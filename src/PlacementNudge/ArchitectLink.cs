using UnityEngine;

namespace PlacementNudge
{
    // optional: leave Architect's own building pieces to its nudge, so the two don't fight
    internal static class ArchitectLink
    {
        private static bool s_found;

        internal static void Find()
        {
            s_found = AppDomain.CurrentDomain.GetAssemblies().Any(a => a.GetName().Name == "Architect");
            if (s_found)
                PlacementNudgeMod.Debug("Architect found, leaving its building pieces alone");
        }

        internal static bool IsPiece(GameObject go)
        {
            if (!s_found || go == null)
                return false;
            try
            {
                foreach (var c in go.GetComponents<Component>())
                {
                    if (c != null && c.GetType().FullName == "Architect.Structure")
                        return true;
                }
            }
            catch
            {
            }
            return false;
        }
    }
}
