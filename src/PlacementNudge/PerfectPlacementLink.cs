using System.Reflection;
using UnityEngine;

namespace PlacementNudge
{
    // optional: when PerfectPlacement is installed, ask it to re-lay a carried group and the items on a moved
    // furniture piece after we move the part. Everything is looked up by name, so nothing breaks without it.
    internal static class PerfectPlacementLink
    {
        private static Func<bool> s_groupActive;
        private static Action<Transform> s_followGroup;
        private static Action<Transform> s_followRiders;
        private static Func<GameObject[]> s_carried;
        private static Func<bool> s_freeTurn;

        internal static bool Found { get; private set; }

        internal static void Find()
        {
            Assembly asm = AppDomain.CurrentDomain.GetAssemblies().FirstOrDefault(a => a.GetName().Name == "PerfectPlacement");
            if (asm == null)
            {
                PlacementNudgeMod.Debug("PerfectPlacement not installed, using vanilla placement only");
                return;
            }
            try
            {
                Type group = asm.GetType("PerfectPlacement.Group");
                Type riders = asm.GetType("PerfectPlacement.FurnitureRiders");
                Type docking = asm.GetType("PerfectPlacement.Docking");
                Type api = asm.GetType("PerfectPlacement.Api");
                s_groupActive = Bind(group, "get_Active") as Func<bool>;
                s_followGroup = Bind(group, "Follow") as Action<Transform>;
                s_followRiders = Bind(riders, "Follow") as Action<Transform>;
                s_freeTurn = Bind(docking, "get_FreeTurn") as Func<bool>;
                s_carried = Bind(api, "CarriedGroup") as Func<GameObject[]>;
                Found = true;
                PlacementNudgeMod.Debug("PerfectPlacement found (group " + (s_followGroup != null) + ", riders " + (s_followRiders != null) + ", carried " + (s_carried != null) + ")");
            }
            catch (Exception e)
            {
                MelonLoader.MelonLogger.Warning("PerfectPlacement is installed but couldn't be linked, nudging without it: " + e.GetBaseException().Message);
            }
        }

        private static Delegate Bind(Type type, string name)
        {
            MethodInfo m = type?.GetMethod(name, BindingFlags.Public | BindingFlags.Static);
            if (m == null)
                return null;
            Type dt = m.ReturnType == typeof(void)
                ? typeof(Action<Transform>)
                : (m.GetParameters().Length == 0 ? typeof(Func<>).MakeGenericType(m.ReturnType) : null);
            return dt == null ? null : System.Delegate.CreateDelegate(dt, m, false);
        }

        // after we move the part, put the rest of a carried group and furniture riders around it again
        internal static void Follow(Transform t)
        {
            try
            {
                if (s_groupActive != null && s_followGroup != null && s_groupActive())
                    s_followGroup(t);
                s_followRiders?.Invoke(t);
            }
            catch (Exception e)
            {
                PlacementNudgeMod.Debug("PerfectPlacement follow failed: " + e.GetBaseException().Message);
            }
        }

        // pieces PerfectPlacement is carrying along, so we don't count them as obstacles
        internal static GameObject[] Carried()
        {
            try
            {
                return s_carried?.Invoke();
            }
            catch
            {
                return null;
            }
        }

        // PerfectPlacement turns in 90 degree steps unless free turning is on
        internal static bool QuarterTurns()
        {
            try
            {
                return s_freeTurn != null && !s_freeTurn();
            }
            catch
            {
                return false;
            }
        }
    }
}
