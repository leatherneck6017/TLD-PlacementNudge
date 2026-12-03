using MelonLoader;

namespace PlacementNudge
{
    internal class PlacementNudgeMod : MelonMod
    {
        internal static bool Enabled => Settings.settings == null || Settings.settings.Enabled;
        internal static bool DebugEnabled => Settings.settings != null && Settings.settings.Debug;

        public override void OnInitializeMelon()
        {
            Settings.OnLoad();
        }

        // every mod is loaded by now, so PerfectPlacement is findable if it's installed
        public override void OnLateInitializeMelon()
        {
            PerfectPlacementLink.Find();
            ArchitectLink.Find();
        }

        public override void OnUpdate()
        {
            NudgeInput.Tick();
        }

        internal static void Debug(string message)
        {
            if (DebugEnabled)
                MelonLogger.Msg(message);
        }
    }
}
