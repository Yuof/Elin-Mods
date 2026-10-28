using HarmonyLib;
using System.Collections.Generic;
using System.Linq;

namespace Elin_AutoExplore
{
    [HarmonyPatch]
    public class IgnoreListPatch
    {
        private const string ActSuffix = " Ignore List";

        [HarmonyPatch(typeof(ActPlan), "GetAction")]
        [HarmonyPrefix]
        public static void Prefix(ActPlan __instance)
        {
            if (!EInput.isShiftDown)
            {
                return;
            }
            var ignoreList = Plugin.Instance.IgnoreList;
            var pos = __instance.pos;

            var harvestTask = TaskHarvest.TryGetAct(ELayer.pc, pos);
            if (harvestTask != null)
            {
                harvestTask.SetTarget(ELayer.pc);
                var targetName = AIActionFinder.HarvestName(harvestTask);
                var isMining = AIActionFinder.IsMiningHarvest(harvestTask);
                var ignored = AIActionFinder.IsIgnored(harvestTask);
                AddToggle(__instance, isMining ? "Mining" : "Gathering", ignored, () =>
                {
                    if (ignored)
                    {
                        ignoreList.Gathering.Remove(targetName);
                        ignoreList.Mining.Remove(targetName);
                    }
                    else
                    {
                        (isMining ? ignoreList.Mining : ignoreList.Gathering).Add(targetName);
                    }
                });
            }

            if (TaskMine.CanMine(pos, ELayer.pc.Tool))
            {
                var targetName = pos.cell.GetBlockName();
                var ignored = ignoreList.Mining.Contains(targetName);
                AddToggle(__instance, "Mining", ignored, () =>
                {
                    if (ignored) ignoreList.Mining.Remove(targetName);
                    else ignoreList.Mining.Add(targetName);
                });
            }

            if (pos.HasThing)
            {
                var things = pos.Things
                    .Where(t => t.placeState == PlaceState.roaming && !t.isHidden)
                    .GroupBy(AIActionFinder.PickupName)
                    .Select(g => g.First());
                foreach (var thing in things)
                {
                    var name = AIActionFinder.PickupName(thing);
                    var ignored = AIActionFinder.IsIgnoredPickup(thing);
                    AddToggle(__instance, $"'{name}' Pickup", ignored, () =>
                    {
                        if (ignored)
                        {
                            ignoreList.Pickup.Remove(name);
                            ignoreList.Pickup.Remove(thing.GetName(NameStyle.Simple));
                        }
                        else
                        {
                            ignoreList.Pickup.Add(name);
                        }
                    });
                }
            }
        }

        private static void AddToggle(ActPlan plan, string list, bool ignored, System.Action toggle)
        {
            var actionName = (ignored ? "Remove from " : "Add to ") + list + ActSuffix;
            var dynamicAct = new DynamicAct(actionName, () =>
            {
                toggle();
                return true;
            });
            plan.list.Add(new ActPlan.Item() { act = dynamicAct });
        }

        [HarmonyPatch(typeof(ActPlan.Item), "Perform")]
        [HarmonyPrefix]
        public static bool Prefix(ActPlan.Item __instance)
        {
            if (__instance.act is DynamicAct act && act.id.EndsWith(ActSuffix))
            {
                act.Perform();
                return false;
            }

            return true;
        }
    }
}
