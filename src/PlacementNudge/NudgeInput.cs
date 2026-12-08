using Il2Cpp;
using UnityEngine;
using InputManager = Il2Cpp.InputManager;

namespace PlacementNudge
{
    internal static class NudgeInput
    {
        private const float RepeatDelay = 0.35f;
        private const float RepeatRate = 0.04f;
        private const float ShiftMultiplier = 5f;

        // forward, back, left, right, up, down (x right, y up, z forward)
        private static readonly Vector3[] Dirs =
        {
            new Vector3(0, 0, 1), new Vector3(0, 0, -1), new Vector3(-1, 0, 0),
            new Vector3(1, 0, 0), new Vector3(0, 1, 0), new Vector3(0, -1, 0)
        };
        private static readonly float[] s_next = new float[6];

        internal static void Tick()
        {
            var s = Settings.settings;
            if (s == null || !s.Enabled)
                return;

            var pm = GameManager.GetPlayerManagerComponent();
            var go = pm != null && pm.IsInMeshPlacementMode() ? pm.GetObjectToPlace() : null;
            if (pm == null || go == null || Blocked() || ArchitectLink.IsPiece(go))
            {
                Array.Clear(s_next, 0, s_next.Length);
                if (ArchitectLink.IsPiece(go))
                    Nudge.Clear();
                return;
            }

            if (Pressed(s.ResetKey) || (s.NumpadKeys && Pressed(KeyCode.Keypad5)))
                Nudge.Reset();

            // the mouse wheel still turns the part while it's frozen
            float wheel = Input.mouseScrollDelta.y;
            if (Nudge.Frozen && Mathf.Abs(wheel) > 0.01f)
            {
                bool fine = s.FineRotationModifier switch
                {
                    1 => Input.GetKey(KeyCode.LeftControl) || Input.GetKey(KeyCode.RightControl),
                    2 => Input.GetKey(KeyCode.LeftAlt) || Input.GetKey(KeyCode.RightAlt),
                    _ => Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift)
                };
                float step = fine ? s.FineRotationAngle : PerfectPlacementLink.QuarterTurns() ? 90f : pm.m_PlaceMeshMouseWheelRotationDegrees;
                Nudge.Turn(wheel > 0f ? step : -step);
            }

            KeyCode[] keys = { s.ForwardKey, s.BackKey, s.LeftKey, s.RightKey, s.UpKey, s.DownKey };
            KeyCode[] pad = { KeyCode.Keypad8, KeyCode.Keypad2, KeyCode.Keypad4, KeyCode.Keypad6, KeyCode.Keypad9, KeyCode.Keypad3 };
            Vector3 move = Vector3.zero;
            for (int i = 0; i < Dirs.Length; i++)
            {
                if (Fire(i, keys[i], s.NumpadKeys ? pad[i] : KeyCode.None))
                    move += Dirs[i];
            }
            if (move == Vector3.zero)
                return;

            float size = s.StepSize == 0 ? 0.001f : s.StepSize == 1 ? 0.005f : 0.01f;
            if (Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift))
                size *= ShiftMultiplier;

            // forward and right follow the camera, flattened so looking down doesn't push the part into the floor
            var cam = GameManager.GetVpFPSCamera().transform;
            Vector3 fwd = new Vector3(cam.forward.x, 0f, cam.forward.z);
            if (fwd.sqrMagnitude < 0.01f)
                fwd = new Vector3(cam.up.x, 0f, cam.up.z);
            fwd.Normalize();
            Vector3 right = Vector3.Cross(Vector3.up, fwd);
            Nudge.Move(pm, (right * move.x + Vector3.up * move.y + fwd * move.z) * size);
        }

        // press, then repeat while held
        private static bool Fire(int i, KeyCode key, KeyCode alias)
        {
            float now = Time.unscaledTime;
            if (Pressed(key) || Pressed(alias))
            {
                s_next[i] = now + RepeatDelay;
                return true;
            }
            if (!Held(key) && !Held(alias))
            {
                s_next[i] = 0f;
                return false;
            }
            if (s_next[i] > 0f && now >= s_next[i])
            {
                s_next[i] = now + RepeatRate;
                return true;
            }
            return false;
        }

        private static bool Pressed(KeyCode key)
        {
            return key != KeyCode.None && InputManager.GetKeyDown(InputManager.m_CurrentContext, key);
        }

        private static bool Held(KeyCode key)
        {
            return key != KeyCode.None && Input.GetKey(key);
        }

        // silent in menus, while paused and while typing in the console
        private static bool Blocked()
        {
            return GameManager.m_IsPaused || uConsole.IsOn() || InterfaceManager.IsOverlayActiveImmediate();
        }
    }
}
