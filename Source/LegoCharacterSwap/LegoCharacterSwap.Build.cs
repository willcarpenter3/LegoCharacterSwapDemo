// Copyright Epic Games, Inc. All Rights Reserved.

using UnrealBuildTool;

public class LegoCharacterSwap : ModuleRules
{
	public LegoCharacterSwap(ReadOnlyTargetRules Target) : base(Target)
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
			"LegoCharacterSwap",
			"LegoCharacterSwap/Variant_Platforming",
			"LegoCharacterSwap/Variant_Platforming/Animation",
			"LegoCharacterSwap/Variant_Combat",
			"LegoCharacterSwap/Variant_Combat/AI",
			"LegoCharacterSwap/Variant_Combat/Animation",
			"LegoCharacterSwap/Variant_Combat/Gameplay",
			"LegoCharacterSwap/Variant_Combat/Interfaces",
			"LegoCharacterSwap/Variant_Combat/UI",
			"LegoCharacterSwap/Variant_SideScrolling",
			"LegoCharacterSwap/Variant_SideScrolling/AI",
			"LegoCharacterSwap/Variant_SideScrolling/Gameplay",
			"LegoCharacterSwap/Variant_SideScrolling/Interfaces",
			"LegoCharacterSwap/Variant_SideScrolling/UI"
		});

		// Uncomment if you are using Slate UI
		// PrivateDependencyModuleNames.AddRange(new string[] { "Slate", "SlateCore" });

		// Uncomment if you are using online features
		// PrivateDependencyModuleNames.Add("OnlineSubsystem");

		// To include OnlineSubsystemSteam, add it to the plugins section in your uproject file with the Enabled attribute set to true
	}
}
