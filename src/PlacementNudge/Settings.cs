using System;
using System.IO;
using ModSettings;
using UnityEngine;

namespace PlacementNudge
{
    internal class NudgeSettings : JsonModSettings
    {
        // keep the json next to the dll in Mods/PlacementNudge instead of the Mods root
        public NudgeSettings() : base(Path.Combine("PlacementNudge", "PlacementNudge")) { }

        [Section("Nudge")]
        [Name("Enabled")]
        [Description("Lets you nudge the part you're placing with the keys below. The first nudge freezes the part where it is, so it stops following where you look. Reset puts it back.")]
        public bool Enabled = true;

        [Name("Step size")]
        [Description("How far one key press moves the part. Hold SHIFT for 5 times that.")]
        [Choice("1 mm", "5 mm", "1 cm")]
        public int StepSize = 2;

        [Name("Numpad keys")]
        [Description("Also use the numpad: 8, 2, 4 and 6 to move, 9 and 3 for up and down, 5 to reset.")]
        public bool NumpadKeys = true;

        [Name("Check for overlaps")]
        [Description("Turns the part red and blocks placing when a nudge pushes it into a wall or other object. Turn off to nudge anywhere the game allowed the first spot.")]
        public bool CheckOverlap = true;

        [Name("Fine rotation modifier")]
        [Description("Hold this key while scrolling to turn a frozen part by the fine rotation angle instead of the normal step, even with Perfect Placement's 90 degree turns on. SHIFT still makes nudge moves 5 times bigger.")]
        [Choice("SHIFT", "CTRL", "ALT")]
        public int FineRotationModifier = 0;

        [Name("Fine rotation angle")]
        [Description("How many degrees each scroll notch turns a frozen part while the fine rotation modifier is held.")]
        [Slider(0.1f, 15f, 150, NumberFormat = "{0:F1}")]
        public float FineRotationAngle = 1f;

        [Name("Debug log")]
        [Description("Writes nudge diagnostics to the MelonLoader log.")]
        public bool Debug = false;

        [Section("Keys")]
        [Name("Forward")]
        [Description("Moves the part away from you, the way you're looking.")]
        public KeyCode ForwardKey = KeyCode.UpArrow;

        [Name("Back")]
        [Description("Moves the part toward you.")]
        public KeyCode BackKey = KeyCode.DownArrow;

        [Name("Left")]
        [Description("Moves the part to your left.")]
        public KeyCode LeftKey = KeyCode.LeftArrow;

        [Name("Right")]
        [Description("Moves the part to your right.")]
        public KeyCode RightKey = KeyCode.RightArrow;

        [Name("Up")]
        [Description("Raises the part.")]
        public KeyCode UpKey = KeyCode.PageUp;

        [Name("Down")]
        [Description("Lowers the part.")]
        public KeyCode DownKey = KeyCode.PageDown;

        [Name("Reset")]
        [Description("Drops the nudge and lets the part follow where you look again.")]
        public KeyCode ResetKey = KeyCode.Home;
    }

    internal static class Settings
    {
        internal static NudgeSettings settings;

        public static void OnLoad()
        {
            string dir = Path.Combine(MelonLoader.Utils.MelonEnvironment.ModsDirectory, "PlacementNudge");
            Directory.CreateDirectory(dir);
            try
            {
                settings = new NudgeSettings();
            }
            catch (Exception e)
            {
                // an unreadable json would leave us with no settings, so start fresh
                MelonLoader.MelonLogger.Warning("Couldn't read PlacementNudge.json, resetting to defaults: " + e.GetBaseException().Message);
                File.Delete(Path.Combine(dir, "PlacementNudge.json"));
                settings = new NudgeSettings();
            }
            settings.AddToModSettings("PLACEMENT NUDGE");
        }
    }
}
