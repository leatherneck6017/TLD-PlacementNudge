using HarmonyLib;
using Il2Cpp;

namespace PlacementNudge
{
    internal static class Patches
    {
        // the game just moved the ghost; PerfectPlacement (priority 0) has had its turn. Ours runs after both.
        [HarmonyPatch(typeof(PlayerManager), "DoPositionCheck")]
        private static class DoPositionCheckPatch
        {
            [HarmonyPriority(-100)]
            private static void Postfix(PlayerManager __instance, ref MeshLocationCategory __result)
            {
                try
                {
                    if (PlacementNudgeMod.Enabled)
                        Nudge.OnPositionCheck(__instance, ref __result);
                    else
                        Nudge.Clear();
                }
                catch (Exception e)
                {
                    Nudge.Fail(e);
                }
            }
        }

        // PerfectPlacement rewrites this from its own room check of the un-nudged spot, so decide again
        [HarmonyPatch(typeof(PlayerManager), "CanPlaceCurrentPlaceable")]
        private static class CanPlacePatch
        {
            [HarmonyPriority(-100)]
            private static void Postfix(PlayerManager __instance, ref bool __result)
            {
                if (Nudge.Frozen)
                    __result = Nudge.CanPlace(__instance);
            }
        }

        [HarmonyPatch(typeof(PlayerManager), "ExitMeshPlacement")]
        private static class ExitPatch
        {
            private static void Postfix()
            {
                Nudge.Clear();
            }
        }

        [HarmonyPatch(typeof(PlayerManager), "CancelPlaceMesh")]
        private static class CancelPatch
        {
            private static void Postfix()
            {
                Nudge.Clear();
            }
        }
    }
}
