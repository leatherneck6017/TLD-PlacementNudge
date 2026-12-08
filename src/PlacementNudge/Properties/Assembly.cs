using MelonLoader;

[assembly: MelonInfo(typeof(PlacementNudge.PlacementNudgeMod), "Placement Nudge", "1.0.1", "leatherneck6017")]
[assembly: MelonGame("Hinterland", "TheLongDark")]
// ModSettings has to load first so its settings page can be created
[assembly: MelonAdditionalDependencies("ModSettings")]
// PerfectPlacement is optional, but load after it when it's installed
[assembly: MelonOptionalDependencies("PerfectPlacement")]
