using BepInEx;
using HarmonyLib;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Elin_AutoExplore;

[BepInPlugin("yuof.elin.autoExplore.mod", "Elin AutoExplorer", "1.7.1.0")]
public class Plugin : BaseUnityPlugin
{
    private Chara playerCharacter => ELayer.pc;
    private Point currentPos => this.playerCharacter.pos;
    private MapBounds currentBounds => ELayer._map.bounds;
    private bool isEnable = false;
    private State state = State.Idle;

    // Item the player was holding when auto-eating started (AI_Eat stows it to eat); restored afterwards.
    private Card? heldBeforeEat;
    private bool eatDisplacedHeld;

    private Zone? lastZone;
    private int lastPcHp;
    private AIAct? lastFailedAi;

    private readonly Dictionary<Chara, int> combatStartHp = new Dictionary<Chara, int>();

    // Enemies a combat left unhurt (e.g. invisible player, "don't chase"), with their HP.
    // Skipped until their HP changes, they get adjacent or the player is hurt.
    private readonly Dictionary<Chara, int> stalledEnemies = new Dictionary<Chara, int>();

    public AutoExplorerConfig AutoExplorerConfig { get; private set; } = null!;
    public static Plugin Instance { get; private set; } = null!;
    public  IgnoreList IgnoreList { get; private set; } = null!;

    public bool IsRunning => this.isEnable;

    private AIActionFinder actionFinder = null!;

    private void Awake()
    {
        var harmony = new Harmony("yuof.elin.autoExplore.mod");
        harmony.PatchAll();
        Instance = this;
        this.AutoExplorerConfig = new AutoExplorerConfig(this.Config);
        this.IgnoreList = new IgnoreList(this.AutoExplorerConfig.GatheringRestrictionList, this.AutoExplorerConfig.MiningRestrictionList, this.AutoExplorerConfig.PickupRestrictionList);
        this.actionFinder = new AIActionFinder();

        //this.Logger.LogInfo("AutoExplorer loaded.");
        //this.Logger.LogInfo(harmony.GetPatchedMethods().Select(@base => @base.Name.ToString()).Join());
    }

    private void Unload()
    {
        var harmony = new Harmony("yuof.elin.autoExplore.mod");
        harmony.UnpatchSelf();
    }

    public void Update()
    {
        this.HandleInput();

        if (!this.isEnable) return;

        if (!EClass.core.IsGameStarted
                || this.playerCharacter == null
                || this.playerCharacter.isDead)
        {
            this.isEnable = false;
            return;
        }

        // Sleep recovery is applied when this layer finishes, after the player wakes.
        if (EClass.ui.GetLayer<LayerSleep>())
            return;

        if (ELayer._zone != this.lastZone)
        {
            this.lastZone = ELayer._zone;
            this.actionFinder.ResetForNewZone();
            this.stalledEnemies.Clear();
        }

        if (AIActionFinder.IsOwnLand && !this.AutoExplorerConfig.AllowOnOwnLand.Value)
        {
            this.Stop(Translations.StopOwnLand);
            return;
        }

        if (this.InventoryIsFull())
        {
            this.Stop(Translations.StopInventoryFull);
            return;
        }

        if (this.Drowning())
        {
            this.Stop(Translations.StopDrowning);
            return;
        }

        var currentAi = this.playerCharacter.ai;
        if (currentAi.status == AIAct.Status.Fail && this.state != State.Starting)
        {
            if (HookUserInteraction.UserCanceledAiActs.Contains(currentAi))
            {
                this.Logger.LogWarning("User canceled AIAct. Stopping autoExplore.");
                this.isEnable = false;
                return;
            }

            // Stays current until replaced; log once.
            if (currentAi != this.lastFailedAi)
            {
                this.lastFailedAi = currentAi;
                this.Logger.LogInfo("AIAct failed: " + currentAi.Name);
            }
        }

        if (this.playerCharacter.IsDeadOrSleeping)
            return;

        this.RestoreHeldAfterEating();

        var ai = this.playerCharacter.ai;
        if (!ai.IsRunning || ai.IsIdle)
        {
            if (this.state == State.Combat)
                this.NoteCombatResult();
            this.state = State.Idle;
        }

        if (this.playerCharacter.hp < this.lastPcHp)
            this.stalledEnemies.Clear();
        this.lastPcHp = this.playerCharacter.hp;

        var enemies = this.FindVisibleEnemies();
        var shouldRest = this.AutoExplorerConfig.UseMeditation.Value && this.NeedsRest();
        var shouldEat = this.AutoExplorerConfig.HandleHunger.Value != AutoExplorerConfig.HungerMode.Ignore && this.IsHungry();

        var trap = this.AutoExplorerConfig.HandleTraps.Value ? this.actionFinder.FindTrap() : null;

        switch (this.state)
        {
            case State.Exploring:
                if (shouldEat) { this.HandleFood(); break; }
                if (shouldRest && CanRestOn(this.currentPos, this.playerCharacter)) { this.Rest(); break; }
                // Disarm a trap we walked up to mid-route (only when nothing to fight), so the path past it
                // isn't blocked by the game refusing to step onto the trap. Combat keeps its own state/case.
                if (trap != null && !enemies.Any()) { this.HandleTrap(trap); break; }
                break;
            case State.Combat:
                break;
            case State.Resting:
                if (enemies.Any()) { this.HandleCombat(enemies); break; }
                break;
            case State.Starting:
            case State.Idle:
                if (enemies.Any()) { this.HandleCombat(enemies); break; }
                if (shouldEat) { this.HandleFood(); break; }
                if (shouldRest && this.TryRest()) break;
                if (trap != null) { this.HandleTrap(trap); break; }
                if (this.TryPickUpUnderfoot()) break;
                if (this.AutoExplorerConfig.HandleChests.Value && this.TryHandleAdjacentChest()) break;
                var actions = this.actionFinder.FindPotentialActions();
                if (actions.Any()) { this.HandleActions(actions); break; }
                if (this.AutoExplorerConfig.HandleChests.Value && this.TryHandleImpossibleChest()) break;
                if (this.TryHandleUnusableShrine()) break;
                if (this.AutoExplorerConfig.AutoDescend.Value && !AIActionFinder.IsOwnLand && this.TryDescend()) break;
                this.Stop(Translations.StopNothingToDo);
                break;
            default:
                break;
        }
        //this.Logger.LogInfo("Current State is " + this.state);
    }

    private void Stop(string reason, params object[] args)
    {
        var text = string.Format(Translations.GetTranslation(reason), args);
        this.Logger.LogWarning("Stopping autoExplore: " + text);
        Msg.SayRaw(text);
        this.isEnable = false;
    }

    private void HandleInput()
    {
        if (EInput.isInputFieldActive) return;

        if (this.AutoExplorerConfig.ToggleHarvestingAndMiningMode.Value.IsDown())
        {
            this.Logger.LogInfo("Toggle Harvesting and Mining mode key pressed");
            this.AutoExplorerConfig.SetNextMode();
            return;
        }

        if (Input.GetKeyDown(this.AutoExplorerConfig.ActivationKey.Value))
        {
            this.Logger.LogInfo("L key pressed");
            if (this.isEnable)
            {
                this.isEnable = false;
                this.state = State.Starting;
                this.Logger.LogInfo("Auto explore disabled.");
            }
            else
            {
                this.isEnable = true;
                this.state = State.Starting;
                this.Logger.LogInfo("Auto explore enabled.");
            }
        }

        if (Input.GetKeyDown(this.AutoExplorerConfig.GoDownKey.Value))
        {
            this.Logger.LogInfo("Go down key pressed");
            var stairs = this.actionFinder.FindStairs();
            if (stairs != null)
            {
                this.playerCharacter.SetAIImmediate(stairs);
                this.state = State.Exploring;
            }
        }
        if (Input.GetKeyDown(this.AutoExplorerConfig.GoUpKey.Value))
        {
            this.Logger.LogInfo("Go up key pressed");
            var stairs = this.actionFinder.FindStairs(false);
            if (stairs != null)
            {
                this.playerCharacter.SetAIImmediate(stairs);
                this.state = State.Exploring;
            }
        }

        //this.Logger.LogInfo("Current key: " + Input.inputString);
    }

    // Used by AIActionFinder to emit profiling lines when AutoExplorerConfig.LogPerformance is on.
    internal void LogPerf(string message) => this.Logger.LogMessage(message);

    private bool NeedsRest()
    {
        return this.playerCharacter.hp * 100 < this.playerCharacter.MaxHP * this.AutoExplorerConfig.MinHP.Value
               || this.playerCharacter.mana.value * 100 < this.playerCharacter.mana.max * this.AutoExplorerConfig.MinMP.Value
               || this.playerCharacter.stamina.value <= 0;
    }

    // 1252 = water breathing.
    public static bool CanRestOn(Point p, Chara c) => !p.cell.CanSuffocate() || c.HasElement(1252);

    // Rests here or walks to the nearest dry tile; false if there is none.
    private bool TryRest()
    {
        if (CanRestOn(this.currentPos, this.playerCharacter))
        {
            this.Rest();
            return true;
        }

        var spot = this.actionFinder.FindNearestRestSpot();
        if (spot == null)
            return false;
        this.Logger.LogMessage($"Can't rest underwater, moving to {spot}.");
        this.playerCharacter.SetAIImmediate(new AI_Goto(spot, 0));
        this.state = State.Resting;
        return true;
    }

    private bool InventoryIsFull()
    {
        return this.playerCharacter.burden.GetPhase() >= 3;
    }

    private bool Drowning()
    {
        if (!this.playerCharacter.HasCondition<ConSuffocation>())
            return false;
        return this.playerCharacter.GetCondition<ConSuffocation>().value >= 100;
    }

    private bool IsHungry()
    {
        //this.Logger.LogInfo("Hunger: " + this.playerCharacter.hunger.value);
        return this.playerCharacter.hunger.GetPhase() >= 3;
    }

    private void HandleFood()
    {
        if (this.AutoExplorerConfig.HandleHunger.Value == AutoExplorerConfig.HungerMode.StopAutoExplore)
        {
            this.Stop(Translations.StopHungry);
            return;
        }

        var food = this.FindAutoEatFood();
        if (food == null)
        {
            this.Stop(Translations.StopNoFood);
            return;
        }

        // AI_Eat holds the food in hand (HoldCard), which stows whatever the player was holding (e.g. a
        // pickaxe) back into the pack and leaves the hand empty once eating finishes. Remember it so
        // RestoreHeldAfterEating can put it back, while keeping AI_Eat's proper eating animation/duration.
        this.heldBeforeEat = (this.playerCharacter.held != null && this.playerCharacter.held != food)
            ? this.playerCharacter.held
            : null;
        this.eatDisplacedHeld = false;

        var ai = new AI_Eat() { target = food };
        this.playerCharacter.SetAIImmediate(ai);
        this.state = State.Resting;
    }

    // Prefer ready-to-eat food, then food that still needs prep. Each candidate must pass AI_Eat's own
    // IsValidTarget so the eat action will accept it.
    private Thing? FindAutoEatFood()
    {
        var probe = new AI_Eat { owner = this.playerCharacter };
        return this.playerCharacter.things.Find((Thing a) => this.playerCharacter.CanEat(a, true) && probe.IsValidTarget(a) && !a.c_isImportant, true)
            ?? this.playerCharacter.things.Find((Thing a) => this.playerCharacter.CanEat(a, false) && probe.IsValidTarget(a) && !a.c_isImportant, true);
    }

    // AI_Eat takes the held item out of the hand to eat. Once eating has finished, put it back so the
    // player keeps holding their tool (e.g. a pickaxe between mining actions).
    private void RestoreHeldAfterEating()
    {
        if (this.heldBeforeEat == null)
            return;

        // Wait until eating has actually taken the item out of the hand before watching for completion,
        // so we don't give up during the frame between setting the AI and it starting to run.
        if (!this.eatDisplacedHeld)
        {
            if (this.playerCharacter.held != this.heldBeforeEat)
                this.eatDisplacedHeld = true;
            return;
        }

        if (this.playerCharacter.ai.IsRunning)
            return; // still eating

        var tool = this.heldBeforeEat;
        this.heldBeforeEat = null;
        this.eatDisplacedHeld = false;
        if (!tool.isDestroyed && tool.GetRootCard() == this.playerCharacter)
            this.playerCharacter.HoldCard(tool);
    }


    private void HandleCombat(List<Chara> enemies)
    {
        if (this.AutoExplorerConfig.HandleFighting.Value == false)
        {
            this.state = State.Finished;
            this.Stop(Translations.StopEnemyInSight, enemies[0].Name);
            return;
        }
        if (this.IsBelowCombatHealthLimit())
        {
            this.Stop(Translations.StopLowHealth);
            return;
        }
        var nearestEnemy = enemies.OrderBy(enemy => enemy.pos.Distance(this.currentPos)).First();
        this.Logger.LogMessage($"Current enemies: {enemies.Count()}");
        this.combatStartHp.Clear();
        foreach (var enemy in enemies)
            this.combatStartHp[enemy] = enemy.hp;
        EClass.pc.SetAIImmediate(new GoalAutoCombat(nearestEnemy));
        this.state = State.Combat;
    }

    // The game's auto-combat abort checks (AM_Adv). Restarting combat would reset the half-HP baseline.
    private bool IsBelowCombatHealthLimit()
    {
        var pc = this.playerCharacter;
        var combat = EClass.game.config.autoCombat;
        var hp = pc.Evalue(1421) > 0 ? pc.hp + pc.mana.value : pc.hp;
        return pc.IsCriticallyWounded()
               || (combat.abortOnHalfHP && hp < EClass.player.autoCombatStartHP / 2)
               || (combat.abortOnAllyDying && pc.party.IsCriticallyWounded());
    }

    private void NoteCombatResult()
    {
        if (this.combatStartHp.All(e => !e.Key.isDead && e.Key.hp == e.Value))
        {
            foreach (var e in this.combatStartHp)
            {
                this.Logger.LogMessage($"Combat against {e.Key.Name} made no progress, skipping it for now.");
                this.stalledEnemies[e.Key] = e.Value;
            }
        }
        this.combatStartHp.Clear();
    }

    private bool IsStalled(Chara enemy)
        => this.stalledEnemies.TryGetValue(enemy, out var hp) && hp == enemy.hp && enemy.Dist(this.playerCharacter) > 1;

    private List<Chara> FindVisibleEnemies()
    {
        return ELayer._map.charas
            .Where(chara => chara.hostility == Hostility.Enemy && this.playerCharacter.CanSee(chara) && !this.IsStalled(chara))
            .ToList();
    }

    private void HandleActions(List<AIAct> acts)
    {
        var ai = acts.First();
        this.Logger.LogInfo($"Doing action {ai.Name}/(move:{ai.IsMoveAI}) to point {ai.GetDestinationPoint()}");
        this.playerCharacter.SetAIImmediate(ai);
        this.state = State.Exploring;
    }

    private void HandleTrap(Card trap)
    {
        this.Logger.LogMessage("Handling trap " + trap.Name);
        // Same as clicking "Disarm": takes a turn, can trigger the trap, walks over if out of reach.
        var plan = new ActPlan { ignoreAddCondition = true };
        plan.pos.Set(trap.pos);
        trap.trait.TrySetAct(plan);
        var disarm = plan.list.FirstOrDefault(item => item.act is DynamicAct act && act.id == "actDisarm");
        if (disarm == null)
            return;
        this.playerCharacter.SetNoGoal(); // Perform returns true (turn done) only without a running AI
        if (disarm.Perform())
            EClass.player.EndTurn();
        this.state = State.Disarming;
    }

    // The game only auto-picks on stepping onto a tile, so items landing underfoot are never picked.
    private bool TryPickUpUnderfoot()
    {
        if (!this.currentPos.HasThing)
            return false;
        var picked = false;
        foreach (var thing in this.currentPos.Things.ToArray())
        {
            if (thing.placeState != PlaceState.roaming || !this.actionFinder.CanPick(thing))
                continue;
            this.playerCharacter.Pick(thing);
            if (!thing.isDestroyed && thing.parent == ELayer._zone)
            {
                this.Logger.LogMessage($"Couldn't pick up {thing.Name}, skipping it.");
                this.actionFinder.SkipPickup(thing);
            }
            else
            {
                picked = true;
            }
        }
        return picked;
    }

    // Acts on a chest the moment we're standing next to it (the explore loop walks us adjacent via
    // FindChestApproaches). Lockpicks pickable locks, takes loot from open ones. Unpickable locks are
    // ignored here and dealt with by TryHandleImpossibleChest once the floor is otherwise done.
    private bool TryHandleAdjacentChest()
    {
        var chest = this.actionFinder.FindChests()
            .Where(c => this.currentPos.Distance(c.pos) <= 1)
            .OrderBy(c => this.currentPos.Distance(c.pos))
            .FirstOrDefault();
        if (chest == null)
            return false;

        if (chest.c_lockLv > 0)
        {
            if (!this.actionFinder.CanPickLock(chest))
                return false; // can't pick it; handled at end of floor

            // AI_OpenLock walks to the chest and picks it; it retries until it opens.
            this.Logger.LogMessage("Lockpicking " + chest.Name);
            this.playerCharacter.SetAIImmediate(new AI_OpenLock { target = chest });
            this.state = State.Exploring;
            return true;
        }

        this.LootChest(chest);
        this.state = State.Starting;
        return true;
    }

    // Once the floor is otherwise cleared, walk to any chest whose lock we can never pick, make one real
    // attempt so the player sees the in-game "too hard" message, then stop.
    private bool TryHandleImpossibleChest()
    {
        var chest = this.actionFinder.FindChests()
            .Where(c => c.c_lockLv > 0 && !this.actionFinder.CanPickLock(c))
            .OrderBy(c => this.currentPos.RealDistance(c.pos, this.playerCharacter))
            .FirstOrDefault();
        if (chest == null)
            return false;

        if (this.currentPos.Distance(chest.pos) > 1)
        {
            this.playerCharacter.SetAIImmediate(new AI_Goto(chest.pos, 1));
            this.state = State.Exploring;
            return true;
        }

        chest.trait.TryOpenLock(this.playerCharacter, true);
        this.Stop(Translations.StopChestTooHard, chest.Name);
        return true;
    }

    // Once the floor is otherwise cleared, walk to the nearest shrine we can't auto-use (material/armor)
    // and stop next to it so the player can use it manually.
    private bool TryHandleUnusableShrine()
    {
        var shrine = this.actionFinder.FindUnusableShrines()
            .OrderBy(s => this.currentPos.RealDistance(s.pos, this.playerCharacter))
            .FirstOrDefault();
        if (shrine == null)
            return false;

        if (this.currentPos.Distance(shrine.pos) > 1)
        {
            this.playerCharacter.SetAIImmediate(new AI_Goto(shrine.pos, 1));
            this.state = State.Exploring;
            return true;
        }

        this.Stop(Translations.StopAtShrine, shrine.Name);
        return true;
    }

    private void LootChest(Card chest)
    {
        this.Logger.LogMessage("Looting " + chest.Name);
        foreach (var thing in chest.things.ToList())
        {
            if (this.actionFinder.CanPick(thing, true))
                this.playerCharacter.Pick(thing, false);
        }
    }

    private bool TryDescend()
    {
        // A "Blocked" staircase (TraitStairsLocked) must be unlocked first. The game only allows this
        // once the floor's exit lock is cleared (i.e. the boss/lord is dead), exposed via CanUnlockExit.
        var locked = this.actionFinder.FindLockedStairs();
        if (locked != null)
        {
            if (!ELayer._zone.CanUnlockExit)
                return false; // Boss/lord not defeated yet; we can't open it.

            if (this.currentPos.Distance(locked.pos) <= 1)
            {
                this.Logger.LogMessage("Unlocking blocked staircase.");
                (locked.trait as TraitStairsLocked)!.OnUse(this.playerCharacter);
                this.state = State.Starting; // A real downstairs now exists; re-scan next cycle.
                return true;
            }

            this.playerCharacter.SetAIImmediate(new AI_Goto(locked.pos, 1));
            this.state = State.Exploring;
            return true;
        }

        var stairs = this.actionFinder.FindDownStairs();
        if (stairs != null)
        {
            // Don't descend while a Nefia boss is still alive: MoveZone would pop a confirmation dialog
            // that interrupts automation.
            if (ELayer._zone.IsNefia && ELayer._zone.Boss != null)
                return false;

            if (this.currentPos.Equals(stairs.pos))
            {
                this.Logger.LogMessage("Descending to next floor.");
                (stairs.trait as TraitStairs)!.MoveZone();
                this.state = State.Starting;
                return true;
            }

            this.playerCharacter.SetAIImmediate(new AI_Goto(stairs.pos, 0));
            this.state = State.Exploring;
            return true;
        }

        return false;
    }

    private void Rest()
    {
        this.Logger.LogMessage("Resting");
        var hasBed = this.playerCharacter.things.Find<TraitBed>() != null;
        var canSleep = this.playerCharacter.CanSleep() && hasBed;
        if (!canSleep)
        {
            var Ai = new AI_Meditate();
            this.playerCharacter.SetAIImmediate(Ai);
        }
        else
        {
            var action = new HotItemActionSleep();
            action.Perform();
        }
        this.state = State.Resting;
    }

    private enum State
    {
        Starting,
        Idle,
        Exploring,
        Combat,
        Disarming,
        Resting,
        Finished
    }
}
