// Copyright Epic Games, Inc. All Rights Reserved.

#pragma once

#include "CoreMinimal.h"
#include "GameFramework/GameModeBase.h"
#include "LegoCharacterSwapGameMode.generated.h"

class ALegoCharacterSwapCharacter;
/**
 *  Simple GameMode for a third person game
 */
UCLASS(abstract)
class ALegoCharacterSwapGameMode : public AGameModeBase
{
	GENERATED_BODY()

public:
	
	/** Constructor */
	ALegoCharacterSwapGameMode();
	
	UPROPERTY(EditAnywhere, BlueprintReadWrite, meta = (AllowPrivateAccess = "true"))
	TArray<ALegoCharacterSwapCharacter*> OtherCharacters;
	
	UPROPERTY(EditAnywhere, BlueprintReadWrite, meta = (AllowPrivateAccess = "true"))
	ALegoCharacterSwapCharacter* CurrentPlayerCharacter;
};



