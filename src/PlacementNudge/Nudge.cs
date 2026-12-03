using Il2Cpp;
using UnityEngine;

namespace PlacementNudge
{
    // Once you nudge, the part is frozen at the spot the game had picked and moved by an offset we keep.
    // Every frame after the game (and PerfectPlacement) have positioned the ghost, we put it back there.
    internal static class Nudge
    {
        // furthest a part can be pushed from the spot it was frozen at
        private const float MaxReach = 1f;
        // shrinks the overlap box so a part resting on something doesn't count as inside it
        private const float Margin = 0.006f;

        internal static bool Frozen;

        private static Transform s_ghost, s_refused;
        private static Vector3 s_lastPos, s_anchor, s_basePos, s_offset;
        private static Quaternion s_lastRot, s_baseRot;
        private static int s_lastCategory, s_frozenCategory;
        private static bool s_haveLast, s_haveBox, s_blocked, s_limitShown, s_decoration;
        private static Bounds s_box;
        private static readonly HashSet<int> s_ignored = new HashSet<int>();

        internal static void Clear()
        {
            Frozen = false;
            s_ghost = null;
            s_refused = null;
            s_haveLast = false;
            s_haveBox = false;
            s_blocked = false;
            s_limitShown = false;
            s_offset = Vector3.zero;
            s_ignored.Clear();
        }

        internal static void Fail(Exception e)
        {
            PlacementNudgeMod.Debug("nudge failed, dropping it: " + e);
            Clear();
        }

        // runs after every DoPositionCheck; while frozen it takes over the ghost's position and the verdict
        internal static void OnPositionCheck(PlayerManager pm, ref MeshLocationCategory result)
        {
            var go = pm.GetObjectToPlace();
            if (go == null || ArchitectLink.IsPiece(go))
            {
                Clear();
                return;
            }
            var t = go.transform;
            if (t != s_ghost)
            {
                Clear();
                s_ghost = t;
            }
            if (!Frozen)
            {
                s_lastPos = t.position;
                s_lastRot = t.rotation;
                s_lastCategory = (int)result;
                s_haveLast = true;
                return;
            }

            Vector3 pos = s_basePos + s_offset;
            t.SetPositionAndRotation(pos, s_baseRot);
            // carried group and furniture riders; no-op without PerfectPlacement
            PerfectPlacementLink.Follow(t);
            if (s_decoration)
                pm.ApplyObjectPositionToDecorationItemChain();

            s_blocked = Settings.settings.CheckOverlap && s_haveBox && Hits(t, pos, s_baseRot, false);
            result = (MeshLocationCategory)Verdict();
            pm.m_MeshLocationCategory = result;
        }

        // placing is only allowed on a valid spot; the game's own check reads the category we set
        internal static bool CanPlace(PlayerManager pm)
        {
            return (int)pm.m_MeshLocationCategory == 0;
        }

        // 3 invalid, 11 too close and 21 on a gear item can be fixed by moving; anything else (too far, too windy...) stays
        private static int Verdict()
        {
            int c = s_frozenCategory;
            bool movable = c == 3 || c == 11 || c == 21;
            if ((c != 0 && !movable) || !Settings.settings.CheckOverlap)
                return c;
            return s_blocked ? 3 : 0;
        }

        internal static void Reset()
        {
            if (!Frozen)
                return;
            Frozen = false;
            s_offset = Vector3.zero;
            s_blocked = false;
            s_ignored.Clear();
            HUDMessage.AddMessage("NUDGE RESET", false, false);
            PlacementNudgeMod.Debug("nudge reset");
        }

        internal static void Move(PlayerManager pm, Vector3 delta)
        {
            if (!Frozen && !Freeze(pm))
                return;
            Vector3 next = s_offset + delta;
            Vector3 away = s_basePos + next - s_anchor;
            if (away.magnitude > MaxReach)
            {
                next = away.normalized * MaxReach + s_anchor - s_basePos;
                if (!s_limitShown)
                {
                    s_limitShown = true;
                    HUDMessage.AddMessage("NUDGE LIMIT REACHED", false, false);
                }
            }
            s_offset = next;
        }

        // wheel turns while frozen: spin around the middle of the part, not its pivot
        internal static void Turn(float degrees)
        {
            Quaternion q = Quaternion.AngleAxis(degrees, Vector3.up);
            Vector3 pos = s_basePos + s_offset;
            Vector3 center = s_haveBox ? pos + s_baseRot * Vector3.Scale(s_box.center, s_ghost.lossyScale) : pos;
            s_baseRot = q * s_baseRot;
            s_basePos = center + q * (pos - center) - s_offset;
        }

        private static bool Freeze(PlayerManager pm)
        {
            var go = pm.GetObjectToPlace();
            if (!s_haveLast || go == null || go.transform != s_ghost || s_refused == s_ghost)
                return false;
            // cooking spots, and ice fishing holes that depend on where the ice is
            if (pm.m_LastGearPlacePoint != null || go.GetComponent<IceFishingHole>() != null)
            {
                s_refused = s_ghost;
                HUDMessage.AddMessage("CAN'T NUDGE THIS ONE", false, false);
                PlacementNudgeMod.Debug("nudge refused for " + go.name);
                return false;
            }

            s_basePos = s_anchor = s_lastPos;
            s_baseRot = s_lastRot;
            s_offset = Vector3.zero;
            s_frozenCategory = s_lastCategory;
            s_decoration = go.GetComponent<DecorationItem>() != null;
            s_haveBox = BuildBox(s_ghost);
            s_blocked = false;
            s_limitShown = false;
            s_ignored.Clear();
            // on a good spot, whatever already touches the part (items on a shelf, say) isn't an obstacle
            if (s_haveBox && s_frozenCategory == 0)
                Hits(s_ghost, s_basePos, s_baseRot, true);
            Frozen = true;
            HUDMessage.AddMessage("NUDGING - " + Settings.settings.ResetKey.ToString().ToUpperInvariant() + " TO RESET", false, false);
            PlacementNudgeMod.Debug("nudge started on " + go.name + ", category " + s_frozenCategory + ", ignoring " + s_ignored.Count + " colliders");
            return true;
        }

        // the part's box in its own space, from its meshes; mesh bounds work even when the vertices can't be read
        private static bool BuildBox(Transform t)
        {
            bool any = false;
            Bounds box = new Bounds();
            foreach (var mf in t.GetComponentsInChildren<MeshFilter>())
            {
                var r = mf.GetComponent<Renderer>();
                if (mf.sharedMesh == null || r == null || !r.enabled)
                    continue;
                Grow(t, mf.transform, mf.sharedMesh.bounds, ref box, ref any);
            }
            foreach (var sm in t.GetComponentsInChildren<SkinnedMeshRenderer>())
            {
                if (sm.enabled)
                    Grow(t, sm.transform, sm.localBounds, ref box, ref any);
            }
            s_box = box;
            return any;
        }

        private static void Grow(Transform root, Transform from, Bounds b, ref Bounds box, ref bool any)
        {
            for (int i = 0; i < 8; i++)
            {
                Vector3 corner = b.center + Vector3.Scale(b.extents, new Vector3((i & 1) == 0 ? -1 : 1, (i & 2) == 0 ? -1 : 1, (i & 4) == 0 ? -1 : 1));
                Vector3 local = root.InverseTransformPoint(from.TransformPoint(corner));
                if (!any)
                {
                    box = new Bounds(local, Vector3.zero);
                    any = true;
                }
                else
                {
                    box.Encapsulate(local);
                }
            }
        }

        // anything solid inside the part's box (a little smaller than the part); with remember on, notes what's there instead
        private static bool Hits(Transform t, Vector3 pos, Quaternion rot, bool remember)
        {
            Vector3 scale = t.lossyScale;
            Vector3 half = Vector3.Scale(s_box.extents, new Vector3(Mathf.Abs(scale.x), Mathf.Abs(scale.y), Mathf.Abs(scale.z)));
            half = new Vector3(Mathf.Max(half.x - Margin, 0.001f), Mathf.Max(half.y - Margin, 0.001f), Mathf.Max(half.z - Margin, 0.001f));
            Vector3 center = pos + rot * Vector3.Scale(s_box.center, scale);
            var found = Physics.OverlapBox(center, half, rot, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);
            var carried = remember ? null : PerfectPlacementLink.Carried();
            bool hit = false;
            foreach (var c in found)
            {
                if (c == null || c.transform.IsChildOf(t) || s_ignored.Contains(c.GetInstanceID()) || IsCarried(c.transform, carried))
                    continue;
                if (remember)
                    s_ignored.Add(c.GetInstanceID());
                else
                    hit = true;
            }
            return hit;
        }

        private static bool IsCarried(Transform c, GameObject[] carried)
        {
            if (carried == null)
                return false;
            foreach (var g in carried)
            {
                if (g != null && c.IsChildOf(g.transform))
                    return true;
            }
            return false;
        }
    }
}
