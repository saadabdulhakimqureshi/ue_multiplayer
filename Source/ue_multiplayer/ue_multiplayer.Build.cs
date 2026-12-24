// Copyright Epic Games, Inc. All Rights Reserved.

using UnrealBuildTool;

public class ue_multiplayer : ModuleRules
{
	public ue_multiplayer(ReadOnlyTargetRules Target) : base(Target)
	{
		PCHUsage = PCHUsageMode.UseExplicitOrSharedPCHs;

		PublicDependencyModuleNames.AddRange(new string[] {
			"Core",
			"CoreUObject",
			"Engine",
			"InputCore",
			"EnhancedInput",
			"AIModule",
			"StateTreeModule",
			"GameplayStateTreeModule",
			"UMG",
			"Slate",
			"OnlineSubsystemSteam",
            "OnlineSubsystem"
        });

		PrivateDependencyModuleNames.AddRange(new string[] { });

		PublicIncludePaths.AddRange(new string[] {
			"ue_multiplayer",
			"ue_multiplayer/Variant_Platforming",
			"ue_multiplayer/Variant_Platforming/Animation",
			"ue_multiplayer/Variant_Combat",
			"ue_multiplayer/Variant_Combat/AI",
			"ue_multiplayer/Variant_Combat/Animation",
			"ue_multiplayer/Variant_Combat/Gameplay",
			"ue_multiplayer/Variant_Combat/Interfaces",
			"ue_multiplayer/Variant_Combat/UI",
			"ue_multiplayer/Variant_SideScrolling",
			"ue_multiplayer/Variant_SideScrolling/AI",
			"ue_multiplayer/Variant_SideScrolling/Gameplay",
			"ue_multiplayer/Variant_SideScrolling/Interfaces",
			"ue_multiplayer/Variant_SideScrolling/UI"
		});

		// Uncomment if you are using Slate UI
		// PrivateDependencyModuleNames.AddRange(new string[] { "Slate", "SlateCore" });

		// Uncomment if you are using online features
		// PrivateDependencyModuleNames.Add("OnlineSubsystem");

		// To include OnlineSubsystemSteam, add it to the plugins section in your uproject file with the Enabled attribute set to true
	}
}
