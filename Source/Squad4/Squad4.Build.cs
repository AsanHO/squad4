// Copyright Epic Games, Inc. All Rights Reserved.

using UnrealBuildTool;

public class Squad4 : ModuleRules
{
	public Squad4(ReadOnlyTargetRules Target) : base(Target)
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
			"Slate"
		});

		PrivateDependencyModuleNames.AddRange(new string[] { });

		PublicIncludePaths.AddRange(new string[] {
			"Squad4",
			"Squad4/Variant_Platforming",
			"Squad4/Variant_Platforming/Animation",
			"Squad4/Variant_Combat",
			"Squad4/Variant_Combat/AI",
			"Squad4/Variant_Combat/Animation",
			"Squad4/Variant_Combat/Gameplay",
			"Squad4/Variant_Combat/Interfaces",
			"Squad4/Variant_Combat/UI",
			"Squad4/Variant_SideScrolling",
			"Squad4/Variant_SideScrolling/AI",
			"Squad4/Variant_SideScrolling/Gameplay",
			"Squad4/Variant_SideScrolling/Interfaces",
			"Squad4/Variant_SideScrolling/UI"
		});

		// Uncomment if you are using Slate UI
		// PrivateDependencyModuleNames.AddRange(new string[] { "Slate", "SlateCore" });

		// Uncomment if you are using online features
		// PrivateDependencyModuleNames.Add("OnlineSubsystem");

		// To include OnlineSubsystemSteam, add it to the plugins section in your uproject file with the Enabled attribute set to true
	}
}
