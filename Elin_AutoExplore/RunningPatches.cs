using HarmonyLib;

namespace Elin_AutoExplore
{
    // Active only while autoexplore runs.
    [HarmonyPatch]
    public static class RunningPatches
    {
        // Walk over trolleys instead of riding them.
        [HarmonyPatch(typeof(TraitTrolley), nameof(TraitTrolley.OnActivateTrap))]
        [HarmonyPrefix]
        public static bool SkipTrolleyRide(Chara c)
        {
            if (!c.IsPC || !Plugin.Instance.IsRunning)
                return true;
            TraitSwitch.haltMove = false;
            return false;
        }

        // Also catches the game's own pickups: stepping on items and smooth-picked drops.
        [HarmonyPatch(typeof(Chara), nameof(Chara.Pick))]
        [HarmonyPrefix]
        public static bool SkipIgnoredPickup(Chara __instance, Thing t, ref Thing __result)
        {
            if (!__instance.IsPC || !Plugin.Instance.IsRunning || !AIActionFinder.IsIgnoredPickup(t))
                return true;
            __result = t.parent == EClass._zone ? t : EClass._zone.AddCard(t, __instance.pos).Thing;
            return false;
        }

        // Configurable low-health limit; also drives the game's own auto-combat abort (AM_Adv).
        [HarmonyPatch(typeof(Chara), nameof(Chara.IsCriticallyWounded))]
        [HarmonyPrefix]
        public static bool CombatStopHealth(Chara __instance, bool includeRide, ref bool __result)
        {
            if (!__instance.IsPC || !Plugin.Instance.IsRunning || (__instance.host != null && !includeRide))
                return true;
            var config = Plugin.Instance.AutoExplorerConfig;
            var countMP = config.CombatStopCountsMP.Value && __instance.Evalue(1421) > 0;
            long hp = countMP ? __instance.hp + __instance.mana.value : __instance.hp;
            long max = countMP ? __instance.MaxHP + __instance.mana.max : __instance.MaxHP;
            __result = hp > 0 && hp * 100 < max * config.CombatStopHP.Value;
            return false;
        }

        // Traps off: visible live traps block pathing (game A* and our flood).
        // Target resolved at runtime; its signature differs between branches (see CellPath).
        [HarmonyPatch]
        public static class AvoidTraps
        {
            public static System.Reflection.MethodBase TargetMethod() => AccessTools.Method(typeof(Cell), "IsPathBlocked");

            public static void Postfix(Cell __instance, ref bool __result)
            {
                if (__result || !Plugin.Instance.IsRunning || Plugin.Instance.AutoExplorerConfig.HandleTraps.Value)
                    return;
                var things = __instance.detail?.things;
                if (things == null)
                    return;
                foreach (var thing in things)
                {
                    if (thing.trait is TraitTrap trap && !thing.isHidden && thing.IsInstalled && !trap.IsJammed)
                    {
                        __result = true;
                        return;
                    }
                }
            }
        }
    }
}
