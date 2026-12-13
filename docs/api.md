# API

CommonLibF4 public methods and namespace functions visible through `RE/Fallout.h`.
This is a manual implementation checklist for F4Forge.
Check an entry when it is implemented; regenerating preserves checked entries with the same signature.
An unchecked entry has not been marked as implemented.
Expand a header to see its methods.

Declarations: 5586.

Events: [CommonLibF4 event candidates](#commonlibf4-event-candidates) · [SDK events](#sdk-events).

<details>
<summary><code>RE/A/AIFormulas.h</code></summary>

## [`RE/A/AIFormulas.h`](../native/lib/commonlibf4/include/RE/A/AIFormulas.h)

- [ ] `ComputePickpocketSuccess` — `std::uint32_t (float, float, std::int32_t, float, Actor *, Actor *, TESForm *, bool)`
- [ ] `GetBarterValue` — `float (float, float, bool, TESObjectREFR *)`

</details>

<details>
<summary><code>RE/A/AIProcess.h</code></summary>

## [`RE/A/AIProcess.h`](../native/lib/commonlibf4/include/RE/A/AIProcess.h)

- [ ] `AddToProcedureIndexRunning` — `void (Actor *, std::int32_t)`
- [ ] `ComputeLastTimeProcessed` — `void ()`
- [ ] `GetActorLightLevel` — `float ()`
- [ ] `GetCommandType` — `COMMAND_TYPE ()`
- [ ] `GetCurrentAmmo` — `TESAmmo *(BGSEquipIndex) const`
- [ ] `GetOccupiedFurniture` — `ObjectRefHandle ()`
- [ ] `IsWeaponSubgraphFinishedLoading` — `bool (const Actor &)`
- [ ] `KnockExplosion` — `void (Actor *, const NiPoint3 &, float)`
- [ ] `PlayIdle` — `bool (Actor &, TESIdleForm *, TESObjectREFR *)`
- [ ] `ProcessGreet` — `bool (Actor *, DIALOGUE_TYPE, DIALOGUE_SUBTYPE, TESObjectREFR *, BGSDialogueBranch *, bool, bool, bool, bool)`
- [ ] `RequestLoadAnimationsForWeaponChange` — `bool (Actor &)`
- [ ] `SetActorsDetectionEvent` — `void (Actor *, const NiPoint3 &, std::int32_t, TESObjectREFR *)`
- [ ] `SetCommandType` — `void (COMMAND_TYPE)`
- [ ] `SetCurrentAmmo` — `void (BGSEquipIndex, TESAmmo *)`
- [ ] `SetEquippedItem` — `void (Actor *, const BGSObjectInstance &, const BGSEquipSlot *)`
- [ ] `SetRunOncePackage` — `void (TESPackage *, Actor *)`
- [ ] `SetWeaponBonesCulled` — `bool (const Actor &, bool, WEAPON_CULL_TYPE)`
- [ ] `SetupSpecialIdle` — `bool (Actor &, DEFAULT_OBJECT, TESIdleForm *, bool, TESObjectREFR *)`
- [ ] `StopCurrentIdle` — `void (Actor *, bool, bool)`

</details>

<details>
<summary><code>RE/A/AITimer.h</code></summary>

## [`RE/A/AITimer.h`](../native/lib/commonlibf4/include/RE/A/AITimer.h)

- [ ] `fTimer` — `static float ()`

</details>

<details>
<summary><code>RE/A/ActiveEffect.h</code></summary>

## [`RE/A/ActiveEffect.h`](../native/lib/commonlibf4/include/RE/A/ActiveEffect.h)

- [ ] `CheckDisplacementSpellOnTarget` — `bool ()`

</details>

<details>
<summary><code>RE/A/ActiveEffectReferenceEffectController.h</code></summary>

## [`RE/A/ActiveEffectReferenceEffectController.h`](../native/lib/commonlibf4/include/RE/A/ActiveEffectReferenceEffectController.h)

- [ ] `EffectShouldFaceTarget` — `virtual bool ()`
- [ ] `GetAllowNo3D` — `virtual bool ()`
- [ ] `GetEffectPersists` — `virtual bool ()`
- [ ] `GetElapsedTime` — `virtual float ()`
- [ ] `GetFacingTarget` — `virtual TESObjectREFR *()`
- [ ] `GetGoryVisuals` — `virtual bool ()`
- [ ] `GetHitEffectArt` — `virtual BGSArtObject *()`
- [ ] `GetHitEffectShader` — `virtual TESEffectShader *()`
- [ ] `GetManagerHandlesSaveLoad` — `virtual bool ()`
- [ ] `GetNoInitialFlare` — `virtual bool ()`
- [ ] `GetScale` — `virtual float ()`
- [ ] `GetSourcePosition` — `virtual const NiPoint3 &()`
- [ ] `GetTargetReference` — `virtual TESObjectREFR *()`
- [ ] `GetUseSourcePosition` — `virtual bool ()`
- [ ] `GetWindPoint` — `virtual const NiPoint3 &()`
- [ ] `HandleEvent` — `virtual void (const BSFixedString &)`
- [ ] `LoadGame` — `virtual void (BGSLoadGameBuffer *)`
- [ ] `RemoveHitEffect` — `virtual void (ReferenceEffect *)`
- [ ] `SaveGame` — `virtual void (BGSSaveGameBuffer *)`
- [ ] `SetWindPoint` — `virtual void (const NiPoint3 &)`
- [ ] `SwitchAttachedRoot` — `virtual void (NiNode *, NiNode *)`

</details>

<details>
<summary><code>RE/A/Actor.h</code></summary>

## [`RE/A/Actor.h`](../native/lib/commonlibf4/include/RE/A/Actor.h)

- [x] `AddPerk` — `void (BGSPerk *, std::uint8_t)`
- [x] `ApplyPerksFromBase` — `virtual void ()`
- [x] `AttachArrow` — `virtual void (const BSTSmartPointer<BipedAnim> &, BGSEquipIndex)`
- [x] `CalculateCachedOwnerIsInCombatantFaction` — `virtual bool () const`
- [x] `CalculateCachedOwnerIsNPC` — `virtual bool () const`
- [x] `CalculateCachedOwnerIsUndead` — `virtual bool () const`
- [x] `CalculateDetectionFormula` — `void (Actor *, DetectionData *)`
- [x] `CalculateLOSLocation` — `virtual NiPoint3 (ACTOR_LOS_LOCATION) const`
- [x] `CanUseIdle` — `bool (TESIdleForm *) const`
- [x] `CheckCast` — `virtual bool (MagicItem *, bool, MagicSystem::CannotCastReason *)`
- [x] `CheckClampDamageModifier` — `virtual float (ActorValueInfo &, float)`
- [x] `CheckTempModifiers` — `virtual void ()`
- [x] `CheckValidTarget` — `virtual bool (TESObjectREFR &) const`
- [x] `ClearAttackStates` — `void ()`
- [ ] `ComputeMotionFeedbackSpeedAndDirection` — `virtual bool (const ActorMotionFeedbackData &, float, ActorMotionFeedbackOutput &)`
- [ ] `CreateActorMover` — `virtual void ()`
- [ ] `CreateMovementController` — `virtual void ()`
- [ ] `DestroyActorMover` — `virtual void ()`
- [x] `DetachArrow` — `virtual void (const BSTSmartPointer<BipedAnim> &, BGSEquipIndex)`
- [ ] `DoHitMe` — `void (const HitData *)`
- [x] `DoReparentWeapon` — `virtual void (const TESObjectWEAP *, BGSEquipIndex, bool)`
- [x] `DrawWeaponMagicHands` — `virtual void (bool)`
- [x] `DrinkPotion` — `virtual bool (AlchemyItem *, std::uint32_t)`
- [x] `DropObject` — `virtual ObjectRefHandle (const BGSObjectInstance &, BSTSmallArray<std::uint32_t, 4> *, std::int32_t, const NiPoint3 *, const NiPoint3 *)`
- [x] `EndDialogue` — `virtual void ()`
- [x] `EndInterruptPackage` — `void (bool)`
- [x] `ExitCover` — `void ()`
- [x] `ForEachPerkEntry` — `virtual void (std::uint8_t, PerkEntryVisitor &) const`
- [x] `ForceDetect` — `void (Actor *, bool, float)`
- [x] `Get3DUpdateFlag` — `virtual bool (RESET_3D_FLAGS) const`
- [x] `GetAcrobatics` — `virtual float () const`
- [x] `GetAimVector` — `void (NiPoint3 &)`
- [x] `GetAlpha` — `virtual float ()`
- [x] `GetAnimationCanBeInterpolated` — `virtual bool () const`
- [x] `GetBodyPartData` — `BGSBodyPartData *()`
- [x] `GetCannibal` — `virtual bool ()`
- [x] `GetClosestBone` — `NiAVObject *(NiPoint3, NiPoint3)`
- [x] `GetCollisionFilter` — `CFilter ()`
- [x] `GetCombatGroup` — `virtual CombatGroup *() const`
- [x] `GetCombatStyle` — `TESCombatStyle *()`
- [x] `GetCrimeGoldValue` — `virtual std::uint32_t (const TESFaction *) const`
- [x] `GetCrimeTrackingFaction` — `TESFaction *()`
- [x] `GetCurrentAmmo` — `TESAmmo *(BGSEquipIndex) const`
- [x] `GetCurrentCollisionGroup` — `std::uint32_t ()`
- [x] `GetCurrentEyeLevel` — `virtual float () const`
- [x] `GetCurrentFireLocation` — `bool (BGSEquipIndex, NiPoint3 &)`
- [x] `GetDesiredSpeed` — `float ()`
- [x] `GetEquippedItem` — `BGSObjectInstance *(BGSObjectInstance *, BGSEquipIndex)`
- [x] `GetEyeAngles` — `virtual void (float &, float &) const`
- [x] `GetEyeHeading` — `virtual float () const`
- [x] `GetEyeVector` — `virtual void (NiPoint3 &, NiPoint3 &, bool) const`
- [x] `GetGhost` — `bool ()`
- [x] `GetHeading` — `virtual float () const`
- [x] `GetHostileToActor` — `bool (Actor *)`
- [x] `GetLevel` — `std::int16_t ()`
- [x] `GetMobilityCrippled` — `std::uint8_t ()`
- [x] `GetMountHandle` — `ActorHandle ()`
- [x] `GetNPC` — `TESNPC *() const noexcept`
- [x] `GetPerkRank` — `std::uint8_t (BGSPerk *)`
- [x] `GetPowerAttackPercent` — `virtual std::uint8_t (POWER_ATTACK_TYPE)`
- [x] `GetResponseString` — `virtual const BSFixedString &() const`
- [x] `GetSex` — `SEX ()`
- [x] `GetSpeakingAnimArchType` — `virtual BGSKeyword *()`
- [x] `GetUsesAttackPercents` — `virtual bool ()`
- [x] `GetVampireFeed` — `virtual bool ()`
- [x] `GoToPrison` — `virtual void (TESFaction *, bool, bool)`
- [ ] `HandleDefaultAnimationSwitch` — `void ()`
- [x] `HandleHealthDamage` — `virtual void (Actor *, float)`
- [ ] `HandleItemEquip` — `void (bool)`
- [x] `HasBeenAttacked` — `virtual bool ()`
- [x] `HasObjects` — `bool (TESBoundObject *, PACKAGE_OBJECT_TYPE, std::int32_t, std::uint32_t, PACKAGE_OBJECT_TYPE &)`
- [x] `HasPerkEntries` — `virtual bool (std::uint8_t) const`
- [x] `InitiateCannibalPackage` — `virtual void (Actor *)`
- [x] `InitiateDialogue` — `virtual bool (Actor *, PackageLocation *, PackageLocation *)`
- [x] `InitiateDoNothingPackage` — `void ()`
- [x] `InitiateFlee` — `virtual void (TESObjectREFR *, bool, bool, bool, TESObjectCELL *, TESObjectREFR *, float, float)`
- [x] `InitiateGetUpPackage` — `virtual void ()`
- [x] `InitiateVampireFeedPackage` — `virtual void (Actor *, TESObjectREFR *)`
- [x] `IsAtPoint` — `virtual bool (const NiPoint3 &, float, bool, bool)`
- [x] `IsCrippled` — `bool ()`
- [x] `IsFollowing` — `bool ()`
- [x] `IsInCombat` — `virtual bool () const`
- [x] `IsInFaction` — `virtual bool (const TESFaction *) const`
- [x] `IsJumping` — `bool ()`
- [x] `IsPathValid` — `bool ()`
- [x] `IsPathing` — `bool ()`
- [x] `IsPathingComplete` — `bool ()`
- [x] `IsPowerAttackCoolingDown` — `virtual bool () const`
- [x] `IsQuadruped` — `bool ()`
- [x] `IsSneaking` — `bool ()`
- [x] `IsVisible` — `bool () const`
- [ ] `KillDying` — `virtual void ()`
- [x] `KillImpl` — `virtual void (Actor *, float, bool, bool)`
- [x] `ModCrimeGoldValue` — `virtual std::uint32_t (TESFaction *, bool, std::int32_t)`
- [x] `ModifyMovementData` — `virtual void (float, NiPoint3 &, NiPoint3 &)`
- [ ] `Move` — `bhkCharacterController *(float, NiPoint3, bool)`
- [x] `PayFine` — `virtual void (TESFaction *, bool, bool)`
- [x] `PerformAction` — `bool (BGSAction *, TESObjectREFR *)`
- [x] `PickUpObject` — `virtual void (TESObjectREFR *, std::int32_t, bool)`
- [x] `PlayPickUpSound` — `virtual void (TESBoundObject *, bool, bool)`
- [x] `PlaySoundByEditorName` — `BSSoundHandle &(BSSoundHandle &, const char *, bool, std::uint32_t) const`
- [ ] `PotentiallyFixRagdollState` — `virtual void ()`
- [ ] `PrecacheData` — `virtual void ()`
- [ ] `ProcessTracking` — `virtual void (float, NiAVObject *)`
- [x] `PutActorInChairBedQuick` — `virtual bool (TESObjectREFR *, std::uint32_t)`
- [x] `PutActorOnMountQuick` — `virtual bool ()`
- [x] `PutCreatedPackage` — `virtual void (TESPackage *, bool, bool, bool)`
- [x] `QLastRiddenMount` — `virtual ActorHandle () const`
- [x] `QSpeakingDone` — `virtual bool () const`
- [x] `ReloadWeapon` — `virtual bool (const BGSObjectInstanceT<TESObjectWEAP> &, BGSEquipIndex)`
- [x] `RemoveCrimeGoldValue` — `virtual void (TESFaction *, bool, std::int32_t)`
- [x] `RemovePerk` — `void (BGSPerk *)`
- [x] `Reset3D` — `void (bool, std::uint32_t, bool, std::uint32_t)`
- [ ] `ResetHavokPhysics` — `virtual void ()`
- [x] `Resurrect` — `virtual void (bool, bool)`
- [x] `RewardExperience` — `void (float, bool, TESObjectREFR *, TESObjectREFR *)`
- [ ] `SPECIALModifiedCallback` — `void (const ActorValueInfo *, float, float)`
- [x] `ServePrisonTime` — `virtual void ()`
- [x] `SetActorStartingPosition` — `virtual void ()`
- [x] `SetAlpha` — `virtual void (float)`
- [x] `SetAvoidanceDisabled` — `virtual void (bool)`
- [x] `SetBeenAttacked` — `virtual void (bool)`
- [x] `SetCannibal` — `virtual void (bool)`
- [ ] `SetCombatGroup` — `virtual void (CombatGroup *)`
- [x] `SetCrimeGoldValue` — `virtual void (TESFaction *, bool, std::uint32_t)`
- [x] `SetCurrentAmmo` — `void (BGSEquipIndex, TESAmmo *)`
- [x] `SetCurrentAmmoCount` — `void (BGSEquipIndex, std::uint32_t)`
- [x] `SetGunState` — `void (GUN_STATE, bool)`
- [x] `SetHeading` — `void (float)`
- [x] `SetInDialoguewithPlayer` — `virtual void (bool)`
- [x] `SetLastRiddenMount` — `virtual void (ActorHandle)`
- [x] `SetLifeState` — `virtual void (ACTOR_LIFE_STATE)`
- [x] `SetPosition` — `virtual void (const NiPoint3 &, bool)`
- [x] `SetRefraction` — `virtual void (bool, float)`
- [x] `SetSneaking` — `virtual bool (bool)`
- [x] `SetSpeakingDone` — `virtual void (bool)`
- [ ] `SetUpTalkingActivatorActor` — `virtual Actor *(Actor *, Actor *&)`
- [x] `SetVampireFeed` — `virtual void (bool)`
- [x] `ShouldDoCharacterUpdate` — `virtual bool () const`
- [x] `ShouldHandleEquipNow` — `virtual bool () const`
- [x] `ShouldPivotToFaceCamera` — `virtual bool () const`
- [ ] `ShouldRespondToActorCollision` — `virtual bool (const MovementMessageActorCollision &, const BSPointerHandleSmartPointer<BSPointerHandleManagerInterface<Actor, HandleManager>> &) const`
- [x] `StartPowerAttackCoolDown` — `virtual void ()`
- [x] `StopCombat` — `virtual void ()`
- [x] `StopInteractingQuick` — `void (bool, bool, bool)`
- [x] `TrespassAlarm` — `void (TESObjectREFR *, TESForm *, std::int32_t)`
- [x] `UnequipObject` — `void (TESBoundObject *, ObjectEquipParams)`
- [ ] `Update` — `virtual void (float)`
- [x] `UpdateActor3DPosition` — `virtual void ()`
- [x] `UpdateAlpha` — `virtual void ()`
- [x] `UpdateCharacterControllerSimulationSettings` — `virtual void (bhkCharacterController &)`
- [ ] `UpdateCombat` — `virtual void ()`
- [x] `UpdateCombatControllerSettings` — `virtual void ()`
- [x] `UpdateFadeSettings` — `virtual void (bhkCharacterController *)`
- [ ] `UpdateFeedbackGraphSpeedAndDirection` — `virtual bool (const ActorMotionFeedbackOutput &)`
- [x] `UpdateMotionDrivenState` — `virtual void ()`
- [ ] `UpdateNoAI` — `virtual void (float)`
- [ ] `UpdateNonRenderSafe` — `virtual void (float)`
- [ ] `UpdateSprinting` — `void ()`
- [x] `UpdateVoiceTimer` — `void (bool)`
- [x] `UseAmmo` — `virtual std::uint32_t (const BGSObjectInstanceT<TESObjectWEAP> &, BGSEquipIndex, std::uint32_t)`
- [x] `UseSkill` — `virtual void (ActorValueInfo *, float, TESForm *)`
- [ ] `ValidateNewPath` — `virtual void (const MovementMessageNewPath &)`
- [ ] `WeaponSwingCallBack` — `virtual void (BGSEquipIndex)`
- [ ] `WornArmorChanged` — `virtual void (const BGSObjectInstance &)`

</details>

<details>
<summary><code>RE/A/ActorEquipManager.h</code></summary>

## [`RE/A/ActorEquipManager.h`](../native/lib/commonlibf4/include/RE/A/ActorEquipManager.h)

- [x] `EquipObject` — `bool (Actor *, const BGSObjectInstance &, std::uint32_t, std::uint32_t, const BGSEquipSlot *, bool, bool, bool, bool, bool)`
- [ ] `GetSingleton` — `static ActorEquipManager *()`
- [ ] `UnequipItem` — `void (Actor *, const EquippedItem *, bool)`
- [x] `UnequipObject` — `bool (Actor *, const BGSObjectInstance *, std::uint32_t, const BGSEquipSlot *, std::uint32_t, bool, bool, bool, bool, const BGSEquipSlot *)`

</details>

<details>
<summary><code>RE/A/ActorPackageData.h</code></summary>

## [`RE/A/ActorPackageData.h`](../native/lib/commonlibf4/include/RE/A/ActorPackageData.h)

- [ ] `ClearProcedureExecState` — `virtual void ()`
- [ ] `GetPackageType` — `virtual PTYPE ()`
- [ ] `GetProcedureExecState` — `virtual IProcedureTreeExecState *()`
- [ ] `InitLoadGame` — `virtual void (ActorPackageLoadFormBuffer *)`
- [ ] `LoadGame` — `virtual void (ActorPackageLoadFormBuffer *)`
- [ ] `ResetPackData` — `virtual void (TESPackage *)`
- [ ] `SaveGame` — `virtual void (BGSSaveFormBuffer *)`
- [ ] `SetProcedureExecState` — `virtual void (IProcedureTreeExecState &)`

</details>

<details>
<summary><code>RE/A/ActorState.h</code></summary>

## [`RE/A/ActorState.h`](../native/lib/commonlibf4/include/RE/A/ActorState.h)

- [ ] `DoGetSitSleepState` — `virtual SIT_SLEEP_STATE () const`
- [ ] `DoSetSitSleepState` — `virtual bool (SIT_SLEEP_STATE)`
- [ ] `GetWeaponMagicDrawn` — `bool () const noexcept`
- [ ] `IsSwimming` — `bool () const noexcept`
- [ ] `SetInIronSightsImpl` — `virtual bool (bool)`
- [ ] `SetReloadingImpl` — `virtual void (bool)`
- [ ] `SetWeaponMagicDrawn` — `virtual bool (bool)`
- [ ] `SetWeaponState` — `virtual bool (WEAPON_STATE)`

</details>

<details>
<summary><code>RE/A/ActorUtils.h</code></summary>

## [`RE/A/ActorUtils.h`](../native/lib/commonlibf4/include/RE/A/ActorUtils.h)

- [ ] `GetEquippedArmorDamageResistance` — `float (Actor *, const ActorValueInfo *)`
- [ ] `RE::ActorUtils::ArmorRatingVisitorBase::PostProcess` — `virtual void (TESBoundObject *)`
- [ ] `RE::ActorUtils::ArmorRatingVisitorBase::ShouldProcess` — `virtual bool (TESBoundObject *)`
- [ ] `RE::ActorUtils::ArmorRatingVisitorBase::operator()` — `std::int64_t (const BGSInventoryItem *, std::uint32_t)`

</details>

<details>
<summary><code>RE/A/ActorValue.h</code></summary>

## [`RE/A/ActorValue.h`](../native/lib/commonlibf4/include/RE/A/ActorValue.h)

- [ ] `GetSingleton` — `static ActorValue *()`

</details>

<details>
<summary><code>RE/A/ActorValueOwner.h</code></summary>

## [`RE/A/ActorValueOwner.h`](../native/lib/commonlibf4/include/RE/A/ActorValueOwner.h)

- [ ] `GetActorValue` — `virtual float (const ActorValueInfo &) const`
- [ ] `GetBaseActorValue` — `virtual float (const ActorValueInfo &) const`
- [ ] `GetIsPlayerOwner` — `virtual bool () const`
- [ ] `GetModifier` — `virtual float (ACTOR_VALUE_MODIFIER, const ActorValueInfo &) const`
- [ ] `GetPermanentActorValue` — `virtual float (const ActorValueInfo &) const`
- [ ] `ModActorValue` — `virtual void (ACTOR_VALUE_MODIFIER, const ActorValueInfo &, float)`
- [ ] `ModBaseActorValue` — `virtual void (const ActorValueInfo &, float)`
- [ ] `RestoreActorValue` — `virtual void (const ActorValueInfo &, float)`
- [ ] `SetActorValue` — `virtual void (const ActorValueInfo &, float)`
- [ ] `SetBaseActorValue` — `virtual void (const ActorValueInfo &, float)`

</details>

<details>
<summary><code>RE/A/AnimationSystemUtils.h</code></summary>

## [`RE/A/AnimationSystemUtils.h`](../native/lib/commonlibf4/include/RE/A/AnimationSystemUtils.h)

- [ ] `WillEventChangeState` — `bool (const TESObjectREFR &, const BSFixedString &)`

</details>

<details>
<summary><code>RE/A/ApplyChangesFunctor.h</code></summary>

## [`RE/A/ApplyChangesFunctor.h`](../native/lib/commonlibf4/include/RE/A/ApplyChangesFunctor.h)

- [ ] `WriteDataImpl` — `virtual void (TESBoundObject &, BGSInventoryItem::Stack &)`

</details>

<details>
<summary><code>RE/A/ApplyColorUpdateEvent.h</code></summary>

## [`RE/A/ApplyColorUpdateEvent.h`](../native/lib/commonlibf4/include/RE/A/ApplyColorUpdateEvent.h)

- [ ] `GetEventSource` — `static EventSource_t *()`

</details>

<details>
<summary><code>RE/A/AttachTechniqueInput.h</code></summary>

## [`RE/A/AttachTechniqueInput.h`](../native/lib/commonlibf4/include/RE/A/AttachTechniqueInput.h)

- [ ] `RE::BSAttachTechniques::AttachTechniqueInput::Clear` — `virtual void ()`

</details>

<details>
<summary><code>RE/B/BGSAnimationSystemUtils.h</code></summary>

## [`RE/B/BGSAnimationSystemUtils.h`](../native/lib/commonlibf4/include/RE/B/BGSAnimationSystemUtils.h)

- [ ] `GetActiveSyncInfo` — `bool (const IAnimationGraphManagerHolder *, ActiveSyncInfo &)`
- [ ] `InitializeActorInstant` — `bool (Actor &, bool)`
- [ ] `IsActiveGraphInTransition` — `bool (const TESObjectREFR *)`

</details>

<details>
<summary><code>RE/B/BGSAttachParentArray.h</code></summary>

## [`RE/B/BGSAttachParentArray.h`](../native/lib/commonlibf4/include/RE/B/BGSAttachParentArray.h)

- [ ] `ClearDataComponent` — `virtual void ()`
- [ ] `CopyComponent` — `virtual void (BaseFormComponent *)`
- [ ] `CopyComponent` — `virtual void (BaseFormComponent *, TESForm *)`
- [ ] `GetFormComponentType` — `virtual std::uint32_t () const`
- [ ] `InitializeDataComponent` — `virtual void ()`
- [ ] `SetParentGroupNumber` — `void (BGSKeyword *, std::uint32_t)`

</details>

<details>
<summary><code>RE/B/BGSAudio.h</code></summary>

## [`RE/B/BGSAudio.h`](../native/lib/commonlibf4/include/RE/B/BGSAudio.h)

- [ ] `GetSoundDescriptor` — `static BGSSoundDescriptorForm *(const char *)`
- [ ] `GetUIOutputModel` — `static const BGSSoundOutput *()`

</details>

<details>
<summary><code>RE/B/BGSBaseAlias.h</code></summary>

## [`RE/B/BGSBaseAlias.h`](../native/lib/commonlibf4/include/RE/B/BGSBaseAlias.h)

- [ ] `ClearExternalQuest` — `virtual void ()`
- [ ] `GetLinkedAlias` — `virtual BGSBaseAlias *() const`
- [ ] `InitItem` — `virtual void ()`
- [ ] `IsQuestObject` — `bool () const noexcept`
- [ ] `Load` — `virtual bool ()`
- [ ] `QExternalQuest` — `virtual TESQuest *() const`
- [ ] `QType` — `virtual const BSFixedString &() const`
- [ ] `UpdateFromExternalAlias` — `virtual void () const`

</details>

<details>
<summary><code>RE/B/BGSBipedObjectForm.h</code></summary>

## [`RE/B/BGSBipedObjectForm.h`](../native/lib/commonlibf4/include/RE/B/BGSBipedObjectForm.h)

- [ ] `FillsBipedSlot` — `virtual bool (std::int32_t) const`

</details>

<details>
<summary><code>RE/B/BGSCharacterTint.h</code></summary>

## [`RE/B/BGSCharacterTint.h`](../native/lib/commonlibf4/include/RE/B/BGSCharacterTint.h)

- [ ] `RE::BGSCharacterTint::Entry::CopyData` — `virtual bool (const Entry)`
- [ ] `RE::BGSCharacterTint::Entry::GetIsIdentical` — `virtual bool (const Entry *)`
- [ ] `RE::BGSCharacterTint::Entry::GetMatchesTemplateDefault` — `virtual bool (const Template::Entry *)`
- [ ] `RE::BGSCharacterTint::Entry::GetType` — `virtual EntryType ()`
- [ ] `RE::BGSCharacterTint::Entry::SetFromTemplateDefault` — `virtual bool (const Template::Entry *)`
- [ ] `RE::BGSCharacterTint::Template::Entry::CopyData` — `virtual void (BGSCharacterTint::Template::Entry *)`
- [ ] `RE::BGSCharacterTint::Template::Entry::GetDefaultValue` — `virtual float ()`
- [ ] `RE::BGSCharacterTint::Template::Entry::InitItem` — `virtual void (TESForm *)`
- [ ] `RE::BGSCharacterTint::Template::Entry::LoadImpl` — `virtual void (TESFile *)`

</details>

<details>
<summary><code>RE/B/BGSConstructibleObject.h</code></summary>

## [`RE/B/BGSConstructibleObject.h`](../native/lib/commonlibf4/include/RE/B/BGSConstructibleObject.h)

- [ ] `GetCreatedItem` — `TESForm *() const noexcept`
- [ ] `GetWorkshopPriority` — `std::uint16_t () const noexcept`
- [ ] `PlayerPassesConditions` — `bool ()`

</details>

<details>
<summary><code>RE/B/BGSCraftItemEvent.h</code></summary>

## [`RE/B/BGSCraftItemEvent.h`](../native/lib/commonlibf4/include/RE/B/BGSCraftItemEvent.h)

- [ ] `EVENT_INDEX` — `static std::uint32_t ()`

</details>

<details>
<summary><code>RE/B/BGSCreatedObjectManager.h</code></summary>

## [`RE/B/BGSCreatedObjectManager.h`](../native/lib/commonlibf4/include/RE/B/BGSCreatedObjectManager.h)

- [ ] `DecrementRef` — `void (AlchemyItem *)`
- [ ] `GetSingleton` — `static BGSCreatedObjectManager *()`
- [ ] `IncrementRef` — `void (AlchemyItem *)`
- [ ] `RE::BGSCreatedObjectManager::BSTCreatedObjectSmartPointerPolicy<T>::Acquire` — `static void (T *)`
- [ ] `RE::BGSCreatedObjectManager::BSTCreatedObjectSmartPointerPolicy<T>::Release` — `static void (T *)`

</details>

<details>
<summary><code>RE/B/BGSDefaultObject.h</code></summary>

## [`RE/B/BGSDefaultObject.h`](../native/lib/commonlibf4/include/RE/B/BGSDefaultObject.h)

- [ ] `GetForm` — `template: T *()`
- [ ] `GetSingleton` — `static BSTArray<BGSDefaultObject *> *()`

</details>

<details>
<summary><code>RE/B/BGSDefaultObjectManager.h</code></summary>

## [`RE/B/BGSDefaultObjectManager.h`](../native/lib/commonlibf4/include/RE/B/BGSDefaultObjectManager.h)

- [ ] `GetDefaultObject` — `TESForm *(DEFAULT_OBJECT) const noexcept`
- [ ] `GetDefaultObject` — `template: T *(DEFAULT_OBJECT) const`
- [ ] `GetSingleton` — `static BGSDefaultObjectManager *()`

</details>

<details>
<summary><code>RE/B/BGSDynamicPersistenceManager.h</code></summary>

## [`RE/B/BGSDynamicPersistenceManager.h`](../native/lib/commonlibf4/include/RE/B/BGSDynamicPersistenceManager.h)

- [ ] `DemoteReference` — `bool (TESObjectREFR *, TESForm *, bool)`
- [ ] `GetSingleton` — `static BGSDynamicPersistenceManager *()`
- [ ] `PromoteReference` — `bool (TESObjectREFR *, TESForm *)`

</details>

<details>
<summary><code>RE/B/BGSEncounterZone.h</code></summary>

## [`RE/B/BGSEncounterZone.h`](../native/lib/commonlibf4/include/RE/B/BGSEncounterZone.h)

- [ ] `IsWorkshop` — `bool () const noexcept`
- [ ] `NeverResets` — `bool () const noexcept`
- [ ] `SetDetachTime` — `void (std::uint32_t)`

</details>

<details>
<summary><code>RE/B/BGSEntryPoint.h</code></summary>

## [`RE/B/BGSEntryPoint.h`](../native/lib/commonlibf4/include/RE/B/BGSEntryPoint.h)

- [ ] `HandleEntryPoint` — `template: void (ENTRY_POINT, Actor *, Args...)`

</details>

<details>
<summary><code>RE/B/BGSEquipType.h</code></summary>

## [`RE/B/BGSEquipType.h`](../native/lib/commonlibf4/include/RE/B/BGSEquipType.h)

- [ ] `GetEquipSlot` — `virtual BGSEquipSlot *(const TBO_InstanceData *) const`
- [ ] `SetEquipSlot` — `virtual void (BGSEquipSlot *)`

</details>

<details>
<summary><code>RE/B/BGSHackTerminal.h</code></summary>

## [`RE/B/BGSHackTerminal.h`](../native/lib/commonlibf4/include/RE/B/BGSHackTerminal.h)

- [ ] `EVENT_INDEX` — `static std::uint32_t ()`

</details>

<details>
<summary><code>RE/B/BGSHeadPart.h</code></summary>

## [`RE/B/BGSHeadPart.h`](../native/lib/commonlibf4/include/RE/B/BGSHeadPart.h)

- [ ] `IsExtraPart` — `bool () const noexcept`

</details>

<details>
<summary><code>RE/B/BGSInventoryInterface.h</code></summary>

## [`RE/B/BGSInventoryInterface.h`](../native/lib/commonlibf4/include/RE/B/BGSInventoryInterface.h)

- [x] `ForceMergeStacks` — `bool (const std::uint32_t &)`
- [x] `GetSingleton` — `static BGSInventoryInterface *()`
- [x] `RequestInventoryItem` — `const BGSInventoryItem *(const std::uint32_t &) const`

</details>

<details>
<summary><code>RE/B/BGSInventoryItem.h</code></summary>

## [`RE/B/BGSInventoryItem.h`](../native/lib/commonlibf4/include/RE/B/BGSInventoryItem.h)

- [x] `FindAndWriteStackData` — `bool (StackDataCompareFunctor &, StackDataWriteFunctor &, bool, ObjectRefHandle)`
- [x] `GetCount` — `std::uint32_t () const noexcept`
- [x] `GetDisplayFullName` — `const char *(const ExtraDataList *) const`
- [x] `GetDisplayFullName` — `const char *(std::uint32_t) const`
- [ ] `GetExtraDataAt` — `ExtraDataList (std::uint32_t)`
- [x] `GetInstanceData` — `TBO_InstanceData *(std::uint32_t) const`
- [x] `GetInventoryValue` — `std::int32_t (std::uint32_t, bool) const`
- [x] `GetStackByID` — `Stack *(std::uint32_t) const`
- [x] `GetStackCount` — `int64_t ()`
- [x] `GetTotalWeight` — `float ()`
- [x] `IsEquipped` — `bool (std::uint32_t)`
- [x] `IsQuestObject` — `bool (std::uint32_t)`
- [x] `MergeStacks` — `void ()`
- [x] `RE::BGSInventoryItem::CheckExtraDataFunctor::CompareData` — `virtual bool (const BGSInventoryItem::Stack &)`
- [x] `RE::BGSInventoryItem::CheckStackIDFunctor::CompareData` — `virtual bool (const BGSInventoryItem::Stack &)`
- [x] `RE::BGSInventoryItem::ModifyModDataFunctor::WriteDataImpl` — `virtual void (TESBoundObject &, BGSInventoryItem::Stack &)`
- [x] `RE::BGSInventoryItem::SetHealthFunctor::WriteDataImpl` — `virtual void (TESBoundObject &, BGSInventoryItem::Stack &)`
- [x] `RE::BGSInventoryItem::Stack::GetCount` — `std::uint32_t () const noexcept`
- [x] `RE::BGSInventoryItem::Stack::IsEquipped` — `bool () const noexcept`
- [x] `RE::BGSInventoryItem::StackDataCompareFunctor::CompareData` — `virtual bool (const BGSInventoryItem::Stack &)`
- [x] `RE::BGSInventoryItem::StackDataCompareFunctor::UseDefaultStackIfNoMatch` — `virtual bool () const`
- [x] `RE::BGSInventoryItem::StackDataWriteFunctor::WriteDataImpl` — `virtual void (TESBoundObject &, BGSInventoryItem::Stack &)`

</details>

<details>
<summary><code>RE/B/BGSInventoryList.h</code></summary>

## [`RE/B/BGSInventoryList.h`](../native/lib/commonlibf4/include/RE/B/BGSInventoryList.h)

- [x] `AddItem2` — `void (TESBoundObject *, std::uint32_t, ExtraDataList *, std::uint16_t) noexcept`
- [x] `AddItem2` — `void (TESBoundObject *, std::uint32_t, std::uint16_t) noexcept`
- [x] `BuildFromContainer` — `void (const TESContainer *)`
- [x] `Clear` — `void () noexcept`
- [x] `FindAndWriteStackDataForItem` — `void (TESBoundObject *, BGSInventoryItem::StackDataCompareFunctor &, BGSInventoryItem::StackDataWriteFunctor &, bool (*)(TESBoundObject *, TESBoundObject *), bool)`
- [x] `FindItemIndex` — `std::uint32_t (TESBoundObject *) const noexcept`
- [x] `ForEachStack` — `void (std::function<bool (BGSInventoryItem &)>, std::function<bool (BGSInventoryItem &, BGSInventoryItem::Stack &)>)`
- [x] `GetItemCount` — `std::uint32_t (TESBoundObject *) const noexcept`
- [x] `GetQuestItemCount` — `std::uint32_t (TESBoundObject *) const noexcept`
- [x] `RemoveItem1` — `void (TESBoundObject *, std::uint32_t, bool) noexcept`
- [x] `RemoveItem1` — `void (TESBoundObject *, std::uint32_t, std::uint32_t, bool) noexcept`
- [x] `StandardObjectCompareCallbackFn` — `static bool (TESBoundObject *, TESBoundObject *)`

</details>

<details>
<summary><code>RE/B/BGSKeyword.h</code></summary>

## [`RE/B/BGSKeyword.h`](../native/lib/commonlibf4/include/RE/B/BGSKeyword.h)

- [ ] `GetIndexForTypedKeyword` — `static uint16_t (const BGSKeyword *, KeywordType)`
- [x] `GetTypedKeywordByIndex` — `static BGSKeyword *(KeywordType, std::uint16_t)`
- [ ] `GetTypedKeywords` — `static auto () -> std::optional<std::span<BSTArray<BGSKeyword *>, std::to_underlying(KeywordType::kTotal)>>`

</details>

<details>
<summary><code>RE/B/BGSKeywordForm.h</code></summary>

## [`RE/B/BGSKeywordForm.h`](../native/lib/commonlibf4/include/RE/B/BGSKeywordForm.h)

- [ ] `AddKeyword` — `void (BGSKeyword *)`
- [ ] `AddKeywords` — `bool (const std::vector<BGSKeyword *> &)`
- [ ] `ClearDataComponent` — `virtual void ()`
- [ ] `CollectAllKeywords` — `virtual void (BSScrapArray<const BGSKeyword *> &, const TBO_InstanceData *) const`
- [ ] `ContainsKeywordString` — `bool (std::string_view) const`
- [ ] `CopyComponent` — `virtual void (BaseFormComponent *)`
- [ ] `CopyKeywords` — `void (const std::vector<BGSKeyword *> &)`
- [x] `ForEachKeyword` — `void (std::function<BSContainer::ForEachResult (BGSKeyword *)>) const`
- [ ] `GetDefaultKeyword` — `virtual BGSKeyword *() const`
- [ ] `GetKeywordAt` — `std::optional<BGSKeyword *> (std::uint32_t) const`
- [ ] `GetKeywordIndex` — `std::optional<std::uint32_t> (BGSKeyword *) const`
- [ ] `GetNumKeywords` — `std::uint32_t () const`
- [x] `HasKeyword` — `virtual bool (const BGSKeyword *, const TBO_InstanceData *) const`
- [ ] `HasKeywordID` — `bool (TESFormID) const`
- [ ] `HasKeywordString` — `bool (std::string_view) const`
- [ ] `InitComponent` — `virtual void ()`
- [ ] `InitializeDataComponent` — `virtual void ()`
- [ ] `RemoveKeyword` — `void (BGSKeyword *)`
- [ ] `RemoveKeywords` — `bool (const std::vector<BGSKeyword *> &)`

</details>

<details>
<summary><code>RE/B/BGSListForm.h</code></summary>

## [`RE/B/BGSListForm.h`](../native/lib/commonlibf4/include/RE/B/BGSListForm.h)

- [ ] `AddScriptAddedForm` — `void (TESForm *)`
- [x] `ContainsItem` — `bool (const TESForm *) const noexcept`
- [x] `ForEachForm` — `void (std::function<BSContainer::ForEachResult (TESForm *)>) const`
- [ ] `GetItemIndex` — `std::optional<std::uint32_t> (const TESForm &) const noexcept`

</details>

<details>
<summary><code>RE/B/BGSLoadGameBuffer.h</code></summary>

## [`RE/B/BGSLoadGameBuffer.h`](../native/lib/commonlibf4/include/RE/B/BGSLoadGameBuffer.h)

- [ ] `GetVersion` — `virtual std::uint8_t ()`
- [ ] `LoadDataEndian` — `void (void *, std::uint32_t, std::uint32_t)`

</details>

<details>
<summary><code>RE/B/BGSLocalizedString.h</code></summary>

## [`RE/B/BGSLocalizedString.h`](../native/lib/commonlibf4/include/RE/B/BGSLocalizedString.h)

- [ ] `c_str` — `const_pointer () const noexcept`
- [ ] `data` — `const_pointer () const noexcept`
- [ ] `empty` — `bool () const noexcept`
- [ ] `length` — `size_type () const noexcept`
- [ ] `operator basic_string_view` — `std::basic_string_view<value_type> () const`
- [ ] `operator=` — `BGSLocalizedString &(std::basic_string_view<value_type>)`
- [ ] `size` — `size_type () const noexcept`
- [ ] `RE::BGSLocalizedStringDL::GetText` — `BGSLocalizedStrings::ScrapStringBuffer (TESFile &) const`
- [ ] `RE::BGSLocalizedStrings::ScrapStringBuffer::GetString` — `const char *() const noexcept`
- [ ] `RE::BSCRC32<BGSLocalizedString>::operator()` — `std::uint32_t (const BGSLocalizedString &) const noexcept`

</details>

<details>
<summary><code>RE/B/BGSLocation.h</code></summary>

## [`RE/B/BGSLocation.h`](../native/lib/commonlibf4/include/RE/B/BGSLocation.h)

- [ ] `IsChild` — `bool (const BGSLocation *) const`
- [ ] `IsParent` — `bool (const BGSLocation *) const`

</details>

<details>
<summary><code>RE/B/BGSMessage.h</code></summary>

## [`RE/B/BGSMessage.h`](../native/lib/commonlibf4/include/RE/B/BGSMessage.h)

- [ ] `AddButton` — `void (MESSAGEBOX_BUTTON *)`
- [ ] `GetConvertedDescription` — `std::uint32_t (BSFixedString &)`

</details>

<details>
<summary><code>RE/B/BGSMessageIcon.h</code></summary>

## [`RE/B/BGSMessageIcon.h`](../native/lib/commonlibf4/include/RE/B/BGSMessageIcon.h)

- [ ] `ClearDataComponent` — `virtual void ()`
- [ ] `CopyComponent` — `virtual void (BaseFormComponent *)`
- [ ] `GetMessageIconTextureName` — `const BSFixedString &() const noexcept`
- [ ] `InitializeDataComponent` — `virtual void ()`
- [ ] `SetMessageIconTextureName` — `void (BSFixedString)`

</details>

<details>
<summary><code>RE/B/BGSMod.h</code></summary>

## [`RE/B/BGSMod.h`](../native/lib/commonlibf4/include/RE/B/BGSMod.h)

- [ ] `RE::BGSMod::Attachment::GetAllLooseMods` — `BSTHashMap<const Mod *, TESObjectMISC *> &()`
- [x] `RE::BGSMod::Attachment::Mod::FindModsForLooseMod` — `static void (TESObjectMISC *, BSScrapArray<BGSMod::Attachment::Mod *> &)`
- [ ] `RE::BGSMod::Attachment::Mod::GetData` — `void (Data &) const`
- [x] `RE::BGSMod::Attachment::Mod::GetLooseMod` — `TESObjectMISC *()`
- [ ] `RE::BGSMod::Attachment::Mod::SetLooseMod` — `void (TESObjectMISC *)`
- [x] `RE::BGSMod::Container::GetData` — `Data *(Data *) const`
- [ ] `RE::BGSMod::Template::Items::ClearDataComponent` — `virtual void ()`
- [ ] `RE::BGSMod::Template::Items::CopyComponent` — `virtual void (BaseFormComponent *)`
- [ ] `RE::BGSMod::Template::Items::CopyComponent` — `virtual void (BaseFormComponent *, TESForm *)`
- [ ] `RE::BGSMod::Template::Items::CreateInstanceDataForObjectAndExtra` — `static void (TESBoundObject &, ExtraDataList &, const INSTANCE_FILTER *, bool)`
- [ ] `RE::BGSMod::Template::Items::GetFormComponentType` — `virtual std::uint32_t () const`
- [ ] `RE::BGSMod::Template::Items::InitComponent` — `virtual void ()`
- [ ] `RE::BGSMod::Template::Items::InitializeDataComponent` — `virtual void ()`

</details>

<details>
<summary><code>RE/B/BGSNote.h</code></summary>

## [`RE/B/BGSNote.h`](../native/lib/commonlibf4/include/RE/B/BGSNote.h)

- [ ] `GetNoteProgram` — `const BSFixedString ()`
- [ ] `GetNoteScene` — `BGSScene *()`
- [ ] `GetNoteSound` — `BGSSoundDescriptorForm *()`
- [ ] `GetNoteTerminal` — `BGSTerminal *()`

</details>

<details>
<summary><code>RE/B/BGSNumericIDIndex.h</code></summary>

## [`RE/B/BGSNumericIDIndex.h`](../native/lib/commonlibf4/include/RE/B/BGSNumericIDIndex.h)

- [ ] `GetNumericID` — `std::uint32_t () const`
- [ ] `IsCreated` — `bool () const noexcept`
- [ ] `IsDefault` — `bool () const noexcept`
- [ ] `SetNumericID` — `void (std::uint32_t)`

</details>

<details>
<summary><code>RE/B/BGSObjectInstanceExtra.h</code></summary>

## [`RE/B/BGSObjectInstanceExtra.h`](../native/lib/commonlibf4/include/RE/B/BGSObjectInstanceExtra.h)

- [x] `AddMod` — `void (const BGSMod::Attachment::Mod &, std::uint8_t, std::uint8_t, bool)`
- [ ] `AttachModToReference` — `static bool (TESObjectREFR &, BGSMod::Attachment::Mod &, std::uint8_t, std::uint8_t)`
- [ ] `CreateBaseInstanceData` — `void (const TESBoundObject &, BSTSmartPointer<TBO_InstanceData> &) const`
- [x] `GetIndexData` — `std::span<BGSMod::ObjectIndexData> () const noexcept`
- [ ] `GetNumMods` — `std::uint32_t (bool)`
- [ ] `HasMod` — `bool (const BGSMod::Attachment::Mod &)`
- [ ] `RemoveInvalidMods` — `std::uint32_t (const BGSAttachParentArray *)`
- [ ] `RemoveMod` — `std::uint32_t (const BGSMod::Attachment::Mod *, std::uint8_t)`

</details>

<details>
<summary><code>RE/B/BGSOpenCloseForm.h</code></summary>

## [`RE/B/BGSOpenCloseForm.h`](../native/lib/commonlibf4/include/RE/B/BGSOpenCloseForm.h)

- [ ] `AutoCloseRef` — `static void (const TESObjectREFR *)`
- [ ] `GetOpenState` — `static OPEN_STATE (const TESObjectREFR *)`
- [ ] `HandleCloseFinish` — `virtual void (TESObjectREFR *, TESObjectREFR *)`
- [ ] `HandleCloseStart` — `virtual void (TESObjectREFR *, TESObjectREFR *, bool)`
- [ ] `HandleOpenFinish` — `virtual void (TESObjectREFR *, TESObjectREFR *)`
- [ ] `HandleOpenStart` — `virtual void (TESObjectREFR *, TESObjectREFR *, bool)`
- [ ] `HasOnlyOpenCloseAnims` — `static bool (const TESObjectREFR *)`
- [ ] `IsAnimating` — `static bool (const TESObjectREFR *)`
- [ ] `IsOpenCloseEvent` — `static bool (const BSFixedString &, const bool &)`
- [ ] `IsOpenCloseForm` — `static bool (TESForm *)`
- [ ] `SetOpenState` — `static bool (const TESObjectREFR *, bool, bool)`

</details>

<details>
<summary><code>RE/B/BGSPerkRankArray.h</code></summary>

## [`RE/B/BGSPerkRankArray.h`](../native/lib/commonlibf4/include/RE/B/BGSPerkRankArray.h)

- [ ] `AllocatePerkRankArray` — `void (std::uint32_t)`
- [ ] `ClearDataComponent` — `virtual void ()`
- [ ] `ClearPerks` — `void (bool)`
- [ ] `CopyComponent` — `virtual void (BaseFormComponent *)`
- [ ] `InitComponent` — `virtual void ()`
- [ ] `InitializeDataComponent` — `virtual void ()`

</details>

<details>
<summary><code>RE/B/BGSPickLockEvent.h</code></summary>

## [`RE/B/BGSPickLockEvent.h`](../native/lib/commonlibf4/include/RE/B/BGSPickLockEvent.h)

- [ ] `EVENT_INDEX` — `static std::uint32_t ()`

</details>

<details>
<summary><code>RE/B/BGSPreloadable.h</code></summary>

## [`RE/B/BGSPreloadable.h`](../native/lib/commonlibf4/include/RE/B/BGSPreloadable.h)

- [ ] `QueueModelsImpl` — `virtual void (void *, IO_TASK_PRIORITY, QueuedFile *, const TBO_InstanceData *)`

</details>

<details>
<summary><code>RE/B/BGSPreviewTransform.h</code></summary>

## [`RE/B/BGSPreviewTransform.h`](../native/lib/commonlibf4/include/RE/B/BGSPreviewTransform.h)

- [ ] `ClearDataComponent` — `virtual void ()`
- [ ] `CopyComponent` — `virtual void (BaseFormComponent *)`
- [ ] `CopyComponent` — `virtual void (BaseFormComponent *, TESForm *)`
- [ ] `GetFormComponentType` — `virtual std::uint32_t () const`
- [ ] `InitComponent` — `virtual void ()`
- [ ] `InitializeDataComponent` — `virtual void ()`

</details>

<details>
<summary><code>RE/B/BGSPrimitive.h</code></summary>

## [`RE/B/BGSPrimitive.h`](../native/lib/commonlibf4/include/RE/B/BGSPrimitive.h)

- [ ] `CreateAbstract` — `static BGSPrimitiveLine *(PRIMITIVE_TYPE, const NiPoint3 *, const NiColorA *)`
- [ ] `IsInside` — `virtual bool (const NiPoint3 &) const`
- [ ] `MakeMultiBoundShape` — `virtual BSMultiBoundShape *(const NiPoint3 &) const`
- [ ] `SetColor` — `virtual void (const NiColorA &)`
- [ ] `SetRadii` — `virtual void (const NiPoint3 &)`

</details>

<details>
<summary><code>RE/B/BGSProjectile.h</code></summary>

## [`RE/B/BGSProjectile.h`](../native/lib/commonlibf4/include/RE/B/BGSProjectile.h)

- [ ] `CollidesWithSmallTransparentLayer` — `bool ()`

</details>

<details>
<summary><code>RE/B/BGSQuestInstanceText.h</code></summary>

## [`RE/B/BGSQuestInstanceText.h`](../native/lib/commonlibf4/include/RE/B/BGSQuestInstanceText.h)

- [ ] `ParseString` — `static void (BSString *, const TESQuest *, std::uint32_t)`

</details>

<details>
<summary><code>RE/B/BGSSaveGameBuffer.h</code></summary>

## [`RE/B/BGSSaveGameBuffer.h`](../native/lib/commonlibf4/include/RE/B/BGSSaveGameBuffer.h)

- [ ] `GetActor` — `virtual Actor *()`
- [ ] `GetForm` — `virtual TESForm *()`
- [ ] `GetReference` — `virtual TESObjectREFR *()`
- [ ] `SaveDataEndian` — `void (const void *, std::uint32_t)`

</details>

<details>
<summary><code>RE/B/BGSSaveLoadFileEntry.h</code></summary>

## [`RE/B/BGSSaveLoadFileEntry.h`](../native/lib/commonlibf4/include/RE/B/BGSSaveLoadFileEntry.h)

- [ ] `DeleteGame` — `void ()`
- [ ] `LoadData` — `void ()`

</details>

<details>
<summary><code>RE/B/BGSSaveLoadManager.h</code></summary>

## [`RE/B/BGSSaveLoadManager.h`](../native/lib/commonlibf4/include/RE/B/BGSSaveLoadManager.h)

- [ ] `BuildSaveGameList` — `void (std::uint64_t)`
- [ ] `GetSaveDirectoryPath` — `void (char *)`
- [ ] `GetSingleton` — `static BGSSaveLoadManager *()`
- [ ] `ProcessEvent` — `virtual BSEventNotifyControl (const SPECIALMenuEvent::NameChangedEvent &, BSTEventSource<SPECIALMenuEvent::NameChangedEvent> *)`
- [ ] `QueueSaveLoadTask` — `void (QUEUED_TASK)`

</details>

<details>
<summary><code>RE/B/BGSScene.h</code></summary>

## [`RE/B/BGSScene.h`](../native/lib/commonlibf4/include/RE/B/BGSScene.h)

- [ ] `ResetAllSceneActions` — `void ()`
- [ ] `SetSceneActive` — `void (bool)`

</details>

<details>
<summary><code>RE/B/BGSSceneAction.h</code></summary>

## [`RE/B/BGSSceneAction.h`](../native/lib/commonlibf4/include/RE/B/BGSSceneAction.h)

- [ ] `CleanUpActionActor` — `virtual void (BGSScene *)`
- [ ] `ClearData` — `virtual void ()`
- [ ] `Copy` — `virtual void ()`
- [ ] `EndAction` — `virtual void (BGSScene *)`
- [ ] `GetActionPercentDone` — `virtual float (const BGSScene *)`
- [ ] `GetActionType` — `virtual SCENE_ACTION_TYPE () const`
- [ ] `InitItem` — `virtual void ()`
- [ ] `InitLoadGame` — `virtual void ()`
- [ ] `IsPackageActive` — `virtual bool (BGSScene *, TESPackage *, Actor *)`
- [ ] `Load` — `virtual void ()`
- [ ] `LoadGame` — `virtual void ()`
- [ ] `OnDelete` — `virtual void ()`
- [ ] `QActionCanEnd` — `virtual bool ()`
- [ ] `QFaceHeadTrackTarget` — `virtual bool (const BGSScene *)`
- [ ] `QIsLooping` — `virtual bool ()`
- [ ] `ResetActionData` — `virtual void ()`
- [ ] `Revert` — `virtual void ()`
- [ ] `SaveGame` — `virtual void ()`
- [ ] `SetInput` — `virtual void ()`
- [ ] `StartAction` — `virtual void (BGSScene *)`
- [ ] `UpdateAction` — `virtual void (BGSScene *)`

</details>

<details>
<summary><code>RE/B/BGSSceneActionNPCResponseDialogue.h</code></summary>

## [`RE/B/BGSSceneActionNPCResponseDialogue.h`](../native/lib/commonlibf4/include/RE/B/BGSSceneActionNPCResponseDialogue.h)

- [ ] `GetCurrentTopicInfo` — `TESTopicInfo *(BGSScene *)`

</details>

<details>
<summary><code>RE/B/BGSSceneActionPlayerDialogue.h</code></summary>

## [`RE/B/BGSSceneActionPlayerDialogue.h`](../native/lib/commonlibf4/include/RE/B/BGSSceneActionPlayerDialogue.h)

- [ ] `GetCurrentTopicInfo` — `TESTopicInfo *(BGSScene *, TESObjectREFR *, std::uint32_t)`

</details>

<details>
<summary><code>RE/B/BGSSoundTagComponent.h</code></summary>

## [`RE/B/BGSSoundTagComponent.h`](../native/lib/commonlibf4/include/RE/B/BGSSoundTagComponent.h)

- [ ] `ClearDataComponent` — `virtual void ()`
- [ ] `CopyComponent` — `virtual void (BaseFormComponent *)`
- [ ] `CopyComponent` — `virtual void (BaseFormComponent *, TESForm *)`
- [ ] `GetFormComponentType` — `virtual std::uint32_t () const`
- [ ] `InitComponent` — `virtual void ()`
- [ ] `InitializeDataComponent` — `virtual void ()`

</details>

<details>
<summary><code>RE/B/BGSStoryEventManager.h</code></summary>

## [`RE/B/BGSStoryEventManager.h`](../native/lib/commonlibf4/include/RE/B/BGSStoryEventManager.h)

- [ ] `AddEvent` — `std::uint32_t (std::uint32_t, const void *)`
- [ ] `AddEvent` — `template: std::uint32_t (const T &)`
- [ ] `GetSingleton` — `static BGSStoryEventManager *()`

</details>

<details>
<summary><code>RE/B/BGSStoryManagerNodeBase.h</code></summary>

## [`RE/B/BGSStoryManagerNodeBase.h`](../native/lib/commonlibf4/include/RE/B/BGSStoryManagerNodeBase.h)

- [ ] `GetQuestsStarted` — `virtual std::uint32_t () const`

</details>

<details>
<summary><code>RE/B/BGSStoryManagerTreeForm.h</code></summary>

## [`RE/B/BGSStoryManagerTreeForm.h`](../native/lib/commonlibf4/include/RE/B/BGSStoryManagerTreeForm.h)

- [ ] `AcceptVisitor` — `virtual BGSStoryManagerTreeVisitor::VisitControl (BGSStoryManagerTreeVisitor &)`
- [ ] `GetChild` — `virtual BGSStoryManagerTreeForm *(std::uint32_t) const`
- [ ] `QChildCount` — `virtual std::uint32_t () const`
- [ ] `QConditions` — `virtual TESCondition *()`

</details>

<details>
<summary><code>RE/B/BGSStoryManagerTreeVisitor.h</code></summary>

## [`RE/B/BGSStoryManagerTreeVisitor.h`](../native/lib/commonlibf4/include/RE/B/BGSStoryManagerTreeVisitor.h)

- [ ] `Revert` — `virtual void ()`
- [ ] `VisitBranchNode` — `virtual VisitControl (BGSStoryManagerBranchNode &)`
- [ ] `VisitQuest` — `virtual VisitControl (TESQuest &)`
- [ ] `VisitQuestNode` — `virtual VisitControl (BGSStoryManagerQuestNode &, bool)`

</details>

<details>
<summary><code>RE/B/BGSSynchronizedAnimationManager.h</code></summary>

## [`RE/B/BGSSynchronizedAnimationManager.h`](../native/lib/commonlibf4/include/RE/B/BGSSynchronizedAnimationManager.h)

- [ ] `GetSingleton` — `static BGSSynchronizedAnimationManager *()`
- [ ] `IsReferenceInSynchronizedScene` — `bool (ObjectRefHandle)`
- [ ] `ProcessEvent` — `virtual BSEventNotifyControl (const AnimationDataCleanupEvent &, BSTEventSource<AnimationDataCleanupEvent> *)`
- [ ] `ProcessEvent` — `virtual BSEventNotifyControl (const AnimationDataSetupEvent &, BSTEventSource<AnimationDataSetupEvent> *)`

</details>

<details>
<summary><code>RE/B/BGSTalkingActivator.h</code></summary>

## [`RE/B/BGSTalkingActivator.h`](../native/lib/commonlibf4/include/RE/B/BGSTalkingActivator.h)

- [ ] `GetReflectedByAutoWater` — `virtual bool ()`

</details>

<details>
<summary><code>RE/B/BGSTerminal.h</code></summary>

## [`RE/B/BGSTerminal.h`](../native/lib/commonlibf4/include/RE/B/BGSTerminal.h)

- [ ] `GetHackDifficultyLockLevel` — `LOCK_LEVEL (TESObjectREFR *)`
- [ ] `IsTerminalRefInUse` — `static bool (TESObjectREFR *)`
- [ ] `Show` — `static void (TESObjectREFR *)`

</details>

<details>
<summary><code>RE/B/BGSTerrainManager.h</code></summary>

## [`RE/B/BGSTerrainManager.h`](../native/lib/commonlibf4/include/RE/B/BGSTerrainManager.h)

- [ ] `RecomputeQuickCullData` — `void (const NiCamera *)`

</details>

<details>
<summary><code>RE/B/BGSTypedKeywordValue.h</code></summary>

## [`RE/B/BGSTypedKeywordValue.h`](../native/lib/commonlibf4/include/RE/B/BGSTypedKeywordValue.h)

- [ ] `RE::BGSTypedKeywordValueArray<TYPE>::AddKeyword` — `void (BGSKeyword *)`
- [ ] `RE::BGSTypedKeywordValueArray<TYPE>::HasKeyword` — `bool (BGSKeyword *)`
- [ ] `RE::detail::BGSKeywordGetIndexForTypedKeyword` — `std::uint16_t (BGSKeyword *, KeywordType)`
- [ ] `RE::detail::BGSKeywordGetTypedKeywordByIndex` — `BGSKeyword *(KeywordType, std::uint16_t)`

</details>

<details>
<summary><code>RE/B/BSAudio.h</code></summary>

## [`RE/B/BSAudio.h`](../native/lib/commonlibf4/include/RE/B/BSAudio.h)

- [ ] `ApplyReverbType` — `virtual void (const std::uint8_t, const BSIReverbType *, std::uint32_t)`
- [ ] `CreateMonitor` — `virtual std::uint32_t (float)`
- [ ] `GetDeviceInfo` — `virtual void ()`
- [ ] `GetGameSound` — `virtual BSGameSound *(const BSResource::ID &)`
- [ ] `GetReceiver` — `virtual const BSAudioMonitor::Receiver *(std::uint32_t)`
- [ ] `GetSystemName` — `virtual const BSFixedString &()`
- [ ] `Init` — `virtual bool ()`
- [ ] `Initialize3D` — `virtual void ()`
- [ ] `ReleaseGameSound` — `virtual void (BSGameSound *)`
- [ ] `ReleaseMonitor` — `virtual void (std::uint32_t)`
- [ ] `Shutdown` — `virtual void ()`
- [ ] `nullfunc_40` — `virtual void ()`

</details>

<details>
<summary><code>RE/B/BSAudioListener.h</code></summary>

## [`RE/B/BSAudioListener.h`](../native/lib/commonlibf4/include/RE/B/BSAudioListener.h)

- [ ] `Reset` — `virtual void (float)`
- [ ] `SetPosition` — `virtual void (const NiPoint3 &)`

</details>

<details>
<summary><code>RE/B/BSAudioManager.h</code></summary>

## [`RE/B/BSAudioManager.h`](../native/lib/commonlibf4/include/RE/B/BSAudioManager.h)

- [ ] `GetPlatformSingleton` — `static BSAudioManager *()`
- [ ] `GetSingleton` — `static BSAudioManager *()`
- [ ] `GetSoundHandle` — `bool (BSSoundHandle &, const BSISoundDescriptor *, float, std::uint32_t, BSISoundDescriptor::ExtraResolutionData *)`
- [ ] `GetSoundHandleByFile` — `void (BSSoundHandle &, const BSResource::ID &, std::uint32_t, std::uint8_t)`
- [ ] `GetSoundHandleByName` — `void (BSSoundHandle &, const char *, float, std::uint32_t, BSISoundDescriptor::ExtraResolutionData *)`

</details>

<details>
<summary><code>RE/B/BSAudioMonitor.h</code></summary>

## [`RE/B/BSAudioMonitor.h`](../native/lib/commonlibf4/include/RE/B/BSAudioMonitor.h)

- [ ] `RE::BSAudioMonitor::Receiver::GetAmplitude` — `float () const noexcept`
- [ ] `RE::BSAudioMonitor::Request::GetID` — `std::uint16_t () const noexcept`
- [ ] `RE::BSAudioMonitor::Request::GetSendLevel` — `float () const noexcept`

</details>

<details>
<summary><code>RE/B/BSAudioUtil.h</code></summary>

## [`RE/B/BSAudioUtil.h`](../native/lib/commonlibf4/include/RE/B/BSAudioUtil.h)

- [ ] `ClampFadeTimeSeconds` — `std::uint16_t (float)`

</details>

<details>
<summary><code>RE/B/BSAwardsSystemUtility.h</code></summary>

## [`RE/B/BSAwardsSystemUtility.h`](../native/lib/commonlibf4/include/RE/B/BSAwardsSystemUtility.h)

- [ ] `DoClearAward` — `virtual void (std::int32_t)`
- [ ] `DoDestroy` — `virtual void ()`
- [ ] `DoGetUltimateAwardEarned` — `virtual bool () const`
- [ ] `DoInitialize` — `virtual void ()`
- [ ] `DoRegister` — `virtual void ()`
- [ ] `DoUnlockAward` — `virtual void (std::int32_t)`
- [ ] `GetSingleton` — `static BSAwardsSystemUtility &()`

</details>

<details>
<summary><code>RE/B/BSCRC32.h</code></summary>

## [`RE/B/BSCRC32.h`](../native/lib/commonlibf4/include/RE/B/BSCRC32.h)

- [ ] `RE::BSCRC32<Key>::operator()` — `std::uint32_t (Key) const noexcept`
- [ ] `RE::BSCRC32<std::basic_string_view<CharT>>::operator()` — `std::uint32_t (std::basic_string_view<CharT>) const noexcept`
- [ ] `RE::BSCRC32<std::nullptr_t>::operator()` — `std::uint32_t (std::nullptr_t) const noexcept`
- [ ] `RE::detail::GenerateCRC32` — `std::uint32_t (std::span<const std::uint8_t>) noexcept`

</details>

<details>
<summary><code>RE/B/BSCubeMapCamera.h</code></summary>

## [`RE/B/BSCubeMapCamera.h`](../native/lib/commonlibf4/include/RE/B/BSCubeMapCamera.h)

- [ ] `Click` — `virtual void (FaceEnableFlags, bool, bool, bool)`

</details>

<details>
<summary><code>RE/B/BSCullingProcess.h</code></summary>

## [`RE/B/BSCullingProcess.h`](../native/lib/commonlibf4/include/RE/B/BSCullingProcess.h)

- [ ] `AppendNonAccum` — `virtual void (NiAVObject *)`
- [ ] `TestBaseVisibility` — `virtual void (BSMultiBound *)`
- [ ] `TestBaseVisibility` — `virtual void (BSOcclusionPlane *)`
- [ ] `TestBaseVisibility` — `virtual void (const NiBound *)`

</details>

<details>
<summary><code>RE/B/BSExternalAudioIO.h</code></summary>

## [`RE/B/BSExternalAudioIO.h`](../native/lib/commonlibf4/include/RE/B/BSExternalAudioIO.h)

- [ ] `RE::BSExternalAudioIO::ExternalIOInterface::Request` — `virtual BSResource::ErrorCode (const BSResource::ID *, BSExternalAudioIO::ExternalLoad **)`

</details>

<details>
<summary><code>RE/B/BSExtraData.h</code></summary>

## [`RE/B/BSExtraData.h`](../native/lib/commonlibf4/include/RE/B/BSExtraData.h)

- [ ] `CompareForUI` — `virtual bool (const BSExtraData *) const`
- [ ] `CompareImpl` — `virtual bool (const BSExtraData &) const`
- [ ] `GetExtraType` — `EXTRA_DATA_TYPE () const noexcept`

</details>

<details>
<summary><code>RE/B/BSFixedString.h</code></summary>

## [`RE/B/BSFixedString.h`](../native/lib/commonlibf4/include/RE/B/BSFixedString.h)

- [ ] `RE::BSCRC32<detail::BSFixedString<CharT, CS>>::operator()` — `std::uint32_t (const detail::BSFixedString<CharT, CS> &) const noexcept`
- [ ] `RE::detail::BSFixedString<CharT, CS>::BSFixedString<CharT, CS>` — `template: void (BSFixedString<value_type, B> &&) noexcept`
- [ ] `RE::detail::BSFixedString<CharT, CS>::BSFixedString<CharT, CS>` — `template: void (const BSFixedString<value_type, B> &)`
- [ ] `RE::detail::BSFixedString<CharT, CS>::BSFixedString<CharT, CS>` — `template: void (const T &)`
- [ ] `RE::detail::BSFixedString<CharT, CS>::back` — `const_reference () const noexcept`
- [ ] `RE::detail::BSFixedString<CharT, CS>::c_str` — `const_pointer () const noexcept`
- [ ] `RE::detail::BSFixedString<CharT, CS>::contains` — `bool (std::basic_string_view<value_type>) const`
- [ ] `RE::detail::BSFixedString<CharT, CS>::data` — `const_pointer () const noexcept`
- [ ] `RE::detail::BSFixedString<CharT, CS>::empty` — `bool () const noexcept`
- [ ] `RE::detail::BSFixedString<CharT, CS>::front` — `const_reference () const noexcept`
- [ ] `RE::detail::BSFixedString<CharT, CS>::length` — `size_type () const noexcept`
- [ ] `RE::detail::BSFixedString<CharT, CS>::operator basic_string_view<type-parameter-0-0, char_traits<type-parameter-0-0>>` — `std::basic_string_view<value_type> () const noexcept`
- [ ] `RE::detail::BSFixedString<CharT, CS>::operator=` — `BSFixedString<CharT, CS> &(const volatile BSFixedString<CharT, CS> &)`
- [ ] `RE::detail::BSFixedString<CharT, CS>::operator=` — `BSFixedString<CharT, CS> &(const_pointer)`
- [ ] `RE::detail::BSFixedString<CharT, CS>::operator=` — `template: BSFixedString<CharT, CS> &(BSFixedString<value_type, B> &&)`
- [ ] `RE::detail::BSFixedString<CharT, CS>::operator=` — `template: BSFixedString<CharT, CS> &(const BSFixedString<value_type, B> &)`
- [ ] `RE::detail::BSFixedString<CharT, CS>::operator=` — `template: BSFixedString<CharT, CS> &(const T &)`
- [ ] `RE::detail::BSFixedString<CharT, CS>::size` — `size_type () const noexcept`
- [ ] `formatter<RE::detail::BSFixedString<CharT, CS>, CharT>::format` — `template: auto (const RE::detail::BSFixedString<CharT, CS> &, FormatContext &) const`

</details>

<details>
<summary><code>RE/B/BSGFxDisplayObject.h</code></summary>

## [`RE/B/BSGFxDisplayObject.h`](../native/lib/commonlibf4/include/RE/B/BSGFxDisplayObject.h)

- [ ] `RemoveChild` — `void (const BSGFxDisplayObject &) const`

</details>

<details>
<summary><code>RE/B/BSGFxFunctionBase.h</code></summary>

## [`RE/B/BSGFxFunctionBase.h`](../native/lib/commonlibf4/include/RE/B/BSGFxFunctionBase.h)

- [ ] `CallFlashFunction` — `virtual void (const Scaleform::GFx::FunctionHandler::Params &)`

</details>

<details>
<summary><code>RE/B/BSGFxFunctionHandler.h</code></summary>

## [`RE/B/BSGFxFunctionHandler.h`](../native/lib/commonlibf4/include/RE/B/BSGFxFunctionHandler.h)

- [ ] `Call` — `virtual void (const Scaleform::GFx::FunctionHandler::Params &)`

</details>

<details>
<summary><code>RE/B/BSGFxObject.h</code></summary>

## [`RE/B/BSGFxObject.h`](../native/lib/commonlibf4/include/RE/B/BSGFxObject.h)

- [ ] `AcquireFlashObjectByMemberName` — `Scaleform::GFx::Value *(const Scaleform::GFx::Value &, const char *)`
- [ ] `AcquireFlashObjectByPath` — `Scaleform::GFx::Value *(const Scaleform::GFx::Movie &, const char *)`

</details>

<details>
<summary><code>RE/B/BSGFxShaderFXTarget.h</code></summary>

## [`RE/B/BSGFxShaderFXTarget.h`](../native/lib/commonlibf4/include/RE/B/BSGFxShaderFXTarget.h)

- [ ] `AppendShaderFXInfos` — `virtual void (BSTArray<UIShaderFXInfo> &, BSTArray<UIShaderFXInfo> &)`
- [ ] `CreateAndSetFiltersToColor` — `void (const NiColor &, float)`
- [ ] `CreateAndSetFiltersToColor` — `void (std::uint8_t, std::uint8_t, std::uint8_t, float)`
- [ ] `CreateAndSetFiltersToHUD` — `void (HUDColorTypes, float)`
- [ ] `EnableShadedBackground` — `void (HUDColorTypes, float)`
- [ ] `ProcessEvent` — `virtual BSEventNotifyControl (const ApplyColorUpdateEvent &, BSTEventSource<ApplyColorUpdateEvent> *)`
- [ ] `SetToHUDColor` — `void (bool)`

</details>

<details>
<summary><code>RE/B/BSGeometry.h</code></summary>

## [`RE/B/BSGeometry.h`](../native/lib/commonlibf4/include/RE/B/BSGeometry.h)

- [ ] `GetCustomIndexBuffer` — `virtual BSGraphics::IndexBuffer *()`
- [ ] `GetRenderableTris` — `virtual std::uint32_t (std::uint32_t)`
- [ ] `GetSegmentData` — `virtual BSGeometrySegmentData *()`
- [ ] `IsBSCombinedTriShape` — `virtual BSCombinedTriShape *()`
- [ ] `IsBSMergeInstancedTriShape` — `virtual BSMergeInstancedTriShape *()`
- [ ] `IsMultiIndexTriShape` — `virtual BSMultiIndexTriShape *()`
- [ ] `SetSegmentData` — `virtual void (BSGeometrySegmentData *)`
- [ ] `UpdatePropertyControllers` — `virtual void (NiUpdateData &)`

</details>

<details>
<summary><code>RE/B/BSGraphics.h</code></summary>

## [`RE/B/BSGraphics.h`](../native/lib/commonlibf4/include/RE/B/BSGraphics.h)

- [ ] `GetCurrentRendererWindow` — `RendererWindow *()`
- [ ] `GetRendererData` — `RendererData *()`
- [ ] `RE::BSGraphics::RenderTargetManager::GetSingleton` — `static RenderTargetManager *()`
- [ ] `RE::BSGraphics::RenderTargetManager::SetEnableDynamicResolution` — `void (bool)`
- [ ] `RE::BSGraphics::Renderer::Begin` — `void (std::uint32_t)`
- [ ] `RE::BSGraphics::Renderer::DecRef` — `void (Buffer *)`
- [ ] `RE::BSGraphics::Renderer::End` — `void ()`
- [ ] `RE::BSGraphics::Renderer::IncRef` — `void (Buffer *)`
- [ ] `RE::BSGraphics::Renderer::Lock` — `void ()`
- [ ] `RE::BSGraphics::Renderer::Unlock` — `void ()`
- [ ] `RE::BSGraphics::RendererWindow::GetWindowRect` — `template: NiRect<T> () const`
- [ ] `RE::BSGraphics::State::GetSingleton` — `static State *()`
- [ ] `RE::BSGraphics::Utility::ConvertHALFToNiPoint3Stream` — `void (const std::uint16_t *, NiPoint3 *, std::uint32_t, std::uint32_t)`
- [ ] `RE::BSGraphics::Utility::ConvertNiPoint3ToHALFStream` — `void (const NiPoint3 *, std::uint16_t *, std::uint32_t)`
- [ ] `RE::BSGraphics::Utility::PackVertexData` — `std::uint64_t (std::uint32_t, NiPoint3 *, NiPoint2 *, NiColorA *, NiPoint3 *, NiPoint3 *, NiPoint3 *, NiColorA *, NiColorA *, std::uint8_t *, NiColorA *, NiColorA *, float *, void *, std::uint32_t *, std::uint16_t *, std::uint32_t, std::uint16_t *, std::uint32_t)`
- [ ] `RE::BSGraphics::Utility::UnpackVertexData` — `void (const std::uint8_t *, const std::uint16_t, const std::uint64_t, NiPoint3 *, NiPoint2 *, NiPoint2 *, NiPoint3 *, NiPoint3 *, NiPoint3 *, NiColorA *, NiColorA *, std::uint8_t *, std::uint8_t *, std::uint8_t *, std::uint8_t *)`
- [ ] `RE::BSGraphics::VertexDesc::ClearAttributeOffsets` — `void ()`
- [ ] `RE::BSGraphics::VertexDesc::ClearFlag` — `void (Vertex::Flags)`
- [ ] `RE::BSGraphics::VertexDesc::GetAttributeOffset` — `std::uint32_t (Vertex::Attribute) const`
- [ ] `RE::BSGraphics::VertexDesc::GetFlags` — `Vertex::Flags () const`
- [ ] `RE::BSGraphics::VertexDesc::GetSize` — `std::uint32_t ()`
- [ ] `RE::BSGraphics::VertexDesc::HasFlag` — `bool (Vertex::Flags) const`
- [ ] `RE::BSGraphics::VertexDesc::SetAttributeOffset` — `void (Vertex::Attribute, std::uint32_t)`
- [ ] `RE::BSGraphics::VertexDesc::SetFlag` — `void (Vertex::Flags)`
- [ ] `RE::BSGraphics::VertexDesc::SetFlags` — `void (Vertex::Flags)`

</details>

<details>
<summary><code>RE/B/BSHandleRefObject.h</code></summary>

## [`RE/B/BSHandleRefObject.h`](../native/lib/commonlibf4/include/RE/B/BSHandleRefObject.h)

- [ ] `DecRefCount` — `std::uint32_t ()`
- [ ] `IncRefCount` — `void ()`
- [ ] `QRefCount` — `std::uint32_t () const noexcept`

</details>

<details>
<summary><code>RE/B/BSHavok.h</code></summary>

## [`RE/B/BSHavok.h`](../native/lib/commonlibf4/include/RE/B/BSHavok.h)

- [ ] `RE::HK_TO_NI` — `template: T1 (const T2 &) noexcept`
- [ ] `RE::NI_TO_HK` — `template: T1 (const T2 &) noexcept`

</details>

<details>
<summary><code>RE/B/BSIAudioEffectChain.h</code></summary>

## [`RE/B/BSIAudioEffectChain.h`](../native/lib/commonlibf4/include/RE/B/BSIAudioEffectChain.h)

- [ ] `ForEachEffectImpl` — `virtual void (const BSIAudioEffectVisitorBase &) const`
- [ ] `GetDebugID` — `virtual const char *() const`
- [ ] `QEffectCount` — `virtual std::uint32_t () const`

</details>

<details>
<summary><code>RE/B/BSIMusicTrack.h</code></summary>

## [`RE/B/BSIMusicTrack.h`](../native/lib/commonlibf4/include/RE/B/BSIMusicTrack.h)

- [ ] `DoClearDucking` — `virtual void ()`
- [ ] `DoFinish` — `virtual void (bool, float)`
- [ ] `DoPause` — `virtual void ()`
- [ ] `DoPlay` — `virtual void ()`
- [ ] `DoSetDuckingAttenuation` — `virtual void (std::uint16_t)`
- [ ] `DoUpdate` — `virtual void ()`
- [ ] `GetDurationImpl` — `virtual float () const`
- [ ] `GetMusicStatus` — `virtual MUSIC_STATUS () const`
- [ ] `GetType` — `virtual std::uint32_t () const`
- [ ] `TestCanPlay` — `virtual bool () const`

</details>

<details>
<summary><code>RE/B/BSIMusicType.h</code></summary>

## [`RE/B/BSIMusicType.h`](../native/lib/commonlibf4/include/RE/B/BSIMusicType.h)

- [ ] `DoApplyDuckingAttenuation` — `virtual void (std::uint16_t)`
- [ ] `DoClearDucking` — `virtual void ()`
- [ ] `DoFinish` — `virtual void (bool)`
- [ ] `DoPause` — `virtual void ()`
- [ ] `DoPlay` — `virtual void ()`
- [ ] `DoPrepare` — `virtual void ()`
- [ ] `DoUpdate` — `virtual void ()`

</details>

<details>
<summary><code>RE/B/BSIReverbType.h</code></summary>

## [`RE/B/BSIReverbType.h`](../native/lib/commonlibf4/include/RE/B/BSIReverbType.h)

- [ ] `DoGetDecayHFRatio` — `virtual float () const`
- [ ] `DoGetDecayTime` — `virtual float () const`
- [ ] `DoGetDensity` — `virtual float () const`
- [ ] `DoGetDiffusion` — `virtual float () const`
- [ ] `DoGetHFReference` — `virtual float () const`
- [ ] `DoGetReflectionDelay` — `virtual float () const`
- [ ] `DoGetReflectionLevel` — `virtual std::int32_t () const`
- [ ] `DoGetReverbDelay` — `virtual float () const`
- [ ] `DoGetReverbLevel` — `virtual std::int32_t () const`
- [ ] `DoGetRoomHFLevel` — `virtual std::int32_t () const`
- [ ] `DoGetRoomLevel` — `virtual std::int32_t () const`

</details>

<details>
<summary><code>RE/B/BSISoundCategory.h</code></summary>

## [`RE/B/BSISoundCategory.h`](../native/lib/commonlibf4/include/RE/B/BSISoundCategory.h)

- [ ] `CategoryMute` — `virtual bool () const`
- [ ] `CategoryPaused` — `virtual bool () const`
- [ ] `GetBlockSpeedChange` — `virtual bool () const`
- [ ] `GetCategoryAttenuation` — `virtual std::uint16_t (BSISoundCategoryUtils::FadeType) const`
- [ ] `GetCategoryFrequency` — `virtual float () const`
- [ ] `GetCategoryVolume` — `virtual float () const`
- [ ] `GetDebugID` — `virtual const char *() const`
- [ ] `GetMinFrequencyMult` — `virtual float () const`
- [ ] `GetSkipOPMOverrides` — `virtual bool () const`
- [ ] `Matches` — `virtual bool (BSISoundCategory *, bool) const`
- [ ] `SetCategoryAttenuation` — `virtual void (BSISoundCategoryUtils::FadeType, std::uint16_t)`
- [ ] `SetCategoryFrequency` — `virtual void (float)`
- [ ] `SetCategoryMute` — `virtual void (bool, bool)`
- [ ] `SetCategoryPaused` — `virtual void (bool, bool)`
- [ ] `SetCategoryVolume` — `virtual void (float)`

</details>

<details>
<summary><code>RE/B/BSISoundDescriptor.h</code></summary>

## [`RE/B/BSISoundDescriptor.h`](../native/lib/commonlibf4/include/RE/B/BSISoundDescriptor.h)

- [ ] `DoAudibilityTest` — `virtual bool (float) const`
- [ ] `DoGetMultiResolves` — `virtual bool () const`
- [ ] `DoMultiResolve` — `virtual bool (BSScrapArray<Resolution> &, ExtraResolutionData *) const`
- [ ] `DoResolve` — `virtual bool (Resolution &, float, ExtraResolutionData *) const`

</details>

<details>
<summary><code>RE/B/BSISoundOutputModel.h</code></summary>

## [`RE/B/BSISoundOutputModel.h`](../native/lib/commonlibf4/include/RE/B/BSISoundOutputModel.h)

- [ ] `DoGetAttenuatesWithDistance` — `virtual bool () const`
- [ ] `DoGetAttenuation` — `virtual const BSIAttenuationCharacteristics *() const`
- [ ] `DoGetAudibility` — `virtual bool (float) const`
- [ ] `DoGetDebugID` — `virtual const char *() const`
- [ ] `DoGetEffectChain` — `virtual const BSIAudioEffectChain *() const`
- [ ] `DoGetHasSpeakerBias` — `virtual bool () const`
- [ ] `DoGetReverbSendLevel` — `virtual float () const`
- [ ] `DoGetSpeakerBias` — `virtual bool (std::uint32_t, std::uint32_t, float (&)[8]) const`
- [ ] `DoGetStaticAttenuation` — `virtual std::uint16_t () const`
- [ ] `DoGetSupportedInputChannels` — `virtual std::uint32_t () const`
- [ ] `DoGetSupportsMonitor` — `virtual bool (std::uint32_t) const`
- [ ] `DoGetTryPlayThroughController` — `virtual bool () const`
- [ ] `DoGetUseDoppler` — `virtual bool () const`
- [ ] `DoGetUseSoSDelay` — `virtual bool () const`
- [ ] `DoGetUsesHRTF` — `virtual bool () const`

</details>

<details>
<summary><code>RE/B/BSIdleInputWatcher.h</code></summary>

## [`RE/B/BSIdleInputWatcher.h`](../native/lib/commonlibf4/include/RE/B/BSIdleInputWatcher.h)

- [ ] `GetSingleton` — `static BSIdleInputWatcher *()`

</details>

<details>
<summary><code>RE/B/BSInputDevice.h</code></summary>

## [`RE/B/BSInputDevice.h`](../native/lib/commonlibf4/include/RE/B/BSInputDevice.h)

- [ ] `ClearInputState` — `virtual void ()`
- [ ] `Initialize` — `virtual void ()`
- [ ] `IsConnected` — `virtual bool () const`
- [ ] `Poll` — `virtual void (float)`
- [ ] `Shutdown` — `virtual void ()`

</details>

<details>
<summary><code>RE/B/BSInputDeviceManager.h</code></summary>

## [`RE/B/BSInputDeviceManager.h`](../native/lib/commonlibf4/include/RE/B/BSInputDeviceManager.h)

- [ ] `GetGamepad` — `BSInputDevice *() const noexcept`
- [ ] `GetSingleton` — `static BSInputDeviceManager *()`
- [ ] `IsGamepadConnected` — `bool () const`

</details>

<details>
<summary><code>RE/B/BSInputEnableLayer.h</code></summary>

## [`RE/B/BSInputEnableLayer.h`](../native/lib/commonlibf4/include/RE/B/BSInputEnableLayer.h)

- [ ] `DecRef` — `std::uint32_t () const`
- [ ] `IncRef` — `std::uint32_t () const`

</details>

<details>
<summary><code>RE/B/BSInputEnableManager.h</code></summary>

## [`RE/B/BSInputEnableManager.h`](../native/lib/commonlibf4/include/RE/B/BSInputEnableManager.h)

- [ ] `AllocateNewLayer` — `bool (BSTSmartPointer<BSInputEnableLayer> &, const char *)`
- [ ] `ClearForcedState` — `void ()`
- [ ] `EnableOtherEvent` — `bool (std::uint32_t, OtherInputEvents::OTHER_EVENT_FLAG, bool, UserEvents::SENDER_ID)`
- [ ] `EnableUserEvent` — `bool (std::uint32_t, UserEvents::USER_EVENT_FLAG, bool, UserEvents::SENDER_ID)`
- [ ] `ForceOtherEventEnabled` — `void (OtherInputEvents::OTHER_EVENT_FLAG, bool)`
- [ ] `ForceUserEventEnabled` — `void (UserEvents::USER_EVENT_FLAG, bool)`
- [ ] `GetSingleton` — `static BSInputEnableManager *()`

</details>

<details>
<summary><code>RE/B/BSInputEventReceiver.h</code></summary>

## [`RE/B/BSInputEventReceiver.h`](../native/lib/commonlibf4/include/RE/B/BSInputEventReceiver.h)

- [ ] `PerformInputProcessing` — `virtual void (const InputEvent *)`

</details>

<details>
<summary><code>RE/B/BSInputEventUser.h</code></summary>

## [`RE/B/BSInputEventUser.h`](../native/lib/commonlibf4/include/RE/B/BSInputEventUser.h)

- [ ] `OnButtonEvent` — `virtual void (const ButtonEvent *)`
- [ ] `OnCharacterEvent` — `virtual void (const CharacterEvent *)`
- [ ] `OnCursorMoveEvent` — `virtual void (const CursorMoveEvent *)`
- [ ] `OnDeviceConnectEvent` — `virtual void (const DeviceConnectEvent *)`
- [ ] `OnKinectEvent` — `virtual void (const KinectEvent *)`
- [ ] `OnMouseMoveEvent` — `virtual void (const MouseMoveEvent *)`
- [ ] `OnThumbstickEvent` — `virtual void (const ThumbstickEvent *)`
- [ ] `ShouldHandleEvent` — `virtual bool (const InputEvent *)`

</details>

<details>
<summary><code>RE/B/BSIntrusiveRefCounted.h</code></summary>

## [`RE/B/BSIntrusiveRefCounted.h`](../native/lib/commonlibf4/include/RE/B/BSIntrusiveRefCounted.h)

- [ ] `DecRef` — `std::uint32_t () const`
- [ ] `IncRef` — `std::uint32_t () const`
- [ ] `QRefCount` — `std::uint32_t () const noexcept`

</details>

<details>
<summary><code>RE/B/BSLightingShaderMaterialBase.h</code></summary>

## [`RE/B/BSLightingShaderMaterialBase.h`](../native/lib/commonlibf4/include/RE/B/BSLightingShaderMaterialBase.h)

- [ ] `ClearTextures` — `virtual void ()`
- [ ] `DoReceiveValuesFromRootMaterial` — `virtual void (const BSShaderData &)`
- [ ] `GetTextures` — `virtual std::uint32_t (NiTexture **, std::uint32_t)`
- [ ] `IsLightingShaderMaterialEnvmap` — `virtual const BSLightingShaderMaterialEnvmap *()`
- [ ] `LoadBinary` — `virtual void (NiStream *)`
- [ ] `OnLoadTextureSet` — `void (const BSTextureSet *)`
- [ ] `OnLoadTextureSet` — `void (const BSTextureSet *, void *)`
- [ ] `OnLoadTextureSet1` — `virtual void (const BSTextureSet *, void *)`
- [ ] `OnLoadTextureSet2` — `virtual void (const BSTextureSet *)`
- [ ] `OnPrefetchTextures` — `virtual void (void *, const BSTextureSet *)`
- [ ] `SaveBinary` — `virtual void (NiStream *)`

</details>

<details>
<summary><code>RE/B/BSMaterialObject.h</code></summary>

## [`RE/B/BSMaterialObject.h`](../native/lib/commonlibf4/include/RE/B/BSMaterialObject.h)

- [ ] `EnsureLoaded` — `virtual void ()`

</details>

<details>
<summary><code>RE/B/BSMemStorage.h</code></summary>

## [`RE/B/BSMemStorage.h`](../native/lib/commonlibf4/include/RE/B/BSMemStorage.h)

- [ ] `GetPosition` — `virtual std::size_t () const`
- [ ] `GetSize` — `virtual std::size_t () const`
- [ ] `Read` — `virtual BSStorageDefs::ErrorCode (std::size_t, std::byte *) const`
- [ ] `Seek` — `virtual BSStorageDefs::ErrorCode (std::size_t, BSStorageDefs::SeekMode) const`
- [ ] `Write` — `virtual BSStorageDefs::ErrorCode (std::size_t, const std::byte *)`

</details>

<details>
<summary><code>RE/B/BSModelDB.h</code></summary>

## [`RE/B/BSModelDB.h`](../native/lib/commonlibf4/include/RE/B/BSModelDB.h)

- [ ] `Demand` — `static BSResource::ErrorCode (const char *, Handle &, const DBTraits::ArgsType &)`
- [ ] `Demand` — `static BSResource::ErrorCode (const char *, NiPointer<NiNode> *, const DBTraits::ArgsType &)`

</details>

<details>
<summary><code>RE/B/BSMultiBoundAABB.h</code></summary>

## [`RE/B/BSMultiBoundAABB.h`](../native/lib/commonlibf4/include/RE/B/BSMultiBoundAABB.h)

- [ ] `IntersectPlane` — `virtual bool (const NiPlane *)`

</details>

<details>
<summary><code>RE/B/BSMultiBoundNode.h</code></summary>

## [`RE/B/BSMultiBoundNode.h`](../native/lib/commonlibf4/include/RE/B/BSMultiBoundNode.h)

- [ ] `CheckBound` — `virtual BSMultiBoundShape::BSMBIntersectResult (const BSMultiBound *)`
- [ ] `CheckBound` — `virtual BSMultiBoundShape::BSMBIntersectResult (const NiBound *)`
- [ ] `GetMultiBoundRoom` — `virtual BSMultiBoundRoom *()`
- [ ] `QPointWithin` — `virtual bool (const NiPoint3 *)`

</details>

<details>
<summary><code>RE/B/BSMultiBoundShape.h</code></summary>

## [`RE/B/BSMultiBoundShape.h`](../native/lib/commonlibf4/include/RE/B/BSMultiBoundShape.h)

- [ ] `CheckBound` — `virtual BSMBIntersectResult (const BSMultiBound *)`
- [ ] `CheckBound` — `virtual BSMBIntersectResult (const NiBound *)`
- [ ] `CompletelyWithinFrustum` — `virtual bool (const NiFrustumPlanes *)`
- [ ] `GetNiBound` — `virtual bool (NiBound *)`
- [ ] `GetPointWithin` — `virtual bool (const NiPoint3 *)`
- [ ] `MoveToWorld` — `virtual bool (const NiTransform *)`
- [ ] `QMultiBoundRadius` — `virtual float ()`
- [ ] `QType` — `virtual BSMBShapeType ()`
- [ ] `SetCenter` — `virtual bool (const NiPoint3 *)`
- [ ] `WithinFrustum` — `virtual bool (const NiFrustumPlanes *)`

</details>

<details>
<summary><code>RE/B/BSNavmesh.h</code></summary>

## [`RE/B/BSNavmesh.h`](../native/lib/commonlibf4/include/RE/B/BSNavmesh.h)

- [ ] `QNavmeshID` — `virtual std::uint32_t () const`

</details>

<details>
<summary><code>RE/B/BSNavmeshInfoMap.h</code></summary>

## [`RE/B/BSNavmeshInfoMap.h`](../native/lib/commonlibf4/include/RE/B/BSNavmeshInfoMap.h)

- [ ] `BuildListOfConnectedInfos` — `virtual void (const BSNavmeshInfo *, BSTArray<BSNavmeshInfo *> *)`
- [ ] `ForEach` — `virtual void (IVisitor &)`
- [ ] `GetAllNavMeshInfo` — `virtual void (BSTArray<BSNavmeshInfo *> *)`
- [ ] `GetNavMeshInfoFixID` — `virtual BSNavmeshInfo *(std::uint32_t)`
- [ ] `GetNavmeshInfo` — `virtual BSNavmeshInfo *(std::uint32_t)`

</details>

<details>
<summary><code>RE/B/BSOcclusionShape.h</code></summary>

## [`RE/B/BSOcclusionShape.h`](../native/lib/commonlibf4/include/RE/B/BSOcclusionShape.h)

- [ ] `GetIsBox` — `virtual bool () const`
- [ ] `GetIsPlane` — `virtual bool () const`

</details>

<details>
<summary><code>RE/B/BSPointerHandle.h</code></summary>

## [`RE/B/BSPointerHandle.h`](../native/lib/commonlibf4/include/RE/B/BSPointerHandle.h)

- [ ] `RE::BSCRC32<BSPointerHandle<T>>::operator()` — `std::uint32_t (const BSPointerHandle<T> &) const noexcept`
- [ ] `RE::BSPointerHandle<T, Handle>::BSPointerHandle<type-parameter-0-0, type-parameter-0-1>` — `template: void (BSPointerHandle<Y, Handle>) noexcept`
- [ ] `RE::BSPointerHandle<T, Handle>::BSPointerHandle<type-parameter-0-0, type-parameter-0-1>` — `template: void (Y *)`
- [ ] `RE::BSPointerHandle<T, Handle>::get` — `NiPointer<T> () const`
- [ ] `RE::BSPointerHandle<T, Handle>::get_handle` — `Handle::HandleType () noexcept`
- [ ] `RE::BSPointerHandle<T, Handle>::operator bool` — `bool () const noexcept`
- [ ] `RE::BSPointerHandle<T, Handle>::operator*` — `NiPointer<T> () const noexcept`
- [ ] `RE::BSPointerHandle<T, Handle>::operator->` — `NiPointer<T> () const noexcept`
- [ ] `RE::BSPointerHandle<T, Handle>::operator=` — `template: BSPointerHandle<type-parameter-0-0, type-parameter-0-1> &(BSPointerHandle<Y, Handle>) noexcept`
- [ ] `RE::BSPointerHandle<T, Handle>::operator=` — `template: BSPointerHandle<type-parameter-0-0, type-parameter-0-1> &(Y *)`
- [ ] `RE::BSPointerHandle<T, Handle>::reset` — `void () noexcept`
- [ ] `RE::BSPointerHandleManagerInterface<T, Manager>::CreateHandle` — `static BSPointerHandle<T> (T *)`
- [ ] `RE::BSPointerHandleManagerInterface<T, Manager>::GetHandle` — `static BSPointerHandle<T> (T *)`
- [ ] `RE::BSPointerHandleManagerInterface<T, Manager>::GetSmartPointer` — `static NiPointer<T> (const BSPointerHandle<T> &)`
- [ ] `RE::BSPointerHandleManagerInterface<T, Manager>::GetSmartPointer` — `static bool (const BSPointerHandle<T> &, NiPointer<T> &)`
- [ ] `RE::BSUntypedPointerHandle<FREE_LIST_BITS, AGE_SHIFT>::has_value` — `bool () const noexcept`
- [ ] `RE::BSUntypedPointerHandle<FREE_LIST_BITS, AGE_SHIFT>::operator bool` — `bool () const noexcept`
- [ ] `RE::BSUntypedPointerHandle<FREE_LIST_BITS, AGE_SHIFT>::operator=` — `BSUntypedPointerHandle<value-parameter-0-0, value-parameter-0-1> &(HandleType) noexcept`
- [ ] `RE::BSUntypedPointerHandle<FREE_LIST_BITS, AGE_SHIFT>::operator=` — `BSUntypedPointerHandle<value-parameter-0-0, value-parameter-0-1> &(const BSUntypedPointerHandle<value-parameter-0-0, value-parameter-0-1> &) noexcept`
- [ ] `RE::BSUntypedPointerHandle<FREE_LIST_BITS, AGE_SHIFT>::reset` — `void () noexcept`
- [ ] `RE::BSUntypedPointerHandle<FREE_LIST_BITS, AGE_SHIFT>::value` — `HandleType () const noexcept`

</details>

<details>
<summary><code>RE/B/BSRandom.h</code></summary>

## [`RE/B/BSRandom.h`](../native/lib/commonlibf4/include/RE/B/BSRandom.h)

- [ ] `Float` — `float (float, float)`
- [ ] `Float0To1` — `float ()`
- [ ] `Int` — `std::int32_t (std::int32_t, std::int32_t)`
- [ ] `UnsignedInt` — `std::uint32_t (std::uint32_t, std::uint32_t)`

</details>

<details>
<summary><code>RE/B/BSReloadShaderI.h</code></summary>

## [`RE/B/BSReloadShaderI.h`](../native/lib/commonlibf4/include/RE/B/BSReloadShaderI.h)

- [ ] `ReloadShaders` — `virtual void (BSIStream *)`

</details>

<details>
<summary><code>RE/B/BSResource.h</code></summary>

## [`RE/B/BSResource.h`](../native/lib/commonlibf4/include/RE/B/BSResource.h)

- [ ] `GetOrCreateStream` — `ErrorCode (const char *, BSTSmartPointer<Stream> &, bool, Location *)`
- [ ] `RegisterLocation` — `void (Location *, std::uint32_t)`

</details>

<details>
<summary><code>RE/B/BSResourceNiBinaryStream.h</code></summary>

## [`RE/B/BSResourceNiBinaryStream.h`](../native/lib/commonlibf4/include/RE/B/BSResourceNiBinaryStream.h)

- [ ] `BinaryStreamWithRescan` — `static BSResourceNiBinaryStream *(const char *)`
- [ ] `DoRead` — `virtual std::size_t (void *, std::size_t)`
- [ ] `DoWrite` — `virtual std::size_t (const void *, std::size_t)`
- [ ] `GetBufferInfo` — `virtual void (BufferInfo &)`
- [ ] `GetPosition` — `virtual std::size_t () const noexcept`
- [ ] `Seek` — `virtual void (std::ptrdiff_t)`
- [ ] `operator bool` — `virtual bool () const noexcept`

</details>

<details>
<summary><code>RE/B/BSResourceStreamParser.h</code></summary>

## [`RE/B/BSResourceStreamParser.h`](../native/lib/commonlibf4/include/RE/B/BSResourceStreamParser.h)

- [ ] `Begin` — `virtual bool ()`
- [ ] `End` — `virtual void ()`
- [ ] `GetStream` — `virtual NiBinaryStream *()`

</details>

<details>
<summary><code>RE/B/BSResource_Archive2_AsyncReaderStream.h</code></summary>

## [`RE/B/BSResource_Archive2_AsyncReaderStream.h`](../native/lib/commonlibf4/include/RE/B/BSResource_Archive2_AsyncReaderStream.h)

- [ ] `RE::BSResource::Archive2::AsyncReaderStream::DoClone` — `virtual void (BSTSmartPointer<AsyncStream> &) const`
- [ ] `RE::BSResource::Archive2::AsyncReaderStream::DoClose` — `virtual void ()`
- [ ] `RE::BSResource::Archive2::AsyncReaderStream::DoOpen` — `virtual ErrorCode ()`
- [ ] `RE::BSResource::Archive2::AsyncReaderStream::DoStartPacketAlignedBufferedRead` — `virtual ErrorCode (PacketAlignedBuffer *, std::uint64_t, std::uint64_t) const`
- [ ] `RE::BSResource::Archive2::AsyncReaderStream::DoStartRead` — `virtual ErrorCode (void *, std::uint64_t, std::uint64_t) const`
- [ ] `RE::BSResource::Archive2::AsyncReaderStream::DoStartWrite` — `virtual ErrorCode (const void *, std::uint64_t, std::uint64_t) const`
- [ ] `RE::BSResource::Archive2::AsyncReaderStream::DoTruncate` — `virtual ErrorCode (std::uint64_t) const`
- [ ] `RE::BSResource::Archive2::AsyncReaderStream::DoWait` — `virtual ErrorCode (std::uint64_t &, bool)`

</details>

<details>
<summary><code>RE/B/BSResource_Archive2_Index.h</code></summary>

## [`RE/B/BSResource_Archive2_Index.h`](../native/lib/commonlibf4/include/RE/B/BSResource_Archive2_Index.h)

- [ ] `RE::BSResource::Archive2::Index::EntryHeader::IsChunk` — `bool () const noexcept`
- [ ] `RE::BSResource::Archive2::Index::EntryHeader::IsLoose` — `bool () const noexcept`

</details>

<details>
<summary><code>RE/B/BSResource_Archive2_ReaderStream.h</code></summary>

## [`RE/B/BSResource_Archive2_ReaderStream.h`](../native/lib/commonlibf4/include/RE/B/BSResource_Archive2_ReaderStream.h)

- [ ] `RE::BSResource::Archive2::ReaderStream::CtxInFullRead` — `bool () const noexcept`
- [ ] `RE::BSResource::Archive2::ReaderStream::CtxInScrapHeap` — `bool () const noexcept`
- [ ] `RE::BSResource::Archive2::ReaderStream::CtxMultiplexed` — `bool () const noexcept`
- [ ] `RE::BSResource::Archive2::ReaderStream::DoClone` — `virtual void (BSTSmartPointer<Stream> &) const`
- [ ] `RE::BSResource::Archive2::ReaderStream::DoClose` — `virtual void ()`
- [ ] `RE::BSResource::Archive2::ReaderStream::DoCreateAsync` — `virtual ErrorCode (BSTSmartPointer<AsyncStream> &) const`
- [ ] `RE::BSResource::Archive2::ReaderStream::DoGetIsFromArchive` — `virtual bool () const`
- [ ] `RE::BSResource::Archive2::ReaderStream::DoGetKey` — `virtual std::uint64_t () const`
- [ ] `RE::BSResource::Archive2::ReaderStream::DoGetName` — `virtual bool (BSFixedString &) const`
- [ ] `RE::BSResource::Archive2::ReaderStream::DoOpen` — `virtual ErrorCode ()`
- [ ] `RE::BSResource::Archive2::ReaderStream::DoPrefetchAll` — `virtual ErrorCode (std::uint32_t) const`
- [ ] `RE::BSResource::Archive2::ReaderStream::DoRead` — `virtual ErrorCode (void *, std::uint64_t, std::uint64_t &) const`
- [ ] `RE::BSResource::Archive2::ReaderStream::DoSeek` — `virtual ErrorCode (std::int64_t, SeekMode, std::uint64_t &) const`
- [ ] `RE::BSResource::Archive2::ReaderStream::DoWrite` — `virtual ErrorCode (const void *, std::uint64_t, std::uint64_t &) const`
- [ ] `RE::BSResource::Archive2::ReaderStream::HasEmbeddedName` — `bool () const noexcept`
- [ ] `RE::BSResource::Archive2::ReaderStream::IsCompressed` — `bool () const noexcept`
- [ ] `RE::BSResource::Archive2::ReaderStream::IsCompressedPlatform` — `bool () const noexcept`
- [ ] `RE::BSResource::Archive2::ReaderStream::IsCompressedStandard` — `bool () const noexcept`

</details>

<details>
<summary><code>RE/B/BSResource_AsyncStream.h</code></summary>

## [`RE/B/BSResource_AsyncStream.h`](../native/lib/commonlibf4/include/RE/B/BSResource_AsyncStream.h)

- [ ] `RE::BSResource::AsyncStream::DoClone` — `virtual void (BSTSmartPointer<AsyncStream> &) const`
- [ ] `RE::BSResource::AsyncStream::DoPrefetchAt` — `virtual ErrorCode (std::uint64_t, std::uint64_t, std::uint32_t) const`
- [ ] `RE::BSResource::AsyncStream::DoStartPacketAlignedBufferedRead` — `virtual ErrorCode (PacketAlignedBuffer *, std::uint64_t, std::uint64_t) const`
- [ ] `RE::BSResource::AsyncStream::DoStartRead` — `virtual ErrorCode (void *, std::uint64_t, std::uint64_t) const`
- [ ] `RE::BSResource::AsyncStream::DoStartWrite` — `virtual ErrorCode (const void *, std::uint64_t, std::uint64_t) const`
- [ ] `RE::BSResource::AsyncStream::DoTruncate` — `virtual ErrorCode (std::uint64_t) const`
- [ ] `RE::BSResource::AsyncStream::DoWait` — `virtual ErrorCode (std::uint64_t &, bool)`

</details>

<details>
<summary><code>RE/B/BSResource_EntryDBBaseUtil.h</code></summary>

## [`RE/B/BSResource_EntryDBBaseUtil.h`](../native/lib/commonlibf4/include/RE/B/BSResource_EntryDBBaseUtil.h)

- [ ] `RE::BSResource::EntryDBBaseUtil::ReleaseEntryAction` — `static bool (EntryBase *)`

</details>

<details>
<summary><code>RE/B/BSResource_FileID.h</code></summary>

## [`RE/B/BSResource_FileID.h`](../native/lib/commonlibf4/include/RE/B/BSResource_FileID.h)

- [ ] `RE::BSResource::FileID::operator==` — `bool (const FileID &) const noexcept`

</details>

<details>
<summary><code>RE/B/BSResource_GlobalLocations.h</code></summary>

## [`RE/B/BSResource_GlobalLocations.h`](../native/lib/commonlibf4/include/RE/B/BSResource_GlobalLocations.h)

- [ ] `RE::BSResource::GlobalLocations::GetSingleton` — `static GlobalLocations *()`

</details>

<details>
<summary><code>RE/B/BSResource_GlobalPaths.h</code></summary>

## [`RE/B/BSResource_GlobalPaths.h`](../native/lib/commonlibf4/include/RE/B/BSResource_GlobalPaths.h)

- [ ] `RE::BSResource::GlobalPaths::GetSingleton` — `static GlobalPaths *()`

</details>

<details>
<summary><code>RE/B/BSResource_ICacheDriveOp.h</code></summary>

## [`RE/B/BSResource_ICacheDriveOp.h`](../native/lib/commonlibf4/include/RE/B/BSResource_ICacheDriveOp.h)

- [ ] `RE::BSResource::ICacheDriveOp::OnComplete` — `virtual void (CacheDrive &)`
- [ ] `RE::BSResource::ICacheDriveOp::OnError` — `virtual void (CacheDrive &)`
- [ ] `RE::BSResource::ICacheDriveOp::OnInit` — `virtual void (CacheDrive &)`
- [ ] `RE::BSResource::ICacheDriveOp::OnPacketWrite` — `virtual void (CacheDrive &, std::uint64_t)`
- [ ] `RE::BSResource::ICacheDriveOp::OnValid` — `virtual void (CacheDrive &)`

</details>

<details>
<summary><code>RE/B/BSResource_ID.h</code></summary>

## [`RE/B/BSResource_ID.h`](../native/lib/commonlibf4/include/RE/B/BSResource_ID.h)

- [ ] `RE::BSResource::ID::GenerateFromPath` — `void (const char *)`
- [ ] `RE::BSResource::ID::operator==` — `bool (const ID &) const noexcept`

</details>

<details>
<summary><code>RE/B/BSResource_IEntryDB.h</code></summary>

## [`RE/B/BSResource_IEntryDB.h`](../native/lib/commonlibf4/include/RE/B/BSResource_IEntryDB.h)

- [ ] `RE::BSResource::IEntryDB::CancelLoads` — `virtual void ()`
- [ ] `RE::BSResource::IEntryDB::DoLoadIfSameOrBetter` — `virtual bool (std::uint32_t)`
- [ ] `RE::BSResource::IEntryDB::DoMergeLoadsFromTo` — `virtual void (std::uint32_t, std::uint32_t)`
- [ ] `RE::BSResource::IEntryDB::FlushReleases` — `virtual void ()`
- [ ] `RE::BSResource::IEntryDB::UserFlush` — `virtual std::uint32_t (NotifyLoadDone *, std::uint32_t)`
- [ ] `RE::BSResource::IEntryDB::NotifyLoadDone::operator()` — `virtual void ()`
- [ ] `RE::BSResource::IEntryDB::PostFlushNotify::DoOnFinalize` — `virtual void ()`
- [ ] `RE::BSResource::IEntryDB::PostFlushNotify::DoOnNotify` — `virtual bool ()`

</details>

<details>
<summary><code>RE/B/BSResource_Location.h</code></summary>

## [`RE/B/BSResource_Location.h`](../native/lib/commonlibf4/include/RE/B/BSResource_Location.h)

- [ ] `RE::BSResource::Location::DoCreateAsyncStream` — `virtual ErrorCode (const char *, BSTSmartPointer<AsyncStream> &, Location *&, bool, LocationTraverser *)`
- [ ] `RE::BSResource::Location::DoCreateStream` — `virtual ErrorCode (const char *, BSTSmartPointer<Stream> &, Location *&, bool, LocationTraverser *)`
- [ ] `RE::BSResource::Location::DoDelete` — `virtual ErrorCode (const char *)`
- [ ] `RE::BSResource::Location::DoGetInfo` — `virtual ErrorCode (const char *, Info &, Location *&)`
- [ ] `RE::BSResource::Location::DoGetInfo` — `virtual ErrorCode (const char *, Info &, LocationTraverser *)`
- [ ] `RE::BSResource::Location::DoGetMinimumAsyncPacketSize` — `virtual std::uint32_t () const`
- [ ] `RE::BSResource::Location::DoGetName` — `virtual const char *() const`
- [ ] `RE::BSResource::Location::DoMount` — `virtual ErrorCode ()`
- [ ] `RE::BSResource::Location::DoQBufferHint` — `virtual std::uint32_t () const`
- [ ] `RE::BSResource::Location::DoTraversePrefix` — `virtual ErrorCode (const char *, LocationTraverser &)`
- [ ] `RE::BSResource::Location::DoUnmount` — `virtual void ()`

</details>

<details>
<summary><code>RE/B/BSResource_LooseFileStreamBase.h</code></summary>

## [`RE/B/BSResource_LooseFileStreamBase.h`](../native/lib/commonlibf4/include/RE/B/BSResource_LooseFileStreamBase.h)

- [ ] `RE::BSResource::LooseFileStreamBase::GetDirName` — `std::string_view () const`
- [ ] `RE::BSResource::LooseFileStreamBase::GetFileName` — `std::string_view () const`
- [ ] `RE::BSResource::LooseFileStreamBase::GetPrefix` — `std::string_view () const`

</details>

<details>
<summary><code>RE/B/BSResource_Stream.h</code></summary>

## [`RE/B/BSResource_Stream.h`](../native/lib/commonlibf4/include/RE/B/BSResource_Stream.h)

- [ ] `RE::BSResource::Stream::CreateAsync` — `ErrorCode (BSTSmartPointer<AsyncStream> &) const`
- [ ] `RE::BSResource::Stream::CreateOp` — `ErrorCode (BSTSmartPointer<ICacheDriveOp> &, const char *) const`
- [ ] `RE::BSResource::Stream::DoClone` — `virtual void (BSTSmartPointer<Stream> &) const`
- [ ] `RE::BSResource::Stream::DoCreateAsync` — `virtual ErrorCode (BSTSmartPointer<AsyncStream> &) const`
- [ ] `RE::BSResource::Stream::DoCreateOp` — `virtual ErrorCode (BSTSmartPointer<ICacheDriveOp> &, const char *) const`
- [ ] `RE::BSResource::Stream::DoGetIsFromArchive` — `virtual bool () const`
- [ ] `RE::BSResource::Stream::DoGetName` — `virtual bool (BSFixedString &) const`
- [ ] `RE::BSResource::Stream::DoPrefetchAll` — `virtual ErrorCode (std::uint32_t) const`
- [ ] `RE::BSResource::Stream::DoPrefetchAt` — `virtual ErrorCode (std::uint64_t, std::uint64_t, std::uint32_t) const`
- [ ] `RE::BSResource::Stream::DoQTaggedPrioritizedReadSupported` — `virtual bool () const`
- [ ] `RE::BSResource::Stream::DoRead` — `virtual ErrorCode (void *, std::uint64_t, std::uint64_t &) const`
- [ ] `RE::BSResource::Stream::DoReadAt` — `virtual ErrorCode (void *, std::uint64_t, std::uint64_t, std::uint64_t &) const`
- [ ] `RE::BSResource::Stream::DoSeek` — `virtual ErrorCode (std::int64_t, SeekMode, std::uint64_t &) const`
- [ ] `RE::BSResource::Stream::DoSetEndOfStream` — `virtual ErrorCode ()`
- [ ] `RE::BSResource::Stream::DoStartTaggedPrioritizedRead` — `virtual ErrorCode (void *, std::uint64_t, std::uint64_t, std::uint32_t, volatile std::uint32_t *, std::uint32_t &, BSEventFlag *) const`
- [ ] `RE::BSResource::Stream::DoWaitTags` — `virtual ErrorCode (volatile std::uint32_t *, std::uint32_t, BSEventFlag *) const`
- [ ] `RE::BSResource::Stream::DoWrite` — `virtual ErrorCode (const void *, std::uint64_t, std::uint64_t &) const`
- [ ] `RE::BSResource::Stream::GetName` — `bool (BSFixedString &) const`
- [ ] `RE::BSResource::Stream::Open` — `ErrorCode (bool, bool)`
- [ ] `RE::BSResource::Stream::PrefetchAll` — `ErrorCode (std::uint32_t) const`
- [ ] `RE::BSResource::Stream::PrefetchAt` — `ErrorCode (std::uint64_t, std::uint64_t, std::uint32_t) const`
- [ ] `RE::BSResource::Stream::QBuffered` — `std::uint32_t () const`
- [ ] `RE::BSResource::Stream::QFullReadHint` — `std::uint32_t () const`
- [ ] `RE::BSResource::Stream::QTaggedPrioritizedReadSupported` — `bool () const`
- [ ] `RE::BSResource::Stream::Read` — `ErrorCode (void *, std::uint64_t, std::uint64_t &) const`
- [ ] `RE::BSResource::Stream::ReadAt` — `ErrorCode (void *, std::uint64_t, std::uint64_t, std::uint64_t &) const`
- [ ] `RE::BSResource::Stream::Seek` — `ErrorCode (std::uint64_t, SeekMode, std::uint64_t &) const`
- [ ] `RE::BSResource::Stream::SetEndOfStream` — `ErrorCode ()`
- [ ] `RE::BSResource::Stream::StartTaggedPrioritizedRead` — `ErrorCode (void *, std::uint64_t, std::uint64_t, std::uint32_t, volatile std::uint32_t *, std::uint32_t &, BSEventFlag *) const`
- [ ] `RE::BSResource::Stream::WaitTags` — `ErrorCode (volatile std::uint32_t *, std::uint32_t, BSEventFlag *) const`
- [ ] `RE::BSResource::Stream::Write` — `ErrorCode (const void *, std::uint64_t, std::uint64_t &) const`

</details>

<details>
<summary><code>RE/B/BSResource_StreamBase.h</code></summary>

## [`RE/B/BSResource_StreamBase.h`](../native/lib/commonlibf4/include/RE/B/BSResource_StreamBase.h)

- [ ] `RE::BSResource::StreamBase::DecRef` — `std::uint32_t ()`
- [ ] `RE::BSResource::StreamBase::DoClose` — `virtual void ()`
- [ ] `RE::BSResource::StreamBase::DoGetInfo` — `virtual ErrorCode (Info &)`
- [ ] `RE::BSResource::StreamBase::DoGetKey` — `virtual std::uint64_t () const`
- [ ] `RE::BSResource::StreamBase::DoOpen` — `virtual ErrorCode ()`
- [ ] `RE::BSResource::StreamBase::IncRef` — `std::uint32_t ()`
- [ ] `RE::BSResource::StreamBase::IsWritable` — `bool () const`

</details>

<details>
<summary><code>RE/B/BSScaleformManager.h</code></summary>

## [`RE/B/BSScaleformManager.h`](../native/lib/commonlibf4/include/RE/B/BSScaleformManager.h)

- [ ] `GetSingleton` — `static BSScaleformManager *()`
- [ ] `GetTranslator` — `BSScaleformTranslator *() const`
- [ ] `IsNameValid` — `bool (const char *)`
- [ ] `LoadMovie` — `bool (IMenu &, Scaleform::Ptr<Scaleform::GFx::Movie> &, const char *, const char *, ScaleModeType, float)`
- [ ] `LoadMovieEx` — `bool (IMenu &, std::string_view, std::string_view, ScaleModeType, float)`

</details>

<details>
<summary><code>RE/B/BSScaleformRenderer.h</code></summary>

## [`RE/B/BSScaleformRenderer.h`](../native/lib/commonlibf4/include/RE/B/BSScaleformRenderer.h)

- [ ] `Initialize` — `void ()`

</details>

<details>
<summary><code>RE/B/BSScaleformTranslator.h</code></summary>

## [`RE/B/BSScaleformTranslator.h`](../native/lib/commonlibf4/include/RE/B/BSScaleformTranslator.h)

- [ ] `AddTranslations` — `void (BSStreamParser<wchar_t> *)`
- [ ] `AddTranslationsFile` — `void (const char *)`
- [ ] `AddTranslationsMod` — `void (const char *)`

</details>

<details>
<summary><code>RE/B/BSSceneGraph.h</code></summary>

## [`RE/B/BSSceneGraph.h`](../native/lib/commonlibf4/include/RE/B/BSSceneGraph.h)

- [ ] `GetFarDistance` — `virtual float ()`
- [ ] `GetNearDistance` — `virtual float ()`
- [ ] `SetViewDistanceBasedOnFrameRate` — `virtual void (float)`

</details>

<details>
<summary><code>RE/B/BSScriptUtil.h</code></summary>

## [`RE/B/BSScriptUtil.h`](../native/lib/commonlibf4/include/RE/B/BSScriptUtil.h)

- [ ] `RE::BSScript::<deduction guide for NativeFunction>` — `template: auto (std::string_view, std::string_view, R (*)(IVirtualMachine &, std::uint32_t, S, Args...), bool) -> NativeFunction<R (IVirtualMachine &, std::uint32_t, S, Args...), true, R, S, Args...>`
- [ ] `RE::BSScript::<deduction guide for NativeFunction>` — `template: auto (std::string_view, std::string_view, R (*)(S, Args...), bool) -> NativeFunction<R (S, Args...), false, R, S, Args...>`
- [ ] `RE::BSScript::GetTypeInfo` — `template: std::optional<TypeInfo> ()`
- [ ] `RE::BSScript::GetVMTypeID` — `template: std::uint32_t () noexcept`
- [ ] `RE::BSScript::PackVariable` — `template: void (Variable &, T &&)`
- [ ] `RE::BSScript::PackVariable` — `template: void (Variable &, T)`
- [ ] `RE::BSScript::PackVariable` — `template: void (Variable &, const volatile T *)`
- [ ] `RE::BSScript::UnpackVariable` — `template: T (const Variable &)`
- [ ] `RE::BSScript::UnpackVariable` — `template: T *(const Variable &)`
- [ ] `RE::BSScript::UnpackVariable` — `template: const T *(const Variable &)`
- [ ] `RE::BSScript::UnpackVariable` — `template: std::monostate (const Variable &)`
- [ ] `RE::BSScript::NativeFunction<F, LONG, R, S, Args>::HasStub` — `virtual bool () const`
- [ ] `RE::BSScript::NativeFunction<F, LONG, R, S, Args>::MarshallAndDispatch` — `virtual bool (Variable &, Internal::VirtualMachine &, std::uint32_t, Variable &, const StackFrame &) const`
- [ ] `RE::BSScript::NativeFunction<F, LONG, R, S, Args>::NativeFunction<F, LONG, R, S, Args...>` — `template: void (std::string_view, std::string_view, Fn, bool)`
- [ ] `RE::BSScript::detail::DispatchHelper` — `template: decltype(auto) (Variable &, Internal::VirtualMachine &, std::uint32_t, const StackFrame &, Stack &, const std::function<F> &, std::index_sequence<I...>)`
- [ ] `RE::BSScript::detail::GetTypeInfo` — `template: std::optional<TypeInfo> ()`
- [ ] `RE::BSScript::detail::PackVariable` — `template: void (Variable &, T &&)`
- [ ] `RE::BSScript::detail::PackVariables` — `template: BSScrapArray<Variable> (Args &&...)`
- [ ] `RE::BSScript::detail::UnpackVariable` — `template: T (const Variable &)`
- [ ] `RE::BSScript::detail::ValidateParameter` — `template: bool () noexcept`
- [ ] `RE::BSScript::detail::ValidateReturn` — `template: bool () noexcept`
- [ ] `RE::BSScript::detail::make_structure_tag` — `template: auto (REX::TStaticString<CharT, N1>, REX::TStaticString<CharT, N2>) noexcept -> REX::TStaticString<CharT, N1 + 1 + N2>`
- [ ] `RE::BSScript::detail::wrapper_accessor::construct` — `template: T (const Variable &)`
- [ ] `RE::BSScript::detail::wrapper_accessor::get_proxy` — `template: auto (T &&)`
- [ ] `RE::BSScript::structure_wrapper<Object, Structure>::find` — `template: std::optional<T> (std::string_view, bool) const`
- [ ] `RE::BSScript::structure_wrapper<Object, Structure>::insert` — `template: bool (std::string_view, T &&)`

</details>

<details>
<summary><code>RE/B/BSScript_Array.h</code></summary>

## [`RE/B/BSScript_Array.h`](../native/lib/commonlibf4/include/RE/B/BSScript_Array.h)

- [ ] `RE::BSScript::Array::back` — `const_reference () const`
- [ ] `RE::BSScript::Array::back` — `reference ()`
- [ ] `RE::BSScript::Array::begin` — `const_iterator () const noexcept`
- [ ] `RE::BSScript::Array::begin` — `iterator () noexcept`
- [ ] `RE::BSScript::Array::cbegin` — `const_iterator () const noexcept`
- [ ] `RE::BSScript::Array::cend` — `const_iterator () const noexcept`
- [ ] `RE::BSScript::Array::crbegin` — `const_reverse_iterator () const noexcept`
- [ ] `RE::BSScript::Array::crend` — `const_reverse_iterator () const noexcept`
- [ ] `RE::BSScript::Array::data` — `const_pointer () const noexcept`
- [ ] `RE::BSScript::Array::data` — `pointer () noexcept`
- [ ] `RE::BSScript::Array::empty` — `bool () const noexcept`
- [ ] `RE::BSScript::Array::end` — `const_iterator () const noexcept`
- [ ] `RE::BSScript::Array::end` — `iterator () noexcept`
- [ ] `RE::BSScript::Array::front` — `const_reference () const`
- [ ] `RE::BSScript::Array::front` — `reference ()`
- [ ] `RE::BSScript::Array::max_size` — `size_type () const noexcept`
- [ ] `RE::BSScript::Array::operator[]` — `const_reference (size_type) const`
- [ ] `RE::BSScript::Array::operator[]` — `reference (size_type)`
- [ ] `RE::BSScript::Array::rbegin` — `const_reverse_iterator () const noexcept`
- [ ] `RE::BSScript::Array::rbegin` — `reverse_iterator () noexcept`
- [ ] `RE::BSScript::Array::rend` — `const_reverse_iterator () const noexcept`
- [ ] `RE::BSScript::Array::rend` — `reverse_iterator () noexcept`
- [ ] `RE::BSScript::Array::size` — `size_type () const noexcept`
- [ ] `RE::BSScript::Array::type` — `TypeInfo::RawType () const`
- [ ] `RE::BSScript::Array::type_info` — `TypeInfo &()`
- [ ] `RE::BSScript::Array::type_info` — `const TypeInfo &() const`

</details>

<details>
<summary><code>RE/B/BSScript_ArrayWrapper.h</code></summary>

## [`RE/B/BSScript_ArrayWrapper.h`](../native/lib/commonlibf4/include/RE/B/BSScript_ArrayWrapper.h)

- [ ] `RE::BSScript::ArrayWrapper<BSScript::Variable>::ReplaceArray` — `void (BSScrapArray<Variable> &, IVirtualMachine &)`

</details>

<details>
<summary><code>RE/B/BSScript_CompiledScriptLoader.h</code></summary>

## [`RE/B/BSScript_CompiledScriptLoader.h`](../native/lib/commonlibf4/include/RE/B/BSScript_CompiledScriptLoader.h)

- [ ] `RE::BSScript::CompiledScriptLoader::Clone` — `virtual ILoader *() const`
- [ ] `RE::BSScript::CompiledScriptLoader::GetClass` — `virtual bool (const char *, UnlinkedTypes::Object &)`
- [ ] `RE::BSScript::CompiledScriptLoader::SetScriptStore` — `virtual void (const BSTSmartPointer<IStore> &)`

</details>

<details>
<summary><code>RE/B/BSScript_ErrorLogger.h</code></summary>

## [`RE/B/BSScript_ErrorLogger.h`](../native/lib/commonlibf4/include/RE/B/BSScript_ErrorLogger.h)

- [ ] `RE::BSScript::ErrorLogger::PostErrorImpl` — `virtual void (const ICachedErrorMessage *, Severity)`
- [ ] `RE::BSScript::ErrorLogger::ResetImpl` — `virtual void ()`

</details>

<details>
<summary><code>RE/B/BSScript_ICachedErrorMessage.h</code></summary>

## [`RE/B/BSScript_ICachedErrorMessage.h`](../native/lib/commonlibf4/include/RE/B/BSScript_ICachedErrorMessage.h)

- [ ] `RE::BSScript::ICachedErrorMessage::GetErrorMsg` — `virtual void (BSFixedString &) const`

</details>

<details>
<summary><code>RE/B/BSScript_IClientVM.h</code></summary>

## [`RE/B/BSScript_IClientVM.h`](../native/lib/commonlibf4/include/RE/B/BSScript_IClientVM.h)

- [ ] `RE::BSScript::IClientVM::IsVMFrozen` — `virtual bool () const`
- [ ] `RE::BSScript::IClientVM::PreSave` — `virtual void ()`

</details>

<details>
<summary><code>RE/B/BSScript_IComplexType.h</code></summary>

## [`RE/B/BSScript_IComplexType.h`](../native/lib/commonlibf4/include/RE/B/BSScript_IComplexType.h)

- [ ] `RE::BSScript::IComplexType::GetRawType` — `virtual TypeInfo::RawType () const`
- [ ] `RE::BSScript::IComplexType::IsObject` — `bool () const`

</details>

<details>
<summary><code>RE/B/BSScript_IHandleReaderWriter.h</code></summary>

## [`RE/B/BSScript_IHandleReaderWriter.h`](../native/lib/commonlibf4/include/RE/B/BSScript_IHandleReaderWriter.h)

- [ ] `RE::BSScript::IHandleReaderWriter::GetHandleVersion` — `virtual std::uint16_t () const`
- [ ] `RE::BSScript::IHandleReaderWriter::ReadHandle` — `virtual bool (const BSStorage &, std::uint64_t &) const`
- [ ] `RE::BSScript::IHandleReaderWriter::ReadHandleNoRemap` — `virtual bool (const BSStorage &, std::uint64_t &) const`
- [ ] `RE::BSScript::IHandleReaderWriter::WriteHandle` — `virtual bool (BSStorage &, std::uint64_t) const`

</details>

<details>
<summary><code>RE/B/BSScript_ILoader.h</code></summary>

## [`RE/B/BSScript_ILoader.h`](../native/lib/commonlibf4/include/RE/B/BSScript_ILoader.h)

- [ ] `RE::BSScript::ILoader::Clone` — `virtual ILoader *() const`
- [ ] `RE::BSScript::ILoader::GetClass` — `virtual bool (const char *, UnlinkedTypes::Object &)`
- [ ] `RE::BSScript::ILoader::SetScriptStore` — `virtual void (const BSTSmartPointer<IStore> &)`

</details>

<details>
<summary><code>RE/B/BSScript_IMemoryPagePolicy.h</code></summary>

## [`RE/B/BSScript_IMemoryPagePolicy.h`](../native/lib/commonlibf4/include/RE/B/BSScript_IMemoryPagePolicy.h)

- [ ] `RE::BSScript::IMemoryPagePolicy::AllocatePage` — `virtual AllocationStatus (std::uint32_t, NewPageStrategy, BSTAutoPointer<MemoryPage> &)`
- [ ] `RE::BSScript::IMemoryPagePolicy::DisposePage` — `virtual void (BSTAutoPointer<MemoryPage> &)`
- [ ] `RE::BSScript::IMemoryPagePolicy::GetLargestAvailablePage` — `virtual AllocationStatus (BSTAutoPointer<MemoryPage> &)`
- [ ] `RE::BSScript::IMemoryPagePolicy::MaximumPageSize` — `virtual std::uint32_t () const`
- [ ] `RE::BSScript::IMemoryPagePolicy::MaximumStackDepth` — `virtual std::uint32_t () const`

</details>

<details>
<summary><code>RE/B/BSScript_IObjectHandlePolicy.h</code></summary>

## [`RE/B/BSScript_IObjectHandlePolicy.h`](../native/lib/commonlibf4/include/RE/B/BSScript_IObjectHandlePolicy.h)

- [ ] `RE::BSScript::IObjectHandlePolicy::ConvertHandleToString` — `virtual void (std::size_t, BSFixedString &) const`
- [ ] `RE::BSScript::IObjectHandlePolicy::EmptyHandle` — `virtual std::size_t () const`
- [ ] `RE::BSScript::IObjectHandlePolicy::GetHandleForObject` — `virtual std::size_t (std::uint32_t, const void *) const`
- [ ] `RE::BSScript::IObjectHandlePolicy::GetHandleScriptsMovedFrom` — `virtual std::size_t (std::size_t) const`
- [ ] `RE::BSScript::IObjectHandlePolicy::GetHandleType` — `virtual bool (std::size_t, std::uint32_t &) const`
- [ ] `RE::BSScript::IObjectHandlePolicy::GetObjectForHandle` — `virtual void *(std::uint32_t, std::size_t) const`
- [ ] `RE::BSScript::IObjectHandlePolicy::GetParentHandle` — `virtual std::size_t (std::size_t) const`
- [ ] `RE::BSScript::IObjectHandlePolicy::GetSaveRemappedHandle` — `virtual std::size_t (std::size_t) const`
- [ ] `RE::BSScript::IObjectHandlePolicy::HandleIsType` — `virtual bool (std::uint32_t, std::size_t) const`
- [ ] `RE::BSScript::IObjectHandlePolicy::HasParent` — `virtual bool (std::size_t) const`
- [ ] `RE::BSScript::IObjectHandlePolicy::IsHandleLoaded` — `virtual bool (std::size_t) const`
- [ ] `RE::BSScript::IObjectHandlePolicy::IsHandleObjectAvailable` — `virtual bool (std::size_t) const`
- [ ] `RE::BSScript::IObjectHandlePolicy::PersistHandle` — `virtual void (std::size_t)`
- [ ] `RE::BSScript::IObjectHandlePolicy::ReleaseHandle` — `virtual void (std::size_t)`
- [ ] `RE::BSScript::IObjectHandlePolicy::ShouldAttemptToCleanHandle` — `virtual bool (std::size_t) const`

</details>

<details>
<summary><code>RE/B/BSScript_IObjectProcessor.h</code></summary>

## [`RE/B/BSScript_IObjectProcessor.h`](../native/lib/commonlibf4/include/RE/B/BSScript_IObjectProcessor.h)

- [ ] `RE::BSScript::IObjectProcessor::Clone` — `virtual IObjectProcessor *()`
- [ ] `RE::BSScript::IObjectProcessor::Process` — `virtual bool (const BSFixedString &)`
- [ ] `RE::BSScript::IObjectProcessor::SetLoader` — `virtual void (ILoader *)`

</details>

<details>
<summary><code>RE/B/BSScript_ISavePatcherInterface.h</code></summary>

## [`RE/B/BSScript_ISavePatcherInterface.h`](../native/lib/commonlibf4/include/RE/B/BSScript_ISavePatcherInterface.h)

- [ ] `RE::BSScript::ISavePatcherInterface::PatchStackFrame` — `virtual void (StackFrame &, IVirtualMachine &)`

</details>

<details>
<summary><code>RE/B/BSScript_IStackCallbackFunctor.h</code></summary>

## [`RE/B/BSScript_IStackCallbackFunctor.h`](../native/lib/commonlibf4/include/RE/B/BSScript_IStackCallbackFunctor.h)

- [ ] `RE::BSScript::IStackCallbackFunctor::CallCanceled` — `virtual void ()`
- [ ] `RE::BSScript::IStackCallbackFunctor::CallQueued` — `virtual void ()`
- [ ] `RE::BSScript::IStackCallbackFunctor::CanSave` — `virtual bool ()`
- [ ] `RE::BSScript::IStackCallbackFunctor::EndMultiDispatch` — `virtual void ()`
- [ ] `RE::BSScript::IStackCallbackFunctor::StartMultiDispatch` — `virtual void ()`
- [ ] `RE::BSScript::IStackCallbackFunctor::operator()` — `virtual void (BSScript::Variable)`

</details>

<details>
<summary><code>RE/B/BSScript_IStackCallbackSaveInterface.h</code></summary>

## [`RE/B/BSScript_IStackCallbackSaveInterface.h`](../native/lib/commonlibf4/include/RE/B/BSScript_IStackCallbackSaveInterface.h)

- [ ] `RE::BSScript::IStackCallbackSaveInterface::LoadStackCallback` — `virtual bool (const BSStorage &, bool &, BSTSmartPointer<IStackCallbackFunctor> &) const`
- [ ] `RE::BSScript::IStackCallbackSaveInterface::SaveStackCallback` — `virtual bool (BSStorage &, const BSTSmartPointer<IStackCallbackFunctor> &) const`

</details>

<details>
<summary><code>RE/B/BSScript_IVMDebugInterface.h</code></summary>

## [`RE/B/BSScript_IVMDebugInterface.h`](../native/lib/commonlibf4/include/RE/B/BSScript_IVMDebugInterface.h)

- [ ] `RE::BSScript::IVMDebugInterface::DumpEventRelayInformationToLog` — `virtual void (const char *, uint64_t, const BSFixedString &) const`
- [ ] `RE::BSScript::IVMDebugInterface::DumpPersistenceInformationToLog` — `virtual void (const char *, uint64_t) const`
- [ ] `RE::BSScript::IVMDebugInterface::DumpRunningStacksToLog` — `virtual void ()`
- [ ] `RE::BSScript::IVMDebugInterface::DumpStackFrameToLog` — `virtual void (std::uint32_t, std::uint32_t, bool)`
- [ ] `RE::BSScript::IVMDebugInterface::GetStackFrame` — `virtual void (std::uint32_t, std::uint32_t, bool, BSFixedString &)`

</details>

<details>
<summary><code>RE/B/BSScript_IVMObjectBindInterface.h</code></summary>

## [`RE/B/BSScript_IVMObjectBindInterface.h`](../native/lib/commonlibf4/include/RE/B/BSScript_IVMObjectBindInterface.h)

- [ ] `RE::BSScript::IVMObjectBindInterface::BindObject` — `virtual void (BSTSmartPointer<Object> &, std::uint64_t, bool)`
- [ ] `RE::BSScript::IVMObjectBindInterface::CreateObjectWithProperties` — `virtual bool (const BSFixedString &, std::uint32_t, BSTSmartPointer<Object> &)`
- [ ] `RE::BSScript::IVMObjectBindInterface::GetBoundHandle` — `virtual std::uint64_t (const BSTSmartPointer<Object> &) const`
- [ ] `RE::BSScript::IVMObjectBindInterface::HandleCObjectDeletion` — `virtual void (std::uint64_t)`
- [ ] `RE::BSScript::IVMObjectBindInterface::HandleLoadedBinding` — `virtual void (BSTSmartPointer<Object> &, std::uint64_t, bool)`
- [ ] `RE::BSScript::IVMObjectBindInterface::InitObjectProperties` — `virtual bool (BSTSmartPointer<Object> &, void *, bool)`
- [ ] `RE::BSScript::IVMObjectBindInterface::RemoveAllBoundObjects` — `virtual void (std::uint64_t)`
- [ ] `RE::BSScript::IVMObjectBindInterface::RemoveAllDiskLoadedBoundObjects` — `virtual void (std::uint64_t)`
- [ ] `RE::BSScript::IVMObjectBindInterface::TypeCanBeBound` — `virtual void (const BSFixedString &, std::uint64_t)`
- [ ] `RE::BSScript::IVMObjectBindInterface::UnbindObject` — `virtual void (const BSTSmartPointer<Object> &)`

</details>

<details>
<summary><code>RE/B/BSScript_IVirtualMachine.h</code></summary>

## [`RE/B/BSScript_IVirtualMachine.h`](../native/lib/commonlibf4/include/RE/B/BSScript_IVirtualMachine.h)

- [ ] `RE::BSScript::IVirtualMachine::AddEventRelay` — `virtual bool (std::uint64_t, const BSFixedString &, const BSTSmartPointer<Object> &)`
- [ ] `RE::BSScript::IVirtualMachine::BindNativeMethod` — `template: void (std::string_view, std::string_view, F, std::optional<bool>, bool)`
- [ ] `RE::BSScript::IVirtualMachine::BindNativeMethod` — `virtual bool (IFunction *)`
- [ ] `RE::BSScript::IVirtualMachine::CalculateFullReloadList` — `virtual void (const BSTSet<BSFixedString> &, BSTObjectArena<BSFixedString> &) const`
- [ ] `RE::BSScript::IVirtualMachine::CastObject` — `virtual bool (const BSTSmartPointer<Object> &, const BSTSmartPointer<ObjectTypeInfo> &, BSTSmartPointer<Object> &)`
- [ ] `RE::BSScript::IVirtualMachine::CreateArray` — `virtual bool (TypeInfo::RawType, const BSFixedString &, std::uint32_t, BSTSmartPointer<Array> &)`
- [ ] `RE::BSScript::IVirtualMachine::CreateArray` — `virtual bool (const TypeInfo &, std::uint32_t, BSTSmartPointer<Array> &)`
- [ ] `RE::BSScript::IVirtualMachine::CreateObject` — `virtual bool (const BSFixedString &, BSTSmartPointer<Object> &)`
- [ ] `RE::BSScript::IVirtualMachine::CreateObject` — `virtual bool (const BSFixedString &, const BSTScrapHashMap<BSFixedString, Variable> &, BSTSmartPointer<Object> &)`
- [ ] `RE::BSScript::IVirtualMachine::CreateStruct` — `virtual bool (const BSFixedString &, BSTSmartPointer<Struct> &)`
- [ ] `RE::BSScript::IVirtualMachine::DispatchMethodCall` — `template: bool (std::uint64_t, const BSFixedString &, const BSFixedString &, const BSTSmartPointer<IStackCallbackFunctor> &, Args...)`
- [ ] `RE::BSScript::IVirtualMachine::DispatchMethodCall` — `virtual bool (const BSTSmartPointer<Object> &, const BSFixedString &, const BSTThreadScrapFunction<bool (BSScrapArray<Variable> &)> &, const BSTSmartPointer<IStackCallbackFunctor> &)`
- [ ] `RE::BSScript::IVirtualMachine::DispatchMethodCall` — `virtual bool (std::uint64_t, const BSFixedString &, const BSFixedString &, const BSTThreadScrapFunction<bool (BSScrapArray<Variable> &)> &, const BSTSmartPointer<IStackCallbackFunctor> &)`
- [ ] `RE::BSScript::IVirtualMachine::DispatchStaticCall` — `template: bool (const BSFixedString &, const BSFixedString &, const BSTSmartPointer<IStackCallbackFunctor> &, Args...)`
- [ ] `RE::BSScript::IVirtualMachine::DispatchStaticCall` — `virtual bool (const BSFixedString &, const BSFixedString &, const BSTThreadScrapFunction<bool (BSScrapArray<Variable> &)> &, const BSTSmartPointer<IStackCallbackFunctor> &)`
- [ ] `RE::BSScript::IVirtualMachine::DispatchUnboundMethodCall` — `virtual bool (std::uint64_t, const BSTSmartPointer<BoundScript> &, const BSFixedString &, const BSTThreadScrapFunction<bool (BSScrapArray<Variable> &)> &, const BSTSmartPointer<IStackCallbackFunctor> &)`
- [ ] `RE::BSScript::IVirtualMachine::FindBoundObject` — `virtual bool (std::uint64_t, const char *, bool, BSTSmartPointer<Object> &, bool) const`
- [ ] `RE::BSScript::IVirtualMachine::ForEachBoundObject` — `virtual void (std::uint64_t, const BSTThreadScrapFunction<BSContainer::ForEachResult (Object *)> &)`
- [ ] `RE::BSScript::IVirtualMachine::GetChildStructTypes` — `virtual bool (const BSFixedString &, BSTObjectArena<BSFixedString> &) const`
- [ ] `RE::BSScript::IVirtualMachine::GetErrorLogger` — `virtual ErrorLogger &() const`
- [ ] `RE::BSScript::IVirtualMachine::GetObjectBindPolicy` — `virtual ObjectBindPolicy &()`
- [ ] `RE::BSScript::IVirtualMachine::GetObjectBindPolicy` — `virtual const ObjectBindPolicy &() const`
- [ ] `RE::BSScript::IVirtualMachine::GetObjectHandlePolicy` — `virtual IObjectHandlePolicy &()`
- [ ] `RE::BSScript::IVirtualMachine::GetObjectHandlePolicy` — `virtual const IObjectHandlePolicy &() const`
- [ ] `RE::BSScript::IVirtualMachine::GetParentNativeType` — `virtual bool (const BSFixedString &, BSTSmartPointer<ObjectTypeInfo> &)`
- [ ] `RE::BSScript::IVirtualMachine::GetPropertyValue` — `virtual bool (const BSTSmartPointer<Object> &, const char *, const BSTSmartPointer<IStackCallbackFunctor> &)`
- [ ] `RE::BSScript::IVirtualMachine::GetSavePatcherInterface` — `virtual ISavePatcherInterface &()`
- [ ] `RE::BSScript::IVirtualMachine::GetScriptObjectType` — `virtual bool (const BSFixedString &, BSTSmartPointer<ObjectTypeInfo> &)`
- [ ] `RE::BSScript::IVirtualMachine::GetScriptObjectType` — `virtual bool (std::uint32_t, BSTSmartPointer<ObjectTypeInfo> &)`
- [ ] `RE::BSScript::IVirtualMachine::GetScriptObjectTypeNoLoad` — `virtual bool (const BSFixedString &, BSTSmartPointer<ObjectTypeInfo> &) const`
- [ ] `RE::BSScript::IVirtualMachine::GetScriptObjectTypeNoLoad` — `virtual bool (std::uint32_t, BSTSmartPointer<ObjectTypeInfo> &) const`
- [ ] `RE::BSScript::IVirtualMachine::GetScriptObjectsWithATypeID` — `virtual void (BSScrapArray<BSFixedString> &) const`
- [ ] `RE::BSScript::IVirtualMachine::GetScriptStructType` — `virtual bool (const BSFixedString &, BSTSmartPointer<StructTypeInfo> &)`
- [ ] `RE::BSScript::IVirtualMachine::GetScriptStructTypeNoLoad` — `virtual bool (const BSFixedString &, BSTSmartPointer<StructTypeInfo> &) const`
- [ ] `RE::BSScript::IVirtualMachine::GetTypeIDForScriptObject` — `virtual bool (const BSFixedString &, std::uint32_t &) const`
- [ ] `RE::BSScript::IVirtualMachine::GetVariableValue` — `virtual bool (const BSTSmartPointer<Object> &, std::uint32_t, Variable &) const`
- [ ] `RE::BSScript::IVirtualMachine::GetVariableValue` — `virtual bool (std::uint64_t, const BSFixedString &, std::uint32_t, Variable &) const`
- [ ] `RE::BSScript::IVirtualMachine::HandleImplementsEvent` — `virtual bool (std::uint64_t, const BSFixedString &) const`
- [ ] `RE::BSScript::IVirtualMachine::IsCompletelyFrozen` — `virtual bool () const`
- [ ] `RE::BSScript::IVirtualMachine::IsWaitingOnLatent` — `virtual bool (std::uint32_t) const`
- [ ] `RE::BSScript::IVirtualMachine::MoveBoundObjects` — `virtual void (std::uint64_t, std::uint64_t)`
- [ ] `RE::BSScript::IVirtualMachine::PostCachedErrorToLogger` — `virtual void (const ICachedErrorMessage &, ErrorLogger::Severity) const`
- [ ] `RE::BSScript::IVirtualMachine::PostCachedErrorToLogger` — `virtual void (const ICachedErrorMessage &, std::uint32_t, ErrorLogger::Severity) const`
- [ ] `RE::BSScript::IVirtualMachine::PostError` — `void (std::string_view, std::uint32_t, ErrorLogger::Severity)`
- [ ] `RE::BSScript::IVirtualMachine::RegisterForLogEvent` — `virtual void (BSTEventSink<LogEvent> *)`
- [ ] `RE::BSScript::IVirtualMachine::RegisterForStatsEvent` — `virtual void (BSTEventSink<StatsEvent> *)`
- [ ] `RE::BSScript::IVirtualMachine::RegisterObjectType` — `virtual bool (std::uint32_t, const char *)`
- [ ] `RE::BSScript::IVirtualMachine::ReloadType` — `virtual bool (const char *)`
- [ ] `RE::BSScript::IVirtualMachine::RemoveAllEventRelays` — `virtual void (const BSTSmartPointer<Object> &)`
- [ ] `RE::BSScript::IVirtualMachine::RemoveEventRelay` — `virtual void (std::uint64_t, const BSFixedString &, const BSTSmartPointer<Object> &)`
- [ ] `RE::BSScript::IVirtualMachine::ResetAllBoundObjects` — `virtual void (std::uint64_t)`
- [ ] `RE::BSScript::IVirtualMachine::ReturnFromLatent` — `virtual void (std::uint32_t, const Variable &)`
- [ ] `RE::BSScript::IVirtualMachine::SendEvent` — `virtual void (std::uint64_t, const BSFixedString &, const BSTThreadScrapFunction<bool (BSScrapArray<Variable> &)> &, const BSTThreadScrapFunction<bool (const BSTSmartPointer<Object> &)> &, const BSTSmartPointer<IStackCallbackFunctor> &)`
- [ ] `RE::BSScript::IVirtualMachine::SetCallableFromTasklets` — `virtual void (const char *, const char *, bool)`
- [ ] `RE::BSScript::IVirtualMachine::SetCallableFromTasklets` — `virtual void (const char *, const char *, const char *, bool)`
- [ ] `RE::BSScript::IVirtualMachine::SetLinkedCallback` — `virtual void (ITypeLinkedCallback *)`
- [ ] `RE::BSScript::IVirtualMachine::SetLoader` — `virtual void (ILoader *)`
- [ ] `RE::BSScript::IVirtualMachine::SetOverstressed` — `virtual void (bool)`
- [ ] `RE::BSScript::IVirtualMachine::SetPropertyValue` — `virtual bool (const BSTSmartPointer<Object> &, const char *, const Variable &, const BSTSmartPointer<IStackCallbackFunctor> &)`
- [ ] `RE::BSScript::IVirtualMachine::TasksToJobs` — `virtual void (JobList &)`
- [ ] `RE::BSScript::IVirtualMachine::TypeIsValid` — `virtual bool (const BSFixedString &)`
- [ ] `RE::BSScript::IVirtualMachine::UnregisterForLogEvent` — `virtual void (BSTEventSink<LogEvent> *)`
- [ ] `RE::BSScript::IVirtualMachine::UnregisterForStatsEvent` — `virtual void (BSTEventSink<StatsEvent> *)`
- [ ] `RE::BSScript::IVirtualMachine::Update` — `virtual void (float)`
- [ ] `RE::BSScript::IVirtualMachine::UpdateTasklets` — `virtual void (float)`

</details>

<details>
<summary><code>RE/B/BSScript_Internal_CodeTasklet.h</code></summary>

## [`RE/B/BSScript_Internal_CodeTasklet.h`](../native/lib/commonlibf4/include/RE/B/BSScript_Internal_CodeTasklet.h)

- [ ] `RE::BSScript::Internal::CodeTasklet::GetFunctionCallInfo` — `virtual bool (CallType &, BSTSmartPointer<ObjectTypeInfo> &, BSFixedString &, Variable &, BSScrapArray<Variable> &) const`

</details>

<details>
<summary><code>RE/B/BSScript_Internal_IFuncCallQuery.h</code></summary>

## [`RE/B/BSScript_Internal_IFuncCallQuery.h`](../native/lib/commonlibf4/include/RE/B/BSScript_Internal_IFuncCallQuery.h)

- [ ] `RE::BSScript::Internal::IFuncCallQuery::GetFunctionCallInfo` — `virtual bool (CallType &, BSTSmartPointer<ObjectTypeInfo> &, BSFixedString &, Variable &, BSScrapArray<Variable> &) const`

</details>

<details>
<summary><code>RE/B/BSScript_Internal_IFunction.h</code></summary>

## [`RE/B/BSScript_Internal_IFunction.h`](../native/lib/commonlibf4/include/RE/B/BSScript_Internal_IFunction.h)

- [ ] `RE::BSScript::IFunction::Call` — `virtual CallResult (const BSTSmartPointer<Stack> &, ErrorLogger &, Internal::VirtualMachine &, bool) const`
- [ ] `RE::BSScript::IFunction::CanBeCalledFromTasklets` — `virtual bool () const`
- [ ] `RE::BSScript::IFunction::GetDocString` — `virtual const BSFixedString &() const`
- [ ] `RE::BSScript::IFunction::GetFunctionType` — `virtual FunctionType () const`
- [ ] `RE::BSScript::IFunction::GetIsEmpty` — `virtual bool () const`
- [ ] `RE::BSScript::IFunction::GetIsNative` — `virtual bool () const`
- [ ] `RE::BSScript::IFunction::GetIsStatic` — `virtual bool () const`
- [ ] `RE::BSScript::IFunction::GetName` — `virtual const BSFixedString &() const`
- [ ] `RE::BSScript::IFunction::GetObjectTypeName` — `virtual const BSFixedString &() const`
- [ ] `RE::BSScript::IFunction::GetParam` — `virtual void (std::uint32_t, BSFixedString &, TypeInfo &) const`
- [ ] `RE::BSScript::IFunction::GetParamCount` — `virtual std::uint32_t () const`
- [ ] `RE::BSScript::IFunction::GetReturnType` — `virtual TypeInfo () const`
- [ ] `RE::BSScript::IFunction::GetSourceFilename` — `virtual const BSFixedString &() const`
- [ ] `RE::BSScript::IFunction::GetStackFrameSize` — `virtual std::uint32_t () const`
- [ ] `RE::BSScript::IFunction::GetStateName` — `virtual const BSFixedString &() const`
- [ ] `RE::BSScript::IFunction::GetUserFlags` — `virtual std::uint32_t () const`
- [ ] `RE::BSScript::IFunction::GetVarNameForStackIndex` — `virtual bool (std::uint32_t, BSFixedString &) const`
- [ ] `RE::BSScript::IFunction::InsertLocals` — `virtual void (StackFrame &) const`
- [ ] `RE::BSScript::IFunction::SetCallableFromTasklets` — `virtual void (bool)`
- [ ] `RE::BSScript::IFunction::TranslateIPToLineNumber` — `virtual bool (std::uint32_t, std::uint32_t &) const`

</details>

<details>
<summary><code>RE/B/BSScript_Internal_IProfilePolicy.h</code></summary>

## [`RE/B/BSScript_Internal_IProfilePolicy.h`](../native/lib/commonlibf4/include/RE/B/BSScript_Internal_IProfilePolicy.h)

- [ ] `RE::BSScript::IProfilePolicy::StackFramePopQueued` — `virtual void (std::uint32_t, std::uint32_t, const Variable &, const BSFixedString &, const BSFixedString &, const BSFixedString &)`
- [ ] `RE::BSScript::IProfilePolicy::StackFramePopped` — `virtual void (std::uint32_t, std::uint32_t, const Variable &, const BSFixedString &, const BSFixedString &, const BSFixedString &)`
- [ ] `RE::BSScript::IProfilePolicy::StackFramePushQueued` — `virtual void (std::uint32_t, std::uint32_t, const BSTSmartPointer<Internal::IFuncCallQuery> &)`
- [ ] `RE::BSScript::IProfilePolicy::StackFramePushed` — `virtual void (std::uint32_t, std::uint32_t, const Variable &, const BSFixedString &, const BSFixedString &, const BSFixedString &)`

</details>

<details>
<summary><code>RE/B/BSScript_Internal_IVMSaveLoadInterface.h</code></summary>

## [`RE/B/BSScript_Internal_IVMSaveLoadInterface.h`](../native/lib/commonlibf4/include/RE/B/BSScript_Internal_IVMSaveLoadInterface.h)

- [ ] `RE::BSScript::IVMSaveLoadInterface::CleanupLoad` — `virtual void ()`
- [ ] `RE::BSScript::IVMSaveLoadInterface::CleanupSave` — `virtual void ()`
- [ ] `RE::BSScript::IVMSaveLoadInterface::CreateEmptyTasklet` — `virtual bool (Stack *, BSTSmartPointer<Internal::CodeTasklet, BSTSmartPointerIntrusiveRefCount> &)`
- [ ] `RE::BSScript::IVMSaveLoadInterface::DropAllRunningData` — `virtual void ()`
- [ ] `RE::BSScript::IVMSaveLoadInterface::GetArrayBySaveHandle` — `virtual bool (std::uint64_t, BSTSmartPointer<Array, BSTSmartPointerIntrusiveRefCount> &) const`
- [ ] `RE::BSScript::IVMSaveLoadInterface::GetObjectBySaveHandle` — `virtual bool (std::uint64_t, BSTSmartPointer<Object, BSTSmartPointerIntrusiveRefCount> &) const`
- [ ] `RE::BSScript::IVMSaveLoadInterface::GetObjectBySaveHandle` — `virtual bool (std::uint64_t, const TypeInfo &, BSTSmartPointer<Object, BSTSmartPointerIntrusiveRefCount> &) const`
- [ ] `RE::BSScript::IVMSaveLoadInterface::GetReadableStringTable` — `virtual Internal::ReadableStringTable &() const`
- [ ] `RE::BSScript::IVMSaveLoadInterface::GetReadableTypeTable` — `virtual const Internal::ReadableTypeTable &() const`
- [ ] `RE::BSScript::IVMSaveLoadInterface::GetSaveGameVersion` — `virtual unsigned short () const`
- [ ] `RE::BSScript::IVMSaveLoadInterface::GetSaveHandleForArray` — `virtual std::uint64_t (const Array *) const`
- [ ] `RE::BSScript::IVMSaveLoadInterface::GetSaveHandleForObject` — `virtual std::uint64_t (const Object *) const`
- [ ] `RE::BSScript::IVMSaveLoadInterface::GetSaveHandleForStruct` — `virtual std::uint64_t (const Struct *) const`
- [ ] `RE::BSScript::IVMSaveLoadInterface::GetStackByID` — `virtual bool (std::uint32_t, BSTSmartPointer<Stack, BSTSmartPointerIntrusiveRefCount> &) const`
- [ ] `RE::BSScript::IVMSaveLoadInterface::GetStructBySaveHandle` — `virtual bool (std::uint64_t, BSTSmartPointer<Struct, BSTSmartPointerIntrusiveRefCount> &) const`
- [ ] `RE::BSScript::IVMSaveLoadInterface::GetWritableStringTable` — `virtual const Internal::WritableStringTable &()`
- [ ] `RE::BSScript::IVMSaveLoadInterface::GetWritableStringTable` — `virtual const Internal::WritableStringTable &() const`
- [ ] `RE::BSScript::IVMSaveLoadInterface::GetWritableTypeTable` — `virtual Internal::WritableTypeTable &()`
- [ ] `RE::BSScript::IVMSaveLoadInterface::GetWritableTypeTable` — `virtual const Internal::WritableTypeTable &() const`
- [ ] `RE::BSScript::IVMSaveLoadInterface::LoadGame` — `virtual bool (const BSStorage &, const IHandleReaderWriter &, bool &, bool &)`
- [ ] `RE::BSScript::IVMSaveLoadInterface::MarkSaveInvalid` — `virtual void (BSStorage &)`
- [ ] `RE::BSScript::IVMSaveLoadInterface::SaveGame` — `virtual bool (BSStorage &, const IHandleReaderWriter &, bool)`
- [ ] `RE::BSScript::IVMSaveLoadInterface::SetSaveHandleForArray` — `virtual void (const Array *, std::uint64_t)`
- [ ] `RE::BSScript::IVMSaveLoadInterface::SetSaveHandleForObject` — `virtual void (const Object *, std::uint64_t)`
- [ ] `RE::BSScript::IVMSaveLoadInterface::SetSaveHandleForStruct` — `virtual void (const Struct *, std::uint64_t)`

</details>

<details>
<summary><code>RE/B/BSScript_Internal_LinkerProcessor.h</code></summary>

## [`RE/B/BSScript_Internal_LinkerProcessor.h`](../native/lib/commonlibf4/include/RE/B/BSScript_Internal_LinkerProcessor.h)

- [ ] `RE::BSScript::LinkerProcessor::Clone` — `virtual IObjectProcessor *()`
- [ ] `RE::BSScript::LinkerProcessor::Process` — `virtual bool (const BSFixedString &)`
- [ ] `RE::BSScript::LinkerProcessor::SetLoader` — `virtual void (ILoader *)`

</details>

<details>
<summary><code>RE/B/BSScript_Internal_NativeFunctionBase.h</code></summary>

## [`RE/B/BSScript_Internal_NativeFunctionBase.h`](../native/lib/commonlibf4/include/RE/B/BSScript_Internal_NativeFunctionBase.h)

- [ ] `RE::BSScript::NF_util::NativeFunctionBase::Call` — `virtual CallResult (const BSTSmartPointer<Stack> &, ErrorLogger &, Internal::VirtualMachine &, bool) const`
- [ ] `RE::BSScript::NF_util::NativeFunctionBase::CanBeCalledFromTasklets` — `virtual bool () const`
- [ ] `RE::BSScript::NF_util::NativeFunctionBase::GetDocString` — `virtual const BSFixedString &() const`
- [ ] `RE::BSScript::NF_util::NativeFunctionBase::GetFunctionType` — `virtual FunctionType () const`
- [ ] `RE::BSScript::NF_util::NativeFunctionBase::GetIsEmpty` — `virtual bool () const`
- [ ] `RE::BSScript::NF_util::NativeFunctionBase::GetIsNative` — `virtual bool () const`
- [ ] `RE::BSScript::NF_util::NativeFunctionBase::GetIsStatic` — `virtual bool () const`
- [ ] `RE::BSScript::NF_util::NativeFunctionBase::GetName` — `virtual const BSFixedString &() const`
- [ ] `RE::BSScript::NF_util::NativeFunctionBase::GetObjectTypeName` — `virtual const BSFixedString &() const`
- [ ] `RE::BSScript::NF_util::NativeFunctionBase::GetParam` — `virtual void (std::uint32_t, BSFixedString &, TypeInfo &) const`
- [ ] `RE::BSScript::NF_util::NativeFunctionBase::GetParamCount` — `virtual std::uint32_t () const`
- [ ] `RE::BSScript::NF_util::NativeFunctionBase::GetReturnType` — `virtual TypeInfo () const`
- [ ] `RE::BSScript::NF_util::NativeFunctionBase::GetSourceFilename` — `virtual const BSFixedString &() const`
- [ ] `RE::BSScript::NF_util::NativeFunctionBase::GetStackFrameSize` — `virtual std::uint32_t () const`
- [ ] `RE::BSScript::NF_util::NativeFunctionBase::GetStateName` — `virtual const BSFixedString &() const`
- [ ] `RE::BSScript::NF_util::NativeFunctionBase::GetUserFlags` — `virtual std::uint32_t () const`
- [ ] `RE::BSScript::NF_util::NativeFunctionBase::GetVarNameForStackIndex` — `virtual bool (std::uint32_t, BSFixedString &) const`
- [ ] `RE::BSScript::NF_util::NativeFunctionBase::HasStub` — `virtual bool () const`
- [ ] `RE::BSScript::NF_util::NativeFunctionBase::InsertLocals` — `virtual void (StackFrame &) const`
- [ ] `RE::BSScript::NF_util::NativeFunctionBase::MarshallAndDispatch` — `virtual bool (Variable &, Internal::VirtualMachine &, std::uint32_t, Variable &, const StackFrame &) const`
- [ ] `RE::BSScript::NF_util::NativeFunctionBase::SetCallableFromTasklets` — `virtual void (bool)`
- [ ] `RE::BSScript::NF_util::NativeFunctionBase::TranslateIPToLineNumber` — `virtual bool (std::uint32_t, std::uint32_t &) const`

</details>

<details>
<summary><code>RE/B/BSScript_Internal_RawFuncCallQuery.h</code></summary>

## [`RE/B/BSScript_Internal_RawFuncCallQuery.h`](../native/lib/commonlibf4/include/RE/B/BSScript_Internal_RawFuncCallQuery.h)

- [ ] `RE::BSScript::Internal::RawFuncCallQuery::GetFunctionCallInfo` — `virtual bool (CallType &, BSTSmartPointer<ObjectTypeInfo> &, BSFixedString &, Variable &, BSScrapArray<Variable> &) const`

</details>

<details>
<summary><code>RE/B/BSScript_Internal_ScriptFunction.h</code></summary>

## [`RE/B/BSScript_Internal_ScriptFunction.h`](../native/lib/commonlibf4/include/RE/B/BSScript_Internal_ScriptFunction.h)

- [ ] `RE::BSScript::Internal::ScriptFunction::Call` — `virtual CallResult (const BSTSmartPointer<Stack> &, ErrorLogger &, Internal::VirtualMachine &, bool) const`
- [ ] `RE::BSScript::Internal::ScriptFunction::CanBeCalledFromTasklets` — `virtual bool () const`
- [ ] `RE::BSScript::Internal::ScriptFunction::GetDocString` — `virtual const BSFixedString &() const`
- [ ] `RE::BSScript::Internal::ScriptFunction::GetFunctionType` — `virtual FunctionType () const`
- [ ] `RE::BSScript::Internal::ScriptFunction::GetIsEmpty` — `virtual bool () const`
- [ ] `RE::BSScript::Internal::ScriptFunction::GetIsNative` — `virtual bool () const`
- [ ] `RE::BSScript::Internal::ScriptFunction::GetIsStatic` — `virtual bool () const`
- [ ] `RE::BSScript::Internal::ScriptFunction::GetName` — `virtual const BSFixedString &() const`
- [ ] `RE::BSScript::Internal::ScriptFunction::GetObjectTypeName` — `virtual const BSFixedString &() const`
- [ ] `RE::BSScript::Internal::ScriptFunction::GetParam` — `virtual void (std::uint32_t, BSFixedString &, TypeInfo &) const`
- [ ] `RE::BSScript::Internal::ScriptFunction::GetParamCount` — `virtual std::uint32_t () const`
- [ ] `RE::BSScript::Internal::ScriptFunction::GetReturnType` — `virtual TypeInfo () const`
- [ ] `RE::BSScript::Internal::ScriptFunction::GetSourceFilename` — `virtual const BSFixedString &() const`
- [ ] `RE::BSScript::Internal::ScriptFunction::GetStackFrameSize` — `virtual std::uint32_t () const`
- [ ] `RE::BSScript::Internal::ScriptFunction::GetStateName` — `virtual const BSFixedString &() const`
- [ ] `RE::BSScript::Internal::ScriptFunction::GetUserFlags` — `virtual std::uint32_t () const`
- [ ] `RE::BSScript::Internal::ScriptFunction::GetVarNameForStackIndex` — `virtual bool (std::uint32_t, BSFixedString &) const`
- [ ] `RE::BSScript::Internal::ScriptFunction::InsertLocals` — `virtual void (StackFrame &) const`
- [ ] `RE::BSScript::Internal::ScriptFunction::SetCallableFromTasklets` — `virtual void (bool)`
- [ ] `RE::BSScript::Internal::ScriptFunction::TranslateIPToLineNumber` — `virtual bool (std::uint32_t, std::uint32_t &) const`

</details>

<details>
<summary><code>RE/B/BSScript_Internal_Stack.h</code></summary>

## [`RE/B/BSScript_Internal_Stack.h`](../native/lib/commonlibf4/include/RE/B/BSScript_Internal_Stack.h)

- [ ] `RE::BSScript::Stack::GetPageForFrame` — `std::uint32_t (const StackFrame *) const`
- [ ] `RE::BSScript::Stack::GetStackFrameVariable` — `Variable &(const StackFrame *, std::uint32_t, std::uint32_t)`

</details>

<details>
<summary><code>RE/B/BSScript_Internal_VirtualMachine.h</code></summary>

## [`RE/B/BSScript_Internal_VirtualMachine.h`](../native/lib/commonlibf4/include/RE/B/BSScript_Internal_VirtualMachine.h)

- [ ] `RE::BSScript::Internal::VirtualMachine::AddEventRelay` — `virtual bool (std::uint64_t, const BSFixedString &, const BSTSmartPointer<Object> &)`
- [ ] `RE::BSScript::Internal::VirtualMachine::BindNativeMethod` — `virtual bool (IFunction *)`
- [ ] `RE::BSScript::Internal::VirtualMachine::BindObject` — `virtual void (BSTSmartPointer<Object> &, std::uint64_t, bool)`
- [ ] `RE::BSScript::Internal::VirtualMachine::CalculateFullReloadList` — `virtual void (const BSTSet<BSFixedString> &, BSTObjectArena<BSFixedString> &) const`
- [ ] `RE::BSScript::Internal::VirtualMachine::CastObject` — `virtual bool (const BSTSmartPointer<Object> &, const BSTSmartPointer<ObjectTypeInfo> &, BSTSmartPointer<Object> &)`
- [ ] `RE::BSScript::Internal::VirtualMachine::CleanupLoad` — `virtual void ()`
- [ ] `RE::BSScript::Internal::VirtualMachine::CleanupSave` — `virtual void ()`
- [ ] `RE::BSScript::Internal::VirtualMachine::CreateArray` — `virtual bool (TypeInfo::RawType, const BSFixedString &, std::uint32_t, BSTSmartPointer<Array> &)`
- [ ] `RE::BSScript::Internal::VirtualMachine::CreateArray` — `virtual bool (const TypeInfo &, std::uint32_t, BSTSmartPointer<Array> &)`
- [ ] `RE::BSScript::Internal::VirtualMachine::CreateEmptyTasklet` — `virtual bool (BSScript::Stack *, BSTSmartPointer<BSScript::Internal::CodeTasklet, BSTSmartPointerIntrusiveRefCount> &)`
- [ ] `RE::BSScript::Internal::VirtualMachine::CreateObject` — `virtual bool (const BSFixedString &, BSTSmartPointer<Object> &)`
- [ ] `RE::BSScript::Internal::VirtualMachine::CreateObject` — `virtual bool (const BSFixedString &, const BSTScrapHashMap<BSFixedString, Variable> &, BSTSmartPointer<Object> &)`
- [ ] `RE::BSScript::Internal::VirtualMachine::CreateObjectWithProperties` — `virtual bool (const BSFixedString &, std::uint32_t, BSTSmartPointer<Object> &)`
- [ ] `RE::BSScript::Internal::VirtualMachine::CreateStruct` — `virtual bool (const BSFixedString &, BSTSmartPointer<Struct> &)`
- [ ] `RE::BSScript::Internal::VirtualMachine::DispatchMethodCall` — `virtual bool (const BSTSmartPointer<Object> &, const BSFixedString &, const BSTThreadScrapFunction<bool (BSScrapArray<Variable> &)> &, const BSTSmartPointer<IStackCallbackFunctor> &)`
- [ ] `RE::BSScript::Internal::VirtualMachine::DispatchMethodCall` — `virtual bool (std::uint64_t, const BSFixedString &, const BSFixedString &, const BSTThreadScrapFunction<bool (BSScrapArray<Variable> &)> &, const BSTSmartPointer<IStackCallbackFunctor> &)`
- [ ] `RE::BSScript::Internal::VirtualMachine::DispatchStaticCall` — `virtual bool (const BSFixedString &, const BSFixedString &, const BSTThreadScrapFunction<bool (BSScrapArray<Variable> &)> &, const BSTSmartPointer<IStackCallbackFunctor> &)`
- [ ] `RE::BSScript::Internal::VirtualMachine::DispatchUnboundMethodCall` — `virtual bool (std::uint64_t, const BSTSmartPointer<BoundScript> &, const BSFixedString &, const BSTThreadScrapFunction<bool (BSScrapArray<Variable> &)> &, const BSTSmartPointer<IStackCallbackFunctor> &)`
- [ ] `RE::BSScript::Internal::VirtualMachine::DropAllRunningData` — `virtual void ()`
- [ ] `RE::BSScript::Internal::VirtualMachine::DumpEventRelayInformationToLog` — `virtual void (const char *, uint64_t, const BSFixedString &) const`
- [ ] `RE::BSScript::Internal::VirtualMachine::DumpPersistenceInformationToLog` — `virtual void (const char *, uint64_t) const`
- [ ] `RE::BSScript::Internal::VirtualMachine::DumpRunningStacksToLog` — `virtual void ()`
- [ ] `RE::BSScript::Internal::VirtualMachine::DumpStackFrameToLog` — `virtual void (std::uint32_t, std::uint32_t, bool)`
- [ ] `RE::BSScript::Internal::VirtualMachine::FindBoundObject` — `virtual bool (std::uint64_t, const char *, bool, BSTSmartPointer<Object> &, bool) const`
- [ ] `RE::BSScript::Internal::VirtualMachine::ForEachBoundObject` — `virtual void (std::uint64_t, const BSTThreadScrapFunction<BSContainer::ForEachResult (Object *)> &)`
- [ ] `RE::BSScript::Internal::VirtualMachine::GetArrayBySaveHandle` — `virtual bool (std::uint64_t, BSTSmartPointer<BSScript::Array, BSTSmartPointerIntrusiveRefCount> &) const`
- [ ] `RE::BSScript::Internal::VirtualMachine::GetBoundHandle` — `virtual std::uint64_t (const BSTSmartPointer<Object> &) const`
- [ ] `RE::BSScript::Internal::VirtualMachine::GetChildStructTypes` — `virtual bool (const BSFixedString &, BSTObjectArena<BSFixedString> &) const`
- [ ] `RE::BSScript::Internal::VirtualMachine::GetErrorLogger` — `virtual ErrorLogger &() const`
- [ ] `RE::BSScript::Internal::VirtualMachine::GetObjectBindPolicy` — `virtual ObjectBindPolicy &()`
- [ ] `RE::BSScript::Internal::VirtualMachine::GetObjectBindPolicy` — `virtual const ObjectBindPolicy &() const`
- [ ] `RE::BSScript::Internal::VirtualMachine::GetObjectBySaveHandle` — `virtual bool (std::uint64_t, BSTSmartPointer<BSScript::Object, BSTSmartPointerIntrusiveRefCount> &) const`
- [ ] `RE::BSScript::Internal::VirtualMachine::GetObjectBySaveHandle` — `virtual bool (std::uint64_t, const BSScript::TypeInfo &, BSTSmartPointer<BSScript::Object, BSTSmartPointerIntrusiveRefCount> &) const`
- [ ] `RE::BSScript::Internal::VirtualMachine::GetObjectHandlePolicy` — `virtual IObjectHandlePolicy &()`
- [ ] `RE::BSScript::Internal::VirtualMachine::GetObjectHandlePolicy` — `virtual const IObjectHandlePolicy &() const`
- [ ] `RE::BSScript::Internal::VirtualMachine::GetParentNativeType` — `virtual bool (const BSFixedString &, BSTSmartPointer<ObjectTypeInfo> &)`
- [ ] `RE::BSScript::Internal::VirtualMachine::GetPropertyValue` — `virtual bool (const BSTSmartPointer<Object> &, const char *, const BSTSmartPointer<IStackCallbackFunctor> &)`
- [ ] `RE::BSScript::Internal::VirtualMachine::GetReadableStringTable` — `virtual BSScript::Internal::ReadableStringTable &() const`
- [ ] `RE::BSScript::Internal::VirtualMachine::GetReadableTypeTable` — `virtual const BSScript::Internal::ReadableTypeTable &() const`
- [ ] `RE::BSScript::Internal::VirtualMachine::GetSaveGameVersion` — `virtual unsigned short () const`
- [ ] `RE::BSScript::Internal::VirtualMachine::GetSaveHandleForArray` — `virtual std::uint64_t (const BSScript::Array *) const`
- [ ] `RE::BSScript::Internal::VirtualMachine::GetSaveHandleForObject` — `virtual std::uint64_t (const BSScript::Object *) const`
- [ ] `RE::BSScript::Internal::VirtualMachine::GetSaveHandleForStruct` — `virtual std::uint64_t (const BSScript::Struct *) const`
- [ ] `RE::BSScript::Internal::VirtualMachine::GetSavePatcherInterface` — `virtual ISavePatcherInterface &()`
- [ ] `RE::BSScript::Internal::VirtualMachine::GetScriptObjectType` — `virtual bool (const BSFixedString &, BSTSmartPointer<ObjectTypeInfo> &)`
- [ ] `RE::BSScript::Internal::VirtualMachine::GetScriptObjectType` — `virtual bool (std::uint32_t, BSTSmartPointer<ObjectTypeInfo> &)`
- [ ] `RE::BSScript::Internal::VirtualMachine::GetScriptObjectTypeNoLoad` — `virtual bool (const BSFixedString &, BSTSmartPointer<ObjectTypeInfo> &) const`
- [ ] `RE::BSScript::Internal::VirtualMachine::GetScriptObjectTypeNoLoad` — `virtual bool (std::uint32_t, BSTSmartPointer<ObjectTypeInfo> &) const`
- [ ] `RE::BSScript::Internal::VirtualMachine::GetScriptObjectsWithATypeID` — `virtual void (BSScrapArray<BSFixedString> &) const`
- [ ] `RE::BSScript::Internal::VirtualMachine::GetScriptStructType` — `virtual bool (const BSFixedString &, BSTSmartPointer<StructTypeInfo> &)`
- [ ] `RE::BSScript::Internal::VirtualMachine::GetScriptStructTypeNoLoad` — `virtual bool (const BSFixedString &, BSTSmartPointer<StructTypeInfo> &) const`
- [ ] `RE::BSScript::Internal::VirtualMachine::GetSingleton` — `static VirtualMachine *()`
- [ ] `RE::BSScript::Internal::VirtualMachine::GetStackByID` — `virtual bool (std::uint32_t, BSTSmartPointer<BSScript::Stack, BSTSmartPointerIntrusiveRefCount> &) const`
- [ ] `RE::BSScript::Internal::VirtualMachine::GetStackFrame` — `virtual void (std::uint32_t, std::uint32_t, bool, BSFixedString &)`
- [ ] `RE::BSScript::Internal::VirtualMachine::GetStructBySaveHandle` — `virtual bool (std::uint64_t, BSTSmartPointer<BSScript::Struct, BSTSmartPointerIntrusiveRefCount> &) const`
- [ ] `RE::BSScript::Internal::VirtualMachine::GetTypeIDForScriptObject` — `virtual bool (const BSFixedString &, std::uint32_t &) const`
- [ ] `RE::BSScript::Internal::VirtualMachine::GetVariableValue` — `virtual bool (const BSTSmartPointer<Object> &, std::uint32_t, Variable &) const`
- [ ] `RE::BSScript::Internal::VirtualMachine::GetVariableValue` — `virtual bool (std::uint64_t, const BSFixedString &, std::uint32_t, Variable &) const`
- [ ] `RE::BSScript::Internal::VirtualMachine::GetWritableStringTable` — `virtual const BSScript::Internal::WritableStringTable &()`
- [ ] `RE::BSScript::Internal::VirtualMachine::GetWritableStringTable` — `virtual const BSScript::Internal::WritableStringTable &() const`
- [ ] `RE::BSScript::Internal::VirtualMachine::GetWritableTypeTable` — `virtual BSScript::Internal::WritableTypeTable &()`
- [ ] `RE::BSScript::Internal::VirtualMachine::GetWritableTypeTable` — `virtual const BSScript::Internal::WritableTypeTable &() const`
- [ ] `RE::BSScript::Internal::VirtualMachine::HandleCObjectDeletion` — `virtual void (std::uint64_t)`
- [ ] `RE::BSScript::Internal::VirtualMachine::HandleImplementsEvent` — `virtual bool (std::uint64_t, const BSFixedString &) const`
- [ ] `RE::BSScript::Internal::VirtualMachine::HandleLoadedBinding` — `virtual void (BSTSmartPointer<Object> &, std::uint64_t, bool)`
- [ ] `RE::BSScript::Internal::VirtualMachine::InitObjectProperties` — `virtual bool (BSTSmartPointer<Object> &, void *, bool)`
- [ ] `RE::BSScript::Internal::VirtualMachine::IsCompletelyFrozen` — `virtual bool () const`
- [ ] `RE::BSScript::Internal::VirtualMachine::IsWaitingOnLatent` — `virtual bool (std::uint32_t) const`
- [ ] `RE::BSScript::Internal::VirtualMachine::LoadGame` — `virtual bool (const BSStorage &, const BSScript::IHandleReaderWriter &, bool &, bool &)`
- [ ] `RE::BSScript::Internal::VirtualMachine::MarkSaveInvalid` — `virtual void (BSStorage &)`
- [ ] `RE::BSScript::Internal::VirtualMachine::MoveBoundObjects` — `virtual void (std::uint64_t, std::uint64_t)`
- [ ] `RE::BSScript::Internal::VirtualMachine::PostCachedErrorToLogger` — `virtual void (const ICachedErrorMessage &, ErrorLogger::Severity) const`
- [ ] `RE::BSScript::Internal::VirtualMachine::PostCachedErrorToLogger` — `virtual void (const ICachedErrorMessage &, std::uint32_t, ErrorLogger::Severity) const`
- [ ] `RE::BSScript::Internal::VirtualMachine::RegisterForLogEvent` — `virtual void (BSTEventSink<LogEvent> *)`
- [ ] `RE::BSScript::Internal::VirtualMachine::RegisterForStatsEvent` — `virtual void (BSTEventSink<StatsEvent> *)`
- [ ] `RE::BSScript::Internal::VirtualMachine::RegisterObjectType` — `virtual bool (std::uint32_t, const char *)`
- [ ] `RE::BSScript::Internal::VirtualMachine::ReloadType` — `virtual bool (const char *)`
- [ ] `RE::BSScript::Internal::VirtualMachine::RemoveAllBoundObjects` — `virtual void (std::uint64_t)`
- [ ] `RE::BSScript::Internal::VirtualMachine::RemoveAllDiskLoadedBoundObjects` — `virtual void (std::uint64_t)`
- [ ] `RE::BSScript::Internal::VirtualMachine::RemoveAllEventRelays` — `virtual void (const BSTSmartPointer<Object> &)`
- [ ] `RE::BSScript::Internal::VirtualMachine::RemoveEventRelay` — `virtual void (std::uint64_t, const BSFixedString &, const BSTSmartPointer<Object> &)`
- [ ] `RE::BSScript::Internal::VirtualMachine::ResetAllBoundObjects` — `virtual void (std::uint64_t)`
- [ ] `RE::BSScript::Internal::VirtualMachine::ReturnFromLatent` — `virtual void (std::uint32_t, const Variable &)`
- [ ] `RE::BSScript::Internal::VirtualMachine::SaveGame` — `virtual bool (BSStorage &, const BSScript::IHandleReaderWriter &, bool)`
- [ ] `RE::BSScript::Internal::VirtualMachine::SendEvent` — `virtual void (std::uint64_t, const BSFixedString &, const BSTThreadScrapFunction<bool (BSScrapArray<Variable> &)> &, const BSTThreadScrapFunction<bool (const BSTSmartPointer<Object> &)> &, const BSTSmartPointer<IStackCallbackFunctor> &)`
- [ ] `RE::BSScript::Internal::VirtualMachine::SetCallableFromTasklets` — `virtual void (const char *, const char *, bool)`
- [ ] `RE::BSScript::Internal::VirtualMachine::SetCallableFromTasklets` — `virtual void (const char *, const char *, const char *, bool)`
- [ ] `RE::BSScript::Internal::VirtualMachine::SetLinkedCallback` — `virtual void (ITypeLinkedCallback *)`
- [ ] `RE::BSScript::Internal::VirtualMachine::SetLoader` — `virtual void (ILoader *)`
- [ ] `RE::BSScript::Internal::VirtualMachine::SetOverstressed` — `virtual void (bool)`
- [ ] `RE::BSScript::Internal::VirtualMachine::SetPropertyValue` — `virtual bool (const BSTSmartPointer<Object> &, const char *, const Variable &, const BSTSmartPointer<IStackCallbackFunctor> &)`
- [ ] `RE::BSScript::Internal::VirtualMachine::SetSaveHandleForArray` — `virtual void (const BSScript::Array *, std::uint64_t)`
- [ ] `RE::BSScript::Internal::VirtualMachine::SetSaveHandleForObject` — `virtual void (const BSScript::Object *, std::uint64_t)`
- [ ] `RE::BSScript::Internal::VirtualMachine::SetSaveHandleForStruct` — `virtual void (const BSScript::Struct *, std::uint64_t)`
- [ ] `RE::BSScript::Internal::VirtualMachine::TasksToJobs` — `virtual void (JobList &)`
- [ ] `RE::BSScript::Internal::VirtualMachine::TypeCanBeBound` — `virtual void (const BSFixedString &, std::uint64_t)`
- [ ] `RE::BSScript::Internal::VirtualMachine::TypeIsValid` — `virtual bool (const BSFixedString &)`
- [ ] `RE::BSScript::Internal::VirtualMachine::UnbindObject` — `virtual void (const BSTSmartPointer<Object> &)`
- [ ] `RE::BSScript::Internal::VirtualMachine::UnregisterForLogEvent` — `virtual void (BSTEventSink<LogEvent> *)`
- [ ] `RE::BSScript::Internal::VirtualMachine::UnregisterForStatsEvent` — `virtual void (BSTEventSink<StatsEvent> *)`
- [ ] `RE::BSScript::Internal::VirtualMachine::Update` — `virtual void (float)`
- [ ] `RE::BSScript::Internal::VirtualMachine::UpdateTasklets` — `virtual void (float)`

</details>

<details>
<summary><code>RE/B/BSScript_Object.h</code></summary>

## [`RE/B/BSScript_Object.h`](../native/lib/commonlibf4/include/RE/B/BSScript_Object.h)

- [ ] `RE::BSScript::Object::DecRef` — `std::uint32_t () const`
- [ ] `RE::BSScript::Object::GetHandle` — `std::size_t () const`
- [ ] `RE::BSScript::Object::GetProperty` — `Variable *(const BSFixedString &)`
- [ ] `RE::BSScript::Object::GetProperty` — `const Variable *(const BSFixedString &) const`
- [ ] `RE::BSScript::Object::GetTypeInfo` — `ObjectTypeInfo *()`
- [ ] `RE::BSScript::Object::GetTypeInfo` — `const ObjectTypeInfo *() const`
- [ ] `RE::BSScript::Object::IncRef` — `void () const`
- [ ] `RE::BSScript::Object::IsConstructed` — `bool () const noexcept`
- [ ] `RE::BSScript::Object::IsInitialized` — `bool () const noexcept`
- [ ] `RE::BSScript::Object::IsValid` — `bool () const noexcept`
- [ ] `RE::BSScript::Object::Resolve` — `void *(std::uint32_t) const`

</details>

<details>
<summary><code>RE/B/BSScript_ObjectBindPolicy.h</code></summary>

## [`RE/B/BSScript_ObjectBindPolicy.h`](../native/lib/commonlibf4/include/RE/B/BSScript_ObjectBindPolicy.h)

- [ ] `RE::BSScript::ObjectBindPolicy::AddBoundInfoImpl` — `virtual void (std::size_t)`
- [ ] `RE::BSScript::ObjectBindPolicy::BindObject` — `void (const BSTSmartPointer<Object> &, std::size_t)`
- [ ] `RE::BSScript::ObjectBindPolicy::ClearAllBoundInfoImpl` — `virtual void ()`
- [ ] `RE::BSScript::ObjectBindPolicy::ClearBoundInfoImpl` — `virtual void (std::size_t)`
- [ ] `RE::BSScript::ObjectBindPolicy::ClearDiskLoadedBoundInfoImpl` — `virtual void (std::size_t)`
- [ ] `RE::BSScript::ObjectBindPolicy::ConvertProperties` — `virtual void (std::size_t, const BSTSmartPointer<BoundScript> &, bool, BSTScrapHashMap<BSFixedString, Variable> &, std::uint32_t &) const`
- [ ] `RE::BSScript::ObjectBindPolicy::ConvertProperties` — `virtual void (std::size_t, const MergedBoundScript &, bool, BSTScrapHashMap<BSFixedString, Variable> &, std::uint32_t &) const`
- [ ] `RE::BSScript::ObjectBindPolicy::EnsureBaseDataLoaded` — `virtual void (std::size_t)`
- [ ] `RE::BSScript::ObjectBindPolicy::GetExtraInfoSize` — `virtual std::uint32_t (std::size_t) const`
- [ ] `RE::BSScript::ObjectBindPolicy::IsIgnoringClear` — `virtual bool () const`
- [ ] `RE::BSScript::ObjectBindPolicy::ObjectNoLongerNeeded` — `virtual void (std::size_t)`
- [ ] `RE::BSScript::ObjectBindPolicy::PostBindObject` — `virtual void (std::size_t)`
- [ ] `RE::BSScript::ObjectBindPolicy::ReadExtraInfo` — `virtual void (std::size_t, std::uint16_t, const IHandleReaderWriter &, const BSStorage &)`
- [ ] `RE::BSScript::ObjectBindPolicy::ResolveProperties` — `virtual void (std::size_t, const BSTSmartPointer<Object> &, const BSTSmartPointer<BoundScript> &, bool)`
- [ ] `RE::BSScript::ObjectBindPolicy::ResolveProperties` — `virtual void (std::size_t, const BSTSmartPointer<Object> &, const MergedBoundScript &, bool)`
- [ ] `RE::BSScript::ObjectBindPolicy::UnbindObject` — `void (const BSTSmartPointer<Object> &)`
- [ ] `RE::BSScript::ObjectBindPolicy::WriteExtraInfo` — `virtual void (std::size_t, const IHandleReaderWriter &, BSStorage &) const`

</details>

<details>
<summary><code>RE/B/BSScript_ObjectTypeInfo.h</code></summary>

## [`RE/B/BSScript_ObjectTypeInfo.h`](../native/lib/commonlibf4/include/RE/B/BSScript_ObjectTypeInfo.h)

- [ ] `RE::BSScript::ObjectTypeInfo::GetGlobalFuncIter` — `GlobalFuncInfo *()`
- [ ] `RE::BSScript::ObjectTypeInfo::GetGlobalFuncIter` — `const GlobalFuncInfo *() const`
- [ ] `RE::BSScript::ObjectTypeInfo::GetInitialState` — `const BSFixedString *() const`
- [ ] `RE::BSScript::ObjectTypeInfo::GetInitialValueIter` — `InitialValueInfo *()`
- [ ] `RE::BSScript::ObjectTypeInfo::GetInitialValueIter` — `const InitialValueInfo *() const`
- [ ] `RE::BSScript::ObjectTypeInfo::GetMemberFuncIter` — `MemberFuncInfo *()`
- [ ] `RE::BSScript::ObjectTypeInfo::GetMemberFuncIter` — `const MemberFuncInfo *() const`
- [ ] `RE::BSScript::ObjectTypeInfo::GetName` — `const char *() const`
- [ ] `RE::BSScript::ObjectTypeInfo::GetNamedStateIter` — `NamedStateInfo *()`
- [ ] `RE::BSScript::ObjectTypeInfo::GetNamedStateIter` — `const NamedStateInfo *() const`
- [ ] `RE::BSScript::ObjectTypeInfo::GetNumGlobalFuncs` — `std::uint32_t () const noexcept`
- [ ] `RE::BSScript::ObjectTypeInfo::GetNumInitalValues` — `std::uint32_t () const noexcept`
- [ ] `RE::BSScript::ObjectTypeInfo::GetNumMemberFuncs` — `std::uint32_t () const noexcept`
- [ ] `RE::BSScript::ObjectTypeInfo::GetNumNamedStates` — `std::uint32_t () const noexcept`
- [ ] `RE::BSScript::ObjectTypeInfo::GetNumProperties` — `std::uint32_t () const noexcept`
- [ ] `RE::BSScript::ObjectTypeInfo::GetNumUserFlags` — `std::uint32_t () const noexcept`
- [ ] `RE::BSScript::ObjectTypeInfo::GetNumVariables` — `std::uint32_t () const noexcept`
- [ ] `RE::BSScript::ObjectTypeInfo::GetParent` — `ObjectTypeInfo *()`
- [ ] `RE::BSScript::ObjectTypeInfo::GetParent` — `const ObjectTypeInfo *() const`
- [ ] `RE::BSScript::ObjectTypeInfo::GetPropertyIndex` — `std::uint32_t (const BSFixedString &) const`
- [ ] `RE::BSScript::ObjectTypeInfo::GetPropertyIter` — `PropertyInfo *()`
- [ ] `RE::BSScript::ObjectTypeInfo::GetPropertyIter` — `const PropertyInfo *() const`
- [ ] `RE::BSScript::ObjectTypeInfo::GetRawType` — `virtual TypeInfo::RawType () const`
- [ ] `RE::BSScript::ObjectTypeInfo::GetTotalNumVariables` — `std::uint32_t () const`
- [ ] `RE::BSScript::ObjectTypeInfo::GetUnlinkedFunctionIter` — `UnlinkedNativeFunction *()`
- [ ] `RE::BSScript::ObjectTypeInfo::GetUnlinkedFunctionIter` — `const UnlinkedNativeFunction *() const`
- [ ] `RE::BSScript::ObjectTypeInfo::GetUserFlagIter` — `UserFlagInfo *()`
- [ ] `RE::BSScript::ObjectTypeInfo::GetUserFlagIter` — `const UserFlagInfo *() const`
- [ ] `RE::BSScript::ObjectTypeInfo::GetVariableCount` — `std::uint32_t () const noexcept`
- [ ] `RE::BSScript::ObjectTypeInfo::GetVariableIter` — `VariableInfo *()`
- [ ] `RE::BSScript::ObjectTypeInfo::GetVariableIter` — `const VariableInfo *() const`
- [ ] `RE::BSScript::ObjectTypeInfo::HasPropertyGroups` — `bool () const`
- [ ] `RE::BSScript::ObjectTypeInfo::IsLinked` — `bool () const noexcept`
- [ ] `RE::BSScript::ObjectTypeInfo::Valid` — `bool () const noexcept`
- [ ] `RE::BSScript::ObjectTypeInfo::NamedStateInfo::GetFuncIter` — `Func *()`
- [ ] `RE::BSScript::ObjectTypeInfo::NamedStateInfo::GetFuncIter` — `const Func *() const`
- [ ] `RE::BSScript::ObjectTypeInfo::NamedStateInfo::GetNumFuncs` — `std::uint32_t () const noexcept`
- [ ] `RE::BSScript::ObjectTypeInfo::UserFlagInfo::GetUserFlag` — `BSFixedString () const`

</details>

<details>
<summary><code>RE/B/BSScript_SimpleAllocMemoryPagePolicy.h</code></summary>

## [`RE/B/BSScript_SimpleAllocMemoryPagePolicy.h`](../native/lib/commonlibf4/include/RE/B/BSScript_SimpleAllocMemoryPagePolicy.h)

- [ ] `RE::BSScript::SimpleAllocMemoryPagePolicy::AllocatePage` — `virtual AllocationStatus (std::uint32_t, NewPageStrategy, BSTAutoPointer<MemoryPage> &)`
- [ ] `RE::BSScript::SimpleAllocMemoryPagePolicy::DisposePage` — `virtual void (BSTAutoPointer<MemoryPage> &)`
- [ ] `RE::BSScript::SimpleAllocMemoryPagePolicy::GetLargestAvailablePage` — `virtual AllocationStatus (BSTAutoPointer<MemoryPage> &)`
- [ ] `RE::BSScript::SimpleAllocMemoryPagePolicy::MaximumPageSize` — `virtual std::uint32_t () const`
- [ ] `RE::BSScript::SimpleAllocMemoryPagePolicy::MaximumStackDepth` — `virtual std::uint32_t () const`

</details>

<details>
<summary><code>RE/B/BSScript_StackFrame.h</code></summary>

## [`RE/B/BSScript_StackFrame.h`](../native/lib/commonlibf4/include/RE/B/BSScript_StackFrame.h)

- [ ] `RE::BSScript::StackFrame::GetPageForFrame` — `std::uint32_t () const`
- [ ] `RE::BSScript::StackFrame::GetStackFrameVariable` — `Variable &(std::uint32_t, std::uint32_t) const`

</details>

<details>
<summary><code>RE/B/BSScript_StructTypeInfo.h</code></summary>

## [`RE/B/BSScript_StructTypeInfo.h`](../native/lib/commonlibf4/include/RE/B/BSScript_StructTypeInfo.h)

- [ ] `RE::BSScript::StructTypeInfo::GetName` — `const char *() const`
- [ ] `RE::BSScript::StructTypeInfo::GetRawType` — `virtual TypeInfo::RawType () const`

</details>

<details>
<summary><code>RE/B/BSScript_TypeInfo.h</code></summary>

## [`RE/B/BSScript_TypeInfo.h`](../native/lib/commonlibf4/include/RE/B/BSScript_TypeInfo.h)

- [ ] `RE::BSScript::TypeInfo::GetComplexType` — `IComplexType *() const`
- [ ] `RE::BSScript::TypeInfo::GetObjectTypeInfo` — `ObjectTypeInfo *() const`
- [ ] `RE::BSScript::TypeInfo::GetRawType` — `RawType () const`
- [ ] `RE::BSScript::TypeInfo::GetStructTypeInfo` — `StructTypeInfo *() const`
- [ ] `RE::BSScript::TypeInfo::IsArray` — `bool () const noexcept`
- [ ] `RE::BSScript::TypeInfo::IsComplex` — `bool () const noexcept`
- [ ] `RE::BSScript::TypeInfo::IsComplexTypeArray` — `bool () const noexcept`
- [ ] `RE::BSScript::TypeInfo::IsObject` — `bool () const`
- [ ] `RE::BSScript::TypeInfo::IsObjectArray` — `bool () const noexcept`
- [ ] `RE::BSScript::TypeInfo::IsStruct` — `bool () const`
- [ ] `RE::BSScript::TypeInfo::IsStructArray` — `bool () const noexcept`
- [ ] `RE::BSScript::TypeInfo::SetArray` — `void (bool) noexcept`
- [ ] `RE::BSScript::TypeInfo::operator=` — `TypeInfo &(IComplexType *) noexcept`
- [ ] `RE::BSScript::TypeInfo::operator=` — `TypeInfo &(RawType) noexcept`
- [ ] `RE::BSScript::TypeInfo::operator=` — `TypeInfo &(TypeInfo &&) noexcept`
- [ ] `RE::BSScript::TypeInfo::operator=` — `TypeInfo &(const TypeInfo &) noexcept`

</details>

<details>
<summary><code>RE/B/BSScript_Variable.h</code></summary>

## [`RE/B/BSScript_Variable.h`](../native/lib/commonlibf4/include/RE/B/BSScript_Variable.h)

- [ ] `RE::BSScript::get` — `template: BSFixedString (const Variable &)`
- [ ] `RE::BSScript::get` — `template: BSTSmartPointer<Array> (const Variable &)`
- [ ] `RE::BSScript::get` — `template: BSTSmartPointer<Object> (const Variable &)`
- [ ] `RE::BSScript::get` — `template: BSTSmartPointer<Struct> (const Variable &)`
- [ ] `RE::BSScript::get` — `template: Variable *(const Variable &)`
- [ ] `RE::BSScript::get` — `template: bool (const Variable &)`
- [ ] `RE::BSScript::get` — `template: float (const Variable &)`
- [ ] `RE::BSScript::get` — `template: std::int32_t (const Variable &)`
- [ ] `RE::BSScript::get` — `template: std::uint32_t (const Variable &)`
- [ ] `RE::BSScript::Variable::GetType` — `TypeInfo () const`
- [ ] `RE::BSScript::Variable::is` — `template: bool () const`
- [ ] `RE::BSScript::Variable::operator=` — `Variable &(BSFixedString)`
- [ ] `RE::BSScript::Variable::operator=` — `Variable &(BSTSmartPointer<Array>)`
- [ ] `RE::BSScript::Variable::operator=` — `Variable &(BSTSmartPointer<Object>)`
- [ ] `RE::BSScript::Variable::operator=` — `Variable &(BSTSmartPointer<Struct>)`
- [ ] `RE::BSScript::Variable::operator=` — `Variable &(Variable &&) noexcept`
- [ ] `RE::BSScript::Variable::operator=` — `Variable &(Variable *)`
- [ ] `RE::BSScript::Variable::operator=` — `Variable &(bool)`
- [ ] `RE::BSScript::Variable::operator=` — `Variable &(const Variable &)`
- [ ] `RE::BSScript::Variable::operator=` — `Variable &(float)`
- [ ] `RE::BSScript::Variable::operator=` — `Variable &(std::int32_t)`
- [ ] `RE::BSScript::Variable::operator=` — `Variable &(std::nullptr_t)`
- [ ] `RE::BSScript::Variable::operator=` — `Variable &(std::uint32_t)`
- [ ] `RE::BSScript::Variable::reset` — `void ()`
- [ ] `RE::BSScript::detail::variable_raw_accessor::get_raw` — `template: auto &&(T &&)`

</details>

<details>
<summary><code>RE/B/BSShader.h</code></summary>

## [`RE/B/BSShader.h`](../native/lib/commonlibf4/include/RE/B/BSShader.h)

- [ ] `GetBonesVertexConstant` — `virtual std::uint32_t () const`
- [ ] `GetTechniqueName` — `virtual void (std::uint32_t, char *, std::uint32_t)`
- [ ] `RecreateRendererData` — `virtual void ()`
- [ ] `ReloadShaders` — `virtual void (bool)`
- [ ] `RestoreGeometry` — `virtual void (BSRenderPass *)`
- [ ] `RestoreMaterial` — `virtual void (const BSShaderMaterial *)`
- [ ] `RestoreTechnique` — `virtual void (std::uint32_t)`
- [ ] `SetupGeometry` — `virtual void (BSRenderPass *)`
- [ ] `SetupMaterial` — `virtual void (const BSShaderMaterial *)`
- [ ] `SetupMaterialSecondary` — `virtual void (const BSShaderMaterial *)`
- [ ] `SetupTechnique` — `virtual bool (std::uint32_t)`

</details>

<details>
<summary><code>RE/B/BSShaderAccumulator.h</code></summary>

## [`RE/B/BSShaderAccumulator.h`](../native/lib/commonlibf4/include/RE/B/BSShaderAccumulator.h)

- [ ] `FinishAccumulatingPostResolveDepth` — `virtual void ()`
- [ ] `FinishAccumulatingPreResolveDepth` — `virtual void ()`

</details>

<details>
<summary><code>RE/B/BSShaderMaterial.h</code></summary>

## [`RE/B/BSShaderMaterial.h`](../native/lib/commonlibf4/include/RE/B/BSShaderMaterial.h)

- [ ] `ComputeCRC32` — `virtual std::uint32_t (std::uint32_t, bool)`
- [ ] `CopyMembers` — `virtual void (const BSShaderMaterial *)`
- [ ] `Create` — `virtual BSShaderMaterial *()`
- [ ] `DoIsCopy` — `virtual bool (const BSShaderMaterial *)`
- [ ] `GetDefault` — `virtual BSShaderMaterial *()`
- [ ] `GetFeature` — `virtual Feature ()`
- [ ] `GetType` — `virtual Type ()`
- [ ] `ReceiveValuesFromRootMaterial` — `virtual void (BSShaderProperty *)`

</details>

<details>
<summary><code>RE/B/BSShaderProperty.h</code></summary>

## [`RE/B/BSShaderProperty.h`](../native/lib/commonlibf4/include/RE/B/BSShaderProperty.h)

- [ ] `AcceptsEffectData` — `virtual bool () const`
- [ ] `CanMerge` — `virtual bool (const BSShaderProperty *)`
- [ ] `ClarifyShader` — `virtual BSShaderProperty *(BSGeometry *, bool, bool)`
- [ ] `ClearUnusedMaterialValues` — `virtual void ()`
- [ ] `CreateVatsMaskRenderPass` — `virtual BSRenderPass *(BSGeometry *)`
- [ ] `DetermineUtilityShaderDecl` — `virtual std::uint32_t () const`
- [ ] `DoClearRenderPasses` — `virtual void ()`
- [ ] `ForEachTexture` — `virtual std::int32_t (ForEachVisitor &)`
- [ ] `GetBaseTexture` — `virtual NiTexture *() const`
- [ ] `GetMaterialType` — `virtual std::uint32_t () const`
- [ ] `GetNumberofPasses` — `virtual std::uint16_t (BSGeometry *)`
- [ ] `GetRenderDepthPass` — `virtual BSRenderPass *(BSGeometry *)`
- [ ] `GetRenderPasses` — `virtual RenderPassArray *(BSGeometry *, std::uint32_t, BSShaderAccumulator *)`
- [ ] `GetRenderPasses_LocalMap` — `virtual RenderPassArray *(BSGeometry *, std::uint32_t, BSShaderAccumulator *)`
- [ ] `GetRenderPasses_ShadowMapOrMask` — `virtual RenderPassArray *(BSGeometry *, std::uint32_t, BSShaderAccumulator *)`
- [ ] `GetRootName` — `virtual const BSFixedString &() const`
- [ ] `GetWaterFogPassList` — `virtual RenderPassArray *(BSGeometry *)`
- [ ] `PrecacheTextures` — `virtual void ()`
- [ ] `QMaterialAlpha` — `virtual float () const`
- [ ] `QShader` — `virtual std::int32_t () const`
- [ ] `SetMaterial` — `void (BSShaderMaterial *, bool)`
- [ ] `SetMaterialAlpha` — `virtual void (float)`

</details>

<details>
<summary><code>RE/B/BSShaderResourceManager.h</code></summary>

## [`RE/B/BSShaderResourceManager.h`](../native/lib/commonlibf4/include/RE/B/BSShaderResourceManager.h)

- [ ] `ApplyMaterials` — `virtual void (NiAVObject *)`
- [ ] `ConvertBSTriShapeToBSDynamicTriShape` — `virtual void (NiNode *, NiDefaultAVObjectPalette *)`
- [ ] `CreateDefaultEffectShaderProperty` — `virtual NiShadeProperty *(bool, bool)`
- [ ] `CreateDynamicLineShape` — `virtual BSDynamicLines *(std::uint32_t, std::uint32_t, std::uint16_t *, std::uint32_t, NiPoint3 *, NiPoint2 *, NiColorA *, NiPoint3 *, NiPoint3 *, NiPoint3 *, NiColorA *, NiColorA *, std::uint8_t *, NiColorA *, NiColorA *, float *)`
- [ ] `CreateDynamicLineShape` — `virtual BSDynamicLines *(std::uint32_t, std::uint32_t, std::uint32_t, NiPoint3 *, NiPoint2 *, NiColorA *, std::uint16_t *)`
- [ ] `CreateDynamicLineShape` — `virtual void *(NiStream *, std::uint64_t, std::uint32_t, std::uint32_t)`
- [ ] `CreateDynamicTriShape` — `virtual BSDynamicTriShape *(std::uint32_t, std::uint32_t, std::uint16_t *, std::uint32_t, NiPoint3 *, NiPoint2 *, NiColorA *, NiPoint3 *, NiPoint3 *, NiPoint3 *, NiColorA *, NiColorA *, std::uint8_t *, NiColorA *, NiColorA *, float *)`
- [ ] `CreateDynamicTriShape` — `virtual BSDynamicTriShape *(std::uint32_t, std::uint32_t, std::uint32_t, NiPoint3 *, NiPoint2 *, NiColorA *, std::uint16_t *)`
- [ ] `CreateLineShape` — `virtual BSLines *(std::uint32_t, std::uint16_t *, std::uint32_t, NiPoint3 *, NiPoint2 *, NiColorA *, NiPoint3 *, NiPoint3 *, NiPoint3 *, NiColorA *, NiColorA *, std::uint8_t *, NiColorA *, NiColorA *, float *)`
- [ ] `CreateMeshLODTriShape` — `virtual BSMeshLODTriShape *(BSTriShape *, std::uint32_t *, std::uint32_t)`
- [ ] `CreateMeshLODTriShape` — `virtual BSMeshLODTriShape *(std::uint32_t *, std::uint32_t, std::uint64_t, std::uint32_t, std::uint32_t, void *)`
- [ ] `CreateParticleShape` — `virtual void *()`
- [ ] `CreateStreamingTexture` — `virtual void (NiTexture *, const void *, void *)`
- [ ] `CreateStreamingTextureArraySlice` — `virtual bool (NiTexture *, const void *, void *, std::uint32_t)`
- [ ] `CreateSubIndexTriShape` — `virtual BSSubIndexTriShape *(std::uint32_t, std::uint32_t, std::uint16_t *, std::uint32_t, NiPoint3 *, NiPoint2 *, NiColorA *, NiPoint3 *, NiPoint3 *, NiPoint3 *, NiColorA *, NiColorA *, std::uint8_t *, NiColorA *, NiColorA *, float *)`
- [ ] `CreateTangentSpace` — `virtual void (std::uint32_t, std::uint16_t *, std::uint32_t, NiPoint3 *, NiPoint2 *, NiPoint3 *, NiPoint3 *, NiPoint3 *)`
- [ ] `CreateTriShape` — `virtual BSTriShape *(std::uint32_t, std::uint16_t *, std::uint32_t, NiPoint3 *, NiPoint2 *, NiColorA *, NiPoint3 *, NiPoint3 *, NiPoint3 *, NiColorA *, NiColorA *, std::uint8_t *, NiColorA *, NiColorA *, float *, bool)`
- [ ] `CreateTriShape` — `virtual BSTriShape *(std::uint32_t, std::uint32_t, NiPoint3 *, NiPoint2 *, NiColorA *, std::uint16_t *)`
- [ ] `CreateTriShape` — `virtual void *(NiStream *, std::uint64_t, std::uint32_t, std::uint32_t, char **)`
- [ ] `CreateTriShapeRendererData` — `virtual void *(void *, std::uint64_t, std::uint16_t *, std::uint32_t)`
- [ ] `CreateVertexBuffer` — `virtual void *(std::uint32_t *, void *, std::uint32_t, std::uint64_t)`
- [ ] `DecRefDynamicLines` — `virtual void (void *)`
- [ ] `DecRefDynamicTriShape` — `virtual void (void *)`
- [ ] `DecRefLines` — `virtual void (void *)`
- [ ] `DecRefParticleShape` — `virtual void (void *)`
- [ ] `DecRefTexture` — `virtual void (BSGraphics::Texture *)`
- [ ] `DecRefTriShape` — `virtual void (void *)`
- [ ] `DecRefVertexBuffer` — `virtual void (void *)`
- [ ] `FindIntersectionsTriShapeFastPath` — `virtual bool (const NiPoint3 *, const NiPoint3 *, NiPick *, BSTriShape *)`
- [ ] `FinishStreamingTexture` — `virtual void (NiTexture *)`
- [ ] `FinishStreamingTextureUpgade` — `virtual void (NiTexture *)`
- [ ] `GetCameraVectors` — `virtual void (NiPoint3 *, NiPoint3 *, NiPoint3 *)`
- [ ] `GetFadeNodeSettings` — `virtual void (FadeNodeSettings *)`
- [ ] `GetShaderFrameCount` — `virtual float ()`
- [ ] `GetShaderTimerDelta` — `virtual float ()`
- [ ] `GetSingleton` — `static BSShaderResourceManager *()`
- [ ] `GetTextureFormat` — `virtual std::uint32_t (NiTexture *)`
- [ ] `GetTextureWidthHeight` — `virtual void (NiTexture *, std::uint32_t *, std::uint32_t *)`
- [ ] `IncRefDynamicLines` — `virtual void (void *)`
- [ ] `IncRefDynamicTriShape` — `virtual void (void *)`
- [ ] `IncRefLines` — `virtual void (void *)`
- [ ] `IncRefParticleShape` — `virtual void (void *)`
- [ ] `IncRefTexture` — `virtual void (BSGraphics::Texture *)`
- [ ] `IncRefTriShape` — `virtual void (void *)`
- [ ] `LoadTexture` — `virtual void (NiTexture *)`
- [ ] `LoadUpgradeTextureData` — `virtual void (NiTexture *)`
- [ ] `ReadStreamingTextureData` — `virtual bool (NiTexture *, void *)`
- [ ] `ReadStreamingTextureDataToArraySlice` — `virtual bool (NiTexture *, void *, std::uint32_t)`
- [ ] `SetTriShapeStreamDynamicFlags` — `virtual void (std::uint32_t)`
- [ ] `UpdateIndexBufferForInstancing` — `virtual std::uint32_t (BSMultiStreamInstanceTriShape *, std::uint32_t)`
- [ ] `UpdateStreamingTextureToDesiredMipLevel` — `virtual bool (NiTexture *, std::uint32_t *, void *, void *)`
- [ ] `UpdateTextureToDesiredMipLevel` — `virtual bool (NiTexture *, std::uint32_t *)`

</details>

<details>
<summary><code>RE/B/BSShaderTechniqueIDMap.h</code></summary>

## [`RE/B/BSShaderTechniqueIDMap.h`](../native/lib/commonlibf4/include/RE/B/BSShaderTechniqueIDMap.h)

- [ ] `RE::BSShaderTechniqueIDMap::ComparePolicy<T>::operator()` — `bool (const T, const T) const noexcept`
- [ ] `RE::BSShaderTechniqueIDMap::HashPolicy<T>::operator()` — `std::uint32_t (const T) const noexcept`

</details>

<details>
<summary><code>RE/B/BSShaderTextureSet.h</code></summary>

## [`RE/B/BSShaderTextureSet.h`](../native/lib/commonlibf4/include/RE/B/BSShaderTextureSet.h)

- [ ] `CreateObject` — `static BSShaderTextureSet *()`

</details>

<details>
<summary><code>RE/B/BSShaderUtil.h</code></summary>

## [`RE/B/BSShaderUtil.h`](../native/lib/commonlibf4/include/RE/B/BSShaderUtil.h)

- [ ] `SetMaterialAlpha` — `void (NiAvObject *, float, bool)`

</details>

<details>
<summary><code>RE/B/BSSimpleList.h</code></summary>

## [`RE/B/BSSimpleList.h`](../native/lib/commonlibf4/include/RE/B/BSSimpleList.h)

- [ ] `RE::swap` — `template: void (BSSimpleList<T> &, BSSimpleList<T> &)`
- [ ] `RE::BSSimpleList<T>::BSSimpleList<T>` — `template: void (InputIt, InputIt)`
- [ ] `RE::BSSimpleList<T>::assign` — `template: void (InputIt, InputIt)`
- [ ] `RE::BSSimpleList<T>::assign` — `void (size_type, const_reference)`
- [ ] `RE::BSSimpleList<T>::assign` — `void (std::initializer_list<T>)`
- [ ] `RE::BSSimpleList<T>::before_begin` — `const_iterator () const noexcept`
- [ ] `RE::BSSimpleList<T>::before_begin` — `iterator () noexcept`
- [ ] `RE::BSSimpleList<T>::begin` — `const_iterator () const noexcept`
- [ ] `RE::BSSimpleList<T>::begin` — `iterator () noexcept`
- [ ] `RE::BSSimpleList<T>::cbefore_begin` — `const_iterator () const noexcept`
- [ ] `RE::BSSimpleList<T>::cbegin` — `const_iterator () const noexcept`
- [ ] `RE::BSSimpleList<T>::cend` — `const_iterator () const noexcept`
- [ ] `RE::BSSimpleList<T>::clear` — `void () noexcept`
- [ ] `RE::BSSimpleList<T>::emplace_after` — `template: iterator (const_iterator, Args &&...)`
- [ ] `RE::BSSimpleList<T>::emplace_front` — `template: reference (Args &&...)`
- [ ] `RE::BSSimpleList<T>::empty` — `bool () const noexcept`
- [ ] `RE::BSSimpleList<T>::end` — `const_iterator () const noexcept`
- [ ] `RE::BSSimpleList<T>::end` — `iterator () noexcept`
- [ ] `RE::BSSimpleList<T>::erase_after` — `iterator (const_iterator)`
- [ ] `RE::BSSimpleList<T>::erase_after` — `iterator (const_iterator, const_iterator)`
- [ ] `RE::BSSimpleList<T>::front` — `const_reference () const noexcept`
- [ ] `RE::BSSimpleList<T>::front` — `reference () noexcept`
- [ ] `RE::BSSimpleList<T>::insert_after` — `iterator (const_iterator, const_reference)`
- [ ] `RE::BSSimpleList<T>::insert_after` — `iterator (const_iterator, size_type, const_reference)`
- [ ] `RE::BSSimpleList<T>::insert_after` — `iterator (const_iterator, std::initializer_list<T>)`
- [ ] `RE::BSSimpleList<T>::insert_after` — `iterator (const_iterator, value_type &&)`
- [ ] `RE::BSSimpleList<T>::insert_after` — `template: iterator (const_iterator, InputIt, InputIt)`
- [ ] `RE::BSSimpleList<T>::operator=` — `BSSimpleList<T> &(BSSimpleList<T> &&) noexcept`
- [ ] `RE::BSSimpleList<T>::operator=` — `BSSimpleList<T> &(const BSSimpleList<T> &)`
- [ ] `RE::BSSimpleList<T>::operator=` — `BSSimpleList<T> &(std::initializer_list<value_type>)`
- [ ] `RE::BSSimpleList<T>::pop_front` — `void ()`
- [ ] `RE::BSSimpleList<T>::push_front` — `void (const_reference)`
- [ ] `RE::BSSimpleList<T>::push_front` — `void (value_type &&)`
- [ ] `RE::BSSimpleList<T>::resize` — `void (size_type)`
- [ ] `RE::BSSimpleList<T>::resize` — `void (size_type, const value_type &)`
- [ ] `RE::BSSimpleList<T>::swap` — `void (BSSimpleList<T> &)`

</details>

<details>
<summary><code>RE/B/BSSoundHandle.h</code></summary>

## [`RE/B/BSSoundHandle.h`](../native/lib/commonlibf4/include/RE/B/BSSoundHandle.h)

- [ ] `ClearFollowedObject` — `void ()`
- [ ] `FadeInPlay` — `bool (std::uint16_t)`
- [ ] `FadeOutAndRelease` — `bool (std::uint16_t)`
- [ ] `FadeTo` — `bool (const std::uint16_t, const std::uint16_t)`
- [ ] `GetDuration` — `std::uint64_t ()`
- [ ] `IsEnvelopeLoop` — `bool ()`
- [ ] `IsPaused` — `bool ()`
- [ ] `IsPlaying` — `bool () const`
- [ ] `IsValid` — `bool ()`
- [ ] `Pause` — `bool ()`
- [ ] `Play` — `bool ()`
- [ ] `PlayAfter` — `bool (const std::uint64_t)`
- [ ] `SetFrequency` — `bool (const float)`
- [ ] `SetFrequencyVariance` — `bool (const std::uint8_t)`
- [ ] `SetObjectToFollow` — `void (const NiAVObject *)`
- [ ] `SetOutputModel` — `bool (const BSISoundOutputModel *)`
- [ ] `SetPosition` — `bool (const NiPoint3 &)`
- [ ] `SetStaticAttenuation` — `bool (const std::uint16_t)`
- [ ] `Stop` — `bool ()`

</details>

<details>
<summary><code>RE/B/BSSpinLock.h</code></summary>

## [`RE/B/BSSpinLock.h`](../native/lib/commonlibf4/include/RE/B/BSSpinLock.h)

- [ ] `RE::<deduction guide for BSAutoLock>` — `template: auto (Mutex &) -> BSAutoLock<Mutex>`
- [ ] `RE::<deduction guide for BSAutoLock>` — `template: auto (Mutex *) -> BSAutoLock<Mutex>`
- [ ] `RE::BSAutoLockDefaultPolicy<Mutex>::lock` — `static void (Mutex &)`
- [ ] `RE::BSAutoLockDefaultPolicy<Mutex>::unlock` — `static void (Mutex &)`
- [ ] `RE::BSAutoLockReadLockPolicy<Mutex>::lock` — `static void (Mutex &)`
- [ ] `RE::BSAutoLockReadLockPolicy<Mutex>::unlock` — `static void (Mutex &)`
- [ ] `RE::BSAutoLockWriteLockPolicy<Mutex>::lock` — `static void (Mutex &)`
- [ ] `RE::BSAutoLockWriteLockPolicy<Mutex>::unlock` — `static void (Mutex &)`
- [ ] `RE::BSReadWriteLock::lock_read` — `void ()`
- [ ] `RE::BSReadWriteLock::lock_write` — `void ()`
- [ ] `RE::BSReadWriteLock::try_lock_read` — `bool ()`
- [ ] `RE::BSReadWriteLock::try_lock_write` — `bool ()`
- [ ] `RE::BSReadWriteLock::unlock_read` — `void ()`
- [ ] `RE::BSReadWriteLock::unlock_write` — `void ()`
- [ ] `lock` — `void (const char *)`
- [ ] `try_lock` — `bool ()`
- [ ] `unlock` — `void ()`

</details>

<details>
<summary><code>RE/B/BSStorage.h</code></summary>

## [`RE/B/BSStorage.h`](../native/lib/commonlibf4/include/RE/B/BSStorage.h)

- [ ] `GetPosition` — `virtual std::size_t () const`
- [ ] `GetSize` — `virtual std::size_t () const`
- [ ] `Read` — `virtual BSStorageDefs::ErrorCode (std::size_t, std::byte *) const`
- [ ] `Seek` — `virtual BSStorageDefs::ErrorCode (std::size_t, BSStorageDefs::SeekMode) const`
- [ ] `Write` — `virtual BSStorageDefs::ErrorCode (std::size_t, const std::byte *)`

</details>

<details>
<summary><code>RE/B/BSStreamParserData.h</code></summary>

## [`RE/B/BSStreamParserData.h`](../native/lib/commonlibf4/include/RE/B/BSStreamParserData.h)

- [ ] `Begin` — `virtual bool ()`
- [ ] `End` — `virtual void ()`
- [ ] `GetStream` — `virtual NiBinaryStream *()`

</details>

<details>
<summary><code>RE/B/BSStringPool.h</code></summary>

## [`RE/B/BSStringPool.h`](../native/lib/commonlibf4/include/RE/B/BSStringPool.h)

- [ ] `RE::GetEntry` — `template: void (BSStringPool::Entry *&, const T *, bool)`
- [ ] `RE::GetEntry` — `void (BSStringPool::Entry *&, const char *, bool)`
- [ ] `RE::GetEntry` — `void (BSStringPool::Entry *&, const wchar_t *, bool)`
- [ ] `RE::BSStringPool::Entry::acquire` — `void ()`
- [ ] `RE::BSStringPool::Entry::crc` — `std::uint16_t () const noexcept`
- [ ] `RE::BSStringPool::Entry::data` — `const char *() const noexcept`
- [ ] `RE::BSStringPool::Entry::data` — `const wchar_t *() const noexcept`
- [ ] `RE::BSStringPool::Entry::data` — `template: const T *() const noexcept`
- [ ] `RE::BSStringPool::Entry::leaf` — `const Entry *() const noexcept`
- [ ] `RE::BSStringPool::Entry::length` — `std::uint32_t () const noexcept`
- [ ] `RE::BSStringPool::Entry::release` — `static void (Entry *&)`
- [ ] `RE::BSStringPool::Entry::shallow` — `bool () const noexcept`
- [ ] `RE::BSStringPool::Entry::size` — `std::uint32_t () const noexcept`
- [ ] `RE::BSStringPool::Entry::u16` — `const wchar_t *() const noexcept`
- [ ] `RE::BSStringPool::Entry::u8` — `const char *() const noexcept`
- [ ] `RE::BSStringPool::Entry::wide` — `bool () const noexcept`

</details>

<details>
<summary><code>RE/B/BSStringT.h</code></summary>

## [`RE/B/BSStringT.h`](../native/lib/commonlibf4/include/RE/B/BSStringT.h)

- [ ] `RE::BSStringT<CharT, N, Allocator>::Set` — `bool (const char *, std::uint64_t)`
- [ ] `RE::BSStringT<CharT, N, Allocator>::c_str` — `const_pointer () const noexcept`
- [ ] `RE::BSStringT<CharT, N, Allocator>::capacity` — `size_type () const noexcept`
- [ ] `RE::BSStringT<CharT, N, Allocator>::data` — `const_pointer () const noexcept`
- [ ] `RE::BSStringT<CharT, N, Allocator>::data` — `pointer () noexcept`
- [ ] `RE::BSStringT<CharT, N, Allocator>::empty` — `bool () const noexcept`
- [ ] `RE::BSStringT<CharT, N, Allocator>::length` — `size_type () const noexcept`
- [ ] `RE::BSStringT<CharT, N, Allocator>::operator basic_string_view<type-parameter-0-0, char_traits<type-parameter-0-0>>` — `std::basic_string_view<value_type, traits_type> () const noexcept`
- [ ] `RE::BSStringT<CharT, N, Allocator>::operator=` — `BSStringT<CharT, N, Allocator> &(BSStringT<CharT, N, Allocator> &&) noexcept`
- [ ] `RE::BSStringT<CharT, N, Allocator>::operator=` — `BSStringT<CharT, N, Allocator> &(const BSStringT<CharT, N, Allocator> &)`
- [ ] `RE::BSStringT<CharT, N, Allocator>::size` — `size_type () const noexcept`
- [ ] `RE::DynamicMemoryManagementPol<CharT, std::uint16_t>::allocate` — `value_type *(size_type)`
- [ ] `RE::DynamicMemoryManagementPol<CharT, std::uint16_t>::deallocate` — `void (value_type *, size_type)`
- [ ] `RE::FixedLengthMemoryManagementPol<CharT, N>::allocate` — `value_type *(size_type)`
- [ ] `RE::FixedLengthMemoryManagementPol<CharT, N>::deallocate` — `void (value_type *, size_type)`

</details>

<details>
<summary><code>RE/B/BSSystemFileStreamer.h</code></summary>

## [`RE/B/BSSystemFileStreamer.h`](../native/lib/commonlibf4/include/RE/B/BSSystemFileStreamer.h)

- [ ] `UncacheAll` — `void (bool)`

</details>

<details>
<summary><code>RE/B/BSTArray.h</code></summary>

## [`RE/B/BSTArray.h`](../native/lib/commonlibf4/include/RE/B/BSTArray.h)

- [ ] `RE::BSScrapArrayAllocator::allocate` — `void *(uint32_t)`
- [ ] `RE::BSScrapArrayAllocator::capacity` — `size_type () const noexcept`
- [ ] `RE::BSScrapArrayAllocator::data` — `const void *() const noexcept`
- [ ] `RE::BSScrapArrayAllocator::data` — `void *() noexcept`
- [ ] `RE::BSScrapArrayAllocator::deallocate` — `void (void *)`
- [ ] `RE::BSScrapArrayAllocator::operator=` — `BSScrapArrayAllocator &(BSScrapArrayAllocator &&)`
- [ ] `RE::BSScrapArrayAllocator::operator=` — `BSScrapArrayAllocator &(const BSScrapArrayAllocator &)`
- [ ] `RE::BSScrapArrayAllocator::set_capacity` — `void (size_type, size_type) noexcept`
- [ ] `RE::BSScrapArrayAllocator::set_data` — `void (void *) noexcept`
- [ ] `RE::BSStaticArray<T>::back` — `const_reference () const noexcept`
- [ ] `RE::BSStaticArray<T>::back` — `reference () noexcept`
- [ ] `RE::BSStaticArray<T>::begin` — `const_iterator () const noexcept`
- [ ] `RE::BSStaticArray<T>::begin` — `iterator () noexcept`
- [ ] `RE::BSStaticArray<T>::cbegin` — `const_iterator () const noexcept`
- [ ] `RE::BSStaticArray<T>::cend` — `const_iterator () const noexcept`
- [ ] `RE::BSStaticArray<T>::data` — `const_pointer () const noexcept`
- [ ] `RE::BSStaticArray<T>::data` — `pointer () noexcept`
- [ ] `RE::BSStaticArray<T>::empty` — `bool () const noexcept`
- [ ] `RE::BSStaticArray<T>::end` — `const_iterator () const noexcept`
- [ ] `RE::BSStaticArray<T>::end` — `iterator () noexcept`
- [ ] `RE::BSStaticArray<T>::front` — `const_reference () const noexcept`
- [ ] `RE::BSStaticArray<T>::front` — `reference () noexcept`
- [ ] `RE::BSStaticArray<T>::operator[]` — `const_reference (size_type) const noexcept`
- [ ] `RE::BSStaticArray<T>::operator[]` — `reference (size_type) noexcept`
- [ ] `RE::BSStaticArray<T>::size` — `size_type () const noexcept`
- [ ] `RE::BSTAlignedHeapArrayAllocator<N>::Allocator::allocate` — `void *(uint32_t)`
- [ ] `RE::BSTAlignedHeapArrayAllocator<N>::Allocator::capacity` — `size_type () const noexcept`
- [ ] `RE::BSTAlignedHeapArrayAllocator<N>::Allocator::data` — `const void *() const noexcept`
- [ ] `RE::BSTAlignedHeapArrayAllocator<N>::Allocator::data` — `void *() noexcept`
- [ ] `RE::BSTAlignedHeapArrayAllocator<N>::Allocator::deallocate` — `void (void *)`
- [ ] `RE::BSTAlignedHeapArrayAllocator<N>::Allocator::operator=` — `Allocator &(Allocator &&) noexcept`
- [ ] `RE::BSTAlignedHeapArrayAllocator<N>::Allocator::operator=` — `Allocator &(const Allocator &)`
- [ ] `RE::BSTAlignedHeapArrayAllocator<N>::Allocator::set_capacity` — `void (size_type, size_type) noexcept`
- [ ] `RE::BSTAlignedHeapArrayAllocator<N>::Allocator::set_data` — `void (void *) noexcept`
- [ ] `RE::BSTArray<T, Allocator>::BSTArray<T, Allocator>` — `template: void (InputIt, InputIt)`
- [ ] `RE::BSTArray<T, Allocator>::assign` — `template: void (ForwardIt, ForwardIt)`
- [ ] `RE::BSTArray<T, Allocator>::assign` — `void (std::initializer_list<value_type>)`
- [ ] `RE::BSTArray<T, Allocator>::at` — `reference (size_type)`
- [ ] `RE::BSTArray<T, Allocator>::at` — `reference (size_type) const`
- [ ] `RE::BSTArray<T, Allocator>::back` — `const_reference () const noexcept`
- [ ] `RE::BSTArray<T, Allocator>::back` — `reference () noexcept`
- [ ] `RE::BSTArray<T, Allocator>::begin` — `const_iterator () const noexcept`
- [ ] `RE::BSTArray<T, Allocator>::begin` — `iterator () noexcept`
- [ ] `RE::BSTArray<T, Allocator>::capacity` — `size_type () const noexcept`
- [ ] `RE::BSTArray<T, Allocator>::cbegin` — `const_iterator () const noexcept`
- [ ] `RE::BSTArray<T, Allocator>::cend` — `const_iterator () const noexcept`
- [ ] `RE::BSTArray<T, Allocator>::clear` — `void ()`
- [ ] `RE::BSTArray<T, Allocator>::crbegin` — `const_reverse_iterator () const noexcept`
- [ ] `RE::BSTArray<T, Allocator>::crend` — `const_reverse_iterator () const noexcept`
- [ ] `RE::BSTArray<T, Allocator>::data` — `const_pointer () const noexcept`
- [ ] `RE::BSTArray<T, Allocator>::data` — `pointer () noexcept`
- [ ] `RE::BSTArray<T, Allocator>::emplace` — `template: iterator (const_iterator, Args &&...)`
- [ ] `RE::BSTArray<T, Allocator>::emplace_back` — `template: reference (Args &&...)`
- [ ] `RE::BSTArray<T, Allocator>::empty` — `bool () const noexcept`
- [ ] `RE::BSTArray<T, Allocator>::end` — `const_iterator () const noexcept`
- [ ] `RE::BSTArray<T, Allocator>::end` — `iterator () noexcept`
- [ ] `RE::BSTArray<T, Allocator>::erase` — `iterator (const_iterator)`
- [ ] `RE::BSTArray<T, Allocator>::erase` — `iterator (const_iterator, const_iterator)`
- [ ] `RE::BSTArray<T, Allocator>::front` — `const_reference () const noexcept`
- [ ] `RE::BSTArray<T, Allocator>::front` — `reference () noexcept`
- [ ] `RE::BSTArray<T, Allocator>::insert` — `iterator (const_iterator, const value_type &)`
- [ ] `RE::BSTArray<T, Allocator>::insert` — `iterator (const_iterator, std::initializer_list<value_type>)`
- [ ] `RE::BSTArray<T, Allocator>::insert` — `iterator (const_iterator, value_type &&)`
- [ ] `RE::BSTArray<T, Allocator>::insert` — `template: iterator (const_iterator, ForwardIt, ForwardIt)`
- [ ] `RE::BSTArray<T, Allocator>::max_size` — `size_type () const noexcept`
- [ ] `RE::BSTArray<T, Allocator>::operator=` — `BSTArray<T, Allocator> &(BSTArray<T, Allocator> &&)`
- [ ] `RE::BSTArray<T, Allocator>::operator=` — `BSTArray<T, Allocator> &(const BSTArray<T, Allocator> &)`
- [ ] `RE::BSTArray<T, Allocator>::operator=` — `auto (std::initializer_list<value_type>)`
- [ ] `RE::BSTArray<T, Allocator>::operator[]` — `const_reference (size_type) const noexcept`
- [ ] `RE::BSTArray<T, Allocator>::operator[]` — `reference (size_type) noexcept`
- [ ] `RE::BSTArray<T, Allocator>::pop_back` — `void ()`
- [ ] `RE::BSTArray<T, Allocator>::push_back` — `void (const value_type &)`
- [ ] `RE::BSTArray<T, Allocator>::push_back` — `void (value_type &&)`
- [ ] `RE::BSTArray<T, Allocator>::rbegin` — `const_reverse_iterator () const noexcept`
- [ ] `RE::BSTArray<T, Allocator>::rbegin` — `reverse_iterator () noexcept`
- [ ] `RE::BSTArray<T, Allocator>::rend` — `const_reverse_iterator () const noexcept`
- [ ] `RE::BSTArray<T, Allocator>::rend` — `reverse_iterator () noexcept`
- [ ] `RE::BSTArray<T, Allocator>::reserve` — `void (size_type)`
- [ ] `RE::BSTArray<T, Allocator>::resize` — `void (size_type)`
- [ ] `RE::BSTArray<T, Allocator>::resize` — `void (size_type, const value_type &)`
- [ ] `RE::BSTArray<T, Allocator>::shrink_to_fit` — `void ()`
- [ ] `RE::BSTArray<T, Allocator>::size` — `size_type () const noexcept`
- [ ] `RE::BSTArray<T, Allocator>::swap` — `void (BSTArray<T, Allocator> &)`
- [ ] `RE::BSTArrayHeapAllocator::allocate` — `void *(uint32_t)`
- [ ] `RE::BSTArrayHeapAllocator::capacity` — `size_type () const noexcept`
- [ ] `RE::BSTArrayHeapAllocator::data` — `const void *() const noexcept`
- [ ] `RE::BSTArrayHeapAllocator::data` — `void *() noexcept`
- [ ] `RE::BSTArrayHeapAllocator::deallocate` — `void (void *)`
- [ ] `RE::BSTArrayHeapAllocator::operator=` — `BSTArrayHeapAllocator &(BSTArrayHeapAllocator &&) noexcept`
- [ ] `RE::BSTArrayHeapAllocator::operator=` — `BSTArrayHeapAllocator &(const BSTArrayHeapAllocator &)`
- [ ] `RE::BSTArrayHeapAllocator::set_capacity` — `void (size_type, size_type) noexcept`
- [ ] `RE::BSTArrayHeapAllocator::set_data` — `void (void *) noexcept`
- [ ] `RE::BSTSmallArrayHeapAllocator<N>::allocate` — `void *(uint32_t)`
- [ ] `RE::BSTSmallArrayHeapAllocator<N>::capacity` — `size_type () const noexcept`
- [ ] `RE::BSTSmallArrayHeapAllocator<N>::data` — `const void *() const noexcept`
- [ ] `RE::BSTSmallArrayHeapAllocator<N>::data` — `void *() noexcept`
- [ ] `RE::BSTSmallArrayHeapAllocator<N>::deallocate` — `void (void *)`
- [ ] `RE::BSTSmallArrayHeapAllocator<N>::operator=` — `BSTSmallArrayHeapAllocator<N> &(BSTSmallArrayHeapAllocator<N> &&)`
- [ ] `RE::BSTSmallArrayHeapAllocator<N>::operator=` — `BSTSmallArrayHeapAllocator<N> &(const BSTSmallArrayHeapAllocator<N> &)`
- [ ] `RE::BSTSmallArrayHeapAllocator<N>::set_capacity` — `void (size_type, size_type) noexcept`
- [ ] `RE::BSTSmallArrayHeapAllocator<N>::set_data` — `void (void *) noexcept`
- [ ] `RE::BSTSmallSharedArray<T>::begin` — `const_iterator () const noexcept`
- [ ] `RE::BSTSmallSharedArray<T>::begin` — `iterator () noexcept`
- [ ] `RE::BSTSmallSharedArray<T>::cbegin` — `const_iterator () const noexcept`
- [ ] `RE::BSTSmallSharedArray<T>::cend` — `const_iterator () const noexcept`
- [ ] `RE::BSTSmallSharedArray<T>::data` — `const_pointer () const noexcept`
- [ ] `RE::BSTSmallSharedArray<T>::data` — `pointer () noexcept`
- [ ] `RE::BSTSmallSharedArray<T>::empty` — `bool () const noexcept`
- [ ] `RE::BSTSmallSharedArray<T>::end` — `const_iterator () const noexcept`
- [ ] `RE::BSTSmallSharedArray<T>::end` — `iterator () noexcept`
- [ ] `RE::BSTSmallSharedArray<T>::operator[]` — `const_reference (size_type) const noexcept`
- [ ] `RE::BSTSmallSharedArray<T>::operator[]` — `reference (size_type) noexcept`
- [ ] `RE::BSTSmallSharedArray<T>::size` — `size_type () const noexcept`

</details>

<details>
<summary><code>RE/B/BSTAtomicValue.h</code></summary>

## [`RE/B/BSTAtomicValue.h`](../native/lib/commonlibf4/include/RE/B/BSTAtomicValue.h)

- [ ] `RE::BSTAtomicValue<T>::load_unchecked` — `const value_type &() const noexcept`
- [ ] `RE::BSTAtomicValue<T>::load_unchecked` — `value_type &() noexcept`
- [ ] `RE::BSTAtomicValue<T>::operator++` — `T ()`
- [ ] `RE::BSTAtomicValue<T>::operator++` — `T (int)`
- [ ] `RE::BSTAtomicValue<T>::operator--` — `T ()`
- [ ] `RE::BSTAtomicValue<T>::operator--` — `T (int)`

</details>

<details>
<summary><code>RE/B/BSTBTree.h</code></summary>

## [`RE/B/BSTBTree.h`](../native/lib/commonlibf4/include/RE/B/BSTBTree.h)

- [ ] `RE::BSTBTree<Key, T, Compare>::begin` — `const_iterator () const noexcept`
- [ ] `RE::BSTBTree<Key, T, Compare>::begin` — `iterator () noexcept`
- [ ] `RE::BSTBTree<Key, T, Compare>::cbegin` — `const_iterator () const noexcept`
- [ ] `RE::BSTBTree<Key, T, Compare>::cend` — `const_iterator () const noexcept`
- [ ] `RE::BSTBTree<Key, T, Compare>::end` — `const_iterator () const noexcept`
- [ ] `RE::BSTBTree<Key, T, Compare>::end` — `iterator () noexcept`
- [ ] `RE::BSTBTree<Key, T, Compare>::find` — `const_iterator (const key_type &) const`
- [ ] `RE::BSTBTree<Key, T, Compare>::find` — `iterator (const key_type &)`
- [ ] `RE::BSTBTree<Key, T, Compare>::find` — `template: const_iterator (const K &) const`
- [ ] `RE::BSTBTree<Key, T, Compare>::find` — `template: iterator (const K &)`
- [ ] `RE::BSTBTree<Key, T, Compare>::key_comp` — `key_compare () const`
- [ ] `RE::BSTBTree<Key, T, Compare>::node_type::begin` — `const_iterator () const noexcept`
- [ ] `RE::BSTBTree<Key, T, Compare>::node_type::begin` — `iterator () noexcept`
- [ ] `RE::BSTBTree<Key, T, Compare>::node_type::cbegin` — `const_iterator () const noexcept`
- [ ] `RE::BSTBTree<Key, T, Compare>::node_type::cend` — `const_iterator () const noexcept`
- [ ] `RE::BSTBTree<Key, T, Compare>::node_type::end` — `const_iterator () const noexcept`
- [ ] `RE::BSTBTree<Key, T, Compare>::node_type::end` — `iterator () noexcept`

</details>

<details>
<summary><code>RE/B/BSTDataBuffer.h</code></summary>

## [`RE/B/BSTDataBuffer.h`](../native/lib/commonlibf4/include/RE/B/BSTDataBuffer.h)

- [ ] `RE::BSTDataBuffer<N, Allocator>::GetBlock` — `std::pair<const Block *, std::uint32_t> (std::uint8_t) const noexcept`
- [ ] `RE::BSTDataBuffer<N, Allocator>::GetBuffer` — `template: std::span<T> (std::uint8_t) const noexcept`

</details>

<details>
<summary><code>RE/B/BSTEvent.h</code></summary>

## [`RE/B/BSTEvent.h`](../native/lib/commonlibf4/include/RE/B/BSTEvent.h)

- [ ] `RE::BSTEventSink<Event>::ProcessEvent` — `virtual BSEventNotifyControl (const Event &, BSTEventSource<Event> *)`
- [ ] `RE::BSTEventSource<Event>::Notify` — `void (const event_type &)`
- [ ] `RE::BSTEventSource<Event>::RegisterSink` — `void (BSTEventSink<event_type> *)`
- [ ] `RE::BSTEventSource<Event>::UnregisterSink` — `void (BSTEventSink<event_type> *)`
- [ ] `RE::BSTGlobalEvent::GetSingleton` — `static BSTGlobalEvent *()`
- [ ] `RE::BSTGlobalEvent::EventSource<Event>::ProcessEvent` — `virtual BSEventNotifyControl (const KillSDMEvent &, BSTEventSource<KillSDMEvent> *)`
- [ ] `RE::BSTValueEventSink<T>::ProcessEvent` — `virtual BSEventNotifyControl (const T &, BSTEventSource<T> *)`
- [ ] `RE::BSTValueEventSource<T>::ProcessEvent` — `BSEventNotifyControl (const event_type &, BSTEventSource<event_type> *)`

</details>

<details>
<summary><code>RE/B/BSTHashMap.h</code></summary>

## [`RE/B/BSTHashMap.h`](../native/lib/commonlibf4/include/RE/B/BSTHashMap.h)

- [ ] `RE::BSTScatterTable<Hash, KeyEqual, Traits, Allocator>::begin` — `const_iterator () const noexcept`
- [ ] `RE::BSTScatterTable<Hash, KeyEqual, Traits, Allocator>::begin` — `iterator () noexcept`
- [ ] `RE::BSTScatterTable<Hash, KeyEqual, Traits, Allocator>::cbegin` — `const_iterator () const noexcept`
- [ ] `RE::BSTScatterTable<Hash, KeyEqual, Traits, Allocator>::cend` — `const_iterator () const noexcept`
- [ ] `RE::BSTScatterTable<Hash, KeyEqual, Traits, Allocator>::clear` — `void ()`
- [ ] `RE::BSTScatterTable<Hash, KeyEqual, Traits, Allocator>::contains` — `bool (const key_type &) const`
- [ ] `RE::BSTScatterTable<Hash, KeyEqual, Traits, Allocator>::emplace` — `template: std::pair<iterator, bool> (Args &&...)`
- [ ] `RE::BSTScatterTable<Hash, KeyEqual, Traits, Allocator>::empty` — `bool () const noexcept`
- [ ] `RE::BSTScatterTable<Hash, KeyEqual, Traits, Allocator>::end` — `const_iterator () const noexcept`
- [ ] `RE::BSTScatterTable<Hash, KeyEqual, Traits, Allocator>::end` — `iterator () noexcept`
- [ ] `RE::BSTScatterTable<Hash, KeyEqual, Traits, Allocator>::erase` — `iterator (const_iterator)`
- [ ] `RE::BSTScatterTable<Hash, KeyEqual, Traits, Allocator>::erase` — `iterator (iterator)`
- [ ] `RE::BSTScatterTable<Hash, KeyEqual, Traits, Allocator>::erase` — `size_type (const key_type &)`
- [ ] `RE::BSTScatterTable<Hash, KeyEqual, Traits, Allocator>::find` — `const_iterator (const key_type &) const`
- [ ] `RE::BSTScatterTable<Hash, KeyEqual, Traits, Allocator>::find` — `iterator (const key_type &)`
- [ ] `RE::BSTScatterTable<Hash, KeyEqual, Traits, Allocator>::insert` — `std::pair<iterator, bool> (const value_type &)`
- [ ] `RE::BSTScatterTable<Hash, KeyEqual, Traits, Allocator>::insert` — `std::pair<iterator, bool> (value_type &&)`
- [ ] `RE::BSTScatterTable<Hash, KeyEqual, Traits, Allocator>::insert` — `template: void (InputIt, InputIt)`
- [ ] `RE::BSTScatterTable<Hash, KeyEqual, Traits, Allocator>::operator=` — `BSTScatterTable<Hash, KeyEqual, Traits, Allocator> &(BSTScatterTable<Hash, KeyEqual, Traits, Allocator> &&)`
- [ ] `RE::BSTScatterTable<Hash, KeyEqual, Traits, Allocator>::operator=` — `BSTScatterTable<Hash, KeyEqual, Traits, Allocator> &(const BSTScatterTable<Hash, KeyEqual, Traits, Allocator> &)`
- [ ] `RE::BSTScatterTable<Hash, KeyEqual, Traits, Allocator>::reserve` — `void (size_type)`
- [ ] `RE::BSTScatterTable<Hash, KeyEqual, Traits, Allocator>::size` — `size_type () const noexcept`
- [ ] `RE::BSTScatterTableHeapAllocator<S, A>::allocate_bytes` — `void *(std::size_t)`
- [ ] `RE::BSTScatterTableHeapAllocator<S, A>::deallocate_bytes` — `void (void *)`
- [ ] `RE::BSTScatterTableHeapAllocator<S, A>::get_entries` — `void *() const noexcept`
- [ ] `RE::BSTScatterTableHeapAllocator<S, A>::min_size` — `static size_type () noexcept`
- [ ] `RE::BSTScatterTableHeapAllocator<S, A>::operator=` — `BSTScatterTableHeapAllocator<S, A> &(BSTScatterTableHeapAllocator<S, A> &&) noexcept`
- [ ] `RE::BSTScatterTableHeapAllocator<S, A>::operator=` — `BSTScatterTableHeapAllocator<S, A> &(const BSTScatterTableHeapAllocator<S, A> &)`
- [ ] `RE::BSTScatterTableHeapAllocator<S, A>::set_entries` — `void (void *) noexcept`
- [ ] `RE::BSTScatterTableScrapAllocator<S, A>::allocate_bytes` — `void *(std::size_t)`
- [ ] `RE::BSTScatterTableScrapAllocator<S, A>::deallocate_bytes` — `void (void *)`
- [ ] `RE::BSTScatterTableScrapAllocator<S, A>::get_entries` — `void *() const noexcept`
- [ ] `RE::BSTScatterTableScrapAllocator<S, A>::min_size` — `static size_type () noexcept`
- [ ] `RE::BSTScatterTableScrapAllocator<S, A>::operator=` — `BSTScatterTableScrapAllocator<S, A> &(BSTScatterTableScrapAllocator<S, A> &&)`
- [ ] `RE::BSTScatterTableScrapAllocator<S, A>::operator=` — `BSTScatterTableScrapAllocator<S, A> &(const BSTScatterTableScrapAllocator<S, A> &)`
- [ ] `RE::BSTScatterTableScrapAllocator<S, A>::set_entries` — `void (void *) noexcept`
- [ ] `RE::BSTScatterTableTraits<Key, T>::unwrap_key` — `static const key_type &(const value_type &) noexcept`
- [ ] `RE::BSTSetTraits<Key>::unwrap_key` — `static const key_type &(const value_type &) noexcept`
- [ ] `RE::BSTStaticHashMapBase<N>::Allocator<S, A>::allocate_bytes` — `void *(std::size_t)`
- [ ] `RE::BSTStaticHashMapBase<N>::Allocator<S, A>::deallocate_bytes` — `void (void *)`
- [ ] `RE::BSTStaticHashMapBase<N>::Allocator<S, A>::get_entries` — `void *() const noexcept`
- [ ] `RE::BSTStaticHashMapBase<N>::Allocator<S, A>::min_size` — `static size_type () noexcept`
- [ ] `RE::BSTStaticHashMapBase<N>::Allocator<S, A>::operator=` — `Allocator<S, A> &(Allocator<S, A> &&)`
- [ ] `RE::BSTStaticHashMapBase<N>::Allocator<S, A>::operator=` — `Allocator<S, A> &(const Allocator<S, A> &)`
- [ ] `RE::BSTStaticHashMapBase<N>::Allocator<S, A>::set_entries` — `void (void *) noexcept`

</details>

<details>
<summary><code>RE/B/BSTMessageQueue.h</code></summary>

## [`RE/B/BSTMessageQueue.h`](../native/lib/commonlibf4/include/RE/B/BSTMessageQueue.h)

- [ ] `RE::BSTCommonMessageQueue<T>::DoTryPop` — `virtual bool (T &)`
- [ ] `RE::BSTCommonMessageQueue<T>::DoTryPush` — `virtual bool (const T &)`
- [ ] `RE::BSTCommonMessageQueue<T>::Pop` — `bool (T &)`
- [ ] `RE::BSTCommonMessageQueue<T>::Push` — `bool (const T &)`
- [ ] `RE::BSTCommonMessageQueue<T>::TryPop` — `bool (T &)`
- [ ] `RE::BSTCommonMessageQueue<T>::TryPush` — `bool (const T &)`
- [ ] `RE::BSTCommonScrapHeapMessageQueue<T>::DoTryPop` — `virtual bool (T &)`
- [ ] `RE::BSTCommonScrapHeapMessageQueue<T>::DoTryPush` — `virtual bool (const T &)`
- [ ] `RE::BSTMessageQueue<T>::Pop` — `virtual bool (T &)`
- [ ] `RE::BSTMessageQueue<T>::Push` — `virtual bool (const T &)`
- [ ] `RE::BSTMessageQueue<T>::TryPop` — `virtual bool (T &)`
- [ ] `RE::BSTMessageQueue<T>::TryPush` — `virtual bool (const T &)`

</details>

<details>
<summary><code>RE/B/BSTObjectArena.h</code></summary>

## [`RE/B/BSTObjectArena.h`](../native/lib/commonlibf4/include/RE/B/BSTObjectArena.h)

- [ ] `RE::BSTObjectArena<T, Allocator, N>::begin` — `const_iterator () const noexcept`
- [ ] `RE::BSTObjectArena<T, Allocator, N>::begin` — `iterator () noexcept`
- [ ] `RE::BSTObjectArena<T, Allocator, N>::capacity` — `size_type () const noexcept`
- [ ] `RE::BSTObjectArena<T, Allocator, N>::cbegin` — `const_iterator () const noexcept`
- [ ] `RE::BSTObjectArena<T, Allocator, N>::cend` — `const_iterator () const noexcept`
- [ ] `RE::BSTObjectArena<T, Allocator, N>::clear` — `void ()`
- [ ] `RE::BSTObjectArena<T, Allocator, N>::emplace_back` — `template: iterator (Args &&...)`
- [ ] `RE::BSTObjectArena<T, Allocator, N>::empty` — `bool () const noexcept`
- [ ] `RE::BSTObjectArena<T, Allocator, N>::end` — `const_iterator () const noexcept`
- [ ] `RE::BSTObjectArena<T, Allocator, N>::end` — `iterator () noexcept`
- [ ] `RE::BSTObjectArena<T, Allocator, N>::push_back` — `iterator (const value_type &)`
- [ ] `RE::BSTObjectArena<T, Allocator, N>::push_back` — `iterator (value_type &&)`
- [ ] `RE::BSTObjectArena<T, Allocator, N>::size` — `size_type () const noexcept`
- [ ] `RE::BSTObjectArena<T, Allocator, N>::Page::begin` — `const std::byte *() const noexcept`
- [ ] `RE::BSTObjectArena<T, Allocator, N>::Page::begin` — `std::byte *() noexcept`
- [ ] `RE::BSTObjectArena<T, Allocator, N>::Page::cbegin` — `const std::byte *() const noexcept`
- [ ] `RE::BSTObjectArena<T, Allocator, N>::Page::cend` — `const std::byte *() const noexcept`
- [ ] `RE::BSTObjectArena<T, Allocator, N>::Page::end` — `const std::byte *() const noexcept`
- [ ] `RE::BSTObjectArena<T, Allocator, N>::Page::end` — `std::byte *() noexcept`
- [ ] `RE::BSTObjectArenaScrapAlloc::allocate_bytes` — `void *(std::size_t)`
- [ ] `RE::BSTObjectArenaScrapAlloc::deallocate_bytes` — `void (void *)`

</details>

<details>
<summary><code>RE/B/BSTOptional.h</code></summary>

## [`RE/B/BSTOptional.h`](../native/lib/commonlibf4/include/RE/B/BSTOptional.h)

- [ ] `RE::<deduction guide for BSTOptional>` — `template: auto (T) -> BSTOptional<T>`
- [ ] `RE::BSTOptional<T>::BSTOptional<T>` — `template: void (BSTOptional<U> &&) noexcept(std::is_nothrow_constructible_v<value_type, U &&>)`
- [ ] `RE::BSTOptional<T>::BSTOptional<T>` — `template: void (U &&) noexcept(std::is_nothrow_constructible_v<value_type, U &&>)`
- [ ] `RE::BSTOptional<T>::BSTOptional<T>` — `template: void (const BSTOptional<U> &) noexcept(std::is_nothrow_constructible_v<value_type, const U &>)`
- [ ] `RE::BSTOptional<T>::BSTOptional<T>` — `template: void (std::in_place_t, Args &&...) noexcept(std::is_nothrow_constructible_v<value_type, Args &&...>)`
- [ ] `RE::BSTOptional<T>::BSTOptional<T>` — `template: void (std::in_place_t, std::initializer_list<U>, Args &&...) noexcept(std::is_nothrow_constructible_v<value_type, std::initializer_list<U> &, Args &&...>)`
- [ ] `RE::BSTOptional<T>::emplace` — `template: value_type &(Args &&...) noexcept(std::is_nothrow_constructible_v<value_type, Args &&...>)`
- [ ] `RE::BSTOptional<T>::emplace` — `template: value_type &(std::initializer_list<U>, Args &&...) noexcept(std::is_nothrow_constructible_v<value_type, std::initializer_list<U> &, Args &&...>)`
- [ ] `RE::BSTOptional<T>::has_value` — `bool () const noexcept`
- [ ] `RE::BSTOptional<T>::operator bool` — `bool () const noexcept`
- [ ] `RE::BSTOptional<T>::operator*` — `const value_type &&() const && noexcept`
- [ ] `RE::BSTOptional<T>::operator*` — `const value_type &() const & noexcept`
- [ ] `RE::BSTOptional<T>::operator*` — `value_type &&() && noexcept`
- [ ] `RE::BSTOptional<T>::operator*` — `value_type &() & noexcept`
- [ ] `RE::BSTOptional<T>::operator->` — `const value_type *() const noexcept`
- [ ] `RE::BSTOptional<T>::operator->` — `value_type *() noexcept`
- [ ] `RE::BSTOptional<T>::operator=` — `BSTOptional<T> &(BSTOptional<T> &&)`
- [ ] `RE::BSTOptional<T>::operator=` — `BSTOptional<T> &(BSTOptional<T> &&) noexcept((std::is_nothrow_destructible_v<value_type> && std::is_nothrow_move_constructible_v<value_type> && std::is_nothrow_move_assignable_v<value_type>))`
- [ ] `RE::BSTOptional<T>::operator=` — `BSTOptional<T> &(const BSTOptional<T> &)`
- [ ] `RE::BSTOptional<T>::operator=` — `BSTOptional<T> &(const BSTOptional<T> &) noexcept((std::is_nothrow_destructible_v<value_type> && std::is_nothrow_copy_constructible_v<value_type> && std::is_nothrow_copy_assignable_v<value_type>))`
- [ ] `RE::BSTOptional<T>::operator=` — `BSTOptional<T> &(std::nullopt_t) noexcept(noexcept(this->reset()))`
- [ ] `RE::BSTOptional<T>::operator=` — `template: BSTOptional<T> &(BSTOptional<U> &&) noexcept((std::is_nothrow_destructible_v<value_type> && std::is_nothrow_constructible_v<value_type, U> && std::is_nothrow_assignable_v<value_type &, U>))`
- [ ] `RE::BSTOptional<T>::operator=` — `template: BSTOptional<T> &(U &&) noexcept((std::is_nothrow_destructible_v<value_type> && std::is_nothrow_constructible_v<value_type, U &&> && std::is_nothrow_assignable_v<value_type &, U &&>))`
- [ ] `RE::BSTOptional<T>::operator=` — `template: BSTOptional<T> &(const BSTOptional<U> &) noexcept((std::is_nothrow_destructible_v<value_type> && std::is_nothrow_constructible_v<value_type, const U &> && std::is_nothrow_assignable_v<value_type &, const U &>))`
- [ ] `RE::BSTOptional<T>::reset` — `void () noexcept(noexcept(this->do_reset()))`
- [ ] `RE::BSTOptional<T>::value` — `const value_type &&() const && noexcept`
- [ ] `RE::BSTOptional<T>::value` — `const value_type &() const & noexcept`
- [ ] `RE::BSTOptional<T>::value` — `value_type &&() && noexcept`
- [ ] `RE::BSTOptional<T>::value` — `value_type &() & noexcept`
- [ ] `RE::BSTOptional<T>::value_or` — `template: value_type (U &&) &&`
- [ ] `RE::BSTOptional<T>::value_or` — `template: value_type (U &&) const &`

</details>

<details>
<summary><code>RE/B/BSTPointerAndFlags.h</code></summary>

## [`RE/B/BSTPointerAndFlags.h`](../native/lib/commonlibf4/include/RE/B/BSTPointerAndFlags.h)

- [ ] `RE::BSTPointerAndFlags<T, MASK>::get` — `element_type *() const noexcept`
- [ ] `RE::BSTPointerAndFlags<T, MASK>::operator bool` — `bool () const noexcept`
- [ ] `RE::BSTPointerAndFlags<T, MASK>::operator*` — `element_type &() const noexcept`
- [ ] `RE::BSTPointerAndFlags<T, MASK>::operator->` — `element_type *() const noexcept`
- [ ] `RE::BSTPointerAndFlags<T, MASK>::operator=` — `BSTPointerAndFlags<T, MASK> &(BSTPointerAndFlags<T, MASK> &&) noexcept`
- [ ] `RE::BSTPointerAndFlags<T, MASK>::operator=` — `BSTPointerAndFlags<T, MASK> &(const BSTPointerAndFlags<T, MASK> &)`
- [ ] `RE::BSTPointerAndFlags<T, MASK>::reset` — `void () noexcept`

</details>

<details>
<summary><code>RE/B/BSTSmartPointer.h</code></summary>

## [`RE/B/BSTSmartPointer.h`](../native/lib/commonlibf4/include/RE/B/BSTSmartPointer.h)

- [ ] `RE::<deduction guide for BSTSmartPointer>` — `template: auto (T *) -> BSTSmartPointer<T, BSTSmartPointerIntrusiveRefCount>`
- [ ] `RE::make_smart` — `template: BSTSmartPointer<T> (Args &&...)`
- [ ] `RE::operator==` — `template: bool (const BSTSmartPointer<T, R> &, std::nullptr_t) noexcept`
- [ ] `RE::operator==` — `template: bool (const BSTSmartPointer<T1, R> &, const BSTSmartPointer<T2, R> &)`
- [ ] `RE::BSCRC32<BSTSmartPointer<T, R>>::operator()` — `std::uint32_t (const BSTSmartPointer<T, R> &) const noexcept`
- [ ] `RE::BSTSmartPointer<T, RefManager>::BSTSmartPointer<T, RefManager>` — `template: void (BSTSmartPointer<Y> &&) noexcept`
- [ ] `RE::BSTSmartPointer<T, RefManager>::BSTSmartPointer<T, RefManager>` — `template: void (Y *)`
- [ ] `RE::BSTSmartPointer<T, RefManager>::BSTSmartPointer<T, RefManager>` — `template: void (const BSTSmartPointer<Y> &)`
- [ ] `RE::BSTSmartPointer<T, RefManager>::get` — `element_type *() const noexcept`
- [ ] `RE::BSTSmartPointer<T, RefManager>::operator bool` — `bool () const noexcept`
- [ ] `RE::BSTSmartPointer<T, RefManager>::operator*` — `element_type &() const noexcept`
- [ ] `RE::BSTSmartPointer<T, RefManager>::operator->` — `element_type *() const noexcept`
- [ ] `RE::BSTSmartPointer<T, RefManager>::operator=` — `BSTSmartPointer<T, RefManager> &(BSTSmartPointer<T, RefManager> &&)`
- [ ] `RE::BSTSmartPointer<T, RefManager>::operator=` — `BSTSmartPointer<T, RefManager> &(const BSTSmartPointer<T, RefManager> &)`
- [ ] `RE::BSTSmartPointer<T, RefManager>::operator=` — `template: BSTSmartPointer<T, RefManager> &(BSTSmartPointer<Y> &&)`
- [ ] `RE::BSTSmartPointer<T, RefManager>::operator=` — `template: BSTSmartPointer<T, RefManager> &(const BSTSmartPointer<Y> &)`
- [ ] `RE::BSTSmartPointer<T, RefManager>::reset` — `template: void (Y *)`
- [ ] `RE::BSTSmartPointer<T, RefManager>::reset` — `void ()`
- [ ] `RE::BSTSmartPointerAutoPtr<T>::Acquire` — `static void (T *)`
- [ ] `RE::BSTSmartPointerAutoPtr<T>::Release` — `static void (T *)`
- [ ] `RE::BSTSmartPointerGamebryoRefCount<T>::Acquire` — `static void (T *)`
- [ ] `RE::BSTSmartPointerGamebryoRefCount<T>::Release` — `static void (T *)`
- [ ] `RE::BSTSmartPointerIntrusiveRefCount<T>::Acquire` — `static void (T *)`
- [ ] `RE::BSTSmartPointerIntrusiveRefCount<T>::Release` — `static void (T *)`

</details>

<details>
<summary><code>RE/B/BSTTuple.h</code></summary>

## [`RE/B/BSTTuple.h`](../native/lib/commonlibf4/include/RE/B/BSTTuple.h)

- [ ] `RE::<deduction guide for BSTTuple>` — `template: auto (T1, T2) -> BSTTuple<T1, T2>`
- [ ] `RE::make_pair` — `template: auto (T1 &&, T2 &&)`
- [ ] `RE::make_tuple` — `template: auto (T1 &&, T2 &&)`
- [ ] `RE::operator<` — `template: bool (const BSTTuple<T1, T2> &, const BSTTuple<T1, T2> &)`
- [ ] `RE::operator==` — `template: bool (const BSTTuple<T1, T2> &, const BSTTuple<T1, T2> &)`
- [ ] `RE::swap` — `template: void (BSTTuple<T1, T2> &, BSTTuple<T1, T2> &) noexcept(noexcept(a_lhs.swap(a_rhs)))`
- [ ] `RE::BSTTuple<T1, T2>::BSTTuple<T1, T2>` — `template: void (BSTTuple<U1, U2> &&) noexcept(std::is_nothrow_constructible_v<first_type, U1 &&> && std::is_nothrow_constructible_v<second_type, U2 &&>)`
- [ ] `RE::BSTTuple<T1, T2>::BSTTuple<T1, T2>` — `template: void (U1 &&, U2 &&) noexcept(std::is_nothrow_constructible_v<first_type, U1 &&> && std::is_nothrow_constructible_v<second_type, U2 &&>)`
- [ ] `RE::BSTTuple<T1, T2>::BSTTuple<T1, T2>` — `template: void (const BSTTuple<U1, U2> &) noexcept(std::is_nothrow_constructible_v<first_type, const U1 &> && std::is_nothrow_constructible_v<second_type, const U2 &>)`
- [ ] `RE::BSTTuple<T1, T2>::BSTTuple<T1, T2>` — `template: void (std::piecewise_construct_t, std::tuple<Args1...>, std::tuple<Args2...>)`
- [ ] `RE::BSTTuple<T1, T2>::operator=` — `BSTTuple<T1, T2> &(BSTTuple<T1, T2> &&) noexcept(std::is_nothrow_move_assignable_v<first_type> && std::is_nothrow_move_assignable_v<second_type>)`
- [ ] `RE::BSTTuple<T1, T2>::operator=` — `BSTTuple<T1, T2> &(const BSTTuple<T1, T2> &) noexcept(std::is_nothrow_copy_assignable_v<first_type> && std::is_nothrow_copy_assignable_v<second_type>)`
- [ ] `RE::BSTTuple<T1, T2>::operator=` — `template: BSTTuple<T1, T2> &(BSTTuple<U1, U2> &&) noexcept(std::is_nothrow_assignable_v<first_type &, U1> && std::is_nothrow_assignable_v<second_type &, U2>)`
- [ ] `RE::BSTTuple<T1, T2>::operator=` — `template: BSTTuple<T1, T2> &(const BSTTuple<U1, U2> &) noexcept(std::is_nothrow_assignable_v<first_type &, const U1 &> && std::is_nothrow_assignable_v<second_type &, const U2 &>)`
- [ ] `RE::BSTTuple<T1, T2>::swap` — `void (BSTTuple<T1, T2> &) noexcept(std::is_nothrow_swappable_v<first_type> && std::is_nothrow_swappable_v<second_type>)`

</details>

<details>
<summary><code>RE/B/BSTempEffect.h</code></summary>

## [`RE/B/BSTempEffect.h`](../native/lib/commonlibf4/include/RE/B/BSTempEffect.h)

- [ ] `As` — `template: T *() noexcept`
- [ ] `As` — `template: const T *() const noexcept`
- [ ] `Attach` — `virtual void ()`
- [ ] `Detach` — `virtual void ()`
- [ ] `FinishLoadGame` — `virtual void (BGSLoadGameBuffer *)`
- [ ] `Get3D` — `virtual NiAVObject *() const`
- [ ] `GetClearWhenCellIsUnloaded` — `virtual bool () const`
- [ ] `GetManagerHandlesSaveLoad` — `virtual bool () const`
- [ ] `GetStackable` — `virtual bool () const`
- [ ] `GetStackableMatch` — `virtual bool (BSTempEffect *) const`
- [ ] `GetType` — `virtual TEMP_EFFECT_TYPE () const`
- [ ] `HandleDeferredDeleteImpl` — `virtual void ()`
- [ ] `Initialize` — `virtual void ()`
- [ ] `IsInterfaceEffect` — `virtual bool () const`
- [ ] `LoadGame` — `virtual void (BGSLoadGameBuffer *)`
- [ ] `Pop` — `virtual void ()`
- [ ] `Push` — `virtual void ()`
- [ ] `SaveGame` — `virtual void (BGSSaveGameBuffer *)`
- [ ] `SetInterfaceEffect` — `virtual void (bool)`
- [ ] `Update` — `virtual bool (float)`

</details>

<details>
<summary><code>RE/B/BSTempEffectWeaponBlood.h</code></summary>

## [`RE/B/BSTempEffectWeaponBlood.h`](../native/lib/commonlibf4/include/RE/B/BSTempEffectWeaponBlood.h)

- [ ] `ClearEffectForWeapon` — `static void (NiAVObject *)`

</details>

<details>
<summary><code>RE/B/BSTextureSet.h</code></summary>

## [`RE/B/BSTextureSet.h`](../native/lib/commonlibf4/include/RE/B/BSTextureSet.h)

- [ ] `GetTexture` — `virtual void (BSShaderProperty::TextureTypeEnum, NiPointer<NiTexture> *, bool)`
- [ ] `GetTexture` — `virtual void (const void *, BSShaderProperty::TextureTypeEnum, NiPointer<NiTexture> *, bool)`
- [ ] `GetTextureFilename` — `virtual const char *(BSShaderProperty::TextureTypeEnum)`
- [ ] `GetTextureFilenameFS` — `virtual const BSFixedString *(BSShaderProperty::TextureTypeEnum)`
- [ ] `SetTextureFilename` — `virtual void (BSShaderProperty::TextureTypeEnum, const char *)`

</details>

<details>
<summary><code>RE/B/BSThread.h</code></summary>

## [`RE/B/BSThread.h`](../native/lib/commonlibf4/include/RE/B/BSThread.h)

- [ ] `ThreadProc` — `virtual std::uint32_t ()`

</details>

<details>
<summary><code>RE/B/BSThreadEvent.h</code></summary>

## [`RE/B/BSThreadEvent.h`](../native/lib/commonlibf4/include/RE/B/BSThreadEvent.h)

- [ ] `InitSDM` — `static void ()`

</details>

<details>
<summary><code>RE/B/BSTimer.h</code></summary>

## [`RE/B/BSTimer.h`](../native/lib/commonlibf4/include/RE/B/BSTimer.h)

- [ ] `GetSingleton` — `static BSTimer *()`
- [ ] `QGlobalTimeMultiplier` — `static float ()`
- [ ] `QGlobalTimeMultiplierTarget` — `static float ()`
- [ ] `SetGlobalTimeMultiplier` — `void (float, bool)`

</details>

<details>
<summary><code>RE/B/BSTriShape.h</code></summary>

## [`RE/B/BSTriShape.h`](../native/lib/commonlibf4/include/RE/B/BSTriShape.h)

- [ ] `CreateClone` — `virtual NiObject *(NiCloningProcess &)`
- [ ] `GetRTTI` — `virtual const NiRTTI *() const`
- [ ] `IsEqual` — `virtual bool (NiObject *)`
- [ ] `IsTriShape` — `virtual BSTriShape *()`
- [ ] `LinkObject` — `virtual void (NiStream &)`
- [ ] `LoadBinary` — `virtual void (NiStream &)`
- [ ] `RegisterStreamables` — `virtual bool (NiStream &)`
- [ ] `SaveBinary` — `virtual void (NiStream &)`

</details>

<details>
<summary><code>RE/B/BSUIMessageData.h</code></summary>

## [`RE/B/BSUIMessageData.h`](../native/lib/commonlibf4/include/RE/B/BSUIMessageData.h)

- [ ] `SendUIBoolMessage` — `static void (const BSFixedString &, UI_MESSAGE_TYPE, bool)`
- [ ] `SendUIPtrMessage` — `static void (const BSFixedString &, UI_MESSAGE_TYPE, void *)`
- [ ] `SendUIStringMessage` — `static void (const BSFixedString &, UI_MESSAGE_TYPE, const BSFixedString &)`
- [ ] `SendUIStringUIntMessage` — `static void (const BSFixedString &, UI_MESSAGE_TYPE, const BSFixedString &, std::uint32_t)`

</details>

<details>
<summary><code>RE/B/BSUtilities.h</code></summary>

## [`RE/B/BSUtilities.h`](../native/lib/commonlibf4/include/RE/B/BSUtilities.h)

- [ ] `ConvertFloatToHalf` — `std::uint16_t (float)`
- [ ] `ConvertHalfToFloat` — `float (std::uint16_t)`
- [ ] `GetFlattenedBoneTree` — `BSFlattenedBoneTree *(NiAVObject *)`
- [ ] `GetObjectByName` — `NiAVObject *(NiAVObject *, const BSFixedString &, bool, bool)`

</details>

<details>
<summary><code>RE/B/BSVisit.h</code></summary>

## [`RE/B/BSVisit.h`](../native/lib/commonlibf4/include/RE/B/BSVisit.h)

- [ ] `TraverseScenegraphCollision` — `BSVisitControl (const NiAVObject *, std::function<BSVisitControl (bhkNPCollisionObject *)>)`
- [ ] `TraverseScenegraphGeometries` — `BSVisitControl (NiAVObject *, std::function<BSVisitControl (BSGeometry *)>)`
- [ ] `TraverseScenegraphObjects` — `BSVisitControl (NiAVObject *, std::function<BSVisitControl (NiAVObject *)>)`

</details>

<details>
<summary><code>RE/B/BSXAudio2Audio.h</code></summary>

## [`RE/B/BSXAudio2Audio.h`](../native/lib/commonlibf4/include/RE/B/BSXAudio2Audio.h)

- [ ] `GetSingleton` — `static BSXAudio2Audio *() noexcept`

</details>

<details>
<summary><code>RE/B/BSXAudio2Graph.h</code></summary>

## [`RE/B/BSXAudio2Graph.h`](../native/lib/commonlibf4/include/RE/B/BSXAudio2Graph.h)

- [ ] `Ctor` — `BSXAudio2Graph *(bool)`
- [ ] `GetSingleton` — `static BSXAudio2Graph *()`
- [ ] `OnCriticalError` — `virtual void (REX::W32::HRESULT) noexcept`
- [ ] `OnProcessingPassEnd` — `virtual void () noexcept`
- [ ] `OnProcessingPassStart` — `virtual void () noexcept`

</details>

<details>
<summary><code>RE/B/BSXFlags.h</code></summary>

## [`RE/B/BSXFlags.h`](../native/lib/commonlibf4/include/RE/B/BSXFlags.h)

- [ ] `Find` — `static BSXFlags *(NiObjectNET *)`
- [ ] `GetFlags` — `REX::TEnumSet<Flag> () const`
- [ ] `SetFlags` — `void (const REX::TEnumSet<Flag>)`

</details>

<details>
<summary><code>RE/B/BarterMenu.h</code></summary>

## [`RE/B/BarterMenu.h`](../native/lib/commonlibf4/include/RE/B/BarterMenu.h)

- [x] `ClearTradingData` — `void ()`
- [x] `CompleteTrade` — `void ()`
- [x] `ConfirmInvestment` — `virtual void ()`
- [x] `DoItemTransfer` — `virtual void (std::uint32_t, std::uint32_t, bool)`
- [x] `GetCapsOwedByPlayer` — `std::int64_t ()`
- [x] `GetDisplayBarterValues` — `virtual bool ()`
- [x] `GetInventoryItemByListIndex` — `virtual const InventoryUserUIInterfaceEntry *(bool, std::uint32_t)`
- [x] `GetItemValue` — `virtual std::uint32_t (std::uint32_t, bool)`
- [x] `OnButtonEventRelease` — `virtual bool (const BSFixedString &)`
- [x] `PopulateMenuObj` — `virtual void (ObjectRefHandle, const InventoryUserUIInterfaceEntry &, Scaleform::GFx::Value &)`
- [x] `ProcessMessage` — `virtual UI_MESSAGE_RESULTS (UIMessage &)`
- [x] `SetMenuSuppressed` — `virtual void (bool)`
- [x] `UpdateEncumbranceAndCaps` — `virtual void (bool, std::int32_t)`
- [x] `UpdateList` — `virtual void (bool)`

</details>

<details>
<summary><code>RE/B/BaseBotConfirmCallback.h</code></summary>

## [`RE/B/BaseBotConfirmCallback.h`](../native/lib/commonlibf4/include/RE/B/BaseBotConfirmCallback.h)

- [ ] `OnAccept` — `virtual void ()`

</details>

<details>
<summary><code>RE/B/BaseExtraList.h</code></summary>

## [`RE/B/BaseExtraList.h`](../native/lib/commonlibf4/include/RE/B/BaseExtraList.h)

- [ ] `AddExtra` — `void (BSExtraData *)`
- [ ] `GetByType` — `BSExtraData *(EXTRA_DATA_TYPE) const noexcept`
- [ ] `HasType` — `bool (EXTRA_DATA_TYPE) const noexcept`
- [ ] `RemoveExtra` — `std::unique_ptr<BSExtraData> (EXTRA_DATA_TYPE)`

</details>

<details>
<summary><code>RE/B/BaseFormComponent.h</code></summary>

## [`RE/B/BaseFormComponent.h`](../native/lib/commonlibf4/include/RE/B/BaseFormComponent.h)

- [ ] `ClearDataComponent` — `virtual void ()`
- [ ] `CopyComponent` — `virtual void (BaseFormComponent *)`
- [ ] `CopyComponent` — `virtual void (BaseFormComponent *, TESForm *)`
- [ ] `GetFormComponentType` — `virtual std::uint32_t () const`
- [ ] `InitComponent` — `virtual void ()`
- [ ] `InitializeDataComponent` — `virtual void ()`

</details>

<details>
<summary><code>RE/B/BipedAnim.h</code></summary>

## [`RE/B/BipedAnim.h`](../native/lib/commonlibf4/include/RE/B/BipedAnim.h)

- [ ] `GetBipObject` — `BIPOBJECT *(const BIPED_OBJECT)`
- [ ] `GetBipObject` — `const BIPOBJECT *(const BIPED_OBJECT) const`
- [ ] `GetRequester` — `ObjectRefHandle () const`
- [ ] `GetRoot` — `NiNode *() const`

</details>

<details>
<summary><code>RE/B/ButtonEvent.h</code></summary>

## [`RE/B/ButtonEvent.h`](../native/lib/commonlibf4/include/RE/B/ButtonEvent.h)

- [ ] `GetBSButtonCode` — `BS_BUTTON_CODE () const noexcept`
- [ ] `QAnalogValue` — `float () const noexcept`
- [ ] `QHeldDown` — `bool () const noexcept`
- [ ] `QHeldDown` — `bool (float) const noexcept`
- [ ] `QHeldDownSecs` — `float () const noexcept`
- [ ] `QJustPressed` — `bool () const noexcept`
- [ ] `QPressed` — `bool () const noexcept`
- [ ] `QReleased` — `bool () const noexcept`
- [ ] `QReleased` — `bool (float) const noexcept`

</details>

<details>
<summary><code>RE/B/bhkCharacterController.h</code></summary>

## [`RE/B/bhkCharacterController.h`](../native/lib/commonlibf4/include/RE/B/bhkCharacterController.h)

- [ ] `AddPhysicsStepSubscriptionsImpl` — `virtual bool ()`
- [ ] `ApplyMoveImmediately` — `virtual void ()`
- [ ] `CheckPenetrationImpl` — `virtual bool ()`
- [ ] `CheckSupportImpl` — `virtual void ()`
- [ ] `ClearCollectorDataImpl` — `virtual void ()`
- [ ] `ClearPreviousStepCachedDataImpl` — `virtual void ()`
- [ ] `FinishMoveImpl` — `virtual void (const MoveData &)`
- [ ] `GetBodyIdImpl` — `virtual hknpBodyId () const`
- [ ] `GetBodyImpl` — `virtual const hknpBody *() const`
- [ ] `GetCurrentCollisionsImpl` — `virtual bool (BSScrapArray<const hknpBody *> &)`
- [ ] `GetKeepDistanceImpl` — `virtual float () const`
- [ ] `GetLinearVelocityImpl` — `virtual void (hkVector4f &) const`
- [ ] `GetPositionImpl` — `virtual void (hkVector4f &, bool) const`
- [ ] `GetPredictedPositionImpl` — `virtual void (hkVector4f &, bool) const`
- [ ] `GetTransformImpl` — `virtual void (hkTransformf &) const`
- [ ] `GetVDBAlpha` — `virtual float () const`
- [ ] `GetWorldImpl` — `virtual bhkWorld *() const`
- [ ] `HasPhysicsStepSubscriptionsImpl` — `virtual bool () const`
- [ ] `InitPhysicsSystemImpl` — `virtual void (const bhkCharacterControllerCinfo &)`
- [ ] `IntegrateStepImpl` — `virtual bool (BSTArray<NiPointer<bhkNPCollisionObject>> *)`
- [ ] `Jump` — `void (float)`
- [ ] `RemovePhysicsStepSubscriptionsImpl` — `virtual bool ()`
- [ ] `RotateImpl` — `virtual void (const hkTransformf &, bool)`
- [ ] `SendEventOnNonSupportContactsImpl` — `virtual void (BSTEventSink<bhkNonSupportContactEvent> &, bool)`
- [ ] `SetLinearVelocityImpl` — `virtual void (const hkVector4f &)`
- [ ] `SetPositionImpl` — `virtual void (const hkVector4f &, bool, bool)`
- [ ] `SetShapeImpl` — `virtual bool (hknpShape *, const hkVector4f &)`
- [ ] `SetTransformImpl` — `virtual void (const hkTransformf &)`
- [ ] `SetWorldImpl` — `virtual void (bhkWorld *)`

</details>

<details>
<summary><code>RE/B/bhkNPCollisionObject.h</code></summary>

## [`RE/B/bhkNPCollisionObject.h`](../native/lib/commonlibf4/include/RE/B/bhkNPCollisionObject.h)

- [ ] `AddToWorld` — `virtual void (bhkWorld *)`
- [ ] `CopyMembers` — `void (bhkNPCollisionObject *, NiCloningProcess &)`
- [ ] `CreateInstance` — `virtual void (bhkWorld *)`
- [ ] `CreateObject` — `static bhkNPCollisionObject *()`
- [ ] `GetBody` — `const hknpBody *()`
- [ ] `GetBodyId` — `hknpBodyId &(hknpBodyId &)`
- [ ] `GetPhysicsSystem` — `NiPointer<bhkPhysicsSystem> () const`
- [ ] `GetShape` — `hknpShape *()`
- [ ] `GetTransform` — `bool (hkTransformf &)`
- [ ] `Getbhk` — `static bhkNPCollisionObject *(bhkWorld *, hknpBodyId &)`
- [ ] `RemoveFromWorld` — `virtual void ()`
- [ ] `SetCollisionFilterInfo` — `virtual bool (CFilter)`
- [ ] `SetMotionType` — `void (hknpMotionPropertiesId::Preset)`
- [ ] `SetPhysicsSystem` — `void (NiPointer<bhkPhysicsSystem>)`
- [ ] `SetTransform` — `bool (hkTransformf &)`

</details>

<details>
<summary><code>RE/B/bhkNPCollisionObjectBase.h</code></summary>

## [`RE/B/bhkNPCollisionObjectBase.h`](../native/lib/commonlibf4/include/RE/B/bhkNPCollisionObjectBase.h)

- [ ] `LockMotionImpl` — `virtual void ()`

</details>

<details>
<summary><code>RE/B/bhkPhysicsSystem.h</code></summary>

## [`RE/B/bhkPhysicsSystem.h`](../native/lib/commonlibf4/include/RE/B/bhkPhysicsSystem.h)

- [ ] `AddToWorld` — `void ()`
- [ ] `CopyMembers` — `void (bhkPhysicsSystem *, NiCloningProcess &)`
- [ ] `CreateInstanceImpl` — `virtual bhkPhysicsSystem *(bhkWorld *, const hkTransformf *)`
- [ ] `CreateUniqueSystem` — `virtual bhkPhysicsSystem *(const BSScrapArray<std::uint32_t> *)`
- [ ] `RemoveSubSystemFromWorld` — `virtual bool (const hkLocalArray<hknpBodyId> *)`

</details>

<details>
<summary><code>RE/B/bhkPickData.h</code></summary>

## [`RE/B/bhkPickData.h`](../native/lib/commonlibf4/include/RE/B/bhkPickData.h)

- [ ] `GetAllCollectorRayHitAt` — `bool (std::uint32_t, hknpCollisionResult &)`
- [ ] `GetAllCollectorRayHitSize` — `std::int32_t ()`
- [ ] `GetBody` — `hknpBody *()`
- [ ] `GetHitFraction` — `float () const`
- [ ] `GetNiAVObject` — `NiAVObject *()`
- [ ] `HasHit` — `bool () const`
- [ ] `Reset` — `void ()`
- [ ] `SetStartEnd` — `void (const NiPoint3 &, const NiPoint3 &)`
- [ ] `SortAllCollectorHits` — `void ()`

</details>

<details>
<summary><code>RE/B/bhkUtilFunctions.h</code></summary>

## [`RE/B/bhkUtilFunctions.h`](../native/lib/commonlibf4/include/RE/B/bhkUtilFunctions.h)

- [ ] `FindFirstCollisionObject` — `bhkNPCollisionObject *(const NiAVObject *)`
- [ ] `GetAVObjectFromBodyID` — `NiAVObject *(const hknpBSWorld *, const hknpBodyId)`

</details>

<details>
<summary><code>RE/B/bhkWorld.h</code></summary>

## [`RE/B/bhkWorld.h`](../native/lib/commonlibf4/include/RE/B/bhkWorld.h)

- [ ] `Activate` — `static bool (NiAVObject *, bool, bool, bool)`
- [ ] `AddObjects` — `bool (NiAVObject *, bool, bool, std::uint32_t, bool, const bhkIAddToWorld *)`
- [ ] `AddPhysicsSystem` — `void (hknpPhysicsSystem *, bool)`
- [ ] `Enable` — `static bool (NiAVObject *, bool, bool, bool)`
- [ ] `EnableCollision` — `static bool (NiAVObject *, bool, bool, bool)`
- [ ] `Init` — `virtual void (const hknpWorldCinfo &)`
- [ ] `IsActive` — `static bool (NiAVObject *, bool, bool)`
- [ ] `IsBodyAdded` — `bool (hknpBodyId)`
- [ ] `RemoveObjects` — `static bool (NiAVObject *, bool, bool)`
- [ ] `RemovePhysicsSystem` — `void (hknpPhysicsSystem *)`
- [ ] `SetCollisionGroup` — `static bool (NiAVObject *, std::uint32_t, bool, bool)`
- [ ] `SetDismemberedLimb` — `static bool (NiAVObject *, bool, bool)`
- [ ] `SetMotion` — `static bool (NiAVObject *, std::uint32_t, bool, bool, bool)`
- [ ] `Update` — `virtual bool (std::uint32_t)`

</details>

<details>
<summary><code>RE/C/CFilter.h</code></summary>

## [`RE/C/CFilter.h`](../native/lib/commonlibf4/include/RE/C/CFilter.h)

- [ ] `GetBipedPart` — `BIPED_PART () const`
- [ ] `GetCollisionLayer` — `COL_LAYER () const`
- [ ] `GetSystemGroup` — `std::uint32_t () const`
- [ ] `QLinkedGroup` — `bool () const`
- [ ] `QNoCollision` — `bool () const`
- [ ] `SetBipedPart` — `void (BIPED_PART)`
- [ ] `SetCollisionLayer` — `void (COL_LAYER)`
- [ ] `SetLinkedGroup` — `void (bool)`
- [ ] `SetNoCollision` — `void (bool)`
- [ ] `SetSystemGroup` — `void (std::uint32_t)`

</details>

<details>
<summary><code>RE/C/CXAPOBase.h</code></summary>

## [`RE/C/CXAPOBase.h`](../native/lib/commonlibf4/include/RE/C/CXAPOBase.h)

- [ ] `ValidateFormatDefault` — `virtual REX::W32::HRESULT (REX::W32::WAVEFORMATEX *, REX::W32::BOOL) noexcept`

</details>

<details>
<summary><code>RE/C/Calendar.h</code></summary>

## [`RE/C/Calendar.h`](../native/lib/commonlibf4/include/RE/C/Calendar.h)

- [ ] `GetHoursPassed` — `float () const noexcept`
- [ ] `GetMonth` — `std::uint32_t () const noexcept`
- [ ] `GetSingleton` — `static Calendar *()`

</details>

<details>
<summary><code>RE/C/CanDisplayNextHUDMessage.h</code></summary>

## [`RE/C/CanDisplayNextHUDMessage.h`](../native/lib/commonlibf4/include/RE/C/CanDisplayNextHUDMessage.h)

- [ ] `GetEventSource` — `static EventSource_t *()`

</details>

<details>
<summary><code>RE/C/CellAttachDetachEventSource.h</code></summary>

## [`RE/C/CellAttachDetachEventSource.h`](../native/lib/commonlibf4/include/RE/C/CellAttachDetachEventSource.h)

- [ ] `RE::CellAttachDetachEventSource::CellAttachDetachEventSourceSingleton::GetSingleton` — `static CellAttachDetachEventSourceSingleton &()`

</details>

<details>
<summary><code>RE/C/ColorUpdateEvent.h</code></summary>

## [`RE/C/ColorUpdateEvent.h`](../native/lib/commonlibf4/include/RE/C/ColorUpdateEvent.h)

- [ ] `GetEventSource` — `static EventSource_t *()`

</details>

<details>
<summary><code>RE/C/CombatFormulas.h</code></summary>

## [`RE/C/CombatFormulas.h`](../native/lib/commonlibf4/include/RE/C/CombatFormulas.h)

- [ ] `CalcResistedPercentage` — `float (const ActorValueInfo *, float, float)`
- [ ] `CalcScopeSteadyActionPointDrain` — `float (Actor *, float)`
- [ ] `CalcTargetedLimbDamage` — `float (Actor *, const BGSBodyPart *, float, BSTArray<BSTTuple<TESForm *, BGSTypedFormValuePair::SharedVal>, BSTArrayHeapAllocator> *)`
- [ ] `GetNumCrippledAttackConditions` — `std::int64_t (Actor *)`
- [ ] `GetWeaponDisplayAccuracy` — `float (const BGSObjectInstanceT<TESObjectWEAP> &, Actor *)`
- [ ] `GetWeaponDisplayDamage` — `float (const BGSObjectInstanceT<TESObjectWEAP> &, const TESAmmo *, float)`
- [ ] `GetWeaponDisplayRange` — `float (const BGSObjectInstanceT<TESObjectWEAP> &)`
- [ ] `GetWeaponDisplayRateOfFire` — `float (const TESObjectWEAP &, const TESObjectWEAP::InstanceData *)`

</details>

<details>
<summary><code>RE/C/CombatUtilities.h</code></summary>

## [`RE/C/CombatUtilities.h`](../native/lib/commonlibf4/include/RE/C/CombatUtilities.h)

- [ ] `CalculateProjectileLOS` — `bool (Actor *, BGSProjectile *, bhkPickData &)`
- [ ] `CalculateProjectileLOS` — `bool (Actor *, BGSProjectile *, float, const NiPoint3 &, const NiPoint3 &, NiPoint3 *, TESObjectREFR **, float *)`
- [ ] `CalculateProjectileTrajectory` — `bool (const NiPoint3 &, const NiPoint3 &, float, const NiPoint3 &, float, NiPoint3 &)`
- [ ] `GetWorldGravity` — `float ()`
- [ ] `IsActorUsingMelee` — `bool (Actor *)`
- [ ] `IsActorUsingUnarmed` — `bool (Actor *)`

</details>

<details>
<summary><code>RE/C/ComparisonQualifiers.h</code></summary>

## [`RE/C/ComparisonQualifiers.h`](../native/lib/commonlibf4/include/RE/C/ComparisonQualifiers.h)

- [ ] `ContainerQualifier` — `bool (const BSExtraData *)`
- [ ] `UIQualifier` — `bool (const BSExtraData *)`

</details>

<details>
<summary><code>RE/C/ConcreteFormFactory.h</code></summary>

## [`RE/C/ConcreteFormFactory.h`](../native/lib/commonlibf4/include/RE/C/ConcreteFormFactory.h)

- [ ] `RE::ConcreteFormFactory<T, ID>::Create` — `T *()`
- [ ] `RE::ConcreteFormFactory<T, ID>::GetFormFactory` — `static ConcreteFormFactory<T, ID> *()`

</details>

<details>
<summary><code>RE/C/Console.h</code></summary>

## [`RE/C/Console.h`](../native/lib/commonlibf4/include/RE/C/Console.h)

- [ ] `ExecuteCommand` — `static void (const char *)`
- [ ] `GetCurrentPickIndex` — `static int &()`
- [ ] `GetCurrentPickREFR` — `static ObjectRefHandle ()`
- [ ] `GetPickRef` — `static RE::BSPointerHandle<TESObjectREFR> &()`
- [ ] `GetPickRefs` — `static RE::BSTArray<RE::BSPointerHandle<TESObjectREFR>> &()`
- [ ] `SetCurrentPickREFR` — `void (ObjectRefHandle *)`

</details>

<details>
<summary><code>RE/C/ConsoleLog.h</code></summary>

## [`RE/C/ConsoleLog.h`](../native/lib/commonlibf4/include/RE/C/ConsoleLog.h)

- [ ] `AddString` — `void (const char *)`
- [ ] `GetSingleton` — `static ConsoleLog *()`
- [ ] `Log` — `template: void (const std::format_string<Args...>, Args &&...)`
- [ ] `Print` — `void (const char *, std::va_list)`
- [ ] `PrintLine` — `void (const char *, ...)`
- [ ] `SetUseConsoleOverlay` — `void (bool)`

</details>

<details>
<summary><code>RE/C/ContainerMenu.h</code></summary>

## [`RE/C/ContainerMenu.h`](../native/lib/commonlibf4/include/RE/C/ContainerMenu.h)

- [ ] `DoItemTransfer` — `virtual void (std::uint32_t, std::uint32_t, bool)`
- [ ] `GetCanEquipItem` — `virtual bool (std::uint32_t, bool)`
- [ ] `GetIsItemEquipped` — `virtual bool (std::uint32_t, bool)`
- [ ] `PopulateMenuObj` — `virtual void (ObjectRefHandle, const InventoryUserUIInterfaceEntry &, Scaleform::GFx::Value &)`
- [ ] `ProcessMessage` — `virtual UI_MESSAGE_RESULTS (UIMessage &)`
- [ ] `TakeAllItems` — `void ()`
- [ ] `ToggleItemEquipped` — `virtual void (std::uint32_t, bool)`
- [ ] `UpdateItemPickpocketInfo` — `virtual void (std::int32_t, bool, std::int32_t)`
- [ ] `UpdateList` — `virtual void (bool)`

</details>

<details>
<summary><code>RE/C/ContainerMenuBase.h</code></summary>

## [`RE/C/ContainerMenuBase.h`](../native/lib/commonlibf4/include/RE/C/ContainerMenuBase.h)

- [ ] `AdvanceMovie` — `virtual void (float, std::uint64_t)`
- [ ] `Call` — `virtual void (const Params &)`
- [ ] `ConfirmInvestment` — `virtual void ()`
- [ ] `DoItemTransfer` — `virtual void (std::uint32_t, std::uint32_t, bool)`
- [ ] `GetCanEquipItem` — `virtual bool (std::uint32_t, bool)`
- [ ] `GetDisplayBarterValues` — `virtual bool ()`
- [ ] `GetInventoryItemByListIndex` — `virtual const InventoryUserUIInterfaceEntry *(bool, std::uint32_t)`
- [ ] `GetIsItemEquipped` — `virtual bool (std::uint32_t, bool)`
- [ ] `GetItemValue` — `virtual std::uint32_t (std::uint32_t, bool)`
- [ ] `MapCodeObjectFunctions` — `virtual void ()`
- [ ] `PopulateMenuObj` — `virtual void (ObjectRefHandle, const InventoryUserUIInterfaceEntry &, Scaleform::GFx::Value &)`
- [ ] `PreDisplay` — `virtual void ()`
- [ ] `SetMenuSuppressed` — `virtual void (bool)`
- [ ] `SetMessageBoxMode` — `void (bool)`
- [ ] `ToggleItemEquipped` — `virtual void (std::uint32_t, bool)`
- [ ] `UpdateEncumbranceAndCaps` — `virtual void (bool, std::int32_t)`
- [ ] `UpdateItemPickpocketInfo` — `virtual void (std::int32_t, bool, std::int32_t)`
- [ ] `UpdateList` — `virtual void (bool)`
- [ ] `RE::ContainerMenuBase::ItemSorter::IncrementSort` — `void ()`
- [ ] `RE::ContainerMenuBase::ItemSorter::SetTab` — `void (std::uint32_t)`

</details>

<details>
<summary><code>RE/C/ControlMap.h</code></summary>

## [`RE/C/ControlMap.h`](../native/lib/commonlibf4/include/RE/C/ControlMap.h)

- [ ] `GetMappedKey` — `std::uint32_t (std::string_view, INPUT_DEVICE, InputContextID) const`
- [ ] `GetSingleton` — `static ControlMap *()`
- [ ] `PopInputContext` — `bool (UserEvents::INPUT_CONTEXT_ID)`
- [ ] `PushInputContext` — `void (UserEvents::INPUT_CONTEXT_ID)`
- [ ] `RemapButton` — `bool (const BSFixedString &, INPUT_DEVICE, std::int32_t)`
- [ ] `SaveRemappings` — `void ()`
- [ ] `SetIgnoreKeyboardMouse` — `void (bool) noexcept`
- [ ] `SetTextEntryMode` — `void (bool)`

</details>

<details>
<summary><code>RE/C/CurrentRadiationSourceCount.h</code></summary>

## [`RE/C/CurrentRadiationSourceCount.h`](../native/lib/commonlibf4/include/RE/C/CurrentRadiationSourceCount.h)

- [ ] `GetEventSource` — `static EventSource_t *()`

</details>

<details>
<summary><code>RE/D/DEFAULT_OBJECT_DATA.h</code></summary>

## [`RE/D/DEFAULT_OBJECT_DATA.h`](../native/lib/commonlibf4/include/RE/D/DEFAULT_OBJECT_DATA.h)

- [ ] `GetDefaultObjectData` — `static std::span<DEFAULT_OBJECT_DATA, 394> ()`

</details>

<details>
<summary><code>RE/D/DefaultObjectFormFactory.h</code></summary>

## [`RE/D/DefaultObjectFormFactory.h`](../native/lib/commonlibf4/include/RE/D/DefaultObjectFormFactory.h)

- [ ] `Create` — `static BGSDefaultObject *(const char *, ENUM_FORM_ID)`
- [ ] `Create` — `static BGSDefaultObject *(const char *, const char *, ENUM_FORM_ID)`
- [ ] `DoCreate` — `virtual TESForm *()`
- [ ] `GetFormID` — `virtual ENUM_FORM_ID () const`
- [ ] `GetFormName` — `virtual const char *() const`
- [ ] `GetObjectCategory` — `virtual OBJECT_CATEGORY_TYPE () const`
- [ ] `GetObjectName` — `virtual const char *() const`
- [ ] `GetObjectType` — `virtual OBJECT_TYPE () const`

</details>

<details>
<summary><code>RE/D/DialogueItem.h</code></summary>

## [`RE/D/DialogueItem.h`](../native/lib/commonlibf4/include/RE/D/DialogueItem.h)

- [ ] `GetCurrentResponse` — `DialogueResponse *()`

</details>

<details>
<summary><code>RE/D/DialogueMenuUtils.h</code></summary>

## [`RE/D/DialogueMenuUtils.h`](../native/lib/commonlibf4/include/RE/D/DialogueMenuUtils.h)

- [ ] `CloseMenu` — `void ()`
- [ ] `OpenMenu` — `void ()`
- [ ] `ShowSpeechChallengeAnim` — `void ()`

</details>

<details>
<summary><code>RE/D/DoBeforeNewOrLoadCompletedEvent.h</code></summary>

## [`RE/D/DoBeforeNewOrLoadCompletedEvent.h`](../native/lib/commonlibf4/include/RE/D/DoBeforeNewOrLoadCompletedEvent.h)

- [ ] `GetEventSource` — `static EventSource_t *()`

</details>

<details>
<summary><code>RE/E/EffectItem.h</code></summary>

## [`RE/E/EffectItem.h`](../native/lib/commonlibf4/include/RE/E/EffectItem.h)

- [ ] `GetDescription` — `void (BSString *, const char *, const char *, float, float)`

</details>

<details>
<summary><code>RE/E/EquippedItemData.h</code></summary>

## [`RE/E/EquippedItemData.h`](../native/lib/commonlibf4/include/RE/E/EquippedItemData.h)

- [ ] `GetObjectType` — `virtual std::uint32_t () const`
- [ ] `LoadGame` — `virtual void (BGSLoadFormBuffer *, const EquippedItem &)`
- [ ] `SaveGame` — `virtual void (BGSSaveFormBuffer *, const EquippedItem &) const`

</details>

<details>
<summary><code>RE/E/EquippedWeaponData.h</code></summary>

## [`RE/E/EquippedWeaponData.h`](../native/lib/commonlibf4/include/RE/E/EquippedWeaponData.h)

- [ ] `SetupFireSounds` — `void (Actor &, BGSObjectInstanceT<TESObjectWEAP> &)`

</details>

<details>
<summary><code>RE/E/ExamineConfirmMenu.h</code></summary>

## [`RE/E/ExamineConfirmMenu.h`](../native/lib/commonlibf4/include/RE/E/ExamineConfirmMenu.h)

- [ ] `RE::ExamineConfirmMenu::ICallback::OnAccept` — `virtual void ()`

</details>

<details>
<summary><code>RE/E/ExamineMenu.h</code></summary>

## [`RE/E/ExamineMenu.h`](../native/lib/commonlibf4/include/RE/E/ExamineMenu.h)

- [ ] `AddLooseModToModChoiceArray` — `virtual bool (BGSMod::Attachment::Mod *, std::uint8_t)`
- [ ] `AdvanceMovie` — `virtual void (float, std::uint64_t)`
- [ ] `AttachModToPreview` — `virtual void (bool)`
- [ ] `BuildConfirmed` — `virtual void (bool)`
- [ ] `BuildPossibleModList` — `virtual void (TESBoundObject *)`
- [ ] `BuildWeaponScrappingArray` — `void ()`
- [ ] `Call` — `virtual void (const Params &)`
- [ ] `ConsumeSelectedItems` — `void (bool, const BGSSoundDescriptorForm *)`
- [x] `CreateModdedInventoryItem` — `virtual void ()`
- [ ] `FindWeaponMods` — `virtual void (TESBoundObject *, Scaleform::GFx::Value &)`
- [ ] `GetBuildConfirmButtonLabel` — `virtual const char *()`
- [ ] `GetBuildConfirmQuestion` — `virtual void (char *, std::uint32_t)`
- [ ] `GetCanRepairSelectedItem` — `virtual bool ()`
- [ ] `GetCurrent3D` — `virtual NiAVObject *()`
- [ ] `GetCurrent3DLoaded` — `virtual bool ()`
- [ ] `GetCurrentName` — `virtual const char *()`
- [ ] `GetCurrentObj` — `virtual TESBoundObject *()`
- [ ] `GetInitialObjectInstanceExtra` — `virtual BGSObjectInstanceExtra *()`
- [ ] `GetInventoryEntryEquipState` — `virtual EQUIP_TYPE (const InventoryUserUIInterfaceEntry &)`
- [ ] `GetIsValidInventoryItem` — `virtual bool (const BGSInventoryItem &, std::uint32_t)`
- [ ] `GetItemExtraDataList` — `virtual const ExtraDataList *()`
- [ ] `GetMenuName` — `virtual const char *()`
- [ ] `GetObjectInstanceExtra` — `virtual BGSObjectInstanceExtra *()`
- [ ] `GetRankSuffix` — `virtual const char *(std::uint32_t)`
- [ ] `GetSelectedIndex` — `std::uint32_t ()`
- [ ] `HighlightWeaponPart` — `virtual void ()`
- [ ] `MapCodeObjectFunctions` — `virtual void ()`
- [ ] `NextItemPart` — `virtual void ()`
- [ ] `OnButtonEvent` — `virtual void (const ButtonEvent *)`
- [ ] `OnCursorMoveEvent` — `virtual void (const CursorMoveEvent *)`
- [ ] `OnHideMenu` — `virtual void ()`
- [ ] `OnSwitchBaseItem` — `virtual void ()`
- [ ] `OnThumbstickEvent` — `virtual void (const ThumbstickEvent *)`
- [ ] `PopulateInventoryItemObj` — `virtual void (ObjectRefHandle, const InventoryUserUIInterfaceEntry &, Scaleform::GFx::Value &)`
- [ ] `PreviousItemPart` — `virtual void ()`
- [ ] `ProcessMessage` — `virtual UI_MESSAGE_RESULTS (UIMessage &)`
- [ ] `QIgnoreRank` — `virtual bool ()`
- [ ] `RegisterMenuComponents` — `virtual void (const Scaleform::GFx::FunctionHandler::Params &)`
- [ ] `RenameCurrent` — `virtual void (const char *)`
- [ ] `RepairSelectedItem` — `virtual void ()`
- [ ] `ResetHighlight` — `virtual void ()`
- [ ] `RevertToInventoryItem` — `virtual void ()`
- [ ] `SetDataForConditionCheck` — `virtual void ()`
- [ ] `SetFilter` — `virtual void ()`
- [ ] `SetMouseRotation` — `virtual void (bool)`
- [ ] `ShouldHandleEvent` — `virtual bool (const InputEvent *)`
- [ ] `ShouldInitToFirstMod` — `virtual bool ()`
- [ ] `ShouldShowModSlot` — `virtual bool (const BGSKeyword *)`
- [ ] `ShowConfirmMenu` — `void (ExamineConfirmMenu::InitData *, ExamineConfirmMenu::ICallback *)`
- [ ] `ShowCurrent3D` — `virtual void ()`
- [ ] `SwitchMod` — `virtual void (std::int32_t, Scaleform::GFx::Value &)`
- [ ] `ToggleItemEquipped` — `virtual void ()`
- [ ] `TryCreate` — `virtual bool ()`
- [ ] `UpdateItemCard` — `virtual void (bool)`
- [ ] `UpdateItemList` — `virtual void (std::int32_t)`
- [ ] `UpdateModChoiceList` — `virtual void ()`
- [ ] `UpdateModSlotList` — `virtual void ()`

</details>

<details>
<summary><code>RE/E/Explosion.h</code></summary>

## [`RE/E/Explosion.h`](../native/lib/commonlibf4/include/RE/E/Explosion.h)

- [ ] `FindTargets` — `virtual void ()`
- [ ] `Initialize` — `virtual void ()`
- [ ] `Update` — `virtual void (float)`

</details>

<details>
<summary><code>RE/E/ExteriorCellSingleton.h</code></summary>

## [`RE/E/ExteriorCellSingleton.h`](../native/lib/commonlibf4/include/RE/E/ExteriorCellSingleton.h)

- [ ] `GetSingleton` — `static ExteriorCellSingleton *()`

</details>

<details>
<summary><code>RE/E/ExtraDataList.h</code></summary>

## [`RE/E/ExtraDataList.h`](../native/lib/commonlibf4/include/RE/E/ExtraDataList.h)

- [ ] `AddExtra` — `void (BSExtraData *)`
- [ ] `ClearFavorite` — `bool ()`
- [ ] `CompareList` — `bool (const ExtraDataList *, ComparisonQualifier)`
- [ ] `CopyList` — `void (const ExtraDataList *) noexcept`
- [x] `CreateInstanceData` — `TBO_InstanceData *(TESBoundObject *, bool)`
- [ ] `GetByType` — `BSExtraData *(EXTRA_DATA_TYPE) const noexcept`
- [ ] `GetByType` — `template: T *() const noexcept`
- [x] `GetHealthPerc` — `float ()`
- [ ] `GetLegendaryMod` — `BGSMod::Attachment::Mod *()`
- [ ] `GetPrimitive` — `BGSPrimitive *()`
- [ ] `HasType` — `bool (EXTRA_DATA_TYPE) const noexcept`
- [ ] `HasType` — `template: bool () const noexcept`
- [ ] `IsDamaged` — `bool ()`
- [ ] `IsFavorite` — `bool ()`
- [ ] `RemoveExtra` — `std::unique_ptr<BSExtraData> (EXTRA_DATA_TYPE)`
- [ ] `RemoveExtra` — `template: std::unique_ptr<T> ()`
- [ ] `SetBendableSplineInfo` — `bool (float *, float *, NiPoint3 *, bool *)`
- [ ] `SetCount` — `void (std::int16_t) noexcept`
- [ ] `SetDisplayNameFromInstanceData` — `void (BGSObjectInstanceExtra *, TESBoundObject *, const BSTSmartPointer<TBO_InstanceData> &)`
- [ ] `SetFavorite` — `void (char)`
- [ ] `SetHealthPerc` — `void (float)`
- [x] `SetOverrideName` — `void (const char *)`
- [ ] `SetStartingWorldOrCell` — `void (TESForm *)`

</details>

<details>
<summary><code>RE/E/ExtraTextDisplayData.h</code></summary>

## [`RE/E/ExtraTextDisplayData.h`](../native/lib/commonlibf4/include/RE/E/ExtraTextDisplayData.h)

- [ ] `GetDisplayName` — `const BSFixedStringCS &(TESBoundObject *)`

</details>

<details>
<summary><code>RE/F/FavoritesManager.h</code></summary>

## [`RE/F/FavoritesManager.h`](../native/lib/commonlibf4/include/RE/F/FavoritesManager.h)

- [ ] `ClearCurrentAmmoCount` — `void ()`
- [ ] `GetSingleton` — `static FavoritesManager *()`
- [ ] `IsComponentFavorite` — `bool (const TESBoundObject *)`
- [ ] `UseQuickkeyItem` — `bool (std::uint32_t)`

</details>

<details>
<summary><code>RE/F/FlatScreenModel.h</code></summary>

## [`RE/F/FlatScreenModel.h`](../native/lib/commonlibf4/include/RE/F/FlatScreenModel.h)

- [ ] `GetSingleton` — `static FlatScreenModel *()`

</details>

<details>
<summary><code>RE/G/GameMenuBase.h</code></summary>

## [`RE/G/GameMenuBase.h`](../native/lib/commonlibf4/include/RE/G/GameMenuBase.h)

- [ ] `AppendShaderFXInfos` — `virtual void (BSTAlignedArray<UIShaderFXInfo> &, BSTAlignedArray<UIShaderFXInfo> &) const`
- [ ] `CacheShaderFXQuadsForRenderer_Impl` — `virtual bool ()`
- [ ] `OnAddedToMenuStack` — `virtual void ()`
- [ ] `OnMenuDisplayStateChanged` — `virtual void ()`
- [ ] `OnRemovedFromMenuStack` — `virtual void ()`
- [ ] `SetIsTopButtonBar` — `virtual void (bool)`
- [ ] `SetUpButtonBar` — `void (BSGFxShaderFXTarget &, const char *, HUDColorTypes)`
- [ ] `SetViewportRect` — `virtual void (const NiRect<float> &)`
- [ ] `TransferCachedShaderFXQuadsForRenderer` — `virtual void (const BSFixedString &)`

</details>

<details>
<summary><code>RE/G/GamePlayFormulas.h</code></summary>

## [`RE/G/GamePlayFormulas.h`](../native/lib/commonlibf4/include/RE/G/GamePlayFormulas.h)

- [ ] `CalcSprintingActionPoints` — `float (float, float, float)`
- [ ] `CalculateItemHealthDamageBonus` — `float (float)`
- [ ] `CanHackGateCheck` — `bool (LOCK_LEVEL)`
- [ ] `CanPickLockGateCheck` — `bool (LOCK_LEVEL)`
- [ ] `GetExperienceReward` — `float (ExperienceActivity, DifficultyLevel, float)`
- [ ] `GetForceLockChance` — `float (float, std::int32_t)`
- [ ] `GetHackingWordCount` — `float (float)`
- [ ] `GetLockXPReward` — `float (LOCK_LEVEL)`

</details>

<details>
<summary><code>RE/G/GameScript.h</code></summary>

## [`RE/G/GameScript.h`](../native/lib/commonlibf4/include/RE/G/GameScript.h)

- [ ] `BindCObject` — `void (const BSTSmartPointer<BSScript::Object> &, const RefrOrInventoryObj &, BSScript::IVirtualMachine &)`
- [ ] `LogFormError` — `void (const TESForm *, const char *, BSScript::IVirtualMachine *, std::uint32_t, BSScript::ErrorLogger::Severity)`
- [ ] `RE::GameScript::BaseHandleReaderWriter::GetHandleVersion` — `virtual std::uint16_t () const`
- [ ] `RE::GameScript::BaseHandleReaderWriter::ReadFormID` — `virtual bool (const BSStorage &, std::uint32_t &) const`
- [ ] `RE::GameScript::BaseHandleReaderWriter::ReadHandle` — `virtual bool (const BSStorage &, std::uint64_t &) const`
- [ ] `RE::GameScript::BaseHandleReaderWriter::ReadHandleNoRemap` — `virtual bool (const BSStorage &, std::uint64_t &) const`
- [ ] `RE::GameScript::BaseHandleReaderWriter::WriteFormID` — `virtual bool (BSStorage &, std::uint32_t) const`
- [ ] `RE::GameScript::BaseHandleReaderWriter::WriteHandle` — `virtual bool (BSStorage &, std::uint64_t) const`
- [ ] `RE::GameScript::DataFileHandleReaderWriter::ReadFormID` — `virtual bool (const BSStorage &, std::uint32_t &) const`
- [ ] `RE::GameScript::DataFileHandleReaderWriter::WriteFormID` — `virtual bool (BSStorage &, std::uint32_t) const`
- [ ] `RE::GameScript::DelayFunctor::GetType` — `virtual FunctorType () const`
- [ ] `RE::GameScript::DelayFunctor::IsLatent` — `virtual bool () const`
- [ ] `RE::GameScript::DelayFunctor::LoadImpl` — `virtual bool (const BSStorage &, std::uint32_t, bool &)`
- [ ] `RE::GameScript::DelayFunctor::SaveImpl` — `virtual bool (BSStorage &) const`
- [ ] `RE::GameScript::DelayFunctor::WantsRequeue` — `virtual bool () const`
- [ ] `RE::GameScript::DelayFunctor::operator()` — `virtual BSScript::Variable ()`
- [ ] `RE::GameScript::HandlePolicy::ConvertHandleToString` — `virtual void (std::size_t, BSFixedString &) const`
- [ ] `RE::GameScript::HandlePolicy::DropSaveLoadRemapData` — `void ()`
- [ ] `RE::GameScript::HandlePolicy::EmptyHandle` — `virtual std::size_t () const`
- [ ] `RE::GameScript::HandlePolicy::GetHandleForInventoryID` — `static std::uint64_t (std::uint16_t, std::uint32_t) noexcept`
- [ ] `RE::GameScript::HandlePolicy::GetHandleForObject` — `virtual std::size_t (std::uint32_t, const void *) const`
- [ ] `RE::GameScript::HandlePolicy::GetHandleScriptsMovedFrom` — `virtual std::size_t (std::size_t) const`
- [ ] `RE::GameScript::HandlePolicy::GetHandleType` — `virtual bool (std::size_t, std::uint32_t &) const`
- [ ] `RE::GameScript::HandlePolicy::GetInventoryObjFromHandle` — `void (std::uint64_t, TESObjectREFR *&, std::uint16_t &, TESObjectREFR *&)`
- [ ] `RE::GameScript::HandlePolicy::GetObjectForHandle` — `virtual void *(std::uint32_t, std::size_t) const`
- [ ] `RE::GameScript::HandlePolicy::GetParentHandle` — `virtual std::size_t (std::size_t) const`
- [ ] `RE::GameScript::HandlePolicy::GetSaveRemappedHandle` — `virtual std::size_t (std::size_t) const`
- [ ] `RE::GameScript::HandlePolicy::HandleIsType` — `virtual bool (std::uint32_t, std::size_t) const`
- [ ] `RE::GameScript::HandlePolicy::HasParent` — `virtual bool (std::size_t) const`
- [ ] `RE::GameScript::HandlePolicy::IsHandleLoaded` — `virtual bool (std::size_t) const`
- [ ] `RE::GameScript::HandlePolicy::IsHandleObjectAvailable` — `virtual bool (std::size_t) const`
- [ ] `RE::GameScript::HandlePolicy::PersistHandle` — `virtual void (std::size_t)`
- [ ] `RE::GameScript::HandlePolicy::ReleaseHandle` — `virtual void (std::size_t)`
- [ ] `RE::GameScript::HandlePolicy::ShouldAttemptToCleanHandle` — `virtual bool (std::size_t) const`
- [ ] `RE::GameScript::HandlePolicy::UpdatePersistence` — `void ()`
- [ ] `RE::GameScript::Logger::PostErrorImpl` — `virtual void (const BSScript::ICachedErrorMessage *, Severity)`
- [ ] `RE::GameScript::ObjectBindPolicy::AddBoundInfoImpl` — `virtual void (std::size_t)`
- [ ] `RE::GameScript::ObjectBindPolicy::ClearAllBoundInfoImpl` — `virtual void ()`
- [ ] `RE::GameScript::ObjectBindPolicy::ClearBoundInfoImpl` — `virtual void (std::size_t)`
- [ ] `RE::GameScript::ObjectBindPolicy::ClearDiskLoadedBoundInfoImpl` — `virtual void (std::size_t)`
- [ ] `RE::GameScript::ObjectBindPolicy::ConvertProperties` — `virtual void (std::size_t, const BSScript::MergedBoundScript &, bool, BSTScrapHashMap<BSFixedString, BSScript::Variable> &, std::uint32_t &) const`
- [ ] `RE::GameScript::ObjectBindPolicy::ConvertProperties` — `virtual void (std::size_t, const BSTSmartPointer<BSScript::BoundScript> &, bool, BSTScrapHashMap<BSFixedString, BSScript::Variable> &, std::uint32_t &) const`
- [ ] `RE::GameScript::ObjectBindPolicy::EndSaveLoad` — `void ()`
- [ ] `RE::GameScript::ObjectBindPolicy::EnsureBaseDataLoaded` — `virtual void (std::size_t)`
- [ ] `RE::GameScript::ObjectBindPolicy::GetExtraInfoSize` — `virtual std::uint32_t (std::size_t) const`
- [ ] `RE::GameScript::ObjectBindPolicy::IsIgnoringClear` — `virtual bool () const`
- [ ] `RE::GameScript::ObjectBindPolicy::ObjectNoLongerNeeded` — `virtual void (std::size_t)`
- [ ] `RE::GameScript::ObjectBindPolicy::PostBindObject` — `virtual void (std::size_t)`
- [ ] `RE::GameScript::ObjectBindPolicy::ReadExtraInfo` — `virtual void (std::size_t, std::uint16_t, const BSScript::IHandleReaderWriter &, const BSStorage &)`
- [ ] `RE::GameScript::ObjectBindPolicy::ResolveProperties` — `virtual void (std::size_t, const BSTSmartPointer<BSScript::Object> &, const BSScript::MergedBoundScript &, bool)`
- [ ] `RE::GameScript::ObjectBindPolicy::ResolveProperties` — `virtual void (std::size_t, const BSTSmartPointer<BSScript::Object> &, const BSTSmartPointer<BSScript::BoundScript> &, bool)`
- [ ] `RE::GameScript::ObjectBindPolicy::WriteExtraInfo` — `virtual void (std::size_t, const BSScript::IHandleReaderWriter &, BSStorage &) const`
- [ ] `RE::GameScript::Profiler::StackFramePopQueued` — `virtual void (std::uint32_t, std::uint32_t, const BSScript::Variable &, const BSFixedString &, const BSFixedString &, const BSFixedString &)`
- [ ] `RE::GameScript::Profiler::StackFramePopped` — `virtual void (std::uint32_t, std::uint32_t, const BSScript::Variable &, const BSFixedString &, const BSFixedString &, const BSFixedString &)`
- [ ] `RE::GameScript::Profiler::StackFramePushQueued` — `virtual void (std::uint32_t, std::uint32_t, const BSTSmartPointer<BSScript::Internal::IFuncCallQuery> &)`
- [ ] `RE::GameScript::Profiler::StackFramePushed` — `virtual void (std::uint32_t, std::uint32_t, const BSScript::Variable &, const BSFixedString &, const BSFixedString &, const BSFixedString &)`
- [ ] `RE::GameScript::RefrOrInventoryObj::Container` — `TESObjectREFR *() const noexcept`
- [ ] `RE::GameScript::RefrOrInventoryObj::Reference` — `TESObjectREFR *() const noexcept`
- [ ] `RE::GameScript::RefrOrInventoryObj::UniqueID` — `std::uint16_t () const noexcept`
- [ ] `RE::GameScript::SavePatcher::PatchStackFrame` — `virtual void (BSScript::StackFrame &, BSScript::IVirtualMachine &)`
- [ ] `RE::GameVM::GetSingleton` — `static GameVM *()`
- [ ] `RE::GameVM::GetVM` — `BSTSmartPointer<BSScript::IVirtualMachine> () const noexcept`
- [ ] `RE::GameVM::QueuePostRenderCall` — `bool (const BSTSmartPointer<GameScript::DelayFunctor> &)`
- [ ] `RE::GameVM::RegisterForAllGameEvents` — `void ()`
- [ ] `RE::GameVM::SendEventToObjectAndRelated` — `void (std::size_t, const BSFixedString &, const BSTThreadScrapFunction<bool (BSScrapArray<BSScript::Variable> &)> &, const BSTThreadScrapFunction<bool (const BSTSmartPointer<BSScript::Object> &)> &, const BSTSmartPointer<BSScript::IStackCallbackFunctor> &)`

</details>

<details>
<summary><code>RE/G/GameUIModel.h</code></summary>

## [`RE/G/GameUIModel.h`](../native/lib/commonlibf4/include/RE/G/GameUIModel.h)

- [ ] `GetSingleton` — `static GameUIModel *()`
- [ ] `SetGameColors` — `void ()`
- [ ] `UpdateDataModels` — `void ()`

</details>

<details>
<summary><code>RE/G/GridArray.h</code></summary>

## [`RE/G/GridArray.h`](../native/lib/commonlibf4/include/RE/G/GridArray.h)

- [ ] `ClearItem` — `virtual void (std::uint32_t, std::uint32_t)`
- [ ] `Detach` — `virtual void (std::uint32_t, std::uint32_t)`
- [ ] `DetachAll` — `virtual void ()`
- [ ] `KillAll` — `virtual void ()`
- [ ] `MoveItem` — `virtual void (std::uint32_t, std::uint32_t, std::uint32_t, std::uint32_t)`
- [ ] `SetCenter` — `virtual bool (std::int32_t, std::int32_t)`
- [ ] `Shift` — `virtual void (std::int32_t, std::int32_t)`
- [ ] `SwapItem` — `virtual void (std::uint32_t, std::uint32_t, std::uint32_t, std::uint32_t)`

</details>

<details>
<summary><code>RE/G/GridCellArray.h</code></summary>

## [`RE/G/GridCellArray.h`](../native/lib/commonlibf4/include/RE/G/GridCellArray.h)

- [ ] `ClearItem` — `virtual void (std::uint32_t, std::uint32_t)`
- [ ] `Detach` — `virtual void (std::uint32_t, std::uint32_t)`
- [ ] `Get` — `GridCell *(std::uint32_t, std::uint32_t) const`
- [ ] `GetCell` — `TESObjectCELL *(const std::uint32_t, const std::uint32_t) const noexcept`
- [ ] `KillAll` — `virtual void ()`
- [ ] `MoveItem` — `virtual void (std::uint32_t, std::uint32_t, std::uint32_t, std::uint32_t)`
- [ ] `SetCenter` — `virtual bool (std::int32_t, std::int32_t)`
- [ ] `SwapItem` — `virtual void (std::uint32_t, std::uint32_t, std::uint32_t, std::uint32_t)`

</details>

<details>
<summary><code>RE/H/HUDMenu.h</code></summary>

## [`RE/H/HUDMenu.h`](../native/lib/commonlibf4/include/RE/H/HUDMenu.h)

- [ ] `SetHUDColor` — `void ()`

</details>

<details>
<summary><code>RE/H/HUDMenuUtils.h</code></summary>

## [`RE/H/HUDMenuUtils.h`](../native/lib/commonlibf4/include/RE/H/HUDMenuUtils.h)

- [ ] `GetGameplayHUDBackgroundColor` — `NiColor ()`
- [ ] `GetGameplayHUDColor` — `NiColor ()`
- [ ] `WorldPtToScreenPt3` — `NiPoint3 (const NiPoint3 &)`
- [ ] `WorldPtToScreenPt3` — `void (const NiPoint3 &, NiPoint3 &)`

</details>

<details>
<summary><code>RE/H/HUDModeEvent.h</code></summary>

## [`RE/H/HUDModeEvent.h`](../native/lib/commonlibf4/include/RE/H/HUDModeEvent.h)

- [ ] `GetEventSource` — `static EventSource_t *()`

</details>

<details>
<summary><code>RE/H/HUDSubtitleDisplayData.h</code></summary>

## [`RE/H/HUDSubtitleDisplayData.h`](../native/lib/commonlibf4/include/RE/H/HUDSubtitleDisplayData.h)

- [ ] `operator!=` — `bool (const HUDSubtitleDisplayData &)`
- [ ] `operator==` — `bool (const HUDSubtitleDisplayData &)`

</details>

<details>
<summary><code>RE/H/HeldStateHandler.h</code></summary>

## [`RE/H/HeldStateHandler.h`](../native/lib/commonlibf4/include/RE/H/HeldStateHandler.h)

- [ ] `SetHeldStateActive` — `virtual void (bool)`
- [ ] `UpdateHeldStateActive` — `virtual void (const ButtonEvent *)`

</details>

<details>
<summary><code>RE/H/HolotapeMenu.h</code></summary>

## [`RE/H/HolotapeMenu.h`](../native/lib/commonlibf4/include/RE/H/HolotapeMenu.h)

- [ ] `Call` — `virtual void (const Params &)`
- [ ] `CanHandleWhenDisabled` — `virtual bool (const ButtonEvent *)`
- [ ] `MapCodeObjectFunctions` — `virtual void ()`
- [ ] `OnButtonEventRelease` — `virtual bool (const BSFixedString &)`
- [ ] `OnThumbstickEvent` — `virtual void (const ThumbstickEvent *)`
- [ ] `ProcessCancel` — `virtual void ()`
- [ ] `ProcessChatterImpl` — `virtual void (const Params &)`
- [ ] `ProcessEvent` — `virtual BSEventNotifyControl (const MenuOpenCloseEvent &, BSTEventSource<MenuOpenCloseEvent> *)`
- [ ] `ShouldHandleEvent` — `virtual bool (const InputEvent *)`
- [ ] `ShowHolotapeInPipboy` — `static void (const BSFixedString &)`
- [ ] `ShowHolotapeInTerminal` — `static void (const BSFixedString &)`

</details>

<details>
<summary><code>RE/H/hkArray.h</code></summary>

## [`RE/H/hkArray.h`](../native/lib/commonlibf4/include/RE/H/hkArray.h)

- [ ] `RE::hkArrayBase<T>::back` — `const_reference () const`
- [ ] `RE::hkArrayBase<T>::back` — `reference ()`
- [ ] `RE::hkArrayBase<T>::begin` — `const_iterator () const`
- [ ] `RE::hkArrayBase<T>::begin` — `iterator ()`
- [ ] `RE::hkArrayBase<T>::capacity` — `std::int32_t () const noexcept`
- [ ] `RE::hkArrayBase<T>::cbegin` — `const_iterator () const`
- [ ] `RE::hkArrayBase<T>::cend` — `const_iterator () const`
- [ ] `RE::hkArrayBase<T>::data` — `T *()`
- [ ] `RE::hkArrayBase<T>::data` — `const T *() const`
- [ ] `RE::hkArrayBase<T>::empty` — `bool () const`
- [ ] `RE::hkArrayBase<T>::end` — `const_iterator () const`
- [ ] `RE::hkArrayBase<T>::end` — `iterator ()`
- [ ] `RE::hkArrayBase<T>::front` — `const_reference () const`
- [ ] `RE::hkArrayBase<T>::front` — `reference ()`
- [ ] `RE::hkArrayBase<T>::operator[]` — `const_reference (std::int32_t) const`
- [ ] `RE::hkArrayBase<T>::operator[]` — `reference (std::int32_t)`
- [ ] `RE::hkArrayBase<T>::push_back` — `void (const T &)`
- [ ] `RE::hkArrayBase<T>::reserve` — `void (const std::int32_t)`
- [ ] `RE::hkArrayBase<T>::size` — `std::int32_t () const noexcept`

</details>

<details>
<summary><code>RE/H/hkBaseObject.h</code></summary>

## [`RE/H/hkBaseObject.h`](../native/lib/commonlibf4/include/RE/H/hkBaseObject.h)

- [ ] `__first_virtual_table_function__` — `virtual void ()`

</details>

<details>
<summary><code>RE/H/hkBool.h</code></summary>

## [`RE/H/hkBool.h`](../native/lib/commonlibf4/include/RE/H/hkBool.h)

- [ ] `operator bool` — `bool ()`
- [ ] `operator!=` — `bool (const hkBool &) const`
- [ ] `operator=` — `hkBool &(bool)`
- [ ] `operator==` — `bool (const hkBool &) const`

</details>

<details>
<summary><code>RE/H/hkContainerHeapAllocator.h</code></summary>

## [`RE/H/hkContainerHeapAllocator.h`](../native/lib/commonlibf4/include/RE/H/hkContainerHeapAllocator.h)

- [ ] `GetSingleton` — `static Allocator *()`
- [ ] `RE::hkContainerHeapAllocator::Allocator::BlockAlloc` — `virtual void *(std::int32_t)`
- [ ] `RE::hkContainerHeapAllocator::Allocator::BlockFree` — `virtual void (void *, std::int32_t)`
- [ ] `RE::hkContainerHeapAllocator::Allocator::BufAlloc` — `virtual void *(std::int32_t &)`
- [ ] `RE::hkContainerHeapAllocator::Allocator::BufFree` — `virtual void (void *, std::int32_t)`
- [ ] `RE::hkContainerHeapAllocator::Allocator::GetAllocatedSize` — `virtual std::int32_t (const void *, std::int32_t) const`
- [ ] `RE::hkContainerHeapAllocator::Allocator::GetMemoryStatistics` — `virtual void (MemoryStatistics &) const`

</details>

<details>
<summary><code>RE/H/hkCriticalSection.h</code></summary>

## [`RE/H/hkCriticalSection.h`](../native/lib/commonlibf4/include/RE/H/hkCriticalSection.h)

- [ ] `Enter` — `void ()`
- [ ] `Leave` — `void ()`

</details>

<details>
<summary><code>RE/H/hkFreeListArray.h</code></summary>

## [`RE/H/hkFreeListArray.h`](../native/lib/commonlibf4/include/RE/H/hkFreeListArray.h)

- [ ] `RE::hkDefaultFreeListArrayOperations<T>::GetNext` — `static std::uint32_t (const T &)`
- [ ] `RE::hkDefaultFreeListArrayOperations<T>::SetEmpty` — `static void (T &, std::uint32_t)`

</details>

<details>
<summary><code>RE/H/hkHardwareInfo.h</code></summary>

## [`RE/H/hkHardwareInfo.h`](../native/lib/commonlibf4/include/RE/H/hkHardwareInfo.h)

- [ ] `CalcNumHardwareThreads` — `static std::int32_t ()`

</details>

<details>
<summary><code>RE/H/hkIArchive.h</code></summary>

## [`RE/H/hkIArchive.h`](../native/lib/commonlibf4/include/RE/H/hkIArchive.h)

- [ ] `IsOk` — `bool () const`

</details>

<details>
<summary><code>RE/H/hkLifoAllocator.h</code></summary>

## [`RE/H/hkLifoAllocator.h`](../native/lib/commonlibf4/include/RE/H/hkLifoAllocator.h)

- [ ] `BlockAlloc` — `virtual void *(std::int32_t)`
- [ ] `BlockFree` — `virtual void (void *, std::int32_t)`
- [ ] `BufAlloc` — `virtual void *(std::int32_t &)`
- [ ] `BufFree` — `virtual void (void *, std::int32_t)`
- [ ] `BufRealloc` — `virtual void *(void *, std::int32_t, std::int32_t &)`
- [ ] `GetAllocatedSize` — `virtual std::int32_t (const void *, std::int32_t) const`
- [ ] `GetMemoryStatistics` — `virtual void (MemoryStatistics &) const`
- [ ] `Init` — `void (hkMemoryAllocator *, hkMemoryAllocator *, hkMemoryAllocator *)`
- [ ] `Quit` — `void (hkMemoryAllocator **)`

</details>

<details>
<summary><code>RE/H/hkLocalArray.h</code></summary>

## [`RE/H/hkLocalArray.h`](../native/lib/commonlibf4/include/RE/H/hkLocalArray.h)

- [ ] `RE::hkLocalArray<T>::WasReallocated` — `hkBool () const`

</details>

<details>
<summary><code>RE/H/hkMatrix3.h</code></summary>

## [`RE/H/hkMatrix3.h`](../native/lib/commonlibf4/include/RE/H/hkMatrix3.h)

- [ ] `RE::hkMatrix3f::operator!=` — `bool (const hkMatrix3f &) const noexcept`
- [ ] `RE::hkMatrix3f::operator*` — `hkMatrix3f (const hkMatrix3f &) const noexcept`
- [ ] `RE::hkMatrix3f::operator*` — `hkMatrix3f (float) const noexcept`
- [ ] `RE::hkMatrix3f::operator==` — `bool (const hkMatrix3f &) const noexcept`
- [ ] `RE::hkMatrix3f::operator[]` — `const hkVector4f &(std::size_t) const noexcept`
- [ ] `RE::hkMatrix3f::operator[]` — `hkVector4f &(std::size_t) noexcept`

</details>

<details>
<summary><code>RE/H/hkMemoryAllocator.h</code></summary>

## [`RE/H/hkMemoryAllocator.h`](../native/lib/commonlibf4/include/RE/H/hkMemoryAllocator.h)

- [ ] `BlockAlloc` — `virtual void *(std::int32_t)`
- [ ] `BlockAllocBatch` — `virtual void (void **, std::int32_t, std::int32_t)`
- [ ] `BlockFree` — `virtual void (void *, std::int32_t)`
- [ ] `BlockFreeBatch` — `virtual void (void **, std::int32_t, std::int32_t)`
- [ ] `BufAlloc` — `virtual void *(std::int32_t &)`
- [ ] `BufFree` — `virtual void (void *, std::int32_t)`
- [ ] `BufRealloc` — `virtual void *(void *, std::int32_t, std::int32_t &)`
- [ ] `GetAllocatedSize` — `virtual std::int32_t (const void *, std::int32_t) const`
- [ ] `GetExtendedInterface` — `virtual ExtendedInterface *()`
- [ ] `GetMemoryStatistics` — `virtual void (MemoryStatistics &) const`
- [ ] `ResetPeakMemoryStatistics` — `virtual void ()`

</details>

<details>
<summary><code>RE/H/hkMemoryRouter.h</code></summary>

## [`RE/H/hkMemoryRouter.h`](../native/lib/commonlibf4/include/RE/H/hkMemoryRouter.h)

- [ ] `GetInstance` — `static hkMemoryRouter &()`
- [ ] `GetInstancePtr` — `static hkMemoryRouter *()`
- [ ] `GetStack` — `Stack &() noexcept`
- [ ] `ReplaceInstance` — `static void (hkMemoryRouter *)`
- [ ] `SetDebug` — `void (Allocator *) noexcept`
- [ ] `SetHeap` — `void (Allocator *) noexcept`
- [ ] `SetSolver` — `void (Allocator *) noexcept`
- [ ] `SetTemp` — `void (Allocator *) noexcept`

</details>

<details>
<summary><code>RE/H/hkMemorySystem.h</code></summary>

## [`RE/H/hkMemorySystem.h`](../native/lib/commonlibf4/include/RE/H/hkMemorySystem.h)

- [ ] `AdvanceFrame` — `virtual void ()`
- [ ] `GarbageCollect` — `virtual void ()`
- [ ] `GarbageCollectShared` — `virtual void ()`
- [ ] `GarbageCollectThread` — `virtual void (hkMemoryRouter &)`
- [ ] `GetAllocationCallStack` — `virtual hkResult (const void *, std::uint64_t *, std::int32_t &, std::size_t &)`
- [ ] `GetDebugInterface` — `virtual hkDebugMemorySystem *()`
- [ ] `GetHeapSoftLimit` — `virtual hkResult (std::int32_t)`
- [ ] `GetHeapSoftLimit` — `virtual std::int32_t () const`
- [ ] `GetMemorySnapshot` — `virtual hkResult (hkMemorySnapshot &) const`
- [ ] `GetMemoryStatistics` — `virtual void (MemoryStatistics &)`
- [ ] `GetUncachedLockedHeapAllocator` — `virtual hkMemoryAllocator *()`
- [ ] `HeapCanAllocTotal` — `virtual bool (std::int32_t)`
- [ ] `IsOk` — `virtual std::uint32_t () const`
- [ ] `MainInit` — `virtual hkMemoryRouter *(const FrameInfo &, hkFlags<FlagBits, std::int32_t>)`
- [ ] `MainQuit` — `virtual hkResult (hkFlags<FlagBits, std::int32_t>)`
- [ ] `PrintStatistics` — `virtual void (hkOstream &) const`
- [ ] `SetHeapScrubValues` — `virtual void (std::uint32_t, std::uint32_t)`
- [ ] `SolverCanAllocSingleBlock` — `virtual bool (std::int32_t)`
- [ ] `ThreadInit` — `virtual void (hkMemoryRouter &, const char *, hkFlags<FlagBits, std::int32_t>)`
- [ ] `ThreadQuit` — `virtual void (hkMemoryRouter &, hkFlags<FlagBits, std::int32_t>)`

</details>

<details>
<summary><code>RE/H/hkMonitorStream.h</code></summary>

## [`RE/H/hkMonitorStream.h`](../native/lib/commonlibf4/include/RE/H/hkMonitorStream.h)

- [ ] `Clear` — `void ()`
- [ ] `GetSingleton` — `static hkMonitorStream *()`
- [ ] `Reset` — `void ()`
- [ ] `Resize` — `void (const std::int32_t)`

</details>

<details>
<summary><code>RE/H/hkOArchive.h</code></summary>

## [`RE/H/hkOArchive.h`](../native/lib/commonlibf4/include/RE/H/hkOArchive.h)

- [ ] `IsOk` — `bool () const`

</details>

<details>
<summary><code>RE/H/hkPadSpu.h</code></summary>

## [`RE/H/hkPadSpu.h`](../native/lib/commonlibf4/include/RE/H/hkPadSpu.h)

- [ ] `RE::hkPadSpu<T>::operator*` — `T &() const`
- [ ] `RE::hkPadSpu<T>::operator->` — `T *() const`
- [ ] `RE::hkPadSpu<T>::operator=` — `void (T)`
- [ ] `RE::hkPadSpu<T>::val` — `T () const`

</details>

<details>
<summary><code>RE/H/hkProcess.h</code></summary>

## [`RE/H/hkProcess.h`](../native/lib/commonlibf4/include/RE/H/hkProcess.h)

- [ ] `ConsumeCommand` — `virtual void (std::uint8_t)`
- [ ] `GetConsumableCommands` — `virtual void (std::uint8_t **, std::int32_t *)`
- [ ] `GetType` — `virtual std::int64_t ()`
- [ ] `Init` — `virtual void ()`
- [ ] `IsOk` — `virtual bool ()`
- [ ] `Step` — `virtual void (float)`
- [ ] `Unk01` — `virtual void ()`

</details>

<details>
<summary><code>RE/H/hkProcessContext.h</code></summary>

## [`RE/H/hkProcessContext.h`](../native/lib/commonlibf4/include/RE/H/hkProcessContext.h)

- [ ] `GetType` — `virtual const char *()`
- [ ] `SetOwner` — `virtual void (hkVisualDebugger *)`

</details>

<details>
<summary><code>RE/H/hkProcessFactory.h</code></summary>

## [`RE/H/hkProcessFactory.h`](../native/lib/commonlibf4/include/RE/H/hkProcessFactory.h)

- [ ] `CreateProcess` — `hkProcess *(const char *, hkArray<hkProcessContext *> &)`
- [ ] `GetSingleton` — `static hkProcessFactory *()`

</details>

<details>
<summary><code>RE/H/hkRefPtr.h</code></summary>

## [`RE/H/hkRefPtr.h`](../native/lib/commonlibf4/include/RE/H/hkRefPtr.h)

- [ ] `RE::hkRefPtr<T>::get` — `T *() const noexcept`
- [ ] `RE::hkRefPtr<T>::operator bool` — `bool () const noexcept`
- [ ] `RE::hkRefPtr<T>::operator*` — `T &() const noexcept`
- [ ] `RE::hkRefPtr<T>::operator->` — `T *() const noexcept`
- [ ] `RE::hkRefPtr<T>::operator=` — `hkRefPtr<T> &(T *)`

</details>

<details>
<summary><code>RE/H/hkReferencedObject.h</code></summary>

## [`RE/H/hkReferencedObject.h`](../native/lib/commonlibf4/include/RE/H/hkReferencedObject.h)

- [ ] `AddReference` — `void ()`
- [ ] `DeleteThisReferencedObject` — `virtual void () const`
- [ ] `GetClassType` — `virtual const hkClass *() const`
- [ ] `RemoveReference` — `void ()`

</details>

<details>
<summary><code>RE/H/hkRelArray.h</code></summary>

## [`RE/H/hkRelArray.h`](../native/lib/commonlibf4/include/RE/H/hkRelArray.h)

- [ ] `RE::hkRelArray<T>::begin` — `T *()`
- [ ] `RE::hkRelArray<T>::begin` — `const T *() const`
- [ ] `RE::hkRelArray<T>::operator[]` — `T &(const std::int32_t)`
- [ ] `RE::hkRelArray<T>::operator[]` — `const T &(const std::int32_t) const`

</details>

<details>
<summary><code>RE/H/hkResult.h</code></summary>

## [`RE/H/hkResult.h`](../native/lib/commonlibf4/include/RE/H/hkResult.h)

- [ ] `operator!=` — `bool (const hkResult &) const`
- [ ] `operator=` — `hkResult &(hkResultEnum)`
- [ ] `operator==` — `bool (const hkResult &) const`

</details>

<details>
<summary><code>RE/H/hkSeekableStreamReader.h</code></summary>

## [`RE/H/hkSeekableStreamReader.h`](../native/lib/commonlibf4/include/RE/H/hkSeekableStreamReader.h)

- [ ] `Seek` — `virtual hkResult (std::int32_t, SeekWhence)`
- [ ] `Tell` — `virtual std::int32_t ()`

</details>

<details>
<summary><code>RE/H/hkSlot.h</code></summary>

## [`RE/H/hkSlot.h`](../native/lib/commonlibf4/include/RE/H/hkSlot.h)

- [ ] `matchMethod` — `virtual std::uint32_t (const void *, std::int32_t)`

</details>

<details>
<summary><code>RE/H/hkStreamReader.h</code></summary>

## [`RE/H/hkStreamReader.h`](../native/lib/commonlibf4/include/RE/H/hkStreamReader.h)

- [ ] `IsOk` — `virtual hkBool ()`
- [ ] `IsSeekTellSupported` — `virtual hkSeekableStreamReader *()`
- [ ] `Peek` — `virtual std::int32_t (void *, std::int32_t)`
- [ ] `Read` — `virtual std::int32_t (void *, std::int32_t)`
- [ ] `Skip` — `virtual std::int32_t (std::int32_t)`

</details>

<details>
<summary><code>RE/H/hkStreamWriter.h</code></summary>

## [`RE/H/hkStreamWriter.h`](../native/lib/commonlibf4/include/RE/H/hkStreamWriter.h)

- [ ] `Flush` — `virtual void ()`
- [ ] `IsBuffered` — `virtual hkBool ()`
- [ ] `IsOk` — `virtual hkBool ()`
- [ ] `Seek` — `virtual hkResult (std::int32_t, SeekWhence)`
- [ ] `SeekTellSupported` — `virtual hkBool ()`
- [ ] `Tell` — `virtual std::int32_t ()`
- [ ] `Write` — `virtual std::int32_t (const void *, std::int32_t)`

</details>

<details>
<summary><code>RE/H/hkStridedVertices.h</code></summary>

## [`RE/H/hkStridedVertices.h`](../native/lib/commonlibf4/include/RE/H/hkStridedVertices.h)

- [ ] `hkStridedVertices` — `template: void (const T *, const std::int32_t)`
- [ ] `size` — `std::int32_t () const`

</details>

<details>
<summary><code>RE/H/hkStringPtr.h</code></summary>

## [`RE/H/hkStringPtr.h`](../native/lib/commonlibf4/include/RE/H/hkStringPtr.h)

- [ ] `c_str` — `const char *() const noexcept`
- [ ] `data` — `const char *() const noexcept`
- [ ] `empty` — `bool () const noexcept`
- [ ] `length` — `size_type () const`
- [ ] `size` — `size_type () const`

</details>

<details>
<summary><code>RE/H/hkVector4.h</code></summary>

## [`RE/H/hkVector4.h`](../native/lib/commonlibf4/include/RE/H/hkVector4.h)

- [ ] `RE::hkVector4f::Dot` — `float (const hkVector4f &) const`
- [ ] `RE::hkVector4f::GetNormalized` — `hkVector4f () const`
- [ ] `RE::hkVector4f::Length` — `float () const`
- [ ] `RE::hkVector4f::Normalize` — `hkVector4f &()`
- [ ] `RE::hkVector4f::operator!=` — `bool (const hkVector4f &) const noexcept`
- [ ] `RE::hkVector4f::operator*` — `hkVector4f (const hkVector4f &) const noexcept`
- [ ] `RE::hkVector4f::operator*` — `hkVector4f (float) const noexcept`
- [ ] `RE::hkVector4f::operator*=` — `hkVector4f &(const hkVector4f &) noexcept`
- [ ] `RE::hkVector4f::operator*=` — `hkVector4f &(float) noexcept`
- [ ] `RE::hkVector4f::operator+` — `hkVector4f (const hkVector4f &) const noexcept`
- [ ] `RE::hkVector4f::operator+=` — `hkVector4f &(const hkVector4f &) noexcept`
- [ ] `RE::hkVector4f::operator+=` — `hkVector4f &(float) noexcept`
- [ ] `RE::hkVector4f::operator-` — `hkVector4f () const noexcept`
- [ ] `RE::hkVector4f::operator-` — `hkVector4f (const hkVector4f &) const noexcept`
- [ ] `RE::hkVector4f::operator-=` — `hkVector4f &(const hkVector4f &) noexcept`
- [ ] `RE::hkVector4f::operator-=` — `hkVector4f &(float) noexcept`
- [ ] `RE::hkVector4f::operator/` — `hkVector4f (const hkVector4f &) const noexcept`
- [ ] `RE::hkVector4f::operator/` — `hkVector4f (float) const noexcept`
- [ ] `RE::hkVector4f::operator/=` — `hkVector4f &(const hkVector4f &) noexcept`
- [ ] `RE::hkVector4f::operator/=` — `hkVector4f &(float) noexcept`
- [ ] `RE::hkVector4f::operator<` — `bool (const hkVector4f &) const noexcept`
- [ ] `RE::hkVector4f::operator==` — `bool (const hkVector4f &) const noexcept`
- [ ] `RE::hkVector4f::operator>` — `bool (const hkVector4f &) const noexcept`
- [ ] `RE::hkVector4f::operator[]` — `const float &(std::size_t) const noexcept`
- [ ] `RE::hkVector4f::operator[]` — `float &(std::size_t) noexcept`

</details>

<details>
<summary><code>RE/H/hkVisualDebugger.h</code></summary>

## [`RE/H/hkVisualDebugger.h`](../native/lib/commonlibf4/include/RE/H/hkVisualDebugger.h)

- [ ] `AddContext` — `void (hkProcessContext *)`
- [ ] `AddDefaultProcess` — `void (const char *)`
- [ ] `PollForNewClients` — `virtual void ()`
- [ ] `Serve` — `void (const std::uint32_t)`
- [ ] `Shutdown` — `void ()`
- [ ] `Step` — `virtual void (float)`

</details>

<details>
<summary><code>RE/H/hkVtableClassRegistry.h</code></summary>

## [`RE/H/hkVtableClassRegistry.h`](../native/lib/commonlibf4/include/RE/H/hkVtableClassRegistry.h)

- [ ] `GetSingleton` — `static hkVtableClassRegistry *()`

</details>

<details>
<summary><code>RE/H/hknpAllHitsCollector.h</code></summary>

## [`RE/H/hknpAllHitsCollector.h`](../native/lib/commonlibf4/include/RE/H/hknpAllHitsCollector.h)

- [ ] `AddHit` — `virtual void (const hknpCollisionResult &)`
- [ ] `GetHits` — `virtual const hknpCollisionResult *() const`
- [ ] `GetNumHits` — `virtual std::int32_t () const`
- [ ] `HasHit` — `virtual bool () const`
- [ ] `Reset` — `virtual void ()`

</details>

<details>
<summary><code>RE/H/hknpBSWorld.h</code></summary>

## [`RE/H/hknpBSWorld.h`](../native/lib/commonlibf4/include/RE/H/hknpBSWorld.h)

- [ ] `AccessMotion` — `hknpMotion *(hknpMotionId)`
- [ ] `ActivateBody` — `void (hknpBodyId)`
- [ ] `SetBodyAngularVelocity` — `void (hknpBodyId, const hkVector4 &)`
- [ ] `SetBodyKeyframed` — `void (hknpBodyId, RebuildCachesMode)`
- [ ] `SetBodyLinearVelocity` — `void (hknpBodyId, const hkVector4 &)`
- [ ] `SetBodyStatic` — `void (hknpBodyId, RebuildCachesMode)`
- [ ] `SetBodyVelocity` — `void (hknpBodyId, const hkVector4 &, const hkVector4 &)`

</details>

<details>
<summary><code>RE/H/hknpCapsuleShape.h</code></summary>

## [`RE/H/hknpCapsuleShape.h`](../native/lib/commonlibf4/include/RE/H/hknpCapsuleShape.h)

- [ ] `CreateCapsuleShape` — `static hknpCapsuleShape *(const hkVector4f &, const hkVector4f &, float)`
- [ ] `Init` — `void (const hkVector4f &, const hkVector4f &)`

</details>

<details>
<summary><code>RE/H/hknpClosestHitCollector.h</code></summary>

## [`RE/H/hknpClosestHitCollector.h`](../native/lib/commonlibf4/include/RE/H/hknpClosestHitCollector.h)

- [ ] `AddHit` — `virtual void (const hknpCollisionResult &)`
- [ ] `GetHits` — `virtual const hknpCollisionResult *() const`
- [ ] `GetNumHits` — `virtual std::int32_t () const`
- [ ] `HasHit` — `virtual bool () const`
- [ ] `Reset` — `virtual void ()`

</details>

<details>
<summary><code>RE/H/hknpCollisionQueryCollector.h</code></summary>

## [`RE/H/hknpCollisionQueryCollector.h`](../native/lib/commonlibf4/include/RE/H/hknpCollisionQueryCollector.h)

- [ ] `AddHit` — `virtual void (const hknpCollisionResult &)`
- [ ] `GetHits` — `virtual const hknpCollisionResult *() const`
- [ ] `GetNumHits` — `virtual std::int32_t () const`
- [ ] `HasHit` — `virtual bool () const`
- [ ] `Reset` — `virtual void ()`

</details>

<details>
<summary><code>RE/H/hknpCompoundShape.h</code></summary>

## [`RE/H/hknpCompoundShape.h`](../native/lib/commonlibf4/include/RE/H/hknpCompoundShape.h)

- [ ] `GetInstanceAabb` — `virtual void (hknpShapeInstanceId, hkAabb &) const`
- [ ] `UpdateAabb` — `virtual bool ()`

</details>

<details>
<summary><code>RE/H/hknpConvexPolytopeShape.h</code></summary>

## [`RE/H/hknpConvexPolytopeShape.h`](../native/lib/commonlibf4/include/RE/H/hknpConvexPolytopeShape.h)

- [ ] `CreateFromVerticesInternal` — `static hknpConvexPolytopeShape *(const hkStridedVertices &, const float, const BuildConfig &)`

</details>

<details>
<summary><code>RE/H/hknpConvexShape.h</code></summary>

## [`RE/H/hknpConvexShape.h`](../native/lib/commonlibf4/include/RE/H/hknpConvexShape.h)

- [ ] `CreateFromAabb` — `static hknpConvexShape *(const hkAabb &, const float, const BuildConfig &)`
- [ ] `CreateFromCylinder` — `static hknpConvexShape *(const hkVector4f &, const std::int32_t, const float, const BuildConfig &)`
- [ ] `CreateFromHalfExtents` — `static hknpConvexShape *(const hkVector4f &, const float, const BuildConfig &)`
- [ ] `CreateFromIndexedVertices` — `static hknpConvexShape *(const hkVector4f *, const std::uint16_t *, std::int32_t, const float, const BuildConfig &)`
- [ ] `CreateFromVertices` — `static hknpConvexShape *(const hkStridedVertices &, const float, const BuildConfig &)`

</details>

<details>
<summary><code>RE/H/hknpDefaultViewerColorScheme.h</code></summary>

## [`RE/H/hknpDefaultViewerColorScheme.h`](../native/lib/commonlibf4/include/RE/H/hknpDefaultViewerColorScheme.h)

- [ ] `GetBodyColor` — `virtual std::uint32_t (const hknpWorld *, hknpBodyId, hknpViewer *)`
- [ ] `IsBodyVisible` — `virtual bool (const hknpWorld *, hknpBodyId, hknpViewer *)`

</details>

<details>
<summary><code>RE/H/hknpMotionCinfo.h</code></summary>

## [`RE/H/hknpMotionCinfo.h`](../native/lib/commonlibf4/include/RE/H/hknpMotionCinfo.h)

- [ ] `InitializeAsKeyFramed` — `void (hknpBodyCinfo *, std::uint32_t)`

</details>

<details>
<summary><code>RE/H/hknpPhysicsSystem.h</code></summary>

## [`RE/H/hknpPhysicsSystem.h`](../native/lib/commonlibf4/include/RE/H/hknpPhysicsSystem.h)

- [ ] `AddToWorld` — `void (hknpWorld::AdditionMode, hkFlags<hknpWorld::AdditionFlagsEnum, std::uint8_t>, hknpActivationMode::Enum)`
- [ ] `RemoveFromWorld` — `void ()`

</details>

<details>
<summary><code>RE/H/hknpProcessContext.h</code></summary>

## [`RE/H/hknpProcessContext.h`](../native/lib/commonlibf4/include/RE/H/hknpProcessContext.h)

- [ ] `AddWorld` — `void (hknpWorld *)`
- [ ] `GetType` — `virtual const char *()`
- [ ] `SetColorScheme` — `void (hknpViewerColorScheme *)`

</details>

<details>
<summary><code>RE/H/hknpProcessContextListener.h</code></summary>

## [`RE/H/hknpProcessContextListener.h`](../native/lib/commonlibf4/include/RE/H/hknpProcessContextListener.h)

- [ ] `GetProcess` — `virtual hkProcess *()`
- [ ] `WorldAddedCallback` — `virtual void (hknpWorld *)`
- [ ] `WorldRemovedCallback` — `virtual void (hknpWorld *)`

</details>

<details>
<summary><code>RE/H/hknpShape.h</code></summary>

## [`RE/H/hknpShape.h`](../native/lib/commonlibf4/include/RE/H/hknpShape.h)

- [ ] `BuildMassProperties` — `virtual void (const MassConfig &, hkDiagonalizedMassProperties &) const`
- [ ] `BuildSurfaceGeometry` — `virtual hkResult (const BuildSurfaceGeometryConfig &, hkGeometry *) const`
- [ ] `CalcAabb` — `virtual void (const hkTransformf &, hkAabb &) const`
- [ ] `CalcMinAngleBetweenFaces` — `virtual float () const`
- [ ] `CalcSize` — `virtual std::int32_t () const`
- [ ] `CastRayImpl` — `virtual void (hknpCollisionQueryContext *, const hknpRayCastQuery &, const hknpQueryFilterData &, const hknpShapeQueryInfo &, hknpCollisionQueryCollector *) const`
- [ ] `CheckConsistency` — `virtual void () const`
- [ ] `ConvertVertexIdsToVertices` — `virtual void (const std::uint8_t *, std::int32_t, hkcdVertex *) const`
- [ ] `CreateShapeKeyMask` — `virtual hknpShapeKeyMask *() const`
- [ ] `GetFaceInfo` — `virtual void (std::int32_t, hkVector4f &, std::int32_t &) const`
- [ ] `GetFaceVertices` — `virtual std::int32_t (std::int32_t, hkVector4f &, hkcdVertex *) const`
- [ ] `GetLeafShapes` — `virtual std::int32_t (const std::uint32_t *, std::int32_t, hknpShapeCollector *) const`
- [ ] `GetMutationSignals` — `virtual hknpShapeSignals *()`
- [ ] `GetNumberOfFaces` — `virtual std::int32_t () const`
- [ ] `GetNumberOfSupportVertices` — `virtual std::int32_t () const`
- [ ] `GetShapeKeys` — `virtual std::int32_t (std::uint32_t *, std::int32_t, std::uint32_t, const GetShapeKeysConfig &) const`
- [ ] `GetSignedDistanceContacts` — `virtual std::int32_t (const hknpCdBody &, float, std::int32_t, hkBlockStream<SdfContactPoint>::Writer &) const`
- [ ] `GetSignedDistances` — `virtual void (const SdfQuery &, SdfContactPoint *) const`
- [ ] `GetSupportVertices` — `virtual const hkcdVertex *(hkcdVertex *, std::int32_t) const`
- [ ] `GetSupportingFace` — `virtual std::int32_t (hkVector4f &, hkVector4f &, const hkcdGsk::Cache *, bool, std::uint32_t, hkVector4f &, std::int32_t &) const`
- [ ] `GetSupportingVertex` — `virtual void (const hkVector4f &, hkcdVertex *) const`
- [ ] `GetType` — `virtual hknpShapeType::Enum () const`
- [ ] `QueryAabbImpl` — `virtual void (hknpCollisionQueryContext *, const hknpAabbQuery &, const hknpShapeQueryInfo &, const hknpQueryFilterData &, const hknpShapeQueryInfo &, hkArray<std::uint32_t, hkContainerHeapAllocator> *, hkAabb *) const`
- [ ] `QueryAabbImpl` — `virtual void (hknpCollisionQueryContext *, const hknpAabbQuery &, const hknpShapeQueryInfo &, const hknpQueryFilterData &, const hknpShapeQueryInfo &, hknpCollisionQueryCollector *, hkAabb *) const`
- [ ] `QueryPointImpl` — `virtual void (hknpCollisionQueryContext *, const hknpPointQuery &, const hknpQueryFilterData &, const hknpShapeQueryInfo &, hknpCollisionQueryCollector *) const`
- [ ] `SelectLevelOfDetail` — `virtual std::int32_t (const hknpSolverInfo &, const hknpCdBody &, std::int32_t) const`

</details>

<details>
<summary><code>RE/H/hknpSphereShape.h</code></summary>

## [`RE/H/hknpSphereShape.h`](../native/lib/commonlibf4/include/RE/H/hknpSphereShape.h)

- [ ] `CreateSphereShape` — `static hknpSphereShape *(const hkVector4f &, float)`

</details>

<details>
<summary><code>RE/H/hknpTriangleShape.h</code></summary>

## [`RE/H/hknpTriangleShape.h`](../native/lib/commonlibf4/include/RE/H/hknpTriangleShape.h)

- [ ] `CreateEmptyTriangleShape` — `static hknpTriangleShape *(const float)`
- [ ] `CreateTriangleShape` — `static hknpTriangleShape *(const hkVector4f &, const hkVector4f &, const hkVector4f &, const float)`
- [ ] `SetVertices` — `void (const hkVector4f &, const hkVector4f &, const hkVector4f &)`

</details>

<details>
<summary><code>RE/H/hknpViewer.h</code></summary>

## [`RE/H/hknpViewer.h`](../native/lib/commonlibf4/include/RE/H/hknpViewer.h)

- [ ] `OnSetViewerSpecificBody` — `virtual void ()`

</details>

<details>
<summary><code>RE/H/hknpViewerColorScheme.h</code></summary>

## [`RE/H/hknpViewerColorScheme.h`](../native/lib/commonlibf4/include/RE/H/hknpViewerColorScheme.h)

- [ ] `GetBodyColor` — `virtual std::uint32_t (const hknpWorld *, hknpBodyId, hknpViewer *)`
- [ ] `IsBodyVisible` — `virtual bool (const hknpWorld *, hknpBodyId, hknpViewer *)`

</details>

<details>
<summary><code>RE/H/hknpWorld.h</code></summary>

## [`RE/H/hknpWorld.h`](../native/lib/commonlibf4/include/RE/H/hknpWorld.h)

- [ ] `AddBodies` — `void (hknpBodyId *, std::uint32_t, AdditionMode, hkFlags<AdditionFlagsEnum, std::uint8_t>)`
- [ ] `CreateBody` — `hknpBodyId &(const hknpBodyCinfo &, AdditionMode, hkFlags<AdditionFlagsEnum, std::uint8_t>)`
- [ ] `CreateMotion` — `hknpMotionId &(const hknpMotionCinfo &)`
- [ ] `DisableBodyFlags` — `void (hknpBodyId, hknpCollisionFlags, RebuildCachesMode)`
- [ ] `EnableBodyFlags` — `void (hknpBodyId, hknpCollisionFlags, RebuildCachesMode)`
- [ ] `GetActionManager` — `hknpActionManager *()`
- [ ] `SetBodyCollisionFilterInfo` — `void (hknpBodyId, std::uint32_t, RebuildCachesMode)`
- [ ] `SetBodyMotion` — `void (hknpBodyId, hknpMotionId, RebuildCachesMode)`

</details>

<details>
<summary><code>RE/I/IAnimationGraphManagerHolder.h</code></summary>

## [`RE/I/IAnimationGraphManagerHolder.h`](../native/lib/commonlibf4/include/RE/I/IAnimationGraphManagerHolder.h)

- [ ] `ConstructAnimationGraph` — `virtual bool (BSTSmartPointer<BShkbAnimationGraph> &)`
- [ ] `CreateAnimationChannels` — `virtual bool (BSScrapArray<BSTSmartPointer<BSAnimationGraphChannel>> &)`
- [ ] `DoFailedToLoadGraph` — `virtual void () const`
- [ ] `EventSuccessfullyProcessed` — `virtual void ()`
- [ ] `GetAnimationGraphManagerImpl` — `virtual bool (BSTSmartPointer<BSAnimationGraphManager> &) const`
- [ ] `GetGraphVariableCacheSize` — `virtual std::uint32_t () const`
- [ ] `GetGraphVariableImpl` — `virtual bool (std::uint32_t, bool &) const`
- [ ] `GetGraphVariableImpl` — `virtual bool (std::uint32_t, float &) const`
- [ ] `GetGraphVariableImpl` — `virtual bool (std::uint32_t, std::int32_t &) const`
- [ ] `GetGraphVariableImplBool` — `virtual bool (const BSFixedString &, bool &) const`
- [ ] `GetGraphVariableImplFloat` — `virtual bool (const BSFixedString &, float &) const`
- [ ] `GetGraphVariableImplInt` — `virtual bool (const BSFixedString &, std::int32_t &) const`
- [ ] `InitializeAnimationGraphVariables` — `virtual bool (const BSTSmartPointer<BShkbAnimationGraph> &) const`
- [ ] `ModifyInitialAnimationStateImpl` — `virtual void (const bool)`
- [ ] `NotifyAnimationGraphImpl` — `virtual bool (const BSFixedString &)`
- [ ] `PopulateGraphNodesToTarget` — `virtual bool (BSScrapArray<NiAVObject *> &) const`
- [ ] `PostChangeAnimationManager` — `virtual void (const BSTSmartPointer<BSAnimationGraphManager> &, const BSTSmartPointer<BSAnimationGraphManager> &)`
- [ ] `PostCreateAnimationGraphManager` — `virtual void (BSTSmartPointer<BSAnimationGraphManager> &)`
- [ ] `PostLoadAnimationGraphManager` — `virtual void (const BSTSmartPointer<BSAnimationGraphManager> &)`
- [ ] `PostUpdateAnimationGraphManager` — `virtual void (const BSTSmartPointer<BSAnimationGraphManager> &) const`
- [ ] `PreLoadAnimationGraphManager` — `virtual void (const BSTSmartPointer<BSAnimationGraphManager> &)`
- [ ] `PreUpdateAnimationGraphManager` — `virtual void (const BSTSmartPointer<BSAnimationGraphManager> &) const`
- [ ] `RevertAnimationGraphManager` — `bool (bool)`
- [ ] `SetAnimationGraphManagerImpl` — `virtual bool (const BSTSmartPointer<BSAnimationGraphManager> &)`
- [ ] `SetGraphVariableBool` — `bool (const BSFixedString &, bool)`
- [ ] `SetGraphVariableFloat` — `bool (const BSFixedString &, float)`
- [ ] `SetGraphVariableInt` — `bool (const BSFixedString &, int)`
- [ ] `SetupAnimEventSinks` — `virtual bool (const BSTSmartPointer<BShkbAnimationGraph> &)`
- [ ] `ShouldUpdateAnimation` — `virtual bool ()`

</details>

<details>
<summary><code>RE/I/IDEvent.h</code></summary>

## [`RE/I/IDEvent.h`](../native/lib/commonlibf4/include/RE/I/IDEvent.h)

- [ ] `HasIDCode` — `virtual bool () const`
- [ ] `QDisabled` — `const bool () const noexcept`
- [ ] `QIDCode` — `const std::uint32_t () const noexcept`
- [ ] `QRawUserEvent` — `const BSFixedString &() const noexcept`
- [ ] `QUserEvent` — `virtual const BSFixedString &() const`

</details>

<details>
<summary><code>RE/I/IEventCallback.h</code></summary>

## [`RE/I/IEventCallback.h`](../native/lib/commonlibf4/include/RE/I/IEventCallback.h)

- [ ] `RE::REFREventCallbacks::IEventCallback::GetType` — `virtual const BSFixedString *()`
- [ ] `RE::REFREventCallbacks::IEventCallback::Load` — `virtual bool (const BSStorage &)`
- [ ] `RE::REFREventCallbacks::IEventCallback::Save` — `virtual bool (BSStorage &)`
- [ ] `RE::REFREventCallbacks::IEventCallback::operator()` — `virtual void ()`

</details>

<details>
<summary><code>RE/I/IFormFactory.h</code></summary>

## [`RE/I/IFormFactory.h`](../native/lib/commonlibf4/include/RE/I/IFormFactory.h)

- [ ] `DoCreate` — `virtual TESForm *()`
- [ ] `GetFormFactories` — `static auto () -> std::span<IFormFactory *, std::to_underlying(ENUM_FORM_ID::kTotal)>`
- [ ] `GetFormID` — `virtual ENUM_FORM_ID () const`
- [ ] `GetFormName` — `virtual const char *() const`
- [ ] `GetObjectCategory` — `virtual OBJECT_CATEGORY_TYPE () const`
- [ ] `GetObjectName` — `virtual const char *() const`
- [ ] `GetObjectType` — `virtual OBJECT_TYPE () const`
- [ ] `GetPropertyBridge` — `virtual BGSMod::Property::BridgeI *() const`

</details>

<details>
<summary><code>RE/I/IKeywordFormBase.h</code></summary>

## [`RE/I/IKeywordFormBase.h`](../native/lib/commonlibf4/include/RE/I/IKeywordFormBase.h)

- [ ] `CollectAllKeywords` — `virtual void (BSScrapArray<const BGSKeyword *> &, const TBO_InstanceData *) const`
- [ ] `HasKeyword` — `virtual bool (const BGSKeyword *, const TBO_InstanceData *) const`

</details>

<details>
<summary><code>RE/I/IMemoryHeap.h</code></summary>

## [`RE/I/IMemoryHeap.h`](../native/lib/commonlibf4/include/RE/I/IMemoryHeap.h)

- [ ] `Allocate` — `virtual void *(std::size_t, std::uint32_t)`
- [ ] `AllocateAlignImpl` — `virtual void *(std::size_t, std::uint32_t)`
- [ ] `ContainsBlockImpl` — `virtual bool (const void *) const`
- [ ] `Deallocate` — `virtual void (void *, std::uint32_t)`
- [ ] `DeallocateAlignImpl` — `virtual void (void *&)`
- [ ] `GetHeapStats` — `virtual void (HeapStats *, bool)`
- [ ] `GetName` — `virtual const char *() const`
- [ ] `GetPageSize` — `virtual std::uint32_t () const`
- [ ] `PointerInHeap` — `virtual bool (const void *) const`
- [ ] `ShouldTrySmallBlockPools` — `virtual bool (std::size_t, MEM_CONTEXT)`
- [ ] `TotalSize` — `virtual std::size_t (const void *) const`

</details>

<details>
<summary><code>RE/I/IMemoryStore.h</code></summary>

## [`RE/I/IMemoryStore.h`](../native/lib/commonlibf4/include/RE/I/IMemoryStore.h)

- [ ] `AllocateAlignImpl` — `virtual void *(std::size_t, std::uint32_t)`
- [ ] `DeallocateAlignImpl` — `virtual void (void *&)`
- [ ] `TryAllocateImpl` — `virtual void *(std::size_t, std::uint32_t)`

</details>

<details>
<summary><code>RE/I/IMemoryStoreBase.h</code></summary>

## [`RE/I/IMemoryStoreBase.h`](../native/lib/commonlibf4/include/RE/I/IMemoryStoreBase.h)

- [ ] `ContainsBlockImpl` — `virtual bool (const void *) const`
- [ ] `GetMemoryStats` — `virtual void (MemoryStats *)`
- [ ] `Size` — `virtual std::size_t (const void *) const`

</details>

<details>
<summary><code>RE/I/IMenu.h</code></summary>

## [`RE/I/IMenu.h`](../native/lib/commonlibf4/include/RE/I/IMenu.h)

- [ ] `AdvanceMovie` — `virtual void (float, std::uint64_t)`
- [ ] `AdvancesUnderPauseMenu` — `bool () const noexcept`
- [ ] `AssignsCursorToRenderer` — `bool () const noexcept`
- [ ] `CacheShaderFXQuadsForRenderer_Impl` — `virtual bool ()`
- [ ] `CanAdvanceMovie` — `virtual bool (bool)`
- [ ] `CanHandleWhenDisabled` — `virtual bool (const ButtonEvent *)`
- [ ] `DoAdvanceMovie` — `void (float)`
- [ ] `IsMenuDisplayEnabled` — `bool () const noexcept`
- [ ] `OnAddedToMenuStack` — `virtual void ()`
- [ ] `OnButtonEvent` — `virtual void (const ButtonEvent *)`
- [ ] `OnButtonEventRelease` — `virtual bool (const BSFixedString &)`
- [ ] `OnMenuDisplayStateChanged` — `virtual void ()`
- [ ] `OnMenuStackChanged` — `virtual void (const BSFixedString &, bool)`
- [ ] `OnRemovedFromMenuStack` — `virtual void ()`
- [ ] `OnSetSafeRect` — `void ()`
- [ ] `OnStack` — `bool () const noexcept`
- [ ] `PassesRenderConditionText` — `virtual bool (MENU_RENDER_CONTEXT, const BSFixedString &) const`
- [ ] `PostDisplay` — `virtual void ()`
- [ ] `PreDisplay` — `virtual void ()`
- [ ] `ProcessMessage` — `virtual UI_MESSAGE_RESULTS (UIMessage &)`
- [ ] `ProcessScaleformEvent` — `UI_MESSAGE_RESULTS (Scaleform::GFx::Movie *, const IUIMessageData *)`
- [ ] `RefreshPlatform` — `void ()`
- [ ] `RendersUnderPauseMenu` — `bool () const noexcept`
- [ ] `SetIsTopButtonBar` — `virtual void (bool)`
- [ ] `SetMenuCodeObject` — `void (Scaleform::GFx::Movie &, std::string_view)`
- [ ] `SetViewportRect` — `virtual void (const NiRect<float> &)`
- [ ] `ShouldHandleEvent` — `virtual bool (const InputEvent *)`
- [ ] `TransferCachedShaderFXQuadsForRenderer` — `virtual void (const BSFixedString &)`
- [ ] `UpdateFlag` — `void (UI_MENU_FLAGS, bool) noexcept`
- [ ] `UsesCursor` — `bool () const noexcept`

</details>

<details>
<summary><code>RE/I/IMessageBoxCallback.h</code></summary>

## [`RE/I/IMessageBoxCallback.h`](../native/lib/commonlibf4/include/RE/I/IMessageBoxCallback.h)

- [ ] `operator()` — `virtual void (std::uint8_t)`

</details>

<details>
<summary><code>RE/I/IMovementPlayerControls.h</code></summary>

## [`RE/I/IMovementPlayerControls.h`](../native/lib/commonlibf4/include/RE/I/IMovementPlayerControls.h)

- [ ] `GetControllerOutput` — `virtual void (std::uint32_t, PlayerControlsMovementData &)`

</details>

<details>
<summary><code>RE/I/IMovementPlayerControlsFilter.h</code></summary>

## [`RE/I/IMovementPlayerControlsFilter.h`](../native/lib/commonlibf4/include/RE/I/IMovementPlayerControlsFilter.h)

- [ ] `DampenInput` — `virtual bool (float &, float &) const`
- [ ] `DampenRotationInput` — `virtual bool () const`
- [ ] `FilterControllerOutput` — `virtual void (const MovementData &, MovementData &, float) const`
- [ ] `FilterDampenedOutput` — `virtual void (const MovementData &, MovementData &) const`
- [ ] `ForceWalkBeforeRun` — `virtual bool () const`
- [ ] `GetNormalizedAngleAccelerationMultiplier` — `virtual float () const`
- [ ] `IsInCombatStance` — `virtual bool () const`
- [ ] `IsInThirdPerson` — `virtual bool () const`
- [ ] `ShouldPlayLargeDeltas` — `virtual bool () const`

</details>

<details>
<summary><code>RE/I/IMovementState.h</code></summary>

## [`RE/I/IMovementState.h`](../native/lib/commonlibf4/include/RE/I/IMovementState.h)

- [ ] `DoCanRotate` — `virtual bool () const`
- [ ] `DoGetAnimationSpeed` — `virtual float () const`
- [ ] `DoGetCharacterState` — `virtual CHARACTER_STATE () const`
- [ ] `DoGetCollisionFilter` — `virtual std::uint32_t () const`
- [ ] `DoGetCurrentMaxSpeeds` — `virtual bool (Movement::MaxSpeeds &) const`
- [ ] `DoGetCurrentSpeed` — `virtual float () const`
- [ ] `DoGetDefaultMovementParameters` — `virtual const IMovementParameters &() const`
- [ ] `DoGetEulerAngles` — `virtual void (NiPoint3 &) const`
- [ ] `DoGetFaceTargetAllowRoll` — `virtual bool () const`
- [ ] `DoGetFaceTargetSource` — `virtual void (NiPoint3 &, NiPoint3 &) const`
- [ ] `DoGetFlightAngleGain` — `virtual float () const`
- [ ] `DoGetLocation` — `virtual void (NiPoint3 &) const`
- [ ] `DoGetLookingHeight` — `virtual float () const`
- [ ] `DoGetLookingLocation` — `virtual void (NiPoint3 &) const`
- [ ] `DoGetMaxAngles` — `virtual void (NiPoint3 &) const`
- [ ] `DoGetMovementHeight` — `virtual float () const`
- [ ] `DoGetMovementLength` — `virtual float () const`
- [ ] `DoGetMovementPitch` — `virtual float () const`
- [ ] `DoGetMovementRadius` — `virtual float () const`
- [ ] `DoGetMovementRotation` — `virtual void (NiPoint3 &) const`
- [ ] `DoGetMovementSpeed` — `virtual float () const`
- [ ] `DoGetMovementWidth` — `virtual float () const`
- [ ] `DoGetNumericID` — `virtual std::uint32_t () const`
- [ ] `DoGetPathingLocation` — `virtual void (BSPathingLocation &) const`
- [ ] `DoGetPathingRadius` — `virtual float () const`
- [ ] `DoGetRotationSpeed` — `virtual void (NiPoint3 &) const`
- [ ] `DoGetSprinting` — `virtual bool () const`
- [ ] `DoGetUseVelocityObstacles` — `virtual bool () const`
- [ ] `DoIsHovering` — `virtual bool () const`
- [ ] `DoMakeDefaultMovementParameters` — `virtual bool (BSTSmartPointer<IMovementParameters> &) const`
- [ ] `DoShouldDecelerateToStop` — `virtual bool (float, float &) const`
- [ ] `DoUpdatePathingRequest` — `virtual bool (const BSTSmartPointer<BSPathingRequest> &) const`

</details>

<details>
<summary><code>RE/I/IPathFollowerState.h</code></summary>

## [`RE/I/IPathFollowerState.h`](../native/lib/commonlibf4/include/RE/I/IPathFollowerState.h)

- [ ] `LoadGame` — `virtual void (BSPathingStreamRead *, const ICheckEndReachedFunctorMapper *)`
- [ ] `SaveGame` — `virtual void (BSPathingStreamWrite *, const ICheckEndReachedFunctorMapper *)`
- [ ] `Update` — `virtual IPathFollowerState::PATH_FOLLOWER_STATE_RESULT (const PathFollowerStateUpdateData *, MovementPlannerAgentReturnDataSmallDelta *, MovementTweenerAgentOutputData *)`

</details>

<details>
<summary><code>RE/I/IPipboyThrottledValue.h</code></summary>

## [`RE/I/IPipboyThrottledValue.h`](../native/lib/commonlibf4/include/RE/I/IPipboyThrottledValue.h)

- [ ] `Update` — `void *()`

</details>

<details>
<summary><code>RE/I/IPostAnimationChannelUpdateFunctor.h</code></summary>

## [`RE/I/IPostAnimationChannelUpdateFunctor.h`](../native/lib/commonlibf4/include/RE/I/IPostAnimationChannelUpdateFunctor.h)

- [ ] `DoPostAnimationChannelUpdate` — `virtual void ()`

</details>

<details>
<summary><code>RE/I/IRendererResourceManager.h</code></summary>

## [`RE/I/IRendererResourceManager.h`](../native/lib/commonlibf4/include/RE/I/IRendererResourceManager.h)

- [ ] `ApplyMaterials` — `virtual void (NiAVObject *)`
- [ ] `ConvertBSTriShapeToBSDynamicTriShape` — `virtual void (NiNode *, NiDefaultAVObjectPalette *)`
- [ ] `CreateDefaultEffectShaderProperty` — `virtual NiShadeProperty *(bool, bool)`
- [ ] `CreateDynamicLineShape` — `virtual BSDynamicLines *(std::uint32_t, std::uint32_t, std::uint16_t *, std::uint32_t, NiPoint3 *, NiPoint2 *, NiColorA *, NiPoint3 *, NiPoint3 *, NiPoint3 *, NiColorA *, NiColorA *, std::uint8_t *, NiColorA *, NiColorA *, float *)`
- [ ] `CreateDynamicLineShape` — `virtual BSDynamicLines *(std::uint32_t, std::uint32_t, std::uint32_t, NiPoint3 *, NiPoint2 *, NiColorA *, std::uint16_t *)`
- [ ] `CreateDynamicLineShape` — `virtual void *(NiStream *, std::uint64_t, std::uint32_t, std::uint32_t)`
- [ ] `CreateDynamicTriShape` — `virtual BSDynamicTriShape *(std::uint32_t, std::uint32_t, std::uint16_t *, std::uint32_t, NiPoint3 *, NiPoint2 *, NiColorA *, NiPoint3 *, NiPoint3 *, NiPoint3 *, NiColorA *, NiColorA *, std::uint8_t *, NiColorA *, NiColorA *, float *)`
- [ ] `CreateDynamicTriShape` — `virtual BSDynamicTriShape *(std::uint32_t, std::uint32_t, std::uint32_t, NiPoint3 *, NiPoint2 *, NiColorA *, std::uint16_t *)`
- [ ] `CreateLineShape` — `virtual BSLines *(std::uint32_t, std::uint16_t *, std::uint32_t, NiPoint3 *, NiPoint2 *, NiColorA *, NiPoint3 *, NiPoint3 *, NiPoint3 *, NiColorA *, NiColorA *, std::uint8_t *, NiColorA *, NiColorA *, float *)`
- [ ] `CreateMeshLODTriShape` — `virtual BSMeshLODTriShape *(BSTriShape *, std::uint32_t *, std::uint32_t)`
- [ ] `CreateMeshLODTriShape` — `virtual BSMeshLODTriShape *(std::uint32_t *, std::uint32_t, std::uint64_t, std::uint32_t, std::uint32_t, void *)`
- [ ] `CreateParticleShape` — `virtual void *()`
- [ ] `CreateStreamingTexture` — `virtual void (NiTexture *, const void *, void *)`
- [ ] `CreateStreamingTextureArraySlice` — `virtual bool (NiTexture *, const void *, void *, std::uint32_t)`
- [ ] `CreateSubIndexTriShape` — `virtual BSSubIndexTriShape *(std::uint32_t, std::uint32_t, std::uint16_t *, std::uint32_t, NiPoint3 *, NiPoint2 *, NiColorA *, NiPoint3 *, NiPoint3 *, NiPoint3 *, NiColorA *, NiColorA *, std::uint8_t *, NiColorA *, NiColorA *, float *)`
- [ ] `CreateTangentSpace` — `virtual void (std::uint32_t, std::uint16_t *, std::uint32_t, NiPoint3 *, NiPoint2 *, NiPoint3 *, NiPoint3 *, NiPoint3 *)`
- [ ] `CreateTriShape` — `virtual BSTriShape *(std::uint32_t, std::uint16_t *, std::uint32_t, NiPoint3 *, NiPoint2 *, NiColorA *, NiPoint3 *, NiPoint3 *, NiPoint3 *, NiColorA *, NiColorA *, std::uint8_t *, NiColorA *, NiColorA *, float *, bool)`
- [ ] `CreateTriShape` — `virtual BSTriShape *(std::uint32_t, std::uint32_t, NiPoint3 *, NiPoint2 *, NiColorA *, std::uint16_t *)`
- [ ] `CreateTriShape` — `virtual void *(NiStream *, std::uint64_t, std::uint32_t, std::uint32_t, char **)`
- [ ] `CreateTriShapeRendererData` — `virtual void *(void *, std::uint64_t, std::uint16_t *, std::uint32_t)`
- [ ] `CreateVertexBuffer` — `virtual void *(std::uint32_t *, void *, std::uint32_t, std::uint64_t)`
- [ ] `DecRefDynamicLines` — `virtual void (void *)`
- [ ] `DecRefDynamicTriShape` — `virtual void (void *)`
- [ ] `DecRefLines` — `virtual void (void *)`
- [ ] `DecRefParticleShape` — `virtual void (void *)`
- [ ] `DecRefTexture` — `virtual void (BSGraphics::Texture *)`
- [ ] `DecRefTriShape` — `virtual void (void *)`
- [ ] `DecRefVertexBuffer` — `virtual void (void *)`
- [ ] `FindIntersectionsTriShapeFastPath` — `virtual bool (const NiPoint3 *, const NiPoint3 *, NiPick *, BSTriShape *)`
- [ ] `FinishStreamingTexture` — `virtual void (NiTexture *)`
- [ ] `FinishStreamingTextureUpgade` — `virtual void (NiTexture *)`
- [ ] `GetCameraVectors` — `virtual void (NiPoint3 *, NiPoint3 *, NiPoint3 *)`
- [ ] `GetFadeNodeSettings` — `virtual void (FadeNodeSettings *)`
- [ ] `GetShaderFrameCount` — `virtual float ()`
- [ ] `GetShaderTimerDelta` — `virtual float ()`
- [ ] `GetTextureFormat` — `virtual std::uint32_t (NiTexture *)`
- [ ] `GetTextureWidthHeight` — `virtual void (NiTexture *, std::uint32_t *, std::uint32_t *)`
- [ ] `IncRefDynamicLines` — `virtual void (void *)`
- [ ] `IncRefDynamicTriShape` — `virtual void (void *)`
- [ ] `IncRefLines` — `virtual void (void *)`
- [ ] `IncRefParticleShape` — `virtual void (void *)`
- [ ] `IncRefTexture` — `virtual void (BSGraphics::Texture *)`
- [ ] `IncRefTriShape` — `virtual void (void *)`
- [ ] `LoadTexture` — `virtual void (NiTexture *)`
- [ ] `LoadUpgradeTextureData` — `virtual void (NiTexture *)`
- [ ] `ReadStreamingTextureData` — `virtual bool (NiTexture *, void *)`
- [ ] `ReadStreamingTextureDataToArraySlice` — `virtual bool (NiTexture *, void *, std::uint32_t)`
- [ ] `SetTriShapeStreamDynamicFlags` — `virtual void (std::uint32_t)`
- [ ] `UpdateIndexBufferForInstancing` — `virtual std::uint32_t (BSMultiStreamInstanceTriShape *, std::uint32_t)`
- [ ] `UpdateStreamingTextureToDesiredMipLevel` — `virtual bool (NiTexture *, std::uint32_t *, void *, void *)`
- [ ] `UpdateTextureToDesiredMipLevel` — `virtual bool (NiTexture *, std::uint32_t *)`

</details>

<details>
<summary><code>RE/I/IUIMessageData.h</code></summary>

## [`RE/I/IUIMessageData.h`](../native/lib/commonlibf4/include/RE/I/IUIMessageData.h)

- [ ] `QData` — `virtual IUIMessageData *()`
- [ ] `QData` — `virtual const IUIMessageData *() const`

</details>

<details>
<summary><code>RE/I/ImageSpaceEffect.h</code></summary>

## [`RE/I/ImageSpaceEffect.h`](../native/lib/commonlibf4/include/RE/I/ImageSpaceEffect.h)

- [ ] `BorrowTextures` — `virtual void (ImageSpaceEffectParam *)`
- [ ] `Dispatch` — `virtual void (ImageSpaceEffectParam *, bool, std::uint32_t, EffectDesc *)`
- [ ] `IsActive` — `virtual bool ()`
- [ ] `Render` — `virtual void (BSTriShape *, ImageSpaceEffectParam *)`
- [ ] `RestoreRenderStates` — `virtual bool (ImageSpaceEffectParam *)`
- [ ] `ReturnTextures` — `virtual void ()`
- [ ] `SetRenderStates` — `virtual bool (ImageSpaceEffectParam *)`
- [ ] `Setup` — `virtual void (ImageSpaceManager *, ImageSpaceEffectParam *)`
- [ ] `Shutdown` — `virtual void ()`
- [ ] `UpdateComputeShaderParam` — `virtual void (std::uint32_t)`
- [ ] `UpdateParams` — `virtual bool (ImageSpaceEffectParam *)`

</details>

<details>
<summary><code>RE/I/ImageSpaceEffectBokehDepthOfField.h</code></summary>

## [`RE/I/ImageSpaceEffectBokehDepthOfField.h`](../native/lib/commonlibf4/include/RE/I/ImageSpaceEffectBokehDepthOfField.h)

- [ ] `IsActive` — `virtual bool ()`
- [ ] `Render` — `virtual void (BSTriShape *, ImageSpaceEffectParam *)`
- [ ] `Setup` — `virtual void (ImageSpaceManager *, ImageSpaceEffectParam *)`

</details>

<details>
<summary><code>RE/I/ImageSpaceEffectDepthOfField.h</code></summary>

## [`RE/I/ImageSpaceEffectDepthOfField.h`](../native/lib/commonlibf4/include/RE/I/ImageSpaceEffectDepthOfField.h)

- [ ] `BorrowTextures` — `virtual void (ImageSpaceEffectParam *)`
- [ ] `IsActive` — `virtual bool ()`
- [ ] `ReturnTextures` — `virtual void ()`
- [ ] `Setup` — `virtual void (ImageSpaceManager *, ImageSpaceEffectParam *)`
- [ ] `UpdateParams` — `virtual bool (ImageSpaceEffectParam *)`

</details>

<details>
<summary><code>RE/I/ImageSpaceEffectFullScreenBlur.h</code></summary>

## [`RE/I/ImageSpaceEffectFullScreenBlur.h`](../native/lib/commonlibf4/include/RE/I/ImageSpaceEffectFullScreenBlur.h)

- [ ] `BorrowTextures` — `virtual void (ImageSpaceEffectParam *)`
- [ ] `GetDisable` — `static bool *()`
- [ ] `IsActive` — `virtual bool ()`
- [ ] `Render` — `virtual void (BSTriShape *, ImageSpaceEffectParam *)`
- [ ] `ReturnTextures` — `virtual void ()`
- [ ] `Setup` — `virtual void (ImageSpaceManager *, ImageSpaceEffectParam *)`
- [ ] `UpdateParams` — `virtual bool (ImageSpaceEffectParam *)`

</details>

<details>
<summary><code>RE/I/ImageSpaceEffectGetHit.h</code></summary>

## [`RE/I/ImageSpaceEffectGetHit.h`](../native/lib/commonlibf4/include/RE/I/ImageSpaceEffectGetHit.h)

- [ ] `BorrowTextures` — `virtual void (ImageSpaceEffectParam *)`
- [ ] `GetDisable` — `static bool *()`
- [ ] `IsActive` — `virtual bool ()`
- [ ] `Render` — `virtual void (BSTriShape *, ImageSpaceEffectParam *)`
- [ ] `ReturnTextures` — `virtual void ()`
- [ ] `Setup` — `virtual void (ImageSpaceManager *, ImageSpaceEffectParam *)`
- [ ] `UpdateParams` — `virtual bool (ImageSpaceEffectParam *)`

</details>

<details>
<summary><code>RE/I/ImageSpaceEffectHDR.h</code></summary>

## [`RE/I/ImageSpaceEffectHDR.h`](../native/lib/commonlibf4/include/RE/I/ImageSpaceEffectHDR.h)

- [ ] `GetUsePipboyScreenMask` — `static bool *()`
- [ ] `Render` — `virtual void (BSTriShape *, ImageSpaceEffectParam *)`
- [ ] `Setup` — `virtual void (ImageSpaceManager *, ImageSpaceEffectParam *)`
- [ ] `Shutdown` — `virtual void ()`
- [ ] `UpdateParams` — `virtual bool (ImageSpaceEffectParam *)`

</details>

<details>
<summary><code>RE/I/ImageSpaceEffectMotionBlur.h</code></summary>

## [`RE/I/ImageSpaceEffectMotionBlur.h`](../native/lib/commonlibf4/include/RE/I/ImageSpaceEffectMotionBlur.h)

- [ ] `IsActive` — `virtual bool ()`
- [ ] `Setup` — `virtual void (ImageSpaceManager *, ImageSpaceEffectParam *)`
- [ ] `UpdateParams` — `virtual bool (ImageSpaceEffectParam *)`

</details>

<details>
<summary><code>RE/I/ImageSpaceEffectPipboyScreen.h</code></summary>

## [`RE/I/ImageSpaceEffectPipboyScreen.h`](../native/lib/commonlibf4/include/RE/I/ImageSpaceEffectPipboyScreen.h)

- [ ] `GetPowerArmorPipboy` — `static bool *()`
- [ ] `ReturnTextures` — `virtual void ()`
- [ ] `Setup` — `virtual void (ImageSpaceManager *, ImageSpaceEffectParam *)`
- [ ] `UpdateParams` — `virtual bool (ImageSpaceEffectParam *)`

</details>

<details>
<summary><code>RE/I/ImageSpaceEffectRadialBlur.h</code></summary>

## [`RE/I/ImageSpaceEffectRadialBlur.h`](../native/lib/commonlibf4/include/RE/I/ImageSpaceEffectRadialBlur.h)

- [ ] `GetDisable` — `static bool *()`
- [ ] `IsActive` — `virtual bool ()`
- [ ] `Setup` — `virtual void (ImageSpaceManager *, ImageSpaceEffectParam *)`
- [ ] `UpdateParams` — `virtual bool (ImageSpaceEffectParam *)`

</details>

<details>
<summary><code>RE/I/ImageSpaceEffectTemporalAA.h</code></summary>

## [`RE/I/ImageSpaceEffectTemporalAA.h`](../native/lib/commonlibf4/include/RE/I/ImageSpaceEffectTemporalAA.h)

- [ ] `GetMaskS` — `static std::uint32_t *()`
- [ ] `IsActive` — `virtual bool ()`
- [ ] `Render` — `virtual void (BSTriShape *, ImageSpaceEffectParam *)`
- [ ] `Setup` — `virtual void (ImageSpaceManager *, ImageSpaceEffectParam *)`
- [ ] `UpdateParams` — `virtual bool (ImageSpaceEffectParam *)`

</details>

<details>
<summary><code>RE/I/ImageSpaceManager.h</code></summary>

## [`RE/I/ImageSpaceManager.h`](../native/lib/commonlibf4/include/RE/I/ImageSpaceManager.h)

- [ ] `GetSingleton` — `static ImageSpaceManager *()`

</details>

<details>
<summary><code>RE/I/ImageSpaceModifierInstance.h</code></summary>

## [`RE/I/ImageSpaceModifierInstance.h`](../native/lib/commonlibf4/include/RE/I/ImageSpaceModifierInstance.h)

- [ ] `Apply` — `virtual void ()`
- [ ] `IsExpired` — `virtual bool ()`
- [ ] `IsForm` — `virtual ImageSpaceModifierInstanceForm *()`
- [ ] `PrintInfo` — `virtual void (char *)`
- [ ] `Stop` — `void ()`

</details>

<details>
<summary><code>RE/I/ImageSpaceModifierInstanceDOF.h</code></summary>

## [`RE/I/ImageSpaceModifierInstanceDOF.h`](../native/lib/commonlibf4/include/RE/I/ImageSpaceModifierInstanceDOF.h)

- [ ] `Apply` — `virtual void ()`
- [ ] `PrintInfo` — `virtual void (char *)`
- [ ] `Trigger` — `static ImageSpaceModifierInstanceDOF *(float, float, float, float, DepthOfFieldMode, float, float)`

</details>

<details>
<summary><code>RE/I/ImageSpaceModifierInstanceForm.h</code></summary>

## [`RE/I/ImageSpaceModifierInstanceForm.h`](../native/lib/commonlibf4/include/RE/I/ImageSpaceModifierInstanceForm.h)

- [ ] `Apply` — `virtual void ()`
- [ ] `IsExpired` — `virtual bool ()`
- [ ] `IsForm` — `virtual ImageSpaceModifierInstanceForm *()`
- [ ] `PrintInfo` — `virtual void (char *)`
- [ ] `Stop` — `static void (TESImageSpaceModifier *)`
- [ ] `Stop` — `static void (const BSFixedString &)`
- [ ] `Trigger` — `static ImageSpaceModifierInstanceForm *(TESImageSpaceModifier *, float, NiAVObject *)`
- [ ] `Trigger` — `static ImageSpaceModifierInstanceForm *(const BSFixedString &)`

</details>

<details>
<summary><code>RE/I/ImageSpaceModifierInstanceRB.h</code></summary>

## [`RE/I/ImageSpaceModifierInstanceRB.h`](../native/lib/commonlibf4/include/RE/I/ImageSpaceModifierInstanceRB.h)

- [ ] `Apply` — `virtual void ()`
- [ ] `PrintInfo` — `virtual void (char *)`

</details>

<details>
<summary><code>RE/I/ImageSpaceModifierInstanceTemp.h</code></summary>

## [`RE/I/ImageSpaceModifierInstanceTemp.h`](../native/lib/commonlibf4/include/RE/I/ImageSpaceModifierInstanceTemp.h)

- [ ] `IsExpired` — `virtual bool ()`
- [ ] `PrintInfo` — `virtual void (char *)`

</details>

<details>
<summary><code>RE/I/InputEvent.h</code></summary>

## [`RE/I/InputEvent.h`](../native/lib/commonlibf4/include/RE/I/InputEvent.h)

- [ ] `As` — `template: T *()`
- [ ] `As` — `template: T *() noexcept`
- [ ] `As` — `template: const T *() const`
- [ ] `As` — `template: const T *() const noexcept`
- [ ] `HasIDCode` — `virtual bool () const`
- [ ] `QUserEvent` — `virtual const BSFixedString &() const`

</details>

<details>
<summary><code>RE/I/Interface3D.h</code></summary>

## [`RE/I/Interface3D.h`](../native/lib/commonlibf4/include/RE/I/Interface3D.h)

- [ ] `RE::Interface3D::Renderer::Create` — `static Renderer *(const BSFixedString &, UI_DEPTH_PRIORITY, float, bool)`
- [ ] `RE::Interface3D::Renderer::Disable` — `void ()`
- [ ] `RE::Interface3D::Renderer::DisableAll` — `static void (bool)`
- [ ] `RE::Interface3D::Renderer::Enable` — `void (bool)`
- [ ] `RE::Interface3D::Renderer::GetByName` — `static Renderer *(const BSFixedString &)`
- [ ] `RE::Interface3D::Renderer::MainScreen_AddPointLight` — `void (NiPoint3, NiColor, float, float)`
- [ ] `RE::Interface3D::Renderer::MainScreen_AddSpotLight` — `void (NiPoint3, NiPoint3, NiAVObject *, float, NiColor, float, float, bool)`
- [ ] `RE::Interface3D::Renderer::MainScreen_ClearLights` — `void ()`
- [ ] `RE::Interface3D::Renderer::MainScreen_EnableAO` — `void (bool)`
- [ ] `RE::Interface3D::Renderer::MainScreen_EnableScreenAttached3DMasking` — `void (const char *, const char *)`
- [ ] `RE::Interface3D::Renderer::MainScreen_RegisterGeometryRequiringFullViewport` — `void (NiAVObject *)`
- [ ] `RE::Interface3D::Renderer::MainScreen_SetBackgroundMode` — `void (BackgroundMode)`
- [ ] `RE::Interface3D::Renderer::MainScreen_SetClearDepthStencil` — `void (bool)`
- [ ] `RE::Interface3D::Renderer::MainScreen_SetHideScreenWhenDisabled` — `void (bool)`
- [ ] `RE::Interface3D::Renderer::MainScreen_SetMenuBlendMode` — `void (OffscreenMenuBlendMode)`
- [ ] `RE::Interface3D::Renderer::MainScreen_SetMenuIntensity` — `void (float, float)`
- [ ] `RE::Interface3D::Renderer::MainScreen_SetOpacityAlpha` — `void (float)`
- [ ] `RE::Interface3D::Renderer::MainScreen_SetPostAA` — `void (bool)`
- [ ] `RE::Interface3D::Renderer::MainScreen_SetScreenAttached3D` — `void (NiAVObject *)`
- [ ] `RE::Interface3D::Renderer::MainScreen_SetUseDeferredRenderer` — `void (bool)`
- [ ] `RE::Interface3D::Renderer::MainScreen_SetWorldAttached3D` — `void (NiAVObject *)`
- [ ] `RE::Interface3D::Renderer::MainScreen_SetWorldAttachedMenuIntensity` — `void (float, float)`
- [ ] `RE::Interface3D::Renderer::Offscreen_AddLight` — `void (NiPoint3, NiColor, NiColor, float)`
- [ ] `RE::Interface3D::Renderer::Offscreen_Clear3D` — `void ()`
- [ ] `RE::Interface3D::Renderer::Offscreen_ClearLights` — `void ()`
- [ ] `RE::Interface3D::Renderer::Offscreen_Enable3D` — `void (bool)`
- [ ] `RE::Interface3D::Renderer::Offscreen_GetRenderTargetHeight` — `std::uint32_t ()`
- [ ] `RE::Interface3D::Renderer::Offscreen_GetRenderTargetWidth` — `std::uint32_t ()`
- [ ] `RE::Interface3D::Renderer::Offscreen_Set3D` — `void (NiAVObject *)`
- [ ] `RE::Interface3D::Renderer::Offscreen_SetBackgroundColor` — `void (const NiColorA &)`
- [ ] `RE::Interface3D::Renderer::Offscreen_SetClearDepthStencil` — `void (bool)`
- [ ] `RE::Interface3D::Renderer::Offscreen_SetClearRenderTarget` — `void (bool)`
- [ ] `RE::Interface3D::Renderer::Offscreen_SetDebugMode` — `void (bool, bool, std::uint32_t)`
- [ ] `RE::Interface3D::Renderer::Offscreen_SetDirectionalLight` — `void (float, float, NiColor, float)`
- [ ] `RE::Interface3D::Renderer::Offscreen_SetDisplayMode` — `void (ScreenMode, const char *, const char *)`
- [ ] `RE::Interface3D::Renderer::Offscreen_SetPostEffect` — `void (PostEffect)`
- [ ] `RE::Interface3D::Renderer::Offscreen_SetRenderTargetSize` — `void (OffscreenMenuSize)`
- [ ] `RE::Interface3D::Renderer::Offscreen_SetUseLongRangeCamera` — `void (bool)`
- [ ] `RE::Interface3D::Renderer::Release` — `void ()`
- [ ] `RE::Interface3D::Renderer::SetViewport` — `void (Scaleform::GFx::Movie &, const NiRect<float> &)`

</details>

<details>
<summary><code>RE/I/Inventory3DManager.h</code></summary>

## [`RE/I/Inventory3DManager.h`](../native/lib/commonlibf4/include/RE/I/Inventory3DManager.h)

- [ ] `Begin3D` — `void ()`
- [ ] `ClearModel` — `void ()`
- [ ] `DisableRendering` — `void (const BSFixedString &)`
- [ ] `EnableRendering` — `void (const BSFixedString &)`
- [ ] `End3D` — `void ()`
- [ ] `SetModelScale` — `void (float)`
- [ ] `SetModelScreenPosition` — `void (const NiPoint3 &, bool)`

</details>

<details>
<summary><code>RE/I/InventoryInterface.h</code></summary>

## [`RE/I/InventoryInterface.h`](../native/lib/commonlibf4/include/RE/I/InventoryInterface.h)

- [ ] `RE::BSCRC32<InventoryInterface::Handle>::operator()` — `std::uint32_t (InventoryInterface::Handle) const noexcept`

</details>

<details>
<summary><code>RE/I/InventoryItemDisplayData.h</code></summary>

## [`RE/I/InventoryItemDisplayData.h`](../native/lib/commonlibf4/include/RE/I/InventoryItemDisplayData.h)

- [ ] `PopulateFlashObject` — `void (Scaleform::GFx::Value &)`

</details>

<details>
<summary><code>RE/I/InventoryUserUIUtils.h</code></summary>

## [`RE/I/InventoryUserUIUtils.h`](../native/lib/commonlibf4/include/RE/I/InventoryUserUIUtils.h)

- [ ] `AddItemCardInfoEntry` — `void (Scaleform::GFx::Value &, Scaleform::GFx::Value &, const char *, Scaleform::GFx::Value)`
- [ ] `AddItemCardInfoEntry` — `void (Scaleform::GFx::Value &, Scaleform::GFx::Value &, const char *, Scaleform::GFx::Value, float, float, float)`
- [ ] `AddItemCardInfoEntry` — `void (Scaleform::GFx::Value &, const char *, Scaleform::GFx::Value)`
- [ ] `RE::InventoryUserUIUtils::detail::AddItemCardInfoEntry` — `void (Scaleform::GFx::Value &, Scaleform::GFx::Value &, const BSFixedStringCS &, Scaleform::GFx::Value &, float, float, float)`

</details>

<details>
<summary><code>RE/I/ItemCrafted.h</code></summary>

## [`RE/I/ItemCrafted.h`](../native/lib/commonlibf4/include/RE/I/ItemCrafted.h)

- [ ] `NotifyOfItemCrafted` — `void (const TESFurniture *, const BGSConstructibleObject *)`
- [x] `RegisterSink` — `void (BSTEventSink<Event> *)`
- [x] `UnregisterSink` — `void (BSTEventSink<Event> *)`

</details>

<details>
<summary><code>RE/L/LevelIncrease.h</code></summary>

## [`RE/L/LevelIncrease.h`](../native/lib/commonlibf4/include/RE/L/LevelIncrease.h)

- [ ] `GetEventSource` — `BSTEventSource<LevelIncrease::Event> *()`

</details>

<details>
<summary><code>RE/L/LoadingMenu.h</code></summary>

## [`RE/L/LoadingMenu.h`](../native/lib/commonlibf4/include/RE/L/LoadingMenu.h)

- [ ] `AdvanceMovie` — `virtual void (float, std::uint64_t)`
- [ ] `Call` — `virtual void (const Params &)`
- [ ] `MapCodeObjectFunctions` — `virtual void ()`
- [ ] `OnButtonEvent` — `virtual void (const ButtonEvent *)`
- [ ] `OnButtonEventRelease` — `virtual bool (const BSFixedString &)`
- [ ] `OnThumbstickEvent` — `virtual void (const ThumbstickEvent *)`
- [ ] `PopulateLoadScreens` — `void ()`
- [ ] `ProcessMessage` — `virtual UI_MESSAGE_RESULTS (UIMessage &)`
- [ ] `ShouldHandleEvent` — `virtual bool (const InputEvent *)`
- [ ] `StartTestingLoadMenu` — `static void ()`

</details>

<details>
<summary><code>RE/L/LockpickingMenu.h</code></summary>

## [`RE/L/LockpickingMenu.h`](../native/lib/commonlibf4/include/RE/L/LockpickingMenu.h)

- [ ] `AdvanceMovie` — `virtual void (float, std::uint64_t)`
- [ ] `DamageLockpick` — `static void ()`
- [ ] `OnButtonEvent` — `virtual void (const ButtonEvent *)`
- [ ] `OnButtonEventRelease` — `virtual bool (const BSFixedString &)`
- [ ] `OnMouseMoveEvent` — `virtual void (const MouseMoveEvent *)`
- [ ] `OnThumbstickEvent` — `virtual void (const ThumbstickEvent *)`
- [ ] `OpenLockpickingMenu` — `static void (TESObjectREFR *)`
- [ ] `ProcessMessage` — `virtual UI_MESSAGE_RESULTS (UIMessage &)`
- [ ] `ShouldHandleEvent` — `virtual bool (const InputEvent *)`

</details>

<details>
<summary><code>RE/L/LocksPicked.h</code></summary>

## [`RE/L/LocksPicked.h`](../native/lib/commonlibf4/include/RE/L/LocksPicked.h)

- [ ] `GetEventSource` — `static BSTEventSource<LocksPicked::Event> *()`

</details>

<details>
<summary><code>RE/M/MagicItem.h</code></summary>

## [`RE/M/MagicItem.h`](../native/lib/commonlibf4/include/RE/M/MagicItem.h)

- [ ] `AdjustCost` — `virtual void (float &, Actor *) const`
- [ ] `CopyMagicItemData` — `virtual void (MagicItem *)`
- [ ] `GetAssociatedSkill` — `virtual ActorValueInfo *() const`
- [ ] `GetCastingType` — `virtual MagicSystem::CastingType () const`
- [ ] `GetChargeTime` — `virtual float () const`
- [ ] `GetChunkID` — `virtual CHUNK_ID ()`
- [ ] `GetData` — `virtual Data *()`
- [ ] `GetData` — `virtual const Data *() const`
- [ ] `GetDataSize` — `virtual std::size_t () const`
- [ ] `GetDelivery` — `virtual MagicSystem::Delivery () const`
- [ ] `GetFixedCastDuration` — `virtual float () const`
- [ ] `GetMaxEffectCount` — `virtual std::uint32_t () const`
- [ ] `GetNoAbsorb` — `virtual bool () const`
- [ ] `GetNoDualCastModifications` — `virtual bool () const`
- [ ] `GetRange` — `virtual float () const`
- [ ] `GetSkillUsageData` — `virtual bool (SkillUsageData &) const`
- [ ] `GetSpellType` — `virtual MagicSystem::SpellType () const`
- [ ] `IgnoreLOS` — `virtual bool () const`
- [ ] `IgnoreResistance` — `virtual bool () const`
- [ ] `InitFromChunk` — `virtual void (TESFile *)`
- [ ] `IsFood` — `virtual bool () const`
- [ ] `IsMedicine` — `virtual bool () const`
- [ ] `IsPoison` — `virtual bool () const`
- [ ] `IsTwoHanded` — `virtual bool () const`
- [ ] `IsValidDelivery` — `virtual bool (MagicSystem::Delivery)`
- [ ] `LoadChunkDataPostProcess` — `virtual void (TESFile *)`
- [ ] `LoadMagicItemChunk` — `virtual void (TESFile *, CHUNK_ID)`
- [ ] `SetCastingType` — `virtual void (MagicSystem::CastingType)`
- [ ] `SetDelivery` — `virtual void (MagicSystem::Delivery)`

</details>

<details>
<summary><code>RE/M/MagicTarget.h</code></summary>

## [`RE/M/MagicTarget.h`](../native/lib/commonlibf4/include/RE/M/MagicTarget.h)

- [ ] `AddTarget` — `virtual bool (AddTargetData &)`
- [ ] `CanAddActiveEffect` — `virtual bool () const`
- [ ] `CheckAbsorb` — `virtual bool (Actor *, MagicItem *, const EffectItem *)`
- [ ] `CheckResistance` — `virtual float (MagicItem *, EffectItem *, TESBoundObject *) const`
- [ ] `EffectActiveStatusChanged` — `virtual void (ActiveEffect *)`
- [ ] `EffectAdded` — `virtual void (ActiveEffect *)`
- [ ] `EffectRemoved` — `virtual void (ActiveEffect *)`
- [ ] `GetActiveEffectList` — `virtual ActiveEffectList *()`
- [ ] `GetTargetStatsObject` — `virtual TESObjectREFR *()`
- [ ] `InvalidateCommandedActorEffect` — `virtual void (ActiveEffect *)`
- [ ] `IsInvulnerable` — `virtual bool () const`
- [ ] `IsTakingHealthDamageFromActiveEffect` — `bool ()`
- [ ] `IsTakingRadDamageFromActiveEffect` — `bool ()`
- [ ] `MagicTargetIsActor` — `virtual bool ()`

</details>

<details>
<summary><code>RE/M/Main.h</code></summary>

## [`RE/M/Main.h`](../native/lib/commonlibf4/include/RE/M/Main.h)

- [ ] `GetLandLODRoot` — `static NiNode *()`
- [ ] `GetObjectLODRoot` — `static NiNode *()`
- [ ] `GetSingleton` — `static Main *()`
- [ ] `GetWorldRootNode` — `static SceneGraph *()`
- [ ] `ProcessEvent` — `virtual BSEventNotifyControl (const PositionPlayerEvent &, BSTEventSource<PositionPlayerEvent> *)`
- [ ] `QGameDataLoaded` — `static bool ()`
- [ ] `QGameSystemsShouldUpdate` — `static bool ()`
- [ ] `SetCameraFOV` — `void (float)`
- [ ] `WorldRootCamera` — `static NiCamera *()`

</details>

<details>
<summary><code>RE/M/MemoryManager.h</code></summary>

## [`RE/M/MemoryManager.h`](../native/lib/commonlibf4/include/RE/M/MemoryManager.h)

- [ ] `RE::aligned_alloc` — `template: T *()`
- [ ] `RE::aligned_alloc` — `void *(std::size_t, std::size_t)`
- [ ] `RE::aligned_free` — `void (void *)`
- [ ] `RE::aligned_realloc` — `void *(void *, std::size_t, std::size_t)`
- [ ] `RE::calloc` — `template: T *(std::size_t)`
- [ ] `RE::calloc` — `void *(std::size_t, std::size_t)`
- [ ] `RE::free` — `void (void *)`
- [ ] `RE::malloc` — `template: T *()`
- [ ] `RE::malloc` — `void *(std::size_t)`
- [ ] `RE::realloc` — `void *(void *, std::size_t)`
- [ ] `RE::BGSInventoryList::operator delete` — `static void (void *) noexcept`
- [ ] `RE::BGSInventoryList::operator delete` — `static void (void *, std::align_val_t) noexcept`
- [ ] `RE::BGSInventoryList::operator delete` — `static void (void *, std::size_t) noexcept`
- [ ] `RE::BGSInventoryList::operator delete` — `static void (void *, std::size_t, std::align_val_t) noexcept`
- [ ] `RE::BGSInventoryList::operator delete` — `static void (void *, void *) noexcept`
- [ ] `RE::BGSInventoryList::operator delete[]` — `static void (void *) noexcept`
- [ ] `RE::BGSInventoryList::operator delete[]` — `static void (void *, std::align_val_t) noexcept`
- [ ] `RE::BGSInventoryList::operator delete[]` — `static void (void *, std::size_t) noexcept`
- [ ] `RE::BGSInventoryList::operator delete[]` — `static void (void *, std::size_t, std::align_val_t) noexcept`
- [ ] `RE::BGSInventoryList::operator delete[]` — `static void (void *, void *) noexcept`
- [ ] `RE::BGSInventoryList::operator new` — `static void *(std::size_t)`
- [ ] `RE::BGSInventoryList::operator new` — `static void *(std::size_t, std::align_val_t)`
- [ ] `RE::BGSInventoryList::operator new` — `static void *(std::size_t, std::align_val_t, void *) noexcept`
- [ ] `RE::BGSInventoryList::operator new` — `static void *(std::size_t, void *) noexcept`
- [ ] `RE::BGSInventoryList::operator new[]` — `static void *(std::size_t)`
- [ ] `RE::BGSInventoryList::operator new[]` — `static void *(std::size_t, std::align_val_t)`
- [ ] `RE::BGSInventoryList::operator new[]` — `static void *(std::size_t, std::align_val_t, void *) noexcept`
- [ ] `RE::BGSInventoryList::operator new[]` — `static void *(std::size_t, void *) noexcept`
- [ ] `RE::BGSTextureSet::operator delete` — `static void (void *) noexcept`
- [ ] `RE::BGSTextureSet::operator delete` — `static void (void *, std::align_val_t) noexcept`
- [ ] `RE::BGSTextureSet::operator delete` — `static void (void *, std::size_t) noexcept`
- [ ] `RE::BGSTextureSet::operator delete` — `static void (void *, std::size_t, std::align_val_t) noexcept`
- [ ] `RE::BGSTextureSet::operator delete` — `static void (void *, void *) noexcept`
- [ ] `RE::BGSTextureSet::operator delete[]` — `static void (void *) noexcept`
- [ ] `RE::BGSTextureSet::operator delete[]` — `static void (void *, std::align_val_t) noexcept`
- [ ] `RE::BGSTextureSet::operator delete[]` — `static void (void *, std::size_t) noexcept`
- [ ] `RE::BGSTextureSet::operator delete[]` — `static void (void *, std::size_t, std::align_val_t) noexcept`
- [ ] `RE::BGSTextureSet::operator delete[]` — `static void (void *, void *) noexcept`
- [ ] `RE::BGSTextureSet::operator new` — `static void *(std::size_t)`
- [ ] `RE::BGSTextureSet::operator new` — `static void *(std::size_t, std::align_val_t)`
- [ ] `RE::BGSTextureSet::operator new` — `static void *(std::size_t, std::align_val_t, void *) noexcept`
- [ ] `RE::BGSTextureSet::operator new` — `static void *(std::size_t, void *) noexcept`
- [ ] `RE::BGSTextureSet::operator new[]` — `static void *(std::size_t)`
- [ ] `RE::BGSTextureSet::operator new[]` — `static void *(std::size_t, std::align_val_t)`
- [ ] `RE::BGSTextureSet::operator new[]` — `static void *(std::size_t, std::align_val_t, void *) noexcept`
- [ ] `RE::BGSTextureSet::operator new[]` — `static void *(std::size_t, void *) noexcept`
- [ ] `RE::BSExtraData::operator delete` — `static void (void *) noexcept`
- [ ] `RE::BSExtraData::operator delete` — `static void (void *, std::align_val_t) noexcept`
- [ ] `RE::BSExtraData::operator delete` — `static void (void *, std::size_t) noexcept`
- [ ] `RE::BSExtraData::operator delete` — `static void (void *, std::size_t, std::align_val_t) noexcept`
- [ ] `RE::BSExtraData::operator delete` — `static void (void *, void *) noexcept`
- [ ] `RE::BSExtraData::operator delete[]` — `static void (void *) noexcept`
- [ ] `RE::BSExtraData::operator delete[]` — `static void (void *, std::align_val_t) noexcept`
- [ ] `RE::BSExtraData::operator delete[]` — `static void (void *, std::size_t) noexcept`
- [ ] `RE::BSExtraData::operator delete[]` — `static void (void *, std::size_t, std::align_val_t) noexcept`
- [ ] `RE::BSExtraData::operator delete[]` — `static void (void *, void *) noexcept`
- [ ] `RE::BSExtraData::operator new` — `static void *(std::size_t)`
- [ ] `RE::BSExtraData::operator new` — `static void *(std::size_t, std::align_val_t)`
- [ ] `RE::BSExtraData::operator new` — `static void *(std::size_t, std::align_val_t, void *) noexcept`
- [ ] `RE::BSExtraData::operator new` — `static void *(std::size_t, void *) noexcept`
- [ ] `RE::BSExtraData::operator new[]` — `static void *(std::size_t)`
- [ ] `RE::BSExtraData::operator new[]` — `static void *(std::size_t, std::align_val_t)`
- [ ] `RE::BSExtraData::operator new[]` — `static void *(std::size_t, std::align_val_t, void *) noexcept`
- [ ] `RE::BSExtraData::operator new[]` — `static void *(std::size_t, void *) noexcept`
- [ ] `RE::BSFlattenedBoneTree::operator delete` — `static void (void *) noexcept`
- [ ] `RE::BSFlattenedBoneTree::operator delete` — `static void (void *, std::align_val_t) noexcept`
- [ ] `RE::BSFlattenedBoneTree::operator delete` — `static void (void *, std::size_t) noexcept`
- [ ] `RE::BSFlattenedBoneTree::operator delete` — `static void (void *, std::size_t, std::align_val_t) noexcept`
- [ ] `RE::BSFlattenedBoneTree::operator delete` — `static void (void *, void *) noexcept`
- [ ] `RE::BSFlattenedBoneTree::operator delete[]` — `static void (void *) noexcept`
- [ ] `RE::BSFlattenedBoneTree::operator delete[]` — `static void (void *, std::align_val_t) noexcept`
- [ ] `RE::BSFlattenedBoneTree::operator delete[]` — `static void (void *, std::size_t) noexcept`
- [ ] `RE::BSFlattenedBoneTree::operator delete[]` — `static void (void *, std::size_t, std::align_val_t) noexcept`
- [ ] `RE::BSFlattenedBoneTree::operator delete[]` — `static void (void *, void *) noexcept`
- [ ] `RE::BSFlattenedBoneTree::operator new` — `static void *(std::size_t)`
- [ ] `RE::BSFlattenedBoneTree::operator new` — `static void *(std::size_t, std::align_val_t)`
- [ ] `RE::BSFlattenedBoneTree::operator new` — `static void *(std::size_t, std::align_val_t, void *) noexcept`
- [ ] `RE::BSFlattenedBoneTree::operator new` — `static void *(std::size_t, void *) noexcept`
- [ ] `RE::BSFlattenedBoneTree::operator new[]` — `static void *(std::size_t)`
- [ ] `RE::BSFlattenedBoneTree::operator new[]` — `static void *(std::size_t, std::align_val_t)`
- [ ] `RE::BSFlattenedBoneTree::operator new[]` — `static void *(std::size_t, std::align_val_t, void *) noexcept`
- [ ] `RE::BSFlattenedBoneTree::operator new[]` — `static void *(std::size_t, void *) noexcept`
- [ ] `RE::BSInputEventUser::operator delete` — `static void (void *) noexcept`
- [ ] `RE::BSInputEventUser::operator delete` — `static void (void *, std::align_val_t) noexcept`
- [ ] `RE::BSInputEventUser::operator delete` — `static void (void *, std::size_t) noexcept`
- [ ] `RE::BSInputEventUser::operator delete` — `static void (void *, std::size_t, std::align_val_t) noexcept`
- [ ] `RE::BSInputEventUser::operator delete` — `static void (void *, void *) noexcept`
- [ ] `RE::BSInputEventUser::operator delete[]` — `static void (void *) noexcept`
- [ ] `RE::BSInputEventUser::operator delete[]` — `static void (void *, std::align_val_t) noexcept`
- [ ] `RE::BSInputEventUser::operator delete[]` — `static void (void *, std::size_t) noexcept`
- [ ] `RE::BSInputEventUser::operator delete[]` — `static void (void *, std::size_t, std::align_val_t) noexcept`
- [ ] `RE::BSInputEventUser::operator delete[]` — `static void (void *, void *) noexcept`
- [ ] `RE::BSInputEventUser::operator new` — `static void *(std::size_t)`
- [ ] `RE::BSInputEventUser::operator new` — `static void *(std::size_t, std::align_val_t)`
- [ ] `RE::BSInputEventUser::operator new` — `static void *(std::size_t, std::align_val_t, void *) noexcept`
- [ ] `RE::BSInputEventUser::operator new` — `static void *(std::size_t, void *) noexcept`
- [ ] `RE::BSInputEventUser::operator new[]` — `static void *(std::size_t)`
- [ ] `RE::BSInputEventUser::operator new[]` — `static void *(std::size_t, std::align_val_t)`
- [ ] `RE::BSInputEventUser::operator new[]` — `static void *(std::size_t, std::align_val_t, void *) noexcept`
- [ ] `RE::BSInputEventUser::operator new[]` — `static void *(std::size_t, void *) noexcept`
- [ ] `RE::BSResource::Location::operator delete` — `static void (void *) noexcept`
- [ ] `RE::BSResource::Location::operator delete` — `static void (void *, std::align_val_t) noexcept`
- [ ] `RE::BSResource::Location::operator delete` — `static void (void *, std::size_t) noexcept`
- [ ] `RE::BSResource::Location::operator delete` — `static void (void *, std::size_t, std::align_val_t) noexcept`
- [ ] `RE::BSResource::Location::operator delete` — `static void (void *, void *) noexcept`
- [ ] `RE::BSResource::Location::operator delete[]` — `static void (void *) noexcept`
- [ ] `RE::BSResource::Location::operator delete[]` — `static void (void *, std::align_val_t) noexcept`
- [ ] `RE::BSResource::Location::operator delete[]` — `static void (void *, std::size_t) noexcept`
- [ ] `RE::BSResource::Location::operator delete[]` — `static void (void *, std::size_t, std::align_val_t) noexcept`
- [ ] `RE::BSResource::Location::operator delete[]` — `static void (void *, void *) noexcept`
- [ ] `RE::BSResource::Location::operator new` — `static void *(std::size_t)`
- [ ] `RE::BSResource::Location::operator new` — `static void *(std::size_t, std::align_val_t)`
- [ ] `RE::BSResource::Location::operator new` — `static void *(std::size_t, std::align_val_t, void *) noexcept`
- [ ] `RE::BSResource::Location::operator new` — `static void *(std::size_t, void *) noexcept`
- [ ] `RE::BSResource::Location::operator new[]` — `static void *(std::size_t)`
- [ ] `RE::BSResource::Location::operator new[]` — `static void *(std::size_t, std::align_val_t)`
- [ ] `RE::BSResource::Location::operator new[]` — `static void *(std::size_t, std::align_val_t, void *) noexcept`
- [ ] `RE::BSResource::Location::operator new[]` — `static void *(std::size_t, void *) noexcept`
- [ ] `RE::BSResource::StreamBase::operator delete` — `static void (void *) noexcept`
- [ ] `RE::BSResource::StreamBase::operator delete` — `static void (void *, std::align_val_t) noexcept`
- [ ] `RE::BSResource::StreamBase::operator delete` — `static void (void *, std::size_t) noexcept`
- [ ] `RE::BSResource::StreamBase::operator delete` — `static void (void *, std::size_t, std::align_val_t) noexcept`
- [ ] `RE::BSResource::StreamBase::operator delete` — `static void (void *, void *) noexcept`
- [ ] `RE::BSResource::StreamBase::operator delete[]` — `static void (void *) noexcept`
- [ ] `RE::BSResource::StreamBase::operator delete[]` — `static void (void *, std::align_val_t) noexcept`
- [ ] `RE::BSResource::StreamBase::operator delete[]` — `static void (void *, std::size_t) noexcept`
- [ ] `RE::BSResource::StreamBase::operator delete[]` — `static void (void *, std::size_t, std::align_val_t) noexcept`
- [ ] `RE::BSResource::StreamBase::operator delete[]` — `static void (void *, void *) noexcept`
- [ ] `RE::BSResource::StreamBase::operator new` — `static void *(std::size_t)`
- [ ] `RE::BSResource::StreamBase::operator new` — `static void *(std::size_t, std::align_val_t)`
- [ ] `RE::BSResource::StreamBase::operator new` — `static void *(std::size_t, std::align_val_t, void *) noexcept`
- [ ] `RE::BSResource::StreamBase::operator new` — `static void *(std::size_t, void *) noexcept`
- [ ] `RE::BSResource::StreamBase::operator new[]` — `static void *(std::size_t)`
- [ ] `RE::BSResource::StreamBase::operator new[]` — `static void *(std::size_t, std::align_val_t)`
- [ ] `RE::BSResource::StreamBase::operator new[]` — `static void *(std::size_t, std::align_val_t, void *) noexcept`
- [ ] `RE::BSResource::StreamBase::operator new[]` — `static void *(std::size_t, void *) noexcept`
- [ ] `RE::BSScript::ArrayWrapper<BSScript::Variable>::operator delete` — `static void (void *) noexcept`
- [ ] `RE::BSScript::ArrayWrapper<BSScript::Variable>::operator delete` — `static void (void *, std::align_val_t) noexcept`
- [ ] `RE::BSScript::ArrayWrapper<BSScript::Variable>::operator delete` — `static void (void *, std::size_t) noexcept`
- [ ] `RE::BSScript::ArrayWrapper<BSScript::Variable>::operator delete` — `static void (void *, std::size_t, std::align_val_t) noexcept`
- [ ] `RE::BSScript::ArrayWrapper<BSScript::Variable>::operator delete` — `static void (void *, void *) noexcept`
- [ ] `RE::BSScript::ArrayWrapper<BSScript::Variable>::operator delete[]` — `static void (void *) noexcept`
- [ ] `RE::BSScript::ArrayWrapper<BSScript::Variable>::operator delete[]` — `static void (void *, std::align_val_t) noexcept`
- [ ] `RE::BSScript::ArrayWrapper<BSScript::Variable>::operator delete[]` — `static void (void *, std::size_t) noexcept`
- [ ] `RE::BSScript::ArrayWrapper<BSScript::Variable>::operator delete[]` — `static void (void *, std::size_t, std::align_val_t) noexcept`
- [ ] `RE::BSScript::ArrayWrapper<BSScript::Variable>::operator delete[]` — `static void (void *, void *) noexcept`
- [ ] `RE::BSScript::ArrayWrapper<BSScript::Variable>::operator new` — `static void *(std::size_t)`
- [ ] `RE::BSScript::ArrayWrapper<BSScript::Variable>::operator new` — `static void *(std::size_t, std::align_val_t)`
- [ ] `RE::BSScript::ArrayWrapper<BSScript::Variable>::operator new` — `static void *(std::size_t, std::align_val_t, void *) noexcept`
- [ ] `RE::BSScript::ArrayWrapper<BSScript::Variable>::operator new` — `static void *(std::size_t, void *) noexcept`
- [ ] `RE::BSScript::ArrayWrapper<BSScript::Variable>::operator new[]` — `static void *(std::size_t)`
- [ ] `RE::BSScript::ArrayWrapper<BSScript::Variable>::operator new[]` — `static void *(std::size_t, std::align_val_t)`
- [ ] `RE::BSScript::ArrayWrapper<BSScript::Variable>::operator new[]` — `static void *(std::size_t, std::align_val_t, void *) noexcept`
- [ ] `RE::BSScript::ArrayWrapper<BSScript::Variable>::operator new[]` — `static void *(std::size_t, void *) noexcept`
- [ ] `RE::BSScript::ArrayWrapper<T>::operator delete` — `static void (void *) noexcept`
- [ ] `RE::BSScript::ArrayWrapper<T>::operator delete` — `static void (void *, std::align_val_t) noexcept`
- [ ] `RE::BSScript::ArrayWrapper<T>::operator delete` — `static void (void *, std::size_t) noexcept`
- [ ] `RE::BSScript::ArrayWrapper<T>::operator delete` — `static void (void *, std::size_t, std::align_val_t) noexcept`
- [ ] `RE::BSScript::ArrayWrapper<T>::operator delete` — `static void (void *, void *) noexcept`
- [ ] `RE::BSScript::ArrayWrapper<T>::operator delete[]` — `static void (void *) noexcept`
- [ ] `RE::BSScript::ArrayWrapper<T>::operator delete[]` — `static void (void *, std::align_val_t) noexcept`
- [ ] `RE::BSScript::ArrayWrapper<T>::operator delete[]` — `static void (void *, std::size_t) noexcept`
- [ ] `RE::BSScript::ArrayWrapper<T>::operator delete[]` — `static void (void *, std::size_t, std::align_val_t) noexcept`
- [ ] `RE::BSScript::ArrayWrapper<T>::operator delete[]` — `static void (void *, void *) noexcept`
- [ ] `RE::BSScript::ArrayWrapper<T>::operator new` — `static void *(std::size_t)`
- [ ] `RE::BSScript::ArrayWrapper<T>::operator new` — `static void *(std::size_t, std::align_val_t)`
- [ ] `RE::BSScript::ArrayWrapper<T>::operator new` — `static void *(std::size_t, std::align_val_t, void *) noexcept`
- [ ] `RE::BSScript::ArrayWrapper<T>::operator new` — `static void *(std::size_t, void *) noexcept`
- [ ] `RE::BSScript::ArrayWrapper<T>::operator new[]` — `static void *(std::size_t)`
- [ ] `RE::BSScript::ArrayWrapper<T>::operator new[]` — `static void *(std::size_t, std::align_val_t)`
- [ ] `RE::BSScript::ArrayWrapper<T>::operator new[]` — `static void *(std::size_t, std::align_val_t, void *) noexcept`
- [ ] `RE::BSScript::ArrayWrapper<T>::operator new[]` — `static void *(std::size_t, void *) noexcept`
- [ ] `RE::BSScript::IFunction::operator delete` — `static void (void *) noexcept`
- [ ] `RE::BSScript::IFunction::operator delete` — `static void (void *, std::align_val_t) noexcept`
- [ ] `RE::BSScript::IFunction::operator delete` — `static void (void *, std::size_t) noexcept`
- [ ] `RE::BSScript::IFunction::operator delete` — `static void (void *, std::size_t, std::align_val_t) noexcept`
- [ ] `RE::BSScript::IFunction::operator delete` — `static void (void *, void *) noexcept`
- [ ] `RE::BSScript::IFunction::operator delete[]` — `static void (void *) noexcept`
- [ ] `RE::BSScript::IFunction::operator delete[]` — `static void (void *, std::align_val_t) noexcept`
- [ ] `RE::BSScript::IFunction::operator delete[]` — `static void (void *, std::size_t) noexcept`
- [ ] `RE::BSScript::IFunction::operator delete[]` — `static void (void *, std::size_t, std::align_val_t) noexcept`
- [ ] `RE::BSScript::IFunction::operator delete[]` — `static void (void *, void *) noexcept`
- [ ] `RE::BSScript::IFunction::operator new` — `static void *(std::size_t)`
- [ ] `RE::BSScript::IFunction::operator new` — `static void *(std::size_t, std::align_val_t)`
- [ ] `RE::BSScript::IFunction::operator new` — `static void *(std::size_t, std::align_val_t, void *) noexcept`
- [ ] `RE::BSScript::IFunction::operator new` — `static void *(std::size_t, void *) noexcept`
- [ ] `RE::BSScript::IFunction::operator new[]` — `static void *(std::size_t)`
- [ ] `RE::BSScript::IFunction::operator new[]` — `static void *(std::size_t, std::align_val_t)`
- [ ] `RE::BSScript::IFunction::operator new[]` — `static void *(std::size_t, std::align_val_t, void *) noexcept`
- [ ] `RE::BSScript::IFunction::operator new[]` — `static void *(std::size_t, void *) noexcept`
- [ ] `RE::BSScript::Variable::operator delete` — `static void (void *) noexcept`
- [ ] `RE::BSScript::Variable::operator delete` — `static void (void *, std::align_val_t) noexcept`
- [ ] `RE::BSScript::Variable::operator delete` — `static void (void *, std::size_t) noexcept`
- [ ] `RE::BSScript::Variable::operator delete` — `static void (void *, std::size_t, std::align_val_t) noexcept`
- [ ] `RE::BSScript::Variable::operator delete` — `static void (void *, void *) noexcept`
- [ ] `RE::BSScript::Variable::operator delete[]` — `static void (void *) noexcept`
- [ ] `RE::BSScript::Variable::operator delete[]` — `static void (void *, std::align_val_t) noexcept`
- [ ] `RE::BSScript::Variable::operator delete[]` — `static void (void *, std::size_t) noexcept`
- [ ] `RE::BSScript::Variable::operator delete[]` — `static void (void *, std::size_t, std::align_val_t) noexcept`
- [ ] `RE::BSScript::Variable::operator delete[]` — `static void (void *, void *) noexcept`
- [ ] `RE::BSScript::Variable::operator new` — `static void *(std::size_t)`
- [ ] `RE::BSScript::Variable::operator new` — `static void *(std::size_t, std::align_val_t)`
- [ ] `RE::BSScript::Variable::operator new` — `static void *(std::size_t, std::align_val_t, void *) noexcept`
- [ ] `RE::BSScript::Variable::operator new` — `static void *(std::size_t, void *) noexcept`
- [ ] `RE::BSScript::Variable::operator new[]` — `static void *(std::size_t)`
- [ ] `RE::BSScript::Variable::operator new[]` — `static void *(std::size_t, std::align_val_t)`
- [ ] `RE::BSScript::Variable::operator new[]` — `static void *(std::size_t, std::align_val_t, void *) noexcept`
- [ ] `RE::BSScript::Variable::operator new[]` — `static void *(std::size_t, void *) noexcept`
- [ ] `RE::BSSimpleList<T>::operator delete` — `static void (void *) noexcept`
- [ ] `RE::BSSimpleList<T>::operator delete` — `static void (void *, std::align_val_t) noexcept`
- [ ] `RE::BSSimpleList<T>::operator delete` — `static void (void *, std::size_t) noexcept`
- [ ] `RE::BSSimpleList<T>::operator delete` — `static void (void *, std::size_t, std::align_val_t) noexcept`
- [ ] `RE::BSSimpleList<T>::operator delete` — `static void (void *, void *) noexcept`
- [ ] `RE::BSSimpleList<T>::operator delete[]` — `static void (void *) noexcept`
- [ ] `RE::BSSimpleList<T>::operator delete[]` — `static void (void *, std::align_val_t) noexcept`
- [ ] `RE::BSSimpleList<T>::operator delete[]` — `static void (void *, std::size_t) noexcept`
- [ ] `RE::BSSimpleList<T>::operator delete[]` — `static void (void *, std::size_t, std::align_val_t) noexcept`
- [ ] `RE::BSSimpleList<T>::operator delete[]` — `static void (void *, void *) noexcept`
- [ ] `RE::BSSimpleList<T>::operator new` — `static void *(std::size_t)`
- [ ] `RE::BSSimpleList<T>::operator new` — `static void *(std::size_t, std::align_val_t)`
- [ ] `RE::BSSimpleList<T>::operator new` — `static void *(std::size_t, std::align_val_t, void *) noexcept`
- [ ] `RE::BSSimpleList<T>::operator new` — `static void *(std::size_t, void *) noexcept`
- [ ] `RE::BSSimpleList<T>::operator new[]` — `static void *(std::size_t)`
- [ ] `RE::BSSimpleList<T>::operator new[]` — `static void *(std::size_t, std::align_val_t)`
- [ ] `RE::BSSimpleList<T>::operator new[]` — `static void *(std::size_t, std::align_val_t, void *) noexcept`
- [ ] `RE::BSSimpleList<T>::operator new[]` — `static void *(std::size_t, void *) noexcept`
- [ ] `RE::BSTArray<T, Allocator>::operator delete` — `static void (void *) noexcept`
- [ ] `RE::BSTArray<T, Allocator>::operator delete` — `static void (void *, std::align_val_t) noexcept`
- [ ] `RE::BSTArray<T, Allocator>::operator delete` — `static void (void *, std::size_t) noexcept`
- [ ] `RE::BSTArray<T, Allocator>::operator delete` — `static void (void *, std::size_t, std::align_val_t) noexcept`
- [ ] `RE::BSTArray<T, Allocator>::operator delete` — `static void (void *, void *) noexcept`
- [ ] `RE::BSTArray<T, Allocator>::operator delete[]` — `static void (void *) noexcept`
- [ ] `RE::BSTArray<T, Allocator>::operator delete[]` — `static void (void *, std::align_val_t) noexcept`
- [ ] `RE::BSTArray<T, Allocator>::operator delete[]` — `static void (void *, std::size_t) noexcept`
- [ ] `RE::BSTArray<T, Allocator>::operator delete[]` — `static void (void *, std::size_t, std::align_val_t) noexcept`
- [ ] `RE::BSTArray<T, Allocator>::operator delete[]` — `static void (void *, void *) noexcept`
- [ ] `RE::BSTArray<T, Allocator>::operator new` — `static void *(std::size_t)`
- [ ] `RE::BSTArray<T, Allocator>::operator new` — `static void *(std::size_t, std::align_val_t)`
- [ ] `RE::BSTArray<T, Allocator>::operator new` — `static void *(std::size_t, std::align_val_t, void *) noexcept`
- [ ] `RE::BSTArray<T, Allocator>::operator new` — `static void *(std::size_t, void *) noexcept`
- [ ] `RE::BSTArray<T, Allocator>::operator new[]` — `static void *(std::size_t)`
- [ ] `RE::BSTArray<T, Allocator>::operator new[]` — `static void *(std::size_t, std::align_val_t)`
- [ ] `RE::BSTArray<T, Allocator>::operator new[]` — `static void *(std::size_t, std::align_val_t, void *) noexcept`
- [ ] `RE::BSTArray<T, Allocator>::operator new[]` — `static void *(std::size_t, void *) noexcept`
- [ ] `RE::BSTObjectArena<T, Allocator, N>::operator delete` — `static void (void *) noexcept`
- [ ] `RE::BSTObjectArena<T, Allocator, N>::operator delete` — `static void (void *, std::align_val_t) noexcept`
- [ ] `RE::BSTObjectArena<T, Allocator, N>::operator delete` — `static void (void *, std::size_t) noexcept`
- [ ] `RE::BSTObjectArena<T, Allocator, N>::operator delete` — `static void (void *, std::size_t, std::align_val_t) noexcept`
- [ ] `RE::BSTObjectArena<T, Allocator, N>::operator delete` — `static void (void *, void *) noexcept`
- [ ] `RE::BSTObjectArena<T, Allocator, N>::operator delete[]` — `static void (void *) noexcept`
- [ ] `RE::BSTObjectArena<T, Allocator, N>::operator delete[]` — `static void (void *, std::align_val_t) noexcept`
- [ ] `RE::BSTObjectArena<T, Allocator, N>::operator delete[]` — `static void (void *, std::size_t) noexcept`
- [ ] `RE::BSTObjectArena<T, Allocator, N>::operator delete[]` — `static void (void *, std::size_t, std::align_val_t) noexcept`
- [ ] `RE::BSTObjectArena<T, Allocator, N>::operator delete[]` — `static void (void *, void *) noexcept`
- [ ] `RE::BSTObjectArena<T, Allocator, N>::operator new` — `static void *(std::size_t)`
- [ ] `RE::BSTObjectArena<T, Allocator, N>::operator new` — `static void *(std::size_t, std::align_val_t)`
- [ ] `RE::BSTObjectArena<T, Allocator, N>::operator new` — `static void *(std::size_t, std::align_val_t, void *) noexcept`
- [ ] `RE::BSTObjectArena<T, Allocator, N>::operator new` — `static void *(std::size_t, void *) noexcept`
- [ ] `RE::BSTObjectArena<T, Allocator, N>::operator new[]` — `static void *(std::size_t)`
- [ ] `RE::BSTObjectArena<T, Allocator, N>::operator new[]` — `static void *(std::size_t, std::align_val_t)`
- [ ] `RE::BSTObjectArena<T, Allocator, N>::operator new[]` — `static void *(std::size_t, std::align_val_t, void *) noexcept`
- [ ] `RE::BSTObjectArena<T, Allocator, N>::operator new[]` — `static void *(std::size_t, void *) noexcept`
- [ ] `RE::BSTObjectArena<T, Allocator, N>::Page::operator delete` — `static void (void *) noexcept`
- [ ] `RE::BSTObjectArena<T, Allocator, N>::Page::operator delete` — `static void (void *, std::align_val_t) noexcept`
- [ ] `RE::BSTObjectArena<T, Allocator, N>::Page::operator delete` — `static void (void *, std::size_t) noexcept`
- [ ] `RE::BSTObjectArena<T, Allocator, N>::Page::operator delete` — `static void (void *, std::size_t, std::align_val_t) noexcept`
- [ ] `RE::BSTObjectArena<T, Allocator, N>::Page::operator delete` — `static void (void *, void *) noexcept`
- [ ] `RE::BSTObjectArena<T, Allocator, N>::Page::operator delete[]` — `static void (void *) noexcept`
- [ ] `RE::BSTObjectArena<T, Allocator, N>::Page::operator delete[]` — `static void (void *, std::align_val_t) noexcept`
- [ ] `RE::BSTObjectArena<T, Allocator, N>::Page::operator delete[]` — `static void (void *, std::size_t) noexcept`
- [ ] `RE::BSTObjectArena<T, Allocator, N>::Page::operator delete[]` — `static void (void *, std::size_t, std::align_val_t) noexcept`
- [ ] `RE::BSTObjectArena<T, Allocator, N>::Page::operator delete[]` — `static void (void *, void *) noexcept`
- [ ] `RE::BSTObjectArena<T, Allocator, N>::Page::operator new` — `static void *(std::size_t)`
- [ ] `RE::BSTObjectArena<T, Allocator, N>::Page::operator new` — `static void *(std::size_t, std::align_val_t)`
- [ ] `RE::BSTObjectArena<T, Allocator, N>::Page::operator new` — `static void *(std::size_t, std::align_val_t, void *) noexcept`
- [ ] `RE::BSTObjectArena<T, Allocator, N>::Page::operator new` — `static void *(std::size_t, void *) noexcept`
- [ ] `RE::BSTObjectArena<T, Allocator, N>::Page::operator new[]` — `static void *(std::size_t)`
- [ ] `RE::BSTObjectArena<T, Allocator, N>::Page::operator new[]` — `static void *(std::size_t, std::align_val_t)`
- [ ] `RE::BSTObjectArena<T, Allocator, N>::Page::operator new[]` — `static void *(std::size_t, std::align_val_t, void *) noexcept`
- [ ] `RE::BSTObjectArena<T, Allocator, N>::Page::operator new[]` — `static void *(std::size_t, void *) noexcept`
- [ ] `RE::BSTTuple<T1, T2>::operator delete` — `static void (void *) noexcept`
- [ ] `RE::BSTTuple<T1, T2>::operator delete` — `static void (void *, std::align_val_t) noexcept`
- [ ] `RE::BSTTuple<T1, T2>::operator delete` — `static void (void *, std::size_t) noexcept`
- [ ] `RE::BSTTuple<T1, T2>::operator delete` — `static void (void *, std::size_t, std::align_val_t) noexcept`
- [ ] `RE::BSTTuple<T1, T2>::operator delete` — `static void (void *, void *) noexcept`
- [ ] `RE::BSTTuple<T1, T2>::operator delete[]` — `static void (void *) noexcept`
- [ ] `RE::BSTTuple<T1, T2>::operator delete[]` — `static void (void *, std::align_val_t) noexcept`
- [ ] `RE::BSTTuple<T1, T2>::operator delete[]` — `static void (void *, std::size_t) noexcept`
- [ ] `RE::BSTTuple<T1, T2>::operator delete[]` — `static void (void *, std::size_t, std::align_val_t) noexcept`
- [ ] `RE::BSTTuple<T1, T2>::operator delete[]` — `static void (void *, void *) noexcept`
- [ ] `RE::BSTTuple<T1, T2>::operator new` — `static void *(std::size_t)`
- [ ] `RE::BSTTuple<T1, T2>::operator new` — `static void *(std::size_t, std::align_val_t)`
- [ ] `RE::BSTTuple<T1, T2>::operator new` — `static void *(std::size_t, std::align_val_t, void *) noexcept`
- [ ] `RE::BSTTuple<T1, T2>::operator new` — `static void *(std::size_t, void *) noexcept`
- [ ] `RE::BSTTuple<T1, T2>::operator new[]` — `static void *(std::size_t)`
- [ ] `RE::BSTTuple<T1, T2>::operator new[]` — `static void *(std::size_t, std::align_val_t)`
- [ ] `RE::BSTTuple<T1, T2>::operator new[]` — `static void *(std::size_t, std::align_val_t, void *) noexcept`
- [ ] `RE::BSTTuple<T1, T2>::operator new[]` — `static void *(std::size_t, void *) noexcept`
- [ ] `RE::BaseBotConfirmCallback::operator delete` — `static void (void *) noexcept`
- [ ] `RE::BaseBotConfirmCallback::operator delete` — `static void (void *, std::align_val_t) noexcept`
- [ ] `RE::BaseBotConfirmCallback::operator delete` — `static void (void *, std::size_t) noexcept`
- [ ] `RE::BaseBotConfirmCallback::operator delete` — `static void (void *, std::size_t, std::align_val_t) noexcept`
- [ ] `RE::BaseBotConfirmCallback::operator delete` — `static void (void *, void *) noexcept`
- [ ] `RE::BaseBotConfirmCallback::operator delete[]` — `static void (void *) noexcept`
- [ ] `RE::BaseBotConfirmCallback::operator delete[]` — `static void (void *, std::align_val_t) noexcept`
- [ ] `RE::BaseBotConfirmCallback::operator delete[]` — `static void (void *, std::size_t) noexcept`
- [ ] `RE::BaseBotConfirmCallback::operator delete[]` — `static void (void *, std::size_t, std::align_val_t) noexcept`
- [ ] `RE::BaseBotConfirmCallback::operator delete[]` — `static void (void *, void *) noexcept`
- [ ] `RE::BaseBotConfirmCallback::operator new` — `static void *(std::size_t)`
- [ ] `RE::BaseBotConfirmCallback::operator new` — `static void *(std::size_t, std::align_val_t)`
- [ ] `RE::BaseBotConfirmCallback::operator new` — `static void *(std::size_t, std::align_val_t, void *) noexcept`
- [ ] `RE::BaseBotConfirmCallback::operator new` — `static void *(std::size_t, void *) noexcept`
- [ ] `RE::BaseBotConfirmCallback::operator new[]` — `static void *(std::size_t)`
- [ ] `RE::BaseBotConfirmCallback::operator new[]` — `static void *(std::size_t, std::align_val_t)`
- [ ] `RE::BaseBotConfirmCallback::operator new[]` — `static void *(std::size_t, std::align_val_t, void *) noexcept`
- [ ] `RE::BaseBotConfirmCallback::operator new[]` — `static void *(std::size_t, void *) noexcept`
- [ ] `RE::BaseFormComponent::operator delete` — `static void (void *) noexcept`
- [ ] `RE::BaseFormComponent::operator delete` — `static void (void *, std::align_val_t) noexcept`
- [ ] `RE::BaseFormComponent::operator delete` — `static void (void *, std::size_t) noexcept`
- [ ] `RE::BaseFormComponent::operator delete` — `static void (void *, std::size_t, std::align_val_t) noexcept`
- [ ] `RE::BaseFormComponent::operator delete` — `static void (void *, void *) noexcept`
- [ ] `RE::BaseFormComponent::operator delete[]` — `static void (void *) noexcept`
- [ ] `RE::BaseFormComponent::operator delete[]` — `static void (void *, std::align_val_t) noexcept`
- [ ] `RE::BaseFormComponent::operator delete[]` — `static void (void *, std::size_t) noexcept`
- [ ] `RE::BaseFormComponent::operator delete[]` — `static void (void *, std::size_t, std::align_val_t) noexcept`
- [ ] `RE::BaseFormComponent::operator delete[]` — `static void (void *, void *) noexcept`
- [ ] `RE::BaseFormComponent::operator new` — `static void *(std::size_t)`
- [ ] `RE::BaseFormComponent::operator new` — `static void *(std::size_t, std::align_val_t)`
- [ ] `RE::BaseFormComponent::operator new` — `static void *(std::size_t, std::align_val_t, void *) noexcept`
- [ ] `RE::BaseFormComponent::operator new` — `static void *(std::size_t, void *) noexcept`
- [ ] `RE::BaseFormComponent::operator new[]` — `static void *(std::size_t)`
- [ ] `RE::BaseFormComponent::operator new[]` — `static void *(std::size_t, std::align_val_t)`
- [ ] `RE::BaseFormComponent::operator new[]` — `static void *(std::size_t, std::align_val_t, void *) noexcept`
- [ ] `RE::BaseFormComponent::operator new[]` — `static void *(std::size_t, void *) noexcept`
- [ ] `RE::ContainerItemExtra::operator delete` — `static void (void *) noexcept`
- [ ] `RE::ContainerItemExtra::operator delete` — `static void (void *, std::align_val_t) noexcept`
- [ ] `RE::ContainerItemExtra::operator delete` — `static void (void *, std::size_t) noexcept`
- [ ] `RE::ContainerItemExtra::operator delete` — `static void (void *, std::size_t, std::align_val_t) noexcept`
- [ ] `RE::ContainerItemExtra::operator delete` — `static void (void *, void *) noexcept`
- [ ] `RE::ContainerItemExtra::operator delete[]` — `static void (void *) noexcept`
- [ ] `RE::ContainerItemExtra::operator delete[]` — `static void (void *, std::align_val_t) noexcept`
- [ ] `RE::ContainerItemExtra::operator delete[]` — `static void (void *, std::size_t) noexcept`
- [ ] `RE::ContainerItemExtra::operator delete[]` — `static void (void *, std::size_t, std::align_val_t) noexcept`
- [ ] `RE::ContainerItemExtra::operator delete[]` — `static void (void *, void *) noexcept`
- [ ] `RE::ContainerItemExtra::operator new` — `static void *(std::size_t)`
- [ ] `RE::ContainerItemExtra::operator new` — `static void *(std::size_t, std::align_val_t)`
- [ ] `RE::ContainerItemExtra::operator new` — `static void *(std::size_t, std::align_val_t, void *) noexcept`
- [ ] `RE::ContainerItemExtra::operator new` — `static void *(std::size_t, void *) noexcept`
- [ ] `RE::ContainerItemExtra::operator new[]` — `static void *(std::size_t)`
- [ ] `RE::ContainerItemExtra::operator new[]` — `static void *(std::size_t, std::align_val_t)`
- [ ] `RE::ContainerItemExtra::operator new[]` — `static void *(std::size_t, std::align_val_t, void *) noexcept`
- [ ] `RE::ContainerItemExtra::operator new[]` — `static void *(std::size_t, void *) noexcept`
- [ ] `RE::ContainerItemExtra::Conditional::operator delete` — `static void (void *) noexcept`
- [ ] `RE::ContainerItemExtra::Conditional::operator delete` — `static void (void *, std::align_val_t) noexcept`
- [ ] `RE::ContainerItemExtra::Conditional::operator delete` — `static void (void *, std::size_t) noexcept`
- [ ] `RE::ContainerItemExtra::Conditional::operator delete` — `static void (void *, std::size_t, std::align_val_t) noexcept`
- [ ] `RE::ContainerItemExtra::Conditional::operator delete` — `static void (void *, void *) noexcept`
- [ ] `RE::ContainerItemExtra::Conditional::operator delete[]` — `static void (void *) noexcept`
- [ ] `RE::ContainerItemExtra::Conditional::operator delete[]` — `static void (void *, std::align_val_t) noexcept`
- [ ] `RE::ContainerItemExtra::Conditional::operator delete[]` — `static void (void *, std::size_t) noexcept`
- [ ] `RE::ContainerItemExtra::Conditional::operator delete[]` — `static void (void *, std::size_t, std::align_val_t) noexcept`
- [ ] `RE::ContainerItemExtra::Conditional::operator delete[]` — `static void (void *, void *) noexcept`
- [ ] `RE::ContainerItemExtra::Conditional::operator new` — `static void *(std::size_t)`
- [ ] `RE::ContainerItemExtra::Conditional::operator new` — `static void *(std::size_t, std::align_val_t)`
- [ ] `RE::ContainerItemExtra::Conditional::operator new` — `static void *(std::size_t, std::align_val_t, void *) noexcept`
- [ ] `RE::ContainerItemExtra::Conditional::operator new` — `static void *(std::size_t, void *) noexcept`
- [ ] `RE::ContainerItemExtra::Conditional::operator new[]` — `static void *(std::size_t)`
- [ ] `RE::ContainerItemExtra::Conditional::operator new[]` — `static void *(std::size_t, std::align_val_t)`
- [ ] `RE::ContainerItemExtra::Conditional::operator new[]` — `static void *(std::size_t, std::align_val_t, void *) noexcept`
- [ ] `RE::ContainerItemExtra::Conditional::operator new[]` — `static void *(std::size_t, void *) noexcept`
- [ ] `RE::ContainerObject::operator delete` — `static void (void *) noexcept`
- [ ] `RE::ContainerObject::operator delete` — `static void (void *, std::align_val_t) noexcept`
- [ ] `RE::ContainerObject::operator delete` — `static void (void *, std::size_t) noexcept`
- [ ] `RE::ContainerObject::operator delete` — `static void (void *, std::size_t, std::align_val_t) noexcept`
- [ ] `RE::ContainerObject::operator delete` — `static void (void *, void *) noexcept`
- [ ] `RE::ContainerObject::operator delete[]` — `static void (void *) noexcept`
- [ ] `RE::ContainerObject::operator delete[]` — `static void (void *, std::align_val_t) noexcept`
- [ ] `RE::ContainerObject::operator delete[]` — `static void (void *, std::size_t) noexcept`
- [ ] `RE::ContainerObject::operator delete[]` — `static void (void *, std::size_t, std::align_val_t) noexcept`
- [ ] `RE::ContainerObject::operator delete[]` — `static void (void *, void *) noexcept`
- [ ] `RE::ContainerObject::operator new` — `static void *(std::size_t)`
- [ ] `RE::ContainerObject::operator new` — `static void *(std::size_t, std::align_val_t)`
- [ ] `RE::ContainerObject::operator new` — `static void *(std::size_t, std::align_val_t, void *) noexcept`
- [ ] `RE::ContainerObject::operator new` — `static void *(std::size_t, void *) noexcept`
- [ ] `RE::ContainerObject::operator new[]` — `static void *(std::size_t)`
- [ ] `RE::ContainerObject::operator new[]` — `static void *(std::size_t, std::align_val_t)`
- [ ] `RE::ContainerObject::operator new[]` — `static void *(std::size_t, std::align_val_t, void *) noexcept`
- [ ] `RE::ContainerObject::operator new[]` — `static void *(std::size_t, void *) noexcept`
- [ ] `RE::ExamineConfirmMenu::ICallback::operator delete` — `static void (void *) noexcept`
- [ ] `RE::ExamineConfirmMenu::ICallback::operator delete` — `static void (void *, std::align_val_t) noexcept`
- [ ] `RE::ExamineConfirmMenu::ICallback::operator delete` — `static void (void *, std::size_t) noexcept`
- [ ] `RE::ExamineConfirmMenu::ICallback::operator delete` — `static void (void *, std::size_t, std::align_val_t) noexcept`
- [ ] `RE::ExamineConfirmMenu::ICallback::operator delete` — `static void (void *, void *) noexcept`
- [ ] `RE::ExamineConfirmMenu::ICallback::operator delete[]` — `static void (void *) noexcept`
- [ ] `RE::ExamineConfirmMenu::ICallback::operator delete[]` — `static void (void *, std::align_val_t) noexcept`
- [ ] `RE::ExamineConfirmMenu::ICallback::operator delete[]` — `static void (void *, std::size_t) noexcept`
- [ ] `RE::ExamineConfirmMenu::ICallback::operator delete[]` — `static void (void *, std::size_t, std::align_val_t) noexcept`
- [ ] `RE::ExamineConfirmMenu::ICallback::operator delete[]` — `static void (void *, void *) noexcept`
- [ ] `RE::ExamineConfirmMenu::ICallback::operator new` — `static void *(std::size_t)`
- [ ] `RE::ExamineConfirmMenu::ICallback::operator new` — `static void *(std::size_t, std::align_val_t)`
- [ ] `RE::ExamineConfirmMenu::ICallback::operator new` — `static void *(std::size_t, std::align_val_t, void *) noexcept`
- [ ] `RE::ExamineConfirmMenu::ICallback::operator new` — `static void *(std::size_t, void *) noexcept`
- [ ] `RE::ExamineConfirmMenu::ICallback::operator new[]` — `static void *(std::size_t)`
- [ ] `RE::ExamineConfirmMenu::ICallback::operator new[]` — `static void *(std::size_t, std::align_val_t)`
- [ ] `RE::ExamineConfirmMenu::ICallback::operator new[]` — `static void *(std::size_t, std::align_val_t, void *) noexcept`
- [ ] `RE::ExamineConfirmMenu::ICallback::operator new[]` — `static void *(std::size_t, void *) noexcept`
- [ ] `RE::ExamineConfirmMenu::InitData::operator delete` — `static void (void *) noexcept`
- [ ] `RE::ExamineConfirmMenu::InitData::operator delete` — `static void (void *, std::align_val_t) noexcept`
- [ ] `RE::ExamineConfirmMenu::InitData::operator delete` — `static void (void *, std::size_t) noexcept`
- [ ] `RE::ExamineConfirmMenu::InitData::operator delete` — `static void (void *, std::size_t, std::align_val_t) noexcept`
- [ ] `RE::ExamineConfirmMenu::InitData::operator delete` — `static void (void *, void *) noexcept`
- [ ] `RE::ExamineConfirmMenu::InitData::operator delete[]` — `static void (void *) noexcept`
- [ ] `RE::ExamineConfirmMenu::InitData::operator delete[]` — `static void (void *, std::align_val_t) noexcept`
- [ ] `RE::ExamineConfirmMenu::InitData::operator delete[]` — `static void (void *, std::size_t) noexcept`
- [ ] `RE::ExamineConfirmMenu::InitData::operator delete[]` — `static void (void *, std::size_t, std::align_val_t) noexcept`
- [ ] `RE::ExamineConfirmMenu::InitData::operator delete[]` — `static void (void *, void *) noexcept`
- [ ] `RE::ExamineConfirmMenu::InitData::operator new` — `static void *(std::size_t)`
- [ ] `RE::ExamineConfirmMenu::InitData::operator new` — `static void *(std::size_t, std::align_val_t)`
- [ ] `RE::ExamineConfirmMenu::InitData::operator new` — `static void *(std::size_t, std::align_val_t, void *) noexcept`
- [ ] `RE::ExamineConfirmMenu::InitData::operator new` — `static void *(std::size_t, void *) noexcept`
- [ ] `RE::ExamineConfirmMenu::InitData::operator new[]` — `static void *(std::size_t)`
- [ ] `RE::ExamineConfirmMenu::InitData::operator new[]` — `static void *(std::size_t, std::align_val_t)`
- [ ] `RE::ExamineConfirmMenu::InitData::operator new[]` — `static void *(std::size_t, std::align_val_t, void *) noexcept`
- [ ] `RE::ExamineConfirmMenu::InitData::operator new[]` — `static void *(std::size_t, void *) noexcept`
- [ ] `RE::ExamineConfirmMenu::InitDataRepairFailure::operator delete` — `static void (void *) noexcept`
- [ ] `RE::ExamineConfirmMenu::InitDataRepairFailure::operator delete` — `static void (void *, std::align_val_t) noexcept`
- [ ] `RE::ExamineConfirmMenu::InitDataRepairFailure::operator delete` — `static void (void *, std::size_t) noexcept`
- [ ] `RE::ExamineConfirmMenu::InitDataRepairFailure::operator delete` — `static void (void *, std::size_t, std::align_val_t) noexcept`
- [ ] `RE::ExamineConfirmMenu::InitDataRepairFailure::operator delete` — `static void (void *, void *) noexcept`
- [ ] `RE::ExamineConfirmMenu::InitDataRepairFailure::operator delete[]` — `static void (void *) noexcept`
- [ ] `RE::ExamineConfirmMenu::InitDataRepairFailure::operator delete[]` — `static void (void *, std::align_val_t) noexcept`
- [ ] `RE::ExamineConfirmMenu::InitDataRepairFailure::operator delete[]` — `static void (void *, std::size_t) noexcept`
- [ ] `RE::ExamineConfirmMenu::InitDataRepairFailure::operator delete[]` — `static void (void *, std::size_t, std::align_val_t) noexcept`
- [ ] `RE::ExamineConfirmMenu::InitDataRepairFailure::operator delete[]` — `static void (void *, void *) noexcept`
- [ ] `RE::ExamineConfirmMenu::InitDataRepairFailure::operator new` — `static void *(std::size_t)`
- [ ] `RE::ExamineConfirmMenu::InitDataRepairFailure::operator new` — `static void *(std::size_t, std::align_val_t)`
- [ ] `RE::ExamineConfirmMenu::InitDataRepairFailure::operator new` — `static void *(std::size_t, std::align_val_t, void *) noexcept`
- [ ] `RE::ExamineConfirmMenu::InitDataRepairFailure::operator new` — `static void *(std::size_t, void *) noexcept`
- [ ] `RE::ExamineConfirmMenu::InitDataRepairFailure::operator new[]` — `static void *(std::size_t)`
- [ ] `RE::ExamineConfirmMenu::InitDataRepairFailure::operator new[]` — `static void *(std::size_t, std::align_val_t)`
- [ ] `RE::ExamineConfirmMenu::InitDataRepairFailure::operator new[]` — `static void *(std::size_t, std::align_val_t, void *) noexcept`
- [ ] `RE::ExamineConfirmMenu::InitDataRepairFailure::operator new[]` — `static void *(std::size_t, void *) noexcept`
- [ ] `RE::ExamineConfirmMenu::InitDataScrap::operator delete` — `static void (void *) noexcept`
- [ ] `RE::ExamineConfirmMenu::InitDataScrap::operator delete` — `static void (void *, std::align_val_t) noexcept`
- [ ] `RE::ExamineConfirmMenu::InitDataScrap::operator delete` — `static void (void *, std::size_t) noexcept`
- [ ] `RE::ExamineConfirmMenu::InitDataScrap::operator delete` — `static void (void *, std::size_t, std::align_val_t) noexcept`
- [ ] `RE::ExamineConfirmMenu::InitDataScrap::operator delete` — `static void (void *, void *) noexcept`
- [ ] `RE::ExamineConfirmMenu::InitDataScrap::operator delete[]` — `static void (void *) noexcept`
- [ ] `RE::ExamineConfirmMenu::InitDataScrap::operator delete[]` — `static void (void *, std::align_val_t) noexcept`
- [ ] `RE::ExamineConfirmMenu::InitDataScrap::operator delete[]` — `static void (void *, std::size_t) noexcept`
- [ ] `RE::ExamineConfirmMenu::InitDataScrap::operator delete[]` — `static void (void *, std::size_t, std::align_val_t) noexcept`
- [ ] `RE::ExamineConfirmMenu::InitDataScrap::operator delete[]` — `static void (void *, void *) noexcept`
- [ ] `RE::ExamineConfirmMenu::InitDataScrap::operator new` — `static void *(std::size_t)`
- [ ] `RE::ExamineConfirmMenu::InitDataScrap::operator new` — `static void *(std::size_t, std::align_val_t)`
- [ ] `RE::ExamineConfirmMenu::InitDataScrap::operator new` — `static void *(std::size_t, std::align_val_t, void *) noexcept`
- [ ] `RE::ExamineConfirmMenu::InitDataScrap::operator new` — `static void *(std::size_t, void *) noexcept`
- [ ] `RE::ExamineConfirmMenu::InitDataScrap::operator new[]` — `static void *(std::size_t)`
- [ ] `RE::ExamineConfirmMenu::InitDataScrap::operator new[]` — `static void *(std::size_t, std::align_val_t)`
- [ ] `RE::ExamineConfirmMenu::InitDataScrap::operator new[]` — `static void *(std::size_t, std::align_val_t, void *) noexcept`
- [ ] `RE::ExamineConfirmMenu::InitDataScrap::operator new[]` — `static void *(std::size_t, void *) noexcept`
- [ ] `RE::ExtraDataList::operator delete` — `static void (void *) noexcept`
- [ ] `RE::ExtraDataList::operator delete` — `static void (void *, std::align_val_t) noexcept`
- [ ] `RE::ExtraDataList::operator delete` — `static void (void *, std::size_t) noexcept`
- [ ] `RE::ExtraDataList::operator delete` — `static void (void *, std::size_t, std::align_val_t) noexcept`
- [ ] `RE::ExtraDataList::operator delete` — `static void (void *, void *) noexcept`
- [ ] `RE::ExtraDataList::operator delete[]` — `static void (void *) noexcept`
- [ ] `RE::ExtraDataList::operator delete[]` — `static void (void *, std::align_val_t) noexcept`
- [ ] `RE::ExtraDataList::operator delete[]` — `static void (void *, std::size_t) noexcept`
- [ ] `RE::ExtraDataList::operator delete[]` — `static void (void *, std::size_t, std::align_val_t) noexcept`
- [ ] `RE::ExtraDataList::operator delete[]` — `static void (void *, void *) noexcept`
- [ ] `RE::ExtraDataList::operator new` — `static void *(std::size_t)`
- [ ] `RE::ExtraDataList::operator new` — `static void *(std::size_t, std::align_val_t)`
- [ ] `RE::ExtraDataList::operator new` — `static void *(std::size_t, std::align_val_t, void *) noexcept`
- [ ] `RE::ExtraDataList::operator new` — `static void *(std::size_t, void *) noexcept`
- [ ] `RE::ExtraDataList::operator new[]` — `static void *(std::size_t)`
- [ ] `RE::ExtraDataList::operator new[]` — `static void *(std::size_t, std::align_val_t)`
- [ ] `RE::ExtraDataList::operator new[]` — `static void *(std::size_t, std::align_val_t, void *) noexcept`
- [ ] `RE::ExtraDataList::operator new[]` — `static void *(std::size_t, void *) noexcept`
- [ ] `RE::GameScript::DelayFunctor::operator delete` — `static void (void *) noexcept`
- [ ] `RE::GameScript::DelayFunctor::operator delete` — `static void (void *, std::align_val_t) noexcept`
- [ ] `RE::GameScript::DelayFunctor::operator delete` — `static void (void *, std::size_t) noexcept`
- [ ] `RE::GameScript::DelayFunctor::operator delete` — `static void (void *, std::size_t, std::align_val_t) noexcept`
- [ ] `RE::GameScript::DelayFunctor::operator delete` — `static void (void *, void *) noexcept`
- [ ] `RE::GameScript::DelayFunctor::operator delete[]` — `static void (void *) noexcept`
- [ ] `RE::GameScript::DelayFunctor::operator delete[]` — `static void (void *, std::align_val_t) noexcept`
- [ ] `RE::GameScript::DelayFunctor::operator delete[]` — `static void (void *, std::size_t) noexcept`
- [ ] `RE::GameScript::DelayFunctor::operator delete[]` — `static void (void *, std::size_t, std::align_val_t) noexcept`
- [ ] `RE::GameScript::DelayFunctor::operator delete[]` — `static void (void *, void *) noexcept`
- [ ] `RE::GameScript::DelayFunctor::operator new` — `static void *(std::size_t)`
- [ ] `RE::GameScript::DelayFunctor::operator new` — `static void *(std::size_t, std::align_val_t)`
- [ ] `RE::GameScript::DelayFunctor::operator new` — `static void *(std::size_t, std::align_val_t, void *) noexcept`
- [ ] `RE::GameScript::DelayFunctor::operator new` — `static void *(std::size_t, void *) noexcept`
- [ ] `RE::GameScript::DelayFunctor::operator new[]` — `static void *(std::size_t)`
- [ ] `RE::GameScript::DelayFunctor::operator new[]` — `static void *(std::size_t, std::align_val_t)`
- [ ] `RE::GameScript::DelayFunctor::operator new[]` — `static void *(std::size_t, std::align_val_t, void *) noexcept`
- [ ] `RE::GameScript::DelayFunctor::operator new[]` — `static void *(std::size_t, void *) noexcept`
- [ ] `Allocate` — `void *(std::size_t, std::uint32_t, bool)`
- [ ] `Deallocate` — `void (void *, bool)`
- [ ] `GetSingleton` — `static MemoryManager &()`
- [ ] `GetThreadScrapHeap` — `ScrapHeap *()`
- [ ] `Reallocate` — `void *(void *, std::size_t, std::uint32_t, bool)`
- [ ] `RegisterMemoryManager` — `void ()`
- [ ] `RE::MemoryManager::AutoScrapBuffer::GetPtr` — `void *() const noexcept`
- [ ] `RE::ModConfirmCallback::operator delete` — `static void (void *) noexcept`
- [ ] `RE::ModConfirmCallback::operator delete` — `static void (void *, std::align_val_t) noexcept`
- [ ] `RE::ModConfirmCallback::operator delete` — `static void (void *, std::size_t) noexcept`
- [ ] `RE::ModConfirmCallback::operator delete` — `static void (void *, std::size_t, std::align_val_t) noexcept`
- [ ] `RE::ModConfirmCallback::operator delete` — `static void (void *, void *) noexcept`
- [ ] `RE::ModConfirmCallback::operator delete[]` — `static void (void *) noexcept`
- [ ] `RE::ModConfirmCallback::operator delete[]` — `static void (void *, std::align_val_t) noexcept`
- [ ] `RE::ModConfirmCallback::operator delete[]` — `static void (void *, std::size_t) noexcept`
- [ ] `RE::ModConfirmCallback::operator delete[]` — `static void (void *, std::size_t, std::align_val_t) noexcept`
- [ ] `RE::ModConfirmCallback::operator delete[]` — `static void (void *, void *) noexcept`
- [ ] `RE::ModConfirmCallback::operator new` — `static void *(std::size_t)`
- [ ] `RE::ModConfirmCallback::operator new` — `static void *(std::size_t, std::align_val_t)`
- [ ] `RE::ModConfirmCallback::operator new` — `static void *(std::size_t, std::align_val_t, void *) noexcept`
- [ ] `RE::ModConfirmCallback::operator new` — `static void *(std::size_t, void *) noexcept`
- [ ] `RE::ModConfirmCallback::operator new[]` — `static void *(std::size_t)`
- [ ] `RE::ModConfirmCallback::operator new[]` — `static void *(std::size_t, std::align_val_t)`
- [ ] `RE::ModConfirmCallback::operator new[]` — `static void *(std::size_t, std::align_val_t, void *) noexcept`
- [ ] `RE::ModConfirmCallback::operator new[]` — `static void *(std::size_t, void *) noexcept`
- [ ] `RE::NiAVObject::operator delete` — `static void (void *) noexcept`
- [ ] `RE::NiAVObject::operator delete` — `static void (void *, std::align_val_t) noexcept`
- [ ] `RE::NiAVObject::operator delete` — `static void (void *, std::size_t) noexcept`
- [ ] `RE::NiAVObject::operator delete` — `static void (void *, std::size_t, std::align_val_t) noexcept`
- [ ] `RE::NiAVObject::operator delete` — `static void (void *, void *) noexcept`
- [ ] `RE::NiAVObject::operator delete[]` — `static void (void *) noexcept`
- [ ] `RE::NiAVObject::operator delete[]` — `static void (void *, std::align_val_t) noexcept`
- [ ] `RE::NiAVObject::operator delete[]` — `static void (void *, std::size_t) noexcept`
- [ ] `RE::NiAVObject::operator delete[]` — `static void (void *, std::size_t, std::align_val_t) noexcept`
- [ ] `RE::NiAVObject::operator delete[]` — `static void (void *, void *) noexcept`
- [ ] `RE::NiAVObject::operator new` — `static void *(std::size_t)`
- [ ] `RE::NiAVObject::operator new` — `static void *(std::size_t, std::align_val_t)`
- [ ] `RE::NiAVObject::operator new` — `static void *(std::size_t, std::align_val_t, void *) noexcept`
- [ ] `RE::NiAVObject::operator new` — `static void *(std::size_t, void *) noexcept`
- [ ] `RE::NiAVObject::operator new[]` — `static void *(std::size_t)`
- [ ] `RE::NiAVObject::operator new[]` — `static void *(std::size_t, std::align_val_t)`
- [ ] `RE::NiAVObject::operator new[]` — `static void *(std::size_t, std::align_val_t, void *) noexcept`
- [ ] `RE::NiAVObject::operator new[]` — `static void *(std::size_t, void *) noexcept`
- [ ] `RE::NiAlphaProperty::operator delete` — `static void (void *) noexcept`
- [ ] `RE::NiAlphaProperty::operator delete` — `static void (void *, std::align_val_t) noexcept`
- [ ] `RE::NiAlphaProperty::operator delete` — `static void (void *, std::size_t) noexcept`
- [ ] `RE::NiAlphaProperty::operator delete` — `static void (void *, std::size_t, std::align_val_t) noexcept`
- [ ] `RE::NiAlphaProperty::operator delete` — `static void (void *, void *) noexcept`
- [ ] `RE::NiAlphaProperty::operator delete[]` — `static void (void *) noexcept`
- [ ] `RE::NiAlphaProperty::operator delete[]` — `static void (void *, std::align_val_t) noexcept`
- [ ] `RE::NiAlphaProperty::operator delete[]` — `static void (void *, std::size_t) noexcept`
- [ ] `RE::NiAlphaProperty::operator delete[]` — `static void (void *, std::size_t, std::align_val_t) noexcept`
- [ ] `RE::NiAlphaProperty::operator delete[]` — `static void (void *, void *) noexcept`
- [ ] `RE::NiAlphaProperty::operator new` — `static void *(std::size_t)`
- [ ] `RE::NiAlphaProperty::operator new` — `static void *(std::size_t, std::align_val_t)`
- [ ] `RE::NiAlphaProperty::operator new` — `static void *(std::size_t, std::align_val_t, void *) noexcept`
- [ ] `RE::NiAlphaProperty::operator new` — `static void *(std::size_t, void *) noexcept`
- [ ] `RE::NiAlphaProperty::operator new[]` — `static void *(std::size_t)`
- [ ] `RE::NiAlphaProperty::operator new[]` — `static void *(std::size_t, std::align_val_t)`
- [ ] `RE::NiAlphaProperty::operator new[]` — `static void *(std::size_t, std::align_val_t, void *) noexcept`
- [ ] `RE::NiAlphaProperty::operator new[]` — `static void *(std::size_t, void *) noexcept`
- [ ] `RE::NiNode::operator delete` — `static void (void *) noexcept`
- [ ] `RE::NiNode::operator delete` — `static void (void *, std::align_val_t) noexcept`
- [ ] `RE::NiNode::operator delete` — `static void (void *, std::size_t) noexcept`
- [ ] `RE::NiNode::operator delete` — `static void (void *, std::size_t, std::align_val_t) noexcept`
- [ ] `RE::NiNode::operator delete` — `static void (void *, void *) noexcept`
- [ ] `RE::NiNode::operator delete[]` — `static void (void *) noexcept`
- [ ] `RE::NiNode::operator delete[]` — `static void (void *, std::align_val_t) noexcept`
- [ ] `RE::NiNode::operator delete[]` — `static void (void *, std::size_t) noexcept`
- [ ] `RE::NiNode::operator delete[]` — `static void (void *, std::size_t, std::align_val_t) noexcept`
- [ ] `RE::NiNode::operator delete[]` — `static void (void *, void *) noexcept`
- [ ] `RE::NiNode::operator new` — `static void *(std::size_t)`
- [ ] `RE::NiNode::operator new` — `static void *(std::size_t, std::align_val_t)`
- [ ] `RE::NiNode::operator new` — `static void *(std::size_t, std::align_val_t, void *) noexcept`
- [ ] `RE::NiNode::operator new` — `static void *(std::size_t, void *) noexcept`
- [ ] `RE::NiNode::operator new[]` — `static void *(std::size_t)`
- [ ] `RE::NiNode::operator new[]` — `static void *(std::size_t, std::align_val_t)`
- [ ] `RE::NiNode::operator new[]` — `static void *(std::size_t, std::align_val_t, void *) noexcept`
- [ ] `RE::NiNode::operator new[]` — `static void *(std::size_t, void *) noexcept`
- [ ] `RE::NiObject::operator delete` — `static void (void *) noexcept`
- [ ] `RE::NiObject::operator delete` — `static void (void *, std::align_val_t) noexcept`
- [ ] `RE::NiObject::operator delete` — `static void (void *, std::size_t) noexcept`
- [ ] `RE::NiObject::operator delete` — `static void (void *, std::size_t, std::align_val_t) noexcept`
- [ ] `RE::NiObject::operator delete` — `static void (void *, void *) noexcept`
- [ ] `RE::NiObject::operator delete[]` — `static void (void *) noexcept`
- [ ] `RE::NiObject::operator delete[]` — `static void (void *, std::align_val_t) noexcept`
- [ ] `RE::NiObject::operator delete[]` — `static void (void *, std::size_t) noexcept`
- [ ] `RE::NiObject::operator delete[]` — `static void (void *, std::size_t, std::align_val_t) noexcept`
- [ ] `RE::NiObject::operator delete[]` — `static void (void *, void *) noexcept`
- [ ] `RE::NiObject::operator new` — `static void *(std::size_t)`
- [ ] `RE::NiObject::operator new` — `static void *(std::size_t, std::align_val_t)`
- [ ] `RE::NiObject::operator new` — `static void *(std::size_t, std::align_val_t, void *) noexcept`
- [ ] `RE::NiObject::operator new` — `static void *(std::size_t, void *) noexcept`
- [ ] `RE::NiObject::operator new[]` — `static void *(std::size_t)`
- [ ] `RE::NiObject::operator new[]` — `static void *(std::size_t, std::align_val_t)`
- [ ] `RE::NiObject::operator new[]` — `static void *(std::size_t, std::align_val_t, void *) noexcept`
- [ ] `RE::NiObject::operator new[]` — `static void *(std::size_t, void *) noexcept`
- [ ] `RE::NiObjectNET::operator delete` — `static void (void *) noexcept`
- [ ] `RE::NiObjectNET::operator delete` — `static void (void *, std::align_val_t) noexcept`
- [ ] `RE::NiObjectNET::operator delete` — `static void (void *, std::size_t) noexcept`
- [ ] `RE::NiObjectNET::operator delete` — `static void (void *, std::size_t, std::align_val_t) noexcept`
- [ ] `RE::NiObjectNET::operator delete` — `static void (void *, void *) noexcept`
- [ ] `RE::NiObjectNET::operator delete[]` — `static void (void *) noexcept`
- [ ] `RE::NiObjectNET::operator delete[]` — `static void (void *, std::align_val_t) noexcept`
- [ ] `RE::NiObjectNET::operator delete[]` — `static void (void *, std::size_t) noexcept`
- [ ] `RE::NiObjectNET::operator delete[]` — `static void (void *, std::size_t, std::align_val_t) noexcept`
- [ ] `RE::NiObjectNET::operator delete[]` — `static void (void *, void *) noexcept`
- [ ] `RE::NiObjectNET::operator new` — `static void *(std::size_t)`
- [ ] `RE::NiObjectNET::operator new` — `static void *(std::size_t, std::align_val_t)`
- [ ] `RE::NiObjectNET::operator new` — `static void *(std::size_t, std::align_val_t, void *) noexcept`
- [ ] `RE::NiObjectNET::operator new` — `static void *(std::size_t, void *) noexcept`
- [ ] `RE::NiObjectNET::operator new[]` — `static void *(std::size_t)`
- [ ] `RE::NiObjectNET::operator new[]` — `static void *(std::size_t, std::align_val_t)`
- [ ] `RE::NiObjectNET::operator new[]` — `static void *(std::size_t, std::align_val_t, void *) noexcept`
- [ ] `RE::NiObjectNET::operator new[]` — `static void *(std::size_t, void *) noexcept`
- [ ] `RE::NiRefObject::operator delete` — `static void (void *) noexcept`
- [ ] `RE::NiRefObject::operator delete` — `static void (void *, std::align_val_t) noexcept`
- [ ] `RE::NiRefObject::operator delete` — `static void (void *, std::size_t) noexcept`
- [ ] `RE::NiRefObject::operator delete` — `static void (void *, std::size_t, std::align_val_t) noexcept`
- [ ] `RE::NiRefObject::operator delete` — `static void (void *, void *) noexcept`
- [ ] `RE::NiRefObject::operator delete[]` — `static void (void *) noexcept`
- [ ] `RE::NiRefObject::operator delete[]` — `static void (void *, std::align_val_t) noexcept`
- [ ] `RE::NiRefObject::operator delete[]` — `static void (void *, std::size_t) noexcept`
- [ ] `RE::NiRefObject::operator delete[]` — `static void (void *, std::size_t, std::align_val_t) noexcept`
- [ ] `RE::NiRefObject::operator delete[]` — `static void (void *, void *) noexcept`
- [ ] `RE::NiRefObject::operator new` — `static void *(std::size_t)`
- [ ] `RE::NiRefObject::operator new` — `static void *(std::size_t, std::align_val_t)`
- [ ] `RE::NiRefObject::operator new` — `static void *(std::size_t, std::align_val_t, void *) noexcept`
- [ ] `RE::NiRefObject::operator new` — `static void *(std::size_t, void *) noexcept`
- [ ] `RE::NiRefObject::operator new[]` — `static void *(std::size_t)`
- [ ] `RE::NiRefObject::operator new[]` — `static void *(std::size_t, std::align_val_t)`
- [ ] `RE::NiRefObject::operator new[]` — `static void *(std::size_t, std::align_val_t, void *) noexcept`
- [ ] `RE::NiRefObject::operator new[]` — `static void *(std::size_t, void *) noexcept`
- [ ] `RE::NiTMapItem<Key, T>::operator delete` — `static void (void *) noexcept`
- [ ] `RE::NiTMapItem<Key, T>::operator delete` — `static void (void *, std::align_val_t) noexcept`
- [ ] `RE::NiTMapItem<Key, T>::operator delete` — `static void (void *, std::size_t) noexcept`
- [ ] `RE::NiTMapItem<Key, T>::operator delete` — `static void (void *, std::size_t, std::align_val_t) noexcept`
- [ ] `RE::NiTMapItem<Key, T>::operator delete` — `static void (void *, void *) noexcept`
- [ ] `RE::NiTMapItem<Key, T>::operator delete[]` — `static void (void *) noexcept`
- [ ] `RE::NiTMapItem<Key, T>::operator delete[]` — `static void (void *, std::align_val_t) noexcept`
- [ ] `RE::NiTMapItem<Key, T>::operator delete[]` — `static void (void *, std::size_t) noexcept`
- [ ] `RE::NiTMapItem<Key, T>::operator delete[]` — `static void (void *, std::size_t, std::align_val_t) noexcept`
- [ ] `RE::NiTMapItem<Key, T>::operator delete[]` — `static void (void *, void *) noexcept`
- [ ] `RE::NiTMapItem<Key, T>::operator new` — `static void *(std::size_t)`
- [ ] `RE::NiTMapItem<Key, T>::operator new` — `static void *(std::size_t, std::align_val_t)`
- [ ] `RE::NiTMapItem<Key, T>::operator new` — `static void *(std::size_t, std::align_val_t, void *) noexcept`
- [ ] `RE::NiTMapItem<Key, T>::operator new` — `static void *(std::size_t, void *) noexcept`
- [ ] `RE::NiTMapItem<Key, T>::operator new[]` — `static void *(std::size_t)`
- [ ] `RE::NiTMapItem<Key, T>::operator new[]` — `static void *(std::size_t, std::align_val_t)`
- [ ] `RE::NiTMapItem<Key, T>::operator new[]` — `static void *(std::size_t, std::align_val_t, void *) noexcept`
- [ ] `RE::NiTMapItem<Key, T>::operator new[]` — `static void *(std::size_t, void *) noexcept`
- [ ] `RE::PerkRankData::operator delete` — `static void (void *) noexcept`
- [ ] `RE::PerkRankData::operator delete` — `static void (void *, std::align_val_t) noexcept`
- [ ] `RE::PerkRankData::operator delete` — `static void (void *, std::size_t) noexcept`
- [ ] `RE::PerkRankData::operator delete` — `static void (void *, std::size_t, std::align_val_t) noexcept`
- [ ] `RE::PerkRankData::operator delete` — `static void (void *, void *) noexcept`
- [ ] `RE::PerkRankData::operator delete[]` — `static void (void *) noexcept`
- [ ] `RE::PerkRankData::operator delete[]` — `static void (void *, std::align_val_t) noexcept`
- [ ] `RE::PerkRankData::operator delete[]` — `static void (void *, std::size_t) noexcept`
- [ ] `RE::PerkRankData::operator delete[]` — `static void (void *, std::size_t, std::align_val_t) noexcept`
- [ ] `RE::PerkRankData::operator delete[]` — `static void (void *, void *) noexcept`
- [ ] `RE::PerkRankData::operator new` — `static void *(std::size_t)`
- [ ] `RE::PerkRankData::operator new` — `static void *(std::size_t, std::align_val_t)`
- [ ] `RE::PerkRankData::operator new` — `static void *(std::size_t, std::align_val_t, void *) noexcept`
- [ ] `RE::PerkRankData::operator new` — `static void *(std::size_t, void *) noexcept`
- [ ] `RE::PerkRankData::operator new[]` — `static void *(std::size_t)`
- [ ] `RE::PerkRankData::operator new[]` — `static void *(std::size_t, std::align_val_t)`
- [ ] `RE::PerkRankData::operator new[]` — `static void *(std::size_t, std::align_val_t, void *) noexcept`
- [ ] `RE::PerkRankData::operator new[]` — `static void *(std::size_t, void *) noexcept`
- [ ] `RE::PipboyValue::operator delete` — `static void (void *) noexcept`
- [ ] `RE::PipboyValue::operator delete` — `static void (void *, std::align_val_t) noexcept`
- [ ] `RE::PipboyValue::operator delete` — `static void (void *, std::size_t) noexcept`
- [ ] `RE::PipboyValue::operator delete` — `static void (void *, std::size_t, std::align_val_t) noexcept`
- [ ] `RE::PipboyValue::operator delete` — `static void (void *, void *) noexcept`
- [ ] `RE::PipboyValue::operator delete[]` — `static void (void *) noexcept`
- [ ] `RE::PipboyValue::operator delete[]` — `static void (void *, std::align_val_t) noexcept`
- [ ] `RE::PipboyValue::operator delete[]` — `static void (void *, std::size_t) noexcept`
- [ ] `RE::PipboyValue::operator delete[]` — `static void (void *, std::size_t, std::align_val_t) noexcept`
- [ ] `RE::PipboyValue::operator delete[]` — `static void (void *, void *) noexcept`
- [ ] `RE::PipboyValue::operator new` — `static void *(std::size_t)`
- [ ] `RE::PipboyValue::operator new` — `static void *(std::size_t, std::align_val_t)`
- [ ] `RE::PipboyValue::operator new` — `static void *(std::size_t, std::align_val_t, void *) noexcept`
- [ ] `RE::PipboyValue::operator new` — `static void *(std::size_t, void *) noexcept`
- [ ] `RE::PipboyValue::operator new[]` — `static void *(std::size_t)`
- [ ] `RE::PipboyValue::operator new[]` — `static void *(std::size_t, std::align_val_t)`
- [ ] `RE::PipboyValue::operator new[]` — `static void *(std::size_t, std::align_val_t, void *) noexcept`
- [ ] `RE::PipboyValue::operator new[]` — `static void *(std::size_t, void *) noexcept`
- [ ] `RE::RepairFailureCallback::operator delete` — `static void (void *) noexcept`
- [ ] `RE::RepairFailureCallback::operator delete` — `static void (void *, std::align_val_t) noexcept`
- [ ] `RE::RepairFailureCallback::operator delete` — `static void (void *, std::size_t) noexcept`
- [ ] `RE::RepairFailureCallback::operator delete` — `static void (void *, std::size_t, std::align_val_t) noexcept`
- [ ] `RE::RepairFailureCallback::operator delete` — `static void (void *, void *) noexcept`
- [ ] `RE::RepairFailureCallback::operator delete[]` — `static void (void *) noexcept`
- [ ] `RE::RepairFailureCallback::operator delete[]` — `static void (void *, std::align_val_t) noexcept`
- [ ] `RE::RepairFailureCallback::operator delete[]` — `static void (void *, std::size_t) noexcept`
- [ ] `RE::RepairFailureCallback::operator delete[]` — `static void (void *, std::size_t, std::align_val_t) noexcept`
- [ ] `RE::RepairFailureCallback::operator delete[]` — `static void (void *, void *) noexcept`
- [ ] `RE::RepairFailureCallback::operator new` — `static void *(std::size_t)`
- [ ] `RE::RepairFailureCallback::operator new` — `static void *(std::size_t, std::align_val_t)`
- [ ] `RE::RepairFailureCallback::operator new` — `static void *(std::size_t, std::align_val_t, void *) noexcept`
- [ ] `RE::RepairFailureCallback::operator new` — `static void *(std::size_t, void *) noexcept`
- [ ] `RE::RepairFailureCallback::operator new[]` — `static void *(std::size_t)`
- [ ] `RE::RepairFailureCallback::operator new[]` — `static void *(std::size_t, std::align_val_t)`
- [ ] `RE::RepairFailureCallback::operator new[]` — `static void *(std::size_t, std::align_val_t, void *) noexcept`
- [ ] `RE::RepairFailureCallback::operator new[]` — `static void *(std::size_t, void *) noexcept`
- [ ] `RE::ScrapItemCallback::operator delete` — `static void (void *) noexcept`
- [ ] `RE::ScrapItemCallback::operator delete` — `static void (void *, std::align_val_t) noexcept`
- [ ] `RE::ScrapItemCallback::operator delete` — `static void (void *, std::size_t) noexcept`
- [ ] `RE::ScrapItemCallback::operator delete` — `static void (void *, std::size_t, std::align_val_t) noexcept`
- [ ] `RE::ScrapItemCallback::operator delete` — `static void (void *, void *) noexcept`
- [ ] `RE::ScrapItemCallback::operator delete[]` — `static void (void *) noexcept`
- [ ] `RE::ScrapItemCallback::operator delete[]` — `static void (void *, std::align_val_t) noexcept`
- [ ] `RE::ScrapItemCallback::operator delete[]` — `static void (void *, std::size_t) noexcept`
- [ ] `RE::ScrapItemCallback::operator delete[]` — `static void (void *, std::size_t, std::align_val_t) noexcept`
- [ ] `RE::ScrapItemCallback::operator delete[]` — `static void (void *, void *) noexcept`
- [ ] `RE::ScrapItemCallback::operator new` — `static void *(std::size_t)`
- [ ] `RE::ScrapItemCallback::operator new` — `static void *(std::size_t, std::align_val_t)`
- [ ] `RE::ScrapItemCallback::operator new` — `static void *(std::size_t, std::align_val_t, void *) noexcept`
- [ ] `RE::ScrapItemCallback::operator new` — `static void *(std::size_t, void *) noexcept`
- [ ] `RE::ScrapItemCallback::operator new[]` — `static void *(std::size_t)`
- [ ] `RE::ScrapItemCallback::operator new[]` — `static void *(std::size_t, std::align_val_t)`
- [ ] `RE::ScrapItemCallback::operator new[]` — `static void *(std::size_t, std::align_val_t, void *) noexcept`
- [ ] `RE::ScrapItemCallback::operator new[]` — `static void *(std::size_t, void *) noexcept`
- [ ] `RE::Setting::operator delete` — `static void (void *) noexcept`
- [ ] `RE::Setting::operator delete` — `static void (void *, std::align_val_t) noexcept`
- [ ] `RE::Setting::operator delete` — `static void (void *, std::size_t) noexcept`
- [ ] `RE::Setting::operator delete` — `static void (void *, std::size_t, std::align_val_t) noexcept`
- [ ] `RE::Setting::operator delete` — `static void (void *, void *) noexcept`
- [ ] `RE::Setting::operator delete[]` — `static void (void *) noexcept`
- [ ] `RE::Setting::operator delete[]` — `static void (void *, std::align_val_t) noexcept`
- [ ] `RE::Setting::operator delete[]` — `static void (void *, std::size_t) noexcept`
- [ ] `RE::Setting::operator delete[]` — `static void (void *, std::size_t, std::align_val_t) noexcept`
- [ ] `RE::Setting::operator delete[]` — `static void (void *, void *) noexcept`
- [ ] `RE::Setting::operator new` — `static void *(std::size_t)`
- [ ] `RE::Setting::operator new` — `static void *(std::size_t, std::align_val_t)`
- [ ] `RE::Setting::operator new` — `static void *(std::size_t, std::align_val_t, void *) noexcept`
- [ ] `RE::Setting::operator new` — `static void *(std::size_t, void *) noexcept`
- [ ] `RE::Setting::operator new[]` — `static void *(std::size_t)`
- [ ] `RE::Setting::operator new[]` — `static void *(std::size_t, std::align_val_t)`
- [ ] `RE::Setting::operator new[]` — `static void *(std::size_t, std::align_val_t, void *) noexcept`
- [ ] `RE::Setting::operator new[]` — `static void *(std::size_t, void *) noexcept`
- [ ] `RE::TESObjectREFR::operator delete` — `static void (void *) noexcept`
- [ ] `RE::TESObjectREFR::operator delete` — `static void (void *, std::align_val_t) noexcept`
- [ ] `RE::TESObjectREFR::operator delete` — `static void (void *, std::size_t) noexcept`
- [ ] `RE::TESObjectREFR::operator delete` — `static void (void *, std::size_t, std::align_val_t) noexcept`
- [ ] `RE::TESObjectREFR::operator delete` — `static void (void *, void *) noexcept`
- [ ] `RE::TESObjectREFR::operator delete[]` — `static void (void *) noexcept`
- [ ] `RE::TESObjectREFR::operator delete[]` — `static void (void *, std::align_val_t) noexcept`
- [ ] `RE::TESObjectREFR::operator delete[]` — `static void (void *, std::size_t) noexcept`
- [ ] `RE::TESObjectREFR::operator delete[]` — `static void (void *, std::size_t, std::align_val_t) noexcept`
- [ ] `RE::TESObjectREFR::operator delete[]` — `static void (void *, void *) noexcept`
- [ ] `RE::TESObjectREFR::operator new` — `static void *(std::size_t)`
- [ ] `RE::TESObjectREFR::operator new` — `static void *(std::size_t, std::align_val_t)`
- [ ] `RE::TESObjectREFR::operator new` — `static void *(std::size_t, std::align_val_t, void *) noexcept`
- [ ] `RE::TESObjectREFR::operator new` — `static void *(std::size_t, void *) noexcept`
- [ ] `RE::TESObjectREFR::operator new[]` — `static void *(std::size_t)`
- [ ] `RE::TESObjectREFR::operator new[]` — `static void *(std::size_t, std::align_val_t)`
- [ ] `RE::TESObjectREFR::operator new[]` — `static void *(std::size_t, std::align_val_t, void *) noexcept`
- [ ] `RE::TESObjectREFR::operator new[]` — `static void *(std::size_t, void *) noexcept`
- [ ] `RE::TESSpellList::SpellData::operator delete` — `static void (void *) noexcept`
- [ ] `RE::TESSpellList::SpellData::operator delete` — `static void (void *, std::align_val_t) noexcept`
- [ ] `RE::TESSpellList::SpellData::operator delete` — `static void (void *, std::size_t) noexcept`
- [ ] `RE::TESSpellList::SpellData::operator delete` — `static void (void *, std::size_t, std::align_val_t) noexcept`
- [ ] `RE::TESSpellList::SpellData::operator delete` — `static void (void *, void *) noexcept`
- [ ] `RE::TESSpellList::SpellData::operator delete[]` — `static void (void *) noexcept`
- [ ] `RE::TESSpellList::SpellData::operator delete[]` — `static void (void *, std::align_val_t) noexcept`
- [ ] `RE::TESSpellList::SpellData::operator delete[]` — `static void (void *, std::size_t) noexcept`
- [ ] `RE::TESSpellList::SpellData::operator delete[]` — `static void (void *, std::size_t, std::align_val_t) noexcept`
- [ ] `RE::TESSpellList::SpellData::operator delete[]` — `static void (void *, void *) noexcept`
- [ ] `RE::TESSpellList::SpellData::operator new` — `static void *(std::size_t)`
- [ ] `RE::TESSpellList::SpellData::operator new` — `static void *(std::size_t, std::align_val_t)`
- [ ] `RE::TESSpellList::SpellData::operator new` — `static void *(std::size_t, std::align_val_t, void *) noexcept`
- [ ] `RE::TESSpellList::SpellData::operator new` — `static void *(std::size_t, void *) noexcept`
- [ ] `RE::TESSpellList::SpellData::operator new[]` — `static void *(std::size_t)`
- [ ] `RE::TESSpellList::SpellData::operator new[]` — `static void *(std::size_t, std::align_val_t)`
- [ ] `RE::TESSpellList::SpellData::operator new[]` — `static void *(std::size_t, std::align_val_t, void *) noexcept`
- [ ] `RE::TESSpellList::SpellData::operator new[]` — `static void *(std::size_t, void *) noexcept`
- [ ] `RE::UIMessage::operator delete` — `static void (void *) noexcept`
- [ ] `RE::UIMessage::operator delete` — `static void (void *, std::align_val_t) noexcept`
- [ ] `RE::UIMessage::operator delete` — `static void (void *, std::size_t) noexcept`
- [ ] `RE::UIMessage::operator delete` — `static void (void *, std::size_t, std::align_val_t) noexcept`
- [ ] `RE::UIMessage::operator delete` — `static void (void *, void *) noexcept`
- [ ] `RE::UIMessage::operator delete[]` — `static void (void *) noexcept`
- [ ] `RE::UIMessage::operator delete[]` — `static void (void *, std::align_val_t) noexcept`
- [ ] `RE::UIMessage::operator delete[]` — `static void (void *, std::size_t) noexcept`
- [ ] `RE::UIMessage::operator delete[]` — `static void (void *, std::size_t, std::align_val_t) noexcept`
- [ ] `RE::UIMessage::operator delete[]` — `static void (void *, void *) noexcept`
- [ ] `RE::UIMessage::operator new` — `static void *(std::size_t)`
- [ ] `RE::UIMessage::operator new` — `static void *(std::size_t, std::align_val_t)`
- [ ] `RE::UIMessage::operator new` — `static void *(std::size_t, std::align_val_t, void *) noexcept`
- [ ] `RE::UIMessage::operator new` — `static void *(std::size_t, void *) noexcept`
- [ ] `RE::UIMessage::operator new[]` — `static void *(std::size_t)`
- [ ] `RE::UIMessage::operator new[]` — `static void *(std::size_t, std::align_val_t)`
- [ ] `RE::UIMessage::operator new[]` — `static void *(std::size_t, std::align_val_t, void *) noexcept`
- [ ] `RE::UIMessage::operator new[]` — `static void *(std::size_t, void *) noexcept`
- [ ] `RE::Workshop::WorkshopMenuNode::operator delete` — `static void (void *) noexcept`
- [ ] `RE::Workshop::WorkshopMenuNode::operator delete` — `static void (void *, std::align_val_t) noexcept`
- [ ] `RE::Workshop::WorkshopMenuNode::operator delete` — `static void (void *, std::size_t) noexcept`
- [ ] `RE::Workshop::WorkshopMenuNode::operator delete` — `static void (void *, std::size_t, std::align_val_t) noexcept`
- [ ] `RE::Workshop::WorkshopMenuNode::operator delete` — `static void (void *, void *) noexcept`
- [ ] `RE::Workshop::WorkshopMenuNode::operator delete[]` — `static void (void *) noexcept`
- [ ] `RE::Workshop::WorkshopMenuNode::operator delete[]` — `static void (void *, std::align_val_t) noexcept`
- [ ] `RE::Workshop::WorkshopMenuNode::operator delete[]` — `static void (void *, std::size_t) noexcept`
- [ ] `RE::Workshop::WorkshopMenuNode::operator delete[]` — `static void (void *, std::size_t, std::align_val_t) noexcept`
- [ ] `RE::Workshop::WorkshopMenuNode::operator delete[]` — `static void (void *, void *) noexcept`
- [ ] `RE::Workshop::WorkshopMenuNode::operator new` — `static void *(std::size_t)`
- [ ] `RE::Workshop::WorkshopMenuNode::operator new` — `static void *(std::size_t, std::align_val_t)`
- [ ] `RE::Workshop::WorkshopMenuNode::operator new` — `static void *(std::size_t, std::align_val_t, void *) noexcept`
- [ ] `RE::Workshop::WorkshopMenuNode::operator new` — `static void *(std::size_t, void *) noexcept`
- [ ] `RE::Workshop::WorkshopMenuNode::operator new[]` — `static void *(std::size_t)`
- [ ] `RE::Workshop::WorkshopMenuNode::operator new[]` — `static void *(std::size_t, std::align_val_t)`
- [ ] `RE::Workshop::WorkshopMenuNode::operator new[]` — `static void *(std::size_t, std::align_val_t, void *) noexcept`
- [ ] `RE::Workshop::WorkshopMenuNode::operator new[]` — `static void *(std::size_t, void *) noexcept`
- [ ] `RE::bhkPhysicsSystem::operator delete` — `static void (void *) noexcept`
- [ ] `RE::bhkPhysicsSystem::operator delete` — `static void (void *, std::align_val_t) noexcept`
- [ ] `RE::bhkPhysicsSystem::operator delete` — `static void (void *, std::size_t) noexcept`
- [ ] `RE::bhkPhysicsSystem::operator delete` — `static void (void *, std::size_t, std::align_val_t) noexcept`
- [ ] `RE::bhkPhysicsSystem::operator delete` — `static void (void *, void *) noexcept`
- [ ] `RE::bhkPhysicsSystem::operator delete[]` — `static void (void *) noexcept`
- [ ] `RE::bhkPhysicsSystem::operator delete[]` — `static void (void *, std::align_val_t) noexcept`
- [ ] `RE::bhkPhysicsSystem::operator delete[]` — `static void (void *, std::size_t) noexcept`
- [ ] `RE::bhkPhysicsSystem::operator delete[]` — `static void (void *, std::size_t, std::align_val_t) noexcept`
- [ ] `RE::bhkPhysicsSystem::operator delete[]` — `static void (void *, void *) noexcept`
- [ ] `RE::bhkPhysicsSystem::operator new` — `static void *(std::size_t)`
- [ ] `RE::bhkPhysicsSystem::operator new` — `static void *(std::size_t, std::align_val_t)`
- [ ] `RE::bhkPhysicsSystem::operator new` — `static void *(std::size_t, std::align_val_t, void *) noexcept`
- [ ] `RE::bhkPhysicsSystem::operator new` — `static void *(std::size_t, void *) noexcept`
- [ ] `RE::bhkPhysicsSystem::operator new[]` — `static void *(std::size_t)`
- [ ] `RE::bhkPhysicsSystem::operator new[]` — `static void *(std::size_t, std::align_val_t)`
- [ ] `RE::bhkPhysicsSystem::operator new[]` — `static void *(std::size_t, std::align_val_t, void *) noexcept`
- [ ] `RE::bhkPhysicsSystem::operator new[]` — `static void *(std::size_t, void *) noexcept`
- [ ] `RE::bhkPickData::operator delete` — `static void (void *) noexcept`
- [ ] `RE::bhkPickData::operator delete` — `static void (void *, std::align_val_t) noexcept`
- [ ] `RE::bhkPickData::operator delete` — `static void (void *, std::size_t) noexcept`
- [ ] `RE::bhkPickData::operator delete` — `static void (void *, std::size_t, std::align_val_t) noexcept`
- [ ] `RE::bhkPickData::operator delete` — `static void (void *, void *) noexcept`
- [ ] `RE::bhkPickData::operator delete[]` — `static void (void *) noexcept`
- [ ] `RE::bhkPickData::operator delete[]` — `static void (void *, std::align_val_t) noexcept`
- [ ] `RE::bhkPickData::operator delete[]` — `static void (void *, std::size_t) noexcept`
- [ ] `RE::bhkPickData::operator delete[]` — `static void (void *, std::size_t, std::align_val_t) noexcept`
- [ ] `RE::bhkPickData::operator delete[]` — `static void (void *, void *) noexcept`
- [ ] `RE::bhkPickData::operator new` — `static void *(std::size_t)`
- [ ] `RE::bhkPickData::operator new` — `static void *(std::size_t, std::align_val_t)`
- [ ] `RE::bhkPickData::operator new` — `static void *(std::size_t, std::align_val_t, void *) noexcept`
- [ ] `RE::bhkPickData::operator new` — `static void *(std::size_t, void *) noexcept`
- [ ] `RE::bhkPickData::operator new[]` — `static void *(std::size_t)`
- [ ] `RE::bhkPickData::operator new[]` — `static void *(std::size_t, std::align_val_t)`
- [ ] `RE::bhkPickData::operator new[]` — `static void *(std::size_t, std::align_val_t, void *) noexcept`
- [ ] `RE::bhkPickData::operator new[]` — `static void *(std::size_t, void *) noexcept`

</details>

<details>
<summary><code>RE/M/MenuControls.h</code></summary>

## [`RE/M/MenuControls.h`](../native/lib/commonlibf4/include/RE/M/MenuControls.h)

- [ ] `ForcePauseGame` — `void () const`
- [ ] `ForceResumeGame` — `void () const`
- [ ] `GetSingleton` — `static MenuControls *()`
- [ ] `QueueScreenshot` — `bool () const`
- [ ] `RegisterHandler` — `void (BSInputEventUser *)`
- [ ] `UnregisterHandler` — `void (BSInputEventUser *)`

</details>

<details>
<summary><code>RE/M/MenuCursor.h</code></summary>

## [`RE/M/MenuCursor.h`](../native/lib/commonlibf4/include/RE/M/MenuCursor.h)

- [ ] `CenterCursor` — `void ()`
- [ ] `ClearConstraints` — `void () noexcept`
- [ ] `ConstrainForPipboy` — `void ()`
- [ ] `ConstrainForPipboyPA` — `void ()`
- [ ] `GetSingleton` — `static MenuCursor *()`
- [ ] `RegisterCursor` — `void ()`
- [ ] `SetCursorConstraintsRaw` — `void (std::uint32_t, std::uint32_t, std::uint32_t, std::uint32_t)`
- [ ] `UnregisterCursor` — `void ()`

</details>

<details>
<summary><code>RE/M/MenuTopicManager.h</code></summary>

## [`RE/M/MenuTopicManager.h`](../native/lib/commonlibf4/include/RE/M/MenuTopicManager.h)

- [ ] `GetSingleton` — `static MenuTopicManager *()`
- [ ] `IsCurrentSpeaker` — `bool (const ObjectRefHandle &) const`

</details>

<details>
<summary><code>RE/M/MessageBoxMenu.h</code></summary>

## [`RE/M/MessageBoxMenu.h`](../native/lib/commonlibf4/include/RE/M/MessageBoxMenu.h)

- [ ] `Call` — `virtual void (const Params &)`
- [ ] `MapCodeObjectFunctions` — `virtual void ()`
- [ ] `ProcessMessage` — `virtual UI_MESSAGE_RESULTS (UIMessage &)`
- [ ] `ShowMessage` — `void ()`

</details>

<details>
<summary><code>RE/M/MessageMenuManager.h</code></summary>

## [`RE/M/MessageMenuManager.h`](../native/lib/commonlibf4/include/RE/M/MessageMenuManager.h)

- [ ] `Create` — `void (const char *, const char *, IMessageBoxCallback *, WARNING_TYPES, const char *, const char *, const char *, const char *, bool)`
- [ ] `GetSingleton` — `static MessageMenuManager *()`

</details>

<details>
<summary><code>RE/M/MissileProjectile.h</code></summary>

## [`RE/M/MissileProjectile.h`](../native/lib/commonlibf4/include/RE/M/MissileProjectile.h)

- [ ] `ShouldReorient` — `virtual bool () const`

</details>

<details>
<summary><code>RE/M/ModConfirmCallback.h</code></summary>

## [`RE/M/ModConfirmCallback.h`](../native/lib/commonlibf4/include/RE/M/ModConfirmCallback.h)

- [ ] `OnAccept` — `virtual void ()`

</details>

<details>
<summary><code>RE/M/MonitorAPO.h</code></summary>

## [`RE/M/MonitorAPO.h`](../native/lib/commonlibf4/include/RE/M/MonitorAPO.h)

- [ ] `LockForProcess` — `virtual REX::W32::HRESULT (std::uint32_t, const REX::W32::XAPO_LOCKFORPROCESS_BUFFER_PARAMETERS *, std::uint32_t, const REX::W32::XAPO_LOCKFORPROCESS_BUFFER_PARAMETERS *) noexcept`
- [ ] `Process` — `virtual void (std::uint32_t, const REX::W32::XAPO_PROCESS_BUFFER_PARAMETERS *, uint32_t, REX::W32::XAPO_PROCESS_BUFFER_PARAMETERS *, REX::W32::BOOL) noexcept`
- [ ] `Reset` — `virtual void () noexcept`

</details>

<details>
<summary><code>RE/N/NEW_REFR_DATA.h</code></summary>

## [`RE/N/NEW_REFR_DATA.h`](../native/lib/commonlibf4/include/RE/N/NEW_REFR_DATA.h)

- [ ] `HandlePre3D` — `virtual void (TESObjectREFR *)`

</details>

<details>
<summary><code>RE/N/NavMesh.h</code></summary>

## [`RE/N/NavMesh.h`](../native/lib/commonlibf4/include/RE/N/NavMesh.h)

- [ ] `ProcessBeforeSave` — `virtual bool ()`
- [ ] `Save` — `virtual void ()`
- [ ] `SavesBefore` — `virtual bool (FORM *)`
- [ ] `SavesBefore` — `virtual bool (TESForm *)`

</details>

<details>
<summary><code>RE/N/NiAVObject.h</code></summary>

## [`RE/N/NiAVObject.h`](../native/lib/commonlibf4/include/RE/N/NiAVObject.h)

- [ ] `AttachProperty` — `virtual void (NiAlphaProperty *)`
- [ ] `CullGeometry` — `void (bool)`
- [ ] `CullNode` — `void (bool)`
- [ ] `GetAppCulled` — `bool () const noexcept`
- [ ] `GetCollisionObject` — `NiPointer<NiCollisionObject> () const noexcept`
- [ ] `GetFlags` — `std::uint64_t () const noexcept`
- [ ] `GetLocalRotate` — `const NiMatrix3 &() const noexcept`
- [ ] `GetLocalScale` — `float () const noexcept`
- [ ] `GetLocalTransform` — `const NiTransform &() const noexcept`
- [ ] `GetLocalTranslate` — `const NiPoint3 &() const noexcept`
- [ ] `GetObjectByName` — `virtual NiAVObject *(const BSFixedString &)`
- [ ] `GetWorldRotate` — `const NiMatrix3 &() const noexcept`
- [ ] `GetWorldScale` — `float () const noexcept`
- [ ] `GetWorldTransform` — `const NiTransform &() const noexcept`
- [ ] `GetWorldTranslate` — `const NiPoint3 &() const noexcept`
- [ ] `OnVisible` — `virtual void (NiCullingProcess &)`
- [ ] `PerformOp` — `virtual void (PerformOpFunc &)`
- [ ] `PostAttachUpdate` — `virtual void ()`
- [ ] `PreAttachUpdate` — `virtual void (NiNode *, NiUpdateData &)`
- [ ] `SetAppCulled` — `virtual void (bool)`
- [ ] `SetDefaultMaterialNeedsUpdateFlag` — `virtual void (bool)`
- [ ] `SetLocalRotate` — `void (const NiMatrix3 &) noexcept`
- [ ] `SetLocalScale` — `void (float) noexcept`
- [ ] `SetLocalTransform` — `void (const NiTransform &) noexcept`
- [ ] `SetLocalTranslate` — `void (const NiPoint3 &) noexcept`
- [ ] `SetMaterialNeedsUpdate` — `virtual void (bool)`
- [ ] `SetSelectiveUpdateFlags` — `virtual void (bool &, bool, bool &)`
- [ ] `SetWorldRotate` — `void (const NiMatrix3 &) noexcept`
- [ ] `SetWorldScale` — `void (float) noexcept`
- [ ] `SetWorldTransform` — `void (const NiTransform &) noexcept`
- [ ] `SetWorldTranslate` — `void (const NiPoint3 &) noexcept`
- [ ] `ShadowCaster` — `bool () const noexcept`
- [ ] `Update` — `void (NiUpdateData &)`
- [ ] `UpdateControllers` — `virtual void (NiUpdateData &)`
- [ ] `UpdateDownwardPass` — `virtual void (NiUpdateData &, std::uint32_t)`
- [ ] `UpdateRigidDownwardPass` — `virtual void (NiUpdateData &, std::uint32_t)`
- [ ] `UpdateSelectedDownwardPass` — `virtual void (NiUpdateData &, std::uint32_t)`
- [ ] `UpdateTransformAndBounds` — `virtual void (NiUpdateData &)`
- [ ] `UpdateTransforms` — `virtual void (NiUpdateData &)`
- [ ] `UpdateWorldBound` — `virtual void ()`
- [ ] `UpdateWorldData` — `virtual void (NiUpdateData *)`

</details>

<details>
<summary><code>RE/N/NiAccumulator.h</code></summary>

## [`RE/N/NiAccumulator.h`](../native/lib/commonlibf4/include/RE/N/NiAccumulator.h)

- [ ] `FinishAccumulating` — `virtual void ()`
- [ ] `RegisterObject` — `virtual void (BSGeometry *)`
- [ ] `RegisterObjectArray` — `virtual void (NiVisibleArray *)`
- [ ] `StartAccumulating` — `virtual void (const NiCamera *)`
- [ ] `StartGroupingAlphas` — `virtual void (const NiBound *, bool)`
- [ ] `StopGroupingAlphas` — `virtual void ()`

</details>

<details>
<summary><code>RE/N/NiAlphaProperty.h</code></summary>

## [`RE/N/NiAlphaProperty.h`](../native/lib/commonlibf4/include/RE/N/NiAlphaProperty.h)

- [ ] `SetAlphaBlending` — `void (bool)`
- [ ] `SetAlphaTesting` — `void (bool)`
- [ ] `SetDestBlendMode` — `void (AlphaFunction)`
- [ ] `SetSrcBlendMode` — `void (AlphaFunction)`
- [ ] `SetTestMode` — `void (TestFunction)`
- [ ] `Type` — `virtual std::int32_t ()`

</details>

<details>
<summary><code>RE/N/NiBinaryExtraData.h</code></summary>

## [`RE/N/NiBinaryExtraData.h`](../native/lib/commonlibf4/include/RE/N/NiBinaryExtraData.h)

- [ ] `GetValue` — `void (void **, std::uint32_t *) const`
- [ ] `SetValue` — `void (void *, const std::uint32_t)`

</details>

<details>
<summary><code>RE/N/NiBinaryStream.h</code></summary>

## [`RE/N/NiBinaryStream.h`](../native/lib/commonlibf4/include/RE/N/NiBinaryStream.h)

- [ ] `DoRead` — `virtual std::size_t (void *, std::size_t)`
- [ ] `DoWrite` — `virtual std::size_t (const void *, std::size_t)`
- [ ] `GetBufferInfo` — `virtual void (BufferInfo &)`
- [ ] `GetPosition` — `virtual std::size_t () const`
- [ ] `Seek` — `virtual void (std::ptrdiff_t)`
- [ ] `binary_read` — `std::size_t (void *, std::size_t)`
- [ ] `binary_write` — `std::size_t (const void *, std::size_t)`
- [ ] `get` — `template: bool (CharT &)`
- [ ] `operator bool` — `virtual bool () const`
- [ ] `put` — `template: bool (CharT)`
- [ ] `read` — `template: bool (CharT *, std::size_t)`
- [ ] `write` — `template: bool (const CharT *, std::size_t)`
- [ ] `std::getline` — `template: bool (RE::NiBinaryStream &, std::basic_string<CharT, Traits, Allocator> &)`
- [ ] `std::getline` — `template: bool (RE::NiBinaryStream &, std::basic_string<CharT, Traits, Allocator> &, CharT)`

</details>

<details>
<summary><code>RE/N/NiBooleanExtraData.h</code></summary>

## [`RE/N/NiBooleanExtraData.h`](../native/lib/commonlibf4/include/RE/N/NiBooleanExtraData.h)

- [ ] `GetValue` — `bool () const`
- [ ] `SetValue` — `void (const bool)`

</details>

<details>
<summary><code>RE/N/NiCamera.h</code></summary>

## [`RE/N/NiCamera.h`](../native/lib/commonlibf4/include/RE/N/NiCamera.h)

- [ ] `BoundInFrustum` — `static bool (const NiBound &, NiCamera *)`
- [ ] `CreateClone` — `virtual NiObject *(NiCloningProcess &)`
- [ ] `GetRTTI` — `virtual const NiRTTI *() const`
- [ ] `IsEqual` — `virtual bool (NiObject *)`
- [ ] `LinkObject` — `virtual void (NiStream &)`
- [ ] `LoadBinary` — `virtual void (NiStream &)`
- [ ] `NodeInFrustum` — `bool (NiAVObject *)`
- [ ] `PointInFrustum` — `bool (const NiPoint3 &, float)`
- [ ] `RegisterStreamables` — `virtual bool (NiStream &)`
- [ ] `SaveBinary` — `virtual void (NiStream &)`
- [ ] `UpdateWorldBound` — `virtual void ()`
- [ ] `UpdateWorldData` — `virtual void (NiUpdateData *)`
- [ ] `ViewPointToRay` — `void (float, float, NiPoint3 *, NiPoint3 *)`
- [ ] `WorldPtToScreenPt3` — `bool (const NiPoint3 &, float &, float &, float &, float) const`
- [ ] `WorldPtToScreenPt3` — `static bool (const float (*)[4], const NiRect<float> &, const NiPoint3 &, float &, float &, float &, float)`

</details>

<details>
<summary><code>RE/N/NiCollisionObject.h</code></summary>

## [`RE/N/NiCollisionObject.h`](../native/lib/commonlibf4/include/RE/N/NiCollisionObject.h)

- [ ] `Convert` — `virtual void (std::uint32_t, void *)`
- [ ] `GetSceneGraphObject` — `NiAVObject *() const`
- [ ] `Initialize` — `virtual void (void *)`
- [ ] `SetSceneGraphObject` — `virtual void (NiAVObject *)`
- [ ] `UpdateWorldData` — `virtual void (NiUpdateData &)`

</details>

<details>
<summary><code>RE/N/NiColorExtraData.h</code></summary>

## [`RE/N/NiColorExtraData.h`](../native/lib/commonlibf4/include/RE/N/NiColorExtraData.h)

- [ ] `GetValue` — `const NiColorA &() const`
- [ ] `SetValue` — `void (const NiColor &)`
- [ ] `SetValue` — `void (const NiColorA &)`

</details>

<details>
<summary><code>RE/N/NiControllerManager.h</code></summary>

## [`RE/N/NiControllerManager.h`](../native/lib/commonlibf4/include/RE/N/NiControllerManager.h)

- [ ] `GetNiControllerManager` — `static NiControllerManager *(const NiObjectNET *)`
- [ ] `GetSequenceAt` — `NiControllerSequence *(std::uint16_t)`
- [ ] `GetSequenceByName` — `NiControllerSequence *(const BSFixedString &)`
- [ ] `GetSequenceCount` — `std::uint16_t () const noexcept`

</details>

<details>
<summary><code>RE/N/NiControllerSequence.h</code></summary>

## [`RE/N/NiControllerSequence.h`](../native/lib/commonlibf4/include/RE/N/NiControllerSequence.h)

- [ ] `Activate` — `bool (std::uint8_t, bool, float, float, NiControllerSequence *, bool)`

</details>

<details>
<summary><code>RE/N/NiCullingProcess.h</code></summary>

## [`RE/N/NiCullingProcess.h`](../native/lib/commonlibf4/include/RE/N/NiCullingProcess.h)

- [ ] `AppendVirtual` — `virtual void (BSGeometry *)`
- [ ] `GetRTTI` — `virtual const NiRTTI *() const`
- [ ] `IsBhkBlendCollisionObject` — `virtual bhkBlendCollisionObject ()`
- [ ] `IsBhkLimitedHingeConstraint` — `virtual bhkLimitedHingeConstraint ()`
- [ ] `IsBhkNiCollisionObject` — `virtual bhkNiCollisionObject *()`
- [ ] `IsBhkRigidBody` — `virtual bhkRigidBody ()`
- [ ] `IsDynamicTriShape` — `virtual BSDynamicTriShape *()`
- [ ] `IsFadeNode` — `virtual BSFadeNode *()`
- [ ] `IsGeometry` — `virtual BSGeometry *()`
- [ ] `IsLight` — `virtual NiLight *()`
- [ ] `IsLinesGeom` — `virtual BSLines *()`
- [ ] `IsMultiBoundNode` — `virtual BSMultiBoundNode *()`
- [ ] `IsNiGeometry` — `virtual NiGeometry *()`
- [ ] `IsNiTriBasedGeom` — `virtual NiTriBasedGeom *()`
- [ ] `IsNiTriShape` — `virtual NiTriShape *()`
- [ ] `IsNode` — `virtual NiNode *()`
- [ ] `IsNode` — `virtual const NiNode *() const`
- [ ] `IsParticleSystem` — `virtual NiParticleSystem *()`
- [ ] `IsParticlesGeom` — `virtual NiParticles *()`
- [ ] `IsSegmentedTriShape` — `virtual BSSegmentedTriShape *()`
- [ ] `IsSubIndexTriShape` — `virtual BSSubIndexTriShape *()`
- [ ] `IsSwitchNode` — `virtual NiSwitchNode *()`
- [ ] `IsTriShape` — `virtual BSTriShape *()`
- [ ] `IsTriStrips` — `virtual NiTriStrips *()`
- [ ] `IsbhkNPCollisionObject` — `virtual bhkNPCollisionObject ()`
- [ ] `Process` — `virtual void (NiAVObject *)`
- [ ] `Process` — `virtual void (const NiCamera *, NiAVObject *, NiVisibleArray *)`
- [ ] `SetFrustum` — `void (const NiFrustum *)`

</details>

<details>
<summary><code>RE/N/NiExtraData.h</code></summary>

## [`RE/N/NiExtraData.h`](../native/lib/commonlibf4/include/RE/N/NiExtraData.h)

- [ ] `GetName` — `const BSFixedString &() const`
- [ ] `IsCloneable` — `virtual bool () const`
- [ ] `IsStreamable` — `virtual bool () const`
- [ ] `KeepForExport` — `virtual bool () const`
- [ ] `KeepForExporterOnly` — `virtual bool () const`
- [ ] `SetName` — `void (const BSFixedString &)`

</details>

<details>
<summary><code>RE/N/NiExtraDataContainer.h</code></summary>

## [`RE/N/NiExtraDataContainer.h`](../native/lib/commonlibf4/include/RE/N/NiExtraDataContainer.h)

- [ ] `Add` — `void (NiExtraData *)`
- [ ] `FindExtra` — `NiExtraData *(const BSFixedString &) const`
- [ ] `FindExtra` — `template: T *(const BSFixedString &) const`
- [ ] `FindIndex` — `std::int32_t (const BSFixedString &) const`
- [ ] `GetSize` — `std::uint32_t () const`
- [ ] `RemoveExtra` — `bool (const BSFixedString &)`

</details>

<details>
<summary><code>RE/N/NiFloatExtraData.h</code></summary>

## [`RE/N/NiFloatExtraData.h`](../native/lib/commonlibf4/include/RE/N/NiFloatExtraData.h)

- [ ] `GetValue` — `float () const`
- [ ] `SetValue` — `void (const float)`

</details>

<details>
<summary><code>RE/N/NiIntegerExtraData.h</code></summary>

## [`RE/N/NiIntegerExtraData.h`](../native/lib/commonlibf4/include/RE/N/NiIntegerExtraData.h)

- [ ] `GetValue` — `std::int32_t () const`
- [ ] `SetValue` — `void (const std::int32_t)`

</details>

<details>
<summary><code>RE/N/NiMatrix3.h</code></summary>

## [`RE/N/NiMatrix3.h`](../native/lib/commonlibf4/include/RE/N/NiMatrix3.h)

- [ ] `FromEulerAnglesXYZ` — `void (const NiPoint3 &)`
- [ ] `FromEulerAnglesXYZ` — `void (float, float, float)`
- [ ] `FromEulerAnglesXZY` — `void (float, float, float)`
- [ ] `FromEulerAnglesYXZ` — `void (float, float, float)`
- [ ] `FromEulerAnglesYZX` — `void (float, float, float)`
- [ ] `FromEulerAnglesZXY` — `void (float, float, float)`
- [ ] `FromEulerAnglesZYX` — `void (float, float, float)`
- [ ] `MakeIdentity` — `void () noexcept`
- [ ] `ToEulerAnglesXYZ` — `bool (NiPoint3 &) const`
- [ ] `ToEulerAnglesXYZ` — `bool (float &, float &, float &) const`
- [ ] `ToEulerAnglesXZY` — `bool (float &, float &, float &) const`
- [ ] `ToEulerAnglesYXZ` — `bool (float &, float &, float &) const`
- [ ] `ToEulerAnglesYZX` — `bool (float &, float &, float &) const`
- [ ] `ToEulerAnglesZXY` — `bool (float &, float &, float &) const`
- [ ] `ToEulerAnglesZYX` — `bool (float &, float &, float &) const`
- [ ] `Transpose` — `NiMatrix3 () const noexcept`
- [ ] `operator!=` — `bool (const NiMatrix3 &) const noexcept`
- [ ] `operator*` — `NiMatrix3 (const NiMatrix3 &) const noexcept`
- [ ] `operator*` — `NiMatrix3 (float) const noexcept`
- [ ] `operator*` — `NiPoint3 (const NiPoint3 &) const noexcept`
- [ ] `operator==` — `bool (const NiMatrix3 &) const noexcept`
- [ ] `operator[]` — `NiPoint4 &(std::size_t) noexcept`
- [ ] `operator[]` — `const NiPoint4 &(std::size_t) const noexcept`
- [ ] `formatter<RE::NiMatrix3>::format` — `template: auto (const RE::NiMatrix3 &, FormatContext &) const`
- [ ] `formatter<RE::NiMatrix3>::parse` — `template: auto (ParseContext &)`

</details>

<details>
<summary><code>RE/N/NiMemManager.h</code></summary>

## [`RE/N/NiMemManager.h`](../native/lib/commonlibf4/include/RE/N/NiMemManager.h)

- [ ] `RE::NiFree` — `void (void *)`
- [ ] `RE::NiMalloc` — `void *(std::size_t)`
- [ ] `RE::NiTMallocInterface<T>::allocate` — `static T *(std::size_t)`
- [ ] `RE::NiTMallocInterface<T>::deallocate` — `static void (T *)`
- [ ] `RE::NiTNewInterface<T>::allocate` — `static T *(std::size_t)`
- [ ] `RE::NiTNewInterface<T>::deallocate` — `static void (T *)`

</details>

<details>
<summary><code>RE/N/NiNode.h</code></summary>

## [`RE/N/NiNode.h`](../native/lib/commonlibf4/include/RE/N/NiNode.h)

- [ ] `AttachChild` — `virtual void (NiAVObject *, bool)`
- [ ] `DetachChild` — `virtual void (NiAVObject *)`
- [ ] `DetachChild` — `virtual void (NiAVObject *, NiPointer<NiAVObject> &)`
- [ ] `DetachChildAt` — `virtual void (std::uint32_t)`
- [ ] `DetachChildAt` — `virtual void (std::uint32_t, NiPointer<NiAVObject> &)`
- [ ] `InsertChildAt` — `virtual void (std::uint32_t, NiAVObject *)`
- [ ] `SetAt` — `virtual void (std::uint32_t, NiAVObject *)`
- [ ] `SetAt` — `virtual void (std::uint32_t, NiAVObject *, NiPointer<NiAVObject> &)`
- [ ] `UpdateUpwardPass` — `virtual void (NiUpdateData &)`

</details>

<details>
<summary><code>RE/N/NiObject.h</code></summary>

## [`RE/N/NiObject.h`](../native/lib/commonlibf4/include/RE/N/NiObject.h)

- [ ] `CreateClone` — `virtual NiObject *(NiCloningProcess &)`
- [ ] `GetBlockAllocationSize` — `virtual std::uint32_t () const`
- [ ] `GetGroup` — `virtual NiObjectGroup *() const`
- [ ] `GetRTTI` — `virtual const NiRTTI *() const`
- [ ] `GetStreamableRTTI` — `virtual const NiRTTI *()`
- [ ] `IsBhkBlendCollisionObject` — `virtual bhkBlendCollisionObject *()`
- [ ] `IsBhkLimitedHingeConstraint` — `virtual bhkLimitedHingeConstraint *()`
- [ ] `IsBhkNiCollisionObject` — `virtual bhkNiCollisionObject *()`
- [ ] `IsBhkRigidBody` — `virtual bhkRigidBody *()`
- [ ] `IsDynamicTriShape` — `virtual BSDynamicTriShape *()`
- [ ] `IsEqual` — `virtual bool (NiObject *)`
- [ ] `IsFadeNode` — `virtual BSFadeNode *()`
- [ ] `IsGeometry` — `virtual BSGeometry *()`
- [ ] `IsLight` — `virtual NiLight *()`
- [ ] `IsLinesGeom` — `virtual BSLines *()`
- [ ] `IsMultiBoundNode` — `virtual BSMultiBoundNode *()`
- [ ] `IsNiControllerManager` — `virtual NiControllerManager *()`
- [ ] `IsNiGeometry` — `virtual NiGeometry *()`
- [ ] `IsNiTriBasedGeom` — `virtual NiTriBasedGeom *()`
- [ ] `IsNiTriShape` — `virtual NiTriShape *()`
- [ ] `IsNode` — `virtual NiNode *()`
- [ ] `IsNode` — `virtual const NiNode *() const`
- [ ] `IsParticleSystem` — `virtual NiParticleSystem *()`
- [ ] `IsParticlesGeom` — `virtual NiParticles *()`
- [ ] `IsSegmentedTriShape` — `virtual BSSegmentedTriShape *()`
- [ ] `IsSubIndexTriShape` — `virtual BSSubIndexTriShape *()`
- [ ] `IsSwitchNode` — `virtual NiSwitchNode *()`
- [ ] `IsTriShape` — `virtual BSTriShape *()`
- [ ] `IsTriStrips` — `virtual NiTriStrips *()`
- [ ] `IsbhkNPCollisionObject` — `virtual bhkNPCollisionObject *()`
- [ ] `LinkObject` — `virtual void (NiStream &)`
- [ ] `LoadBinary` — `virtual void (NiStream &)`
- [ ] `PostLinkObject` — `virtual void (NiStream &)`
- [ ] `ProcessClone` — `virtual void (NiCloningProcess &)`
- [ ] `RegisterStreamables` — `virtual bool (NiStream &)`
- [ ] `SaveBinary` — `virtual void (NiStream &)`
- [ ] `SetGroup` — `virtual void (NiObjectGroup *)`
- [ ] `StreamCanSkip` — `virtual bool ()`

</details>

<details>
<summary><code>RE/N/NiObjectNET.h</code></summary>

## [`RE/N/NiObjectNET.h`](../native/lib/commonlibf4/include/RE/N/NiObjectNET.h)

- [ ] `AddExtraData` — `bool (NiExtraData *)`
- [ ] `AddExtraData` — `bool (const BSFixedString &, NiExtraData *)`
- [ ] `GetExtraData` — `NiExtraData *(const BSFixedString &) const`
- [ ] `GetExtraData` — `template: T *(const BSFixedString &) const`
- [ ] `GetExtraDataSize` — `std::uint16_t () const`
- [ ] `GetName` — `const BSFixedString &() const`
- [ ] `HasExtraData` — `bool (const BSFixedString &) const`
- [ ] `InsertExtraData` — `bool (NiExtraData *)`
- [ ] `RemoveExtraData` — `bool (const BSFixedString &)`

</details>

<details>
<summary><code>RE/N/NiPoint2.h</code></summary>

## [`RE/N/NiPoint2.h`](../native/lib/commonlibf4/include/RE/N/NiPoint2.h)

- [ ] `operator!=` — `bool (const NiPoint2 &) const noexcept`
- [ ] `operator*` — `NiPoint2 (const NiPoint2 &) const noexcept`
- [ ] `operator*` — `NiPoint2 (float) const noexcept`
- [ ] `operator*=` — `NiPoint2 &(const NiPoint2 &) noexcept`
- [ ] `operator*=` — `NiPoint2 &(float) noexcept`
- [ ] `operator+` — `NiPoint2 (const NiPoint2 &) const noexcept`
- [ ] `operator+=` — `NiPoint2 &(const NiPoint2 &) noexcept`
- [ ] `operator+=` — `NiPoint2 &(float) noexcept`
- [ ] `operator-` — `NiPoint2 () const noexcept`
- [ ] `operator-` — `NiPoint2 (const NiPoint2 &) const noexcept`
- [ ] `operator-=` — `NiPoint2 &(const NiPoint2 &) noexcept`
- [ ] `operator-=` — `NiPoint2 &(float) noexcept`
- [ ] `operator/` — `NiPoint2 (const NiPoint2 &) const noexcept`
- [ ] `operator/` — `NiPoint2 (float) const noexcept`
- [ ] `operator/=` — `NiPoint2 &(const NiPoint2 &) noexcept`
- [ ] `operator/=` — `NiPoint2 &(float) noexcept`
- [ ] `operator<` — `bool (const NiPoint2 &) const noexcept`
- [ ] `operator==` — `bool (const NiPoint2 &) const noexcept`
- [ ] `operator>` — `bool (const NiPoint2 &) const noexcept`
- [ ] `operator[]` — `const float &(std::size_t) const noexcept`
- [ ] `operator[]` — `float &(std::size_t) noexcept`
- [ ] `formatter<RE::NiPoint2>::format` — `template: auto (const RE::NiPoint2 &, FormatContext &) const`
- [ ] `formatter<RE::NiPoint2>::parse` — `template: auto (ParseContext &)`

</details>

<details>
<summary><code>RE/N/NiPoint3.h</code></summary>

## [`RE/N/NiPoint3.h`](../native/lib/commonlibf4/include/RE/N/NiPoint3.h)

- [ ] `Cross` — `NiPoint3 (const NiPoint3 &) const noexcept`
- [ ] `Dot` — `float (const NiPoint3 &) const noexcept`
- [ ] `GetDistance` — `float (const NiPoint3 &) const noexcept`
- [ ] `GetSquaredDistance` — `float (const NiPoint3 &) const noexcept`
- [ ] `GetZAngleFromVector` — `float () const`
- [ ] `Length` — `float () const noexcept`
- [ ] `SqrLength` — `float () const noexcept`
- [ ] `UnitCross` — `NiPoint3 (const NiPoint3 &) const noexcept`
- [ ] `Unitize` — `float () noexcept`
- [ ] `operator!=` — `bool (const NiPoint3 &) const noexcept`
- [ ] `operator*` — `NiPoint3 (const NiPoint3 &) const noexcept`
- [ ] `operator*` — `NiPoint3 (float) const noexcept`
- [ ] `operator*=` — `NiPoint3 &(const NiPoint3 &) noexcept`
- [ ] `operator*=` — `NiPoint3 &(float) noexcept`
- [ ] `operator+` — `NiPoint3 (const NiPoint3 &) const noexcept`
- [ ] `operator+=` — `NiPoint3 &(const NiPoint3 &) noexcept`
- [ ] `operator+=` — `NiPoint3 &(float) noexcept`
- [ ] `operator-` — `NiPoint3 () const noexcept`
- [ ] `operator-` — `NiPoint3 (const NiPoint3 &) const noexcept`
- [ ] `operator-=` — `NiPoint3 &(const NiPoint3 &) noexcept`
- [ ] `operator-=` — `NiPoint3 &(float) noexcept`
- [ ] `operator/` — `NiPoint3 (const NiPoint3 &) const noexcept`
- [ ] `operator/` — `NiPoint3 (float) const noexcept`
- [ ] `operator/=` — `NiPoint3 &(const NiPoint3 &) noexcept`
- [ ] `operator/=` — `NiPoint3 &(float) noexcept`
- [ ] `operator<` — `bool (const NiPoint3 &) const noexcept`
- [ ] `operator==` — `bool (const NiPoint3 &) const noexcept`
- [ ] `operator>` — `bool (const NiPoint3 &) const noexcept`
- [ ] `operator[]` — `const float &(std::size_t) const noexcept`
- [ ] `operator[]` — `float &(std::size_t) noexcept`
- [ ] `formatter<RE::NiPoint3>::format` — `template: auto (const RE::NiPoint3 &, FormatContext &) const`
- [ ] `formatter<RE::NiPoint3>::parse` — `template: auto (ParseContext &)`

</details>

<details>
<summary><code>RE/N/NiPoint4.h</code></summary>

## [`RE/N/NiPoint4.h`](../native/lib/commonlibf4/include/RE/N/NiPoint4.h)

- [ ] `operator!=` — `bool (const NiPoint4 &) const noexcept`
- [ ] `operator*` — `NiPoint4 (const NiPoint4 &) const noexcept`
- [ ] `operator*` — `NiPoint4 (float) const noexcept`
- [ ] `operator*=` — `NiPoint4 &(const NiPoint4 &) noexcept`
- [ ] `operator*=` — `NiPoint4 &(float) noexcept`
- [ ] `operator+` — `NiPoint4 (const NiPoint4 &) const noexcept`
- [ ] `operator+=` — `NiPoint4 &(const NiPoint4 &) noexcept`
- [ ] `operator+=` — `NiPoint4 &(float) noexcept`
- [ ] `operator-` — `NiPoint4 () const noexcept`
- [ ] `operator-` — `NiPoint4 (const NiPoint4 &) const noexcept`
- [ ] `operator-=` — `NiPoint4 &(const NiPoint4 &) noexcept`
- [ ] `operator-=` — `NiPoint4 &(float) noexcept`
- [ ] `operator/` — `NiPoint4 (const NiPoint4 &) const noexcept`
- [ ] `operator/` — `NiPoint4 (float) const noexcept`
- [ ] `operator/=` — `NiPoint4 &(const NiPoint4 &) noexcept`
- [ ] `operator/=` — `NiPoint4 &(float) noexcept`
- [ ] `operator<` — `bool (const NiPoint4 &) const noexcept`
- [ ] `operator==` — `bool (const NiPoint4 &) const noexcept`
- [ ] `operator>` — `bool (const NiPoint4 &) const noexcept`
- [ ] `operator[]` — `const float &(std::size_t) const noexcept`
- [ ] `operator[]` — `float &(std::size_t) noexcept`
- [ ] `formatter<RE::NiPoint4>::format` — `template: auto (const RE::NiPoint4 &, FormatContext &) const`
- [ ] `formatter<RE::NiPoint4>::parse` — `template: auto (ParseContext &)`

</details>

<details>
<summary><code>RE/N/NiPointer.h</code></summary>

## [`RE/N/NiPointer.h`](../native/lib/commonlibf4/include/RE/N/NiPointer.h)

- [ ] `RE::make_nismart` — `template: NiPointer<T> (Args &&...)`
- [ ] `RE::operator<=>` — `template: std::strong_ordering (const NiPointer<T> &, const NiPointer<U> &) noexcept`
- [ ] `RE::operator<=>` — `template: std::strong_ordering (const NiPointer<T> &, std::nullptr_t) noexcept`
- [ ] `RE::operator==` — `template: bool (const NiPointer<T> &, const NiPointer<U> &) noexcept`
- [ ] `RE::operator==` — `template: bool (const NiPointer<T> &, std::nullptr_t) noexcept`
- [ ] `RE::BSCRC32<NiPointer<T>>::operator()` — `std::uint32_t (const NiPointer<T> &) const noexcept`
- [ ] `RE::NiPointer<T>::NiPointer<T>` — `template: void (NiPointer<Y> &&) noexcept`
- [ ] `RE::NiPointer<T>::NiPointer<T>` — `template: void (Y *)`
- [ ] `RE::NiPointer<T>::NiPointer<T>` — `template: void (const NiPointer<Y> &)`
- [ ] `RE::NiPointer<T>::get` — `element_type *() const noexcept`
- [ ] `RE::NiPointer<T>::operator bool` — `bool () const noexcept`
- [ ] `RE::NiPointer<T>::operator*` — `element_type &() const noexcept`
- [ ] `RE::NiPointer<T>::operator->` — `element_type *() const noexcept`
- [ ] `RE::NiPointer<T>::operator=` — `NiPointer<T> &(NiPointer<T> &&) noexcept`
- [ ] `RE::NiPointer<T>::operator=` — `NiPointer<T> &(const NiPointer<T> &)`
- [ ] `RE::NiPointer<T>::operator=` — `template: NiPointer<T> &(NiPointer<Y> &&) noexcept`
- [ ] `RE::NiPointer<T>::operator=` — `template: NiPointer<T> &(const NiPointer<Y> &)`
- [ ] `RE::NiPointer<T>::reset` — `template: void (Y *)`
- [ ] `RE::NiPointer<T>::reset` — `void ()`

</details>

<details>
<summary><code>RE/N/NiProperty.h</code></summary>

## [`RE/N/NiProperty.h`](../native/lib/commonlibf4/include/RE/N/NiProperty.h)

- [ ] `Type` — `virtual std::int32_t ()`
- [ ] `Update` — `virtual void (NiUpdateData &)`

</details>

<details>
<summary><code>RE/N/NiRTTI.h</code></summary>

## [`RE/N/NiRTTI.h`](../native/lib/commonlibf4/include/RE/N/NiRTTI.h)

- [ ] `::netimmerse_cast` — `template: To (const From *)`
- [ ] `GetBaseRTTI` — `const NiRTTI *() const noexcept`
- [ ] `GetName` — `const char *() const noexcept`
- [ ] `IsKindOf` — `bool (const NiRTTI *) const noexcept`

</details>

<details>
<summary><code>RE/N/NiRefObject.h</code></summary>

## [`RE/N/NiRefObject.h`](../native/lib/commonlibf4/include/RE/N/NiRefObject.h)

- [ ] `DecRefCount` — `std::uint32_t ()`
- [ ] `DeleteThis` — `virtual void ()`
- [ ] `IncRefCount` — `std::uint32_t ()`

</details>

<details>
<summary><code>RE/N/NiShadeProperty.h</code></summary>

## [`RE/N/NiShadeProperty.h`](../native/lib/commonlibf4/include/RE/N/NiShadeProperty.h)

- [ ] `SetupGeometry` — `virtual bool (BSGeometry *)`

</details>

<details>
<summary><code>RE/N/NiStream.h</code></summary>

## [`RE/N/NiStream.h`](../native/lib/commonlibf4/include/RE/N/NiStream.h)

- [ ] `ChangeObject` — `void (NiObject *)`
- [ ] `GetFileName` — `std::string_view () const`
- [ ] `GetLinkIDFromObject` — `std::uint32_t (const NiObject *) const`
- [ ] `Load` — `bool (NiBinaryStream *)`
- [ ] `Load` — `bool (char *, std::uint64_t)`
- [ ] `Load` — `bool (const char *)`
- [ ] `LoadHeader` — `bool ()`
- [ ] `LoadObject` — `bool ()`
- [ ] `LoadObjectSizeTable` — `bool ()`
- [ ] `LoadStream` — `bool ()`
- [ ] `LoadTopLevelObjects` — `void ()`
- [ ] `PreSaveObjectSizeTable` — `std::uint64_t ()`
- [ ] `RegisterFixedString` — `bool (const BSFixedString &)`
- [ ] `RegisterObjects` — `void ()`
- [ ] `RegisterSaveObject` — `bool (NiObject *)`
- [ ] `Save` — `bool (NiBinaryStream *)`
- [ ] `Save` — `bool (char *&, std::uint64_t &)`
- [ ] `Save` — `bool (const char *)`
- [ ] `SaveHeader` — `void ()`
- [ ] `SaveLinkID` — `void (const NiObject *)`
- [ ] `SaveObjectSizeTable` — `bool (std::uint64_t)`
- [ ] `SaveStream` — `bool ()`
- [ ] `SaveTopLevelObjects` — `void ()`

</details>

<details>
<summary><code>RE/N/NiStringExtraData.h</code></summary>

## [`RE/N/NiStringExtraData.h`](../native/lib/commonlibf4/include/RE/N/NiStringExtraData.h)

- [ ] `GetValue` — `const BSFixedString &() const`
- [ ] `SetValue` — `void (const BSFixedString &)`

</details>

<details>
<summary><code>RE/N/NiTArray.h</code></summary>

## [`RE/N/NiTArray.h`](../native/lib/commonlibf4/include/RE/N/NiTArray.h)

- [ ] `RE::NiTArray<T, Allocator>::begin` — `const_iterator () const noexcept`
- [ ] `RE::NiTArray<T, Allocator>::begin` — `iterator () noexcept`
- [ ] `RE::NiTArray<T, Allocator>::capacity` — `size_type () const noexcept`
- [ ] `RE::NiTArray<T, Allocator>::cbegin` — `const_iterator () const noexcept`
- [ ] `RE::NiTArray<T, Allocator>::cend` — `const_iterator () const noexcept`
- [ ] `RE::NiTArray<T, Allocator>::data` — `const_pointer () const noexcept`
- [ ] `RE::NiTArray<T, Allocator>::empty` — `bool () const noexcept`
- [ ] `RE::NiTArray<T, Allocator>::end` — `const_iterator () const noexcept`
- [ ] `RE::NiTArray<T, Allocator>::end` — `iterator () noexcept`
- [ ] `RE::NiTArray<T, Allocator>::operator[]` — `const_reference (size_type) const noexcept`
- [ ] `RE::NiTArray<T, Allocator>::operator[]` — `reference (size_type) noexcept`
- [ ] `RE::NiTArray<T, Allocator>::size` — `size_type () const noexcept`
- [ ] `RE::NiTArray<T, Allocator>::iterator_base<U>::iterator_base<U>` — `template: void (const iterator_base<V> &)`
- [ ] `RE::NiTArray<T, Allocator>::iterator_base<U>::operator!=` — `template: bool (const iterator_base<V> &) const noexcept`
- [ ] `RE::NiTArray<T, Allocator>::iterator_base<U>::operator*` — `reference () const noexcept`
- [ ] `RE::NiTArray<T, Allocator>::iterator_base<U>::operator++` — `iterator_base<U> &() noexcept`
- [ ] `RE::NiTArray<T, Allocator>::iterator_base<U>::operator++` — `iterator_base<U> (int) noexcept`
- [ ] `RE::NiTArray<T, Allocator>::iterator_base<U>::operator--` — `iterator_base<U> &() noexcept`
- [ ] `RE::NiTArray<T, Allocator>::iterator_base<U>::operator--` — `iterator_base<U> (int) noexcept`
- [ ] `RE::NiTArray<T, Allocator>::iterator_base<U>::operator->` — `pointer () const noexcept`
- [ ] `RE::NiTArray<T, Allocator>::iterator_base<U>::operator=` — `iterator_base<U> &(const volatile iterator_base<U> &)`
- [ ] `RE::NiTArray<T, Allocator>::iterator_base<U>::operator=` — `template: iterator_base<U> &(const iterator_base<V> &)`
- [ ] `RE::NiTArray<T, Allocator>::iterator_base<U>::operator==` — `template: bool (const iterator_base<V> &) const noexcept`

</details>

<details>
<summary><code>RE/N/NiTexture.h</code></summary>

## [`RE/N/NiTexture.h`](../native/lib/commonlibf4/include/RE/N/NiTexture.h)

- [ ] `GetName` — `std::string_view () const`
- [ ] `IsBSTextureArray` — `virtual BSTextureArray::Texture *()`
- [ ] `SetAllowDegrade` — `static void (bool)`

</details>

<details>
<summary><code>RE/N/NiTimeController.h</code></summary>

## [`RE/N/NiTimeController.h`](../native/lib/commonlibf4/include/RE/N/NiTimeController.h)

- [ ] `ComputeScaledTime` — `virtual float (float)`
- [ ] `IsStreamable` — `virtual bool () const`
- [ ] `IsTransformController` — `virtual bool () const`
- [ ] `IsVertexController` — `virtual bool () const`
- [ ] `OnPreDisplay` — `virtual void ()`
- [ ] `SetTarget` — `virtual void (NiObjectNET *)`
- [ ] `Start` — `virtual void ()`
- [ ] `Start` — `virtual void (float)`
- [ ] `Stop` — `virtual void ()`
- [ ] `Update` — `virtual void (NiUpdateData &)`

</details>

<details>
<summary><code>RE/N/NiTransform.h</code></summary>

## [`RE/N/NiTransform.h`](../native/lib/commonlibf4/include/RE/N/NiTransform.h)

- [ ] `Invert` — `NiTransform () const noexcept`
- [ ] `MakeIdentity` — `NiTransform &() noexcept`
- [ ] `MakeInvert` — `NiTransform &() noexcept`
- [ ] `operator!=` — `bool (const NiTransform &) const noexcept`
- [ ] `operator*` — `NiPoint3 (const NiPoint3 &) const noexcept`
- [ ] `operator*` — `NiTransform (const NiTransform &) const noexcept`
- [ ] `operator==` — `bool (const NiTransform &) const noexcept`
- [ ] `formatter<RE::NiTransform>::format` — `template: auto (const RE::NiTransform &, FormatContext &) const`
- [ ] `formatter<RE::NiTransform>::parse` — `template: auto (ParseContext &)`

</details>

<details>
<summary><code>RE/N/nsHUDNotifications.h</code></summary>

## [`RE/N/nsHUDNotifications.h`](../native/lib/commonlibf4/include/RE/N/nsHUDNotifications.h)

- [ ] `IsLocationDiscoveredNotification` — `bool (const BSFixedString *)`
- [ ] `IsObjectiveNotification` — `bool (const BSFixedString *)`
- [ ] `IsQuestNotification` — `bool (const BSFixedString *)`

</details>

<details>
<summary><code>RE/N/nsStatsMenuUtils.h</code></summary>

## [`RE/N/nsStatsMenuUtils.h`](../native/lib/commonlibf4/include/RE/N/nsStatsMenuUtils.h)

- [ ] `GetEffectDisplayInfo` — `void (MagicItem *, EffectItem *, float &, float &)`

</details>

<details>
<summary><code>RE/P/PerkPointIncreaseEvent.h</code></summary>

## [`RE/P/PerkPointIncreaseEvent.h`](../native/lib/commonlibf4/include/RE/P/PerkPointIncreaseEvent.h)

- [ ] `GetEventSource` — `static EventSource_t *()`

</details>

<details>
<summary><code>RE/P/PerkUtilities.h</code></summary>

## [`RE/P/PerkUtilities.h`](../native/lib/commonlibf4/include/RE/P/PerkUtilities.h)

- [ ] `RemoveGrenadeTrajectory` — `void ()`

</details>

<details>
<summary><code>RE/P/PipboyCommand.h</code></summary>

## [`RE/P/PipboyCommand.h`](../native/lib/commonlibf4/include/RE/P/PipboyCommand.h)

- [ ] `DoExecute` — `virtual const PipboyCommandResult *()`
- [ ] `DoValidate` — `virtual const PipboyCommandResult *()`
- [ ] `Init` — `virtual void (Json::Value *)`

</details>

<details>
<summary><code>RE/P/PipboyCommandResult.h</code></summary>

## [`RE/P/PipboyCommandResult.h`](../native/lib/commonlibf4/include/RE/P/PipboyCommandResult.h)

- [ ] `Serialize` — `virtual void (Json::Value *)`

</details>

<details>
<summary><code>RE/P/PipboyDataGroup.h</code></summary>

## [`RE/P/PipboyDataGroup.h`](../native/lib/commonlibf4/include/RE/P/PipboyDataGroup.h)

- [ ] `DoClearData` — `virtual void ()`
- [ ] `DoClearSink` — `virtual void ()`
- [ ] `LockDataGroup` — `void ()`
- [ ] `Populate` — `virtual void (bool)`
- [ ] `ProcessEvent` — `virtual BSEventNotifyControl (const PipboyValueChangedEvent &, BSTEventSource<PipboyValueChangedEvent> *)`
- [ ] `UnlockDataGroup` — `void ()`

</details>

<details>
<summary><code>RE/P/PipboyDataManager.h</code></summary>

## [`RE/P/PipboyDataManager.h`](../native/lib/commonlibf4/include/RE/P/PipboyDataManager.h)

- [ ] `GetSingleton` — `static PipboyDataManager *()`

</details>

<details>
<summary><code>RE/P/PipboyHolotapeMenu.h</code></summary>

## [`RE/P/PipboyHolotapeMenu.h`](../native/lib/commonlibf4/include/RE/P/PipboyHolotapeMenu.h)

- [ ] `ProcessCancel` — `virtual void ()`

</details>

<details>
<summary><code>RE/P/PipboyInventoryData.h</code></summary>

## [`RE/P/PipboyInventoryData.h`](../native/lib/commonlibf4/include/RE/P/PipboyInventoryData.h)

- [ ] `AddItemCardInfoEntry` — `void (const BSFixedStringCS *, float, PipboyArray *)`
- [ ] `BaseAddItemCardInfoEntry` — `PipboyObject *(const BSFixedStringCS *, PipboyArray *)`
- [ ] `DoClearData` — `virtual void ()`
- [ ] `DoClearSink` — `virtual void ()`
- [ ] `Populate` — `virtual void (bool)`
- [ ] `PopulateItemCardInfo` — `void (const BGSInventoryItem *, const BGSInventoryItem::Stack *, PipboyObject *)`
- [ ] `ProcessEvent` — `virtual BSEventNotifyControl (const ActorEquipManagerEvent::Event &, BSTEventSource<ActorEquipManagerEvent::Event> *)`
- [ ] `ProcessEvent` — `virtual BSEventNotifyControl (const ActorValueEvents::ActorValueChangedEvent &, BSTEventSource<ActorValueEvents::ActorValueChangedEvent> *)`
- [ ] `ProcessEvent` — `virtual BSEventNotifyControl (const BGSInventoryItemEvent::Event &, BSTEventSource<BGSInventoryItemEvent::Event> *)`
- [ ] `ProcessEvent` — `virtual BSEventNotifyControl (const BGSInventoryListEvent::Event &, BSTEventSource<BGSInventoryListEvent::Event> *)`
- [ ] `ProcessEvent` — `virtual BSEventNotifyControl (const FavoriteMgr_Events::ComponentFavoriteEvent &, BSTEventSource<FavoriteMgr_Events::ComponentFavoriteEvent> *)`
- [ ] `ProcessEvent` — `virtual BSEventNotifyControl (const HolotapeStateChanged::Event &, BSTEventSource<HolotapeStateChanged::Event> *)`
- [ ] `ProcessEvent` — `virtual BSEventNotifyControl (const InventoryInterface::FavoriteChangedEvent &, BSTEventSource<InventoryInterface::FavoriteChangedEvent> *)`
- [ ] `ProcessEvent` — `virtual BSEventNotifyControl (const PerkValueEvents::PerkEntryUpdatedEvent &, BSTEventSource<PerkValueEvents::PerkEntryUpdatedEvent> *)`
- [ ] `ProcessEvent` — `virtual BSEventNotifyControl (const PerkValueEvents::PerkValueChangedEvent &, BSTEventSource<PerkValueEvents::PerkValueChangedEvent> *)`
- [ ] `ProcessEvent` — `virtual BSEventNotifyControl (const PipboyValueChangedEvent &, BSTEventSource<PipboyValueChangedEvent> *)`
- [ ] `ProcessEvent` — `virtual BSEventNotifyControl (const PlayerDifficultySettingChanged::Event &, BSTEventSource<PlayerDifficultySettingChanged::Event> *)`
- [ ] `QueueItemCardRepopulate` — `void (ENUM_FORM_ID)`
- [ ] `RepopulateItemCardOnSection` — `void (ENUM_FORM_ID)`

</details>

<details>
<summary><code>RE/P/PipboyInventoryMenu.h</code></summary>

## [`RE/P/PipboyInventoryMenu.h`](../native/lib/commonlibf4/include/RE/P/PipboyInventoryMenu.h)

- [ ] `SetQuickkey` — `void (int, int)`
- [ ] `UpdateData` — `virtual void ()`

</details>

<details>
<summary><code>RE/P/PipboyInventoryUtils.h</code></summary>

## [`RE/P/PipboyInventoryUtils.h`](../native/lib/commonlibf4/include/RE/P/PipboyInventoryUtils.h)

- [x] `DoSlotsOverlap` — `bool (const TESObjectARMO *, const TESObjectARMO *)`
- [x] `FillDamageTypeInfo` — `void (const BGSInventoryItem &, const BGSInventoryItem::Stack *, BSScrapArray<BSTTuple<std::uint32_t, float>> &)`
- [x] `FillResistTypeInfo` — `void (const BGSInventoryItem &, const BGSInventoryItem::Stack *, BSScrapArray<BSTTuple<std::uint32_t, float>> &, float)`

</details>

<details>
<summary><code>RE/P/PipboyLightEvent.h</code></summary>

## [`RE/P/PipboyLightEvent.h`](../native/lib/commonlibf4/include/RE/P/PipboyLightEvent.h)

- [ ] `GetEventSource` — `static EventSource_t *()`

</details>

<details>
<summary><code>RE/P/PipboyLogData.h</code></summary>

## [`RE/P/PipboyLogData.h`](../native/lib/commonlibf4/include/RE/P/PipboyLogData.h)

- [ ] `DoClearData` — `virtual void ()`
- [ ] `DoClearSink` — `virtual void ()`
- [ ] `Populate` — `virtual void (bool)`
- [ ] `ProcessEvent` — `virtual BSEventNotifyControl (const TESTrackedStatsEvent &, BSTEventSource<TESTrackedStatsEvent> *)`

</details>

<details>
<summary><code>RE/P/PipboyLogMenu.h</code></summary>

## [`RE/P/PipboyLogMenu.h`](../native/lib/commonlibf4/include/RE/P/PipboyLogMenu.h)

- [ ] `UpdateData` — `virtual void ()`

</details>

<details>
<summary><code>RE/P/PipboyManager.h</code></summary>

## [`RE/P/PipboyManager.h`](../native/lib/commonlibf4/include/RE/P/PipboyManager.h)

- [ ] `AddMenuToPipboy` — `void (IMenu &, const NiRect<float> &, const NiRect<float> &)`
- [ ] `ClosedownPipboy` — `void ()`
- [ ] `EnablePipboyShader` — `void ()`
- [ ] `GetSingleton` — `static PipboyManager *()`
- [ ] `InitPipboy` — `void ()`
- [ ] `LowerPipboy` — `void (LOWER_REASON)`
- [ ] `OnButtonEvent` — `virtual void (const ButtonEvent *)`
- [ ] `OnMouseMoveEvent` — `virtual void (const MouseMoveEvent *)`
- [ ] `OnPipboyCloseAnim` — `void ()`
- [ ] `OnPipboyCloseAnimFailed` — `void ()`
- [ ] `OnPipboyClosed` — `void ()`
- [ ] `OnPipboyOpenAnim` — `void ()`
- [ ] `OnPipboyOpenAnimFailed` — `void ()`
- [ ] `OnPipboyOpened` — `void ()`
- [ ] `OnThumbstickEvent` — `virtual void (const ThumbstickEvent *)`
- [ ] `PlayItemAnimOnClose` — `void ()`
- [ ] `PlayPipboyCloseAnim` — `void (bool)`
- [ ] `PlayPipboyGenericOpenAnim` — `void (const BSFixedString &, const BSFixedString &, bool)`
- [ ] `PlayPipboyLoadHolotapeAnim` — `void (BGSNote *, bool)`
- [ ] `PlayPipboyOpenAnim` — `void (const BSFixedString &)`
- [ ] `PlayPipboyOpenTerminalAnim` — `void (BGSTerminal *)`
- [ ] `ProcessEvent` — `virtual BSEventNotifyControl (const BSAnimationGraphEvent &, BSTEventSource<BSAnimationGraphEvent> *)`
- [ ] `ProcessLoweringReason` — `void ()`
- [ ] `QPipboyActive` — `bool ()`
- [ ] `RaisePipboy` — `void ()`
- [ ] `RefreshPipboyRenderSurface` — `void ()`
- [ ] `ShouldHandleEvent` — `virtual bool (const InputEvent *)`
- [ ] `StartAnimationGraphListening` — `void ()`
- [ ] `StopAnimationGraphListening` — `void ()`
- [ ] `UpdateCursorConstraint` — `void (bool)`

</details>

<details>
<summary><code>RE/P/PipboyMapData.h</code></summary>

## [`RE/P/PipboyMapData.h`](../native/lib/commonlibf4/include/RE/P/PipboyMapData.h)

- [ ] `DoClearData` — `virtual void ()`
- [ ] `DoClearSink` — `virtual void ()`
- [ ] `GetTravelLocationRefr` — `ObjectRefHandle (ObjectRefHandle *, std::uint32_t)`
- [ ] `Populate` — `virtual void (bool)`
- [ ] `ProcessEvent` — `virtual BSEventNotifyControl (const ActorValueEvents::ActorValueChangedEvent &, BSTEventSource<ActorValueEvents::ActorValueChangedEvent> *)`
- [ ] `ProcessEvent` — `virtual BSEventNotifyControl (const BGSActorCellEvent &, BSTEventSource<BGSActorCellEvent> *)`
- [ ] `ProcessEvent` — `virtual BSEventNotifyControl (const CustomMarkerUpdate::Event &, BSTEventSource<CustomMarkerUpdate::Event> *)`
- [ ] `ProcessEvent` — `virtual BSEventNotifyControl (const LocalMapCameraUpdate::Event &, BSTEventSource<LocalMapCameraUpdate::Event> *)`
- [ ] `ProcessEvent` — `virtual BSEventNotifyControl (const LocationMarkerArrayUpdate::Event &, BSTEventSource<LocationMarkerArrayUpdate::Event> *)`
- [ ] `ProcessEvent` — `virtual BSEventNotifyControl (const PlayerCharacterQuestEvent::Event &, BSTEventSource<PlayerCharacterQuestEvent::Event> *)`
- [ ] `ProcessEvent` — `virtual BSEventNotifyControl (const PlayerUpdateEvent &, BSTEventSource<PlayerUpdateEvent> *)`
- [ ] `ProcessEvent` — `virtual BSEventNotifyControl (const TESLocationClearedEvent &, BSTEventSource<TESLocationClearedEvent> *)`
- [ ] `ProcessEvent` — `virtual BSEventNotifyControl (const TESQuestEvent::Event &, BSTEventSource<TESQuestEvent::Event> *)`
- [ ] `ProcessEvent` — `virtual BSEventNotifyControl (const TravelMarkerStateChange::Event &, BSTEventSource<TravelMarkerStateChange::Event> *)`

</details>

<details>
<summary><code>RE/P/PipboyMapMenu.h</code></summary>

## [`RE/P/PipboyMapMenu.h`](../native/lib/commonlibf4/include/RE/P/PipboyMapMenu.h)

- [ ] `UpdateData` — `virtual void ()`

</details>

<details>
<summary><code>RE/P/PipboyMenu.h</code></summary>

## [`RE/P/PipboyMenu.h`](../native/lib/commonlibf4/include/RE/P/PipboyMenu.h)

- [ ] `RefreshMapMarkers` — `void (std::uint32_t)`

</details>

<details>
<summary><code>RE/P/PipboyObject.h</code></summary>

## [`RE/P/PipboyObject.h`](../native/lib/commonlibf4/include/RE/P/PipboyObject.h)

- [ ] `AddMember` — `void (const BSFixedString *, PipboyValue *)`
- [ ] `CleanDirtyToGame` — `virtual void ()`
- [ ] `GetMember` — `template: T (const BSFixedString &)`
- [ ] `GetType` — `virtual SERIALIZATION_DATA_TYPE ()`
- [ ] `Serialize` — `virtual void (Json::Value *)`
- [ ] `SerializeChanges` — `virtual void (BSBinarySerializer &, bool)`

</details>

<details>
<summary><code>RE/P/PipboyPerksData.h</code></summary>

## [`RE/P/PipboyPerksData.h`](../native/lib/commonlibf4/include/RE/P/PipboyPerksData.h)

- [ ] `DoClearData` — `virtual void ()`
- [ ] `DoClearSink` — `virtual void ()`
- [ ] `Populate` — `virtual void (bool)`
- [ ] `ProcessEvent` — `virtual BSEventNotifyControl (const PerkValueEvents::PerkValueChangedEvent &, BSTEventSource<PerkValueEvents::PerkValueChangedEvent> *)`

</details>

<details>
<summary><code>RE/P/PipboyPerksMenu.h</code></summary>

## [`RE/P/PipboyPerksMenu.h`](../native/lib/commonlibf4/include/RE/P/PipboyPerksMenu.h)

- [ ] `UpdateData` — `virtual void ()`

</details>

<details>
<summary><code>RE/P/PipboyPlayerInfoData.h</code></summary>

## [`RE/P/PipboyPlayerInfoData.h`](../native/lib/commonlibf4/include/RE/P/PipboyPlayerInfoData.h)

- [ ] `DoClearData` — `virtual void ()`
- [ ] `DoClearSink` — `virtual void ()`
- [ ] `Populate` — `virtual void (bool)`
- [ ] `ProcessEvent` — `virtual BSEventNotifyControl (const ActorEquipManagerEvent::Event &, BSTEventSource<ActorEquipManagerEvent::Event> *)`
- [ ] `ProcessEvent` — `virtual BSEventNotifyControl (const ActorValueEvents::ActorValueChangedEvent &, BSTEventSource<ActorValueEvents::ActorValueChangedEvent> *)`
- [ ] `ProcessEvent` — `virtual BSEventNotifyControl (const BGSInventoryItemEvent::Event &, BSTEventSource<BGSInventoryItemEvent::Event> *)`
- [ ] `ProcessEvent` — `virtual BSEventNotifyControl (const BGSInventoryListEvent::Event &, BSTEventSource<BGSInventoryListEvent::Event> *)`
- [ ] `ProcessEvent` — `virtual BSEventNotifyControl (const HourPassed::Event &, BSTEventSource<HourPassed::Event> *)`
- [ ] `ProcessEvent` — `virtual BSEventNotifyControl (const LevelIncrease::Event &, BSTEventSource<LevelIncrease::Event> *)`
- [ ] `ProcessEvent` — `virtual BSEventNotifyControl (const PerkPointIncreaseEvent &, BSTEventSource<PerkPointIncreaseEvent> *)`
- [ ] `ProcessEvent` — `virtual BSEventNotifyControl (const PerkValueEvents::PerkEntryUpdatedEvent &, BSTEventSource<PerkValueEvents::PerkEntryUpdatedEvent> *)`
- [ ] `ProcessEvent` — `virtual BSEventNotifyControl (const PlayerActiveEffectChanged::Event &, BSTEventSource<PlayerActiveEffectChanged::Event> *)`
- [ ] `ProcessEvent` — `virtual BSEventNotifyControl (const PlayerCharacterQuestEvent::Event &, BSTEventSource<PlayerCharacterQuestEvent::Event> *)`
- [ ] `ProcessEvent` — `virtual BSEventNotifyControl (const PlayerDifficultySettingChanged::Event &, BSTEventSource<PlayerDifficultySettingChanged::Event> *)`
- [ ] `ProcessEvent` — `virtual BSEventNotifyControl (const PlayerUpdateEvent &, BSTEventSource<PlayerUpdateEvent> *)`
- [ ] `ProcessEvent` — `virtual BSEventNotifyControl (const SPECIALMenuEvent::NameChangedEvent &, BSTEventSource<SPECIALMenuEvent::NameChangedEvent> *)`
- [ ] `UpdateCarryWeightData` — `void ()`

</details>

<details>
<summary><code>RE/P/PipboyPlayerInfoMenu.h</code></summary>

## [`RE/P/PipboyPlayerInfoMenu.h`](../native/lib/commonlibf4/include/RE/P/PipboyPlayerInfoMenu.h)

- [ ] `UpdateData` — `virtual void ()`

</details>

<details>
<summary><code>RE/P/PipboyPrimitiveValue.h</code></summary>

## [`RE/P/PipboyPrimitiveValue.h`](../native/lib/commonlibf4/include/RE/P/PipboyPrimitiveValue.h)

- [ ] `RE::PipboyPrimitiveValue<bool>::CleanDirtyToGame` — `virtual void ()`
- [ ] `RE::PipboyPrimitiveValue<bool>::GetType` — `virtual SERIALIZATION_DATA_TYPE ()`
- [ ] `RE::PipboyPrimitiveValue<bool>::Serialize` — `virtual void (Json::Value *)`
- [ ] `RE::PipboyPrimitiveValue<bool>::SerializeChanges` — `virtual void (BSBinarySerializer &, bool)`
- [ ] `RE::PipboyPrimitiveValue<bool>::ctor` — `void (bool, PipboyValue *)`
- [ ] `RE::PipboyPrimitiveValue<bool>::operator bool` — `bool () const`
- [ ] `RE::PipboyPrimitiveValue<std::uint32_t>::CleanDirtyToGame` — `virtual void ()`
- [ ] `RE::PipboyPrimitiveValue<std::uint32_t>::GetType` — `virtual SERIALIZATION_DATA_TYPE ()`
- [ ] `RE::PipboyPrimitiveValue<std::uint32_t>::Serialize` — `virtual void (Json::Value *)`
- [ ] `RE::PipboyPrimitiveValue<std::uint32_t>::SerializeChanges` — `virtual void (BSBinarySerializer &, bool)`
- [ ] `RE::PipboyPrimitiveValue<std::uint32_t>::ctor` — `void (std::uint32_t, PipboyValue *)`
- [ ] `RE::PipboyPrimitiveValue<std::uint32_t>::operator unsigned int` — `std::uint32_t () const`

</details>

<details>
<summary><code>RE/P/PipboyQuestData.h</code></summary>

## [`RE/P/PipboyQuestData.h`](../native/lib/commonlibf4/include/RE/P/PipboyQuestData.h)

- [ ] `DoClearData` — `virtual void ()`
- [ ] `DoClearSink` — `virtual void ()`
- [ ] `Populate` — `virtual void (bool)`
- [ ] `ProcessEvent` — `virtual BSEventNotifyControl (const PlayerCharacterQuestEvent::Event &, BSTEventSource<PlayerCharacterQuestEvent::Event> *)`
- [ ] `ProcessEvent` — `virtual BSEventNotifyControl (const TESQuestEvent::Event &, BSTEventSource<TESQuestEvent::Event> *)`

</details>

<details>
<summary><code>RE/P/PipboyQuestMenu.h</code></summary>

## [`RE/P/PipboyQuestMenu.h`](../native/lib/commonlibf4/include/RE/P/PipboyQuestMenu.h)

- [ ] `UpdateData` — `virtual void ()`

</details>

<details>
<summary><code>RE/P/PipboyRadioData.h</code></summary>

## [`RE/P/PipboyRadioData.h`](../native/lib/commonlibf4/include/RE/P/PipboyRadioData.h)

- [ ] `DoClearData` — `virtual void ()`
- [ ] `DoClearSink` — `virtual void ()`
- [ ] `Populate` — `virtual void (bool)`
- [ ] `ProcessEvent` — `virtual BSEventNotifyControl (const RadioManager::PipboyFrequencyDetectionEvent &, BSTEventSource<RadioManager::PipboyFrequencyDetectionEvent> *)`
- [ ] `ProcessEvent` — `virtual BSEventNotifyControl (const RadioManager::PipboyRadioTuningEvent &, BSTEventSource<RadioManager::PipboyRadioTuningEvent> *)`

</details>

<details>
<summary><code>RE/P/PipboyRadioMenu.h</code></summary>

## [`RE/P/PipboyRadioMenu.h`](../native/lib/commonlibf4/include/RE/P/PipboyRadioMenu.h)

- [ ] `UpdateData` — `virtual void ()`

</details>

<details>
<summary><code>RE/P/PipboySpecialData.h</code></summary>

## [`RE/P/PipboySpecialData.h`](../native/lib/commonlibf4/include/RE/P/PipboySpecialData.h)

- [ ] `DoClearData` — `virtual void ()`
- [ ] `DoClearSink` — `virtual void ()`
- [ ] `Populate` — `virtual void (bool)`
- [ ] `ProcessEvent` — `virtual BSEventNotifyControl (const ActorValueEvents::ActorValueChangedEvent &, BSTEventSource<ActorValueEvents::ActorValueChangedEvent> *)`

</details>

<details>
<summary><code>RE/P/PipboySpecialMenu.h</code></summary>

## [`RE/P/PipboySpecialMenu.h`](../native/lib/commonlibf4/include/RE/P/PipboySpecialMenu.h)

- [ ] `UpdateData` — `virtual void ()`

</details>

<details>
<summary><code>RE/P/PipboyStatsData.h</code></summary>

## [`RE/P/PipboyStatsData.h`](../native/lib/commonlibf4/include/RE/P/PipboyStatsData.h)

- [ ] `DoClearData` — `virtual void ()`
- [ ] `DoClearSink` — `virtual void ()`
- [ ] `Populate` — `virtual void (bool)`
- [ ] `ProcessEvent` — `virtual BSEventNotifyControl (const ActorItemEquipped::Event &, BSTEventSource<ActorItemEquipped::Event> *)`
- [ ] `ProcessEvent` — `virtual BSEventNotifyControl (const ActorValueEvents::ActorValueChangedEvent &, BSTEventSource<ActorValueEvents::ActorValueChangedEvent> *)`
- [ ] `ProcessEvent` — `virtual BSEventNotifyControl (const BGSInventoryItemEvent::Event &, BSTEventSource<BGSInventoryItemEvent::Event> *)`
- [ ] `ProcessEvent` — `virtual BSEventNotifyControl (const BGSInventoryListEvent::Event &, BSTEventSource<BGSInventoryListEvent::Event> *)`
- [ ] `ProcessEvent` — `virtual BSEventNotifyControl (const ConditionBoyEvent &, BSTEventSource<ConditionBoyEvent> *)`
- [ ] `ProcessEvent` — `virtual BSEventNotifyControl (const PlayerActiveEffectChanged::Event &, BSTEventSource<PlayerActiveEffectChanged::Event> *)`

</details>

<details>
<summary><code>RE/P/PipboyStatsMenu.h</code></summary>

## [`RE/P/PipboyStatsMenu.h`](../native/lib/commonlibf4/include/RE/P/PipboyStatsMenu.h)

- [ ] `UpdateData` — `virtual void ()`

</details>

<details>
<summary><code>RE/P/PipboyStatusData.h</code></summary>

## [`RE/P/PipboyStatusData.h`](../native/lib/commonlibf4/include/RE/P/PipboyStatusData.h)

- [ ] `DoClearData` — `virtual void ()`
- [ ] `DoClearSink` — `virtual void ()`
- [ ] `Populate` — `virtual void (bool)`
- [ ] `ProcessEvent` — `virtual BSEventNotifyControl (const BGSInventoryListEvent::Event &, BSTEventSource<BGSInventoryListEvent::Event> *)`
- [ ] `ProcessEvent` — `virtual BSEventNotifyControl (const LoadingStatusChanged::Event &, BSTEventSource<LoadingStatusChanged::Event> *)`
- [ ] `ProcessEvent` — `virtual BSEventNotifyControl (const MenuOpenCloseEvent &, BSTEventSource<MenuOpenCloseEvent> *)`
- [ ] `ProcessEvent` — `virtual BSEventNotifyControl (const PlayerInDialogueChanged::Event &, BSTEventSource<PlayerInDialogueChanged::Event> *)`
- [ ] `ProcessEvent` — `virtual BSEventNotifyControl (const PlayerLifeStateChanged::Event &, BSTEventSource<PlayerLifeStateChanged::Event> *)`
- [ ] `ProcessEvent` — `virtual BSEventNotifyControl (const UserEventEnabledEvent &, BSTEventSource<UserEventEnabledEvent> *)`
- [ ] `ProcessEvent` — `virtual BSEventNotifyControl (const VATSEvents::ModeChange &, BSTEventSource<VATSEvents::ModeChange> *)`

</details>

<details>
<summary><code>RE/P/PipboySubMenu.h</code></summary>

## [`RE/P/PipboySubMenu.h`](../native/lib/commonlibf4/include/RE/P/PipboySubMenu.h)

- [ ] `ProcessEvent` — `virtual BSEventNotifyControl (const PipboyValueChangedEvent &, BSTEventSource<PipboyValueChangedEvent> *)`
- [ ] `UpdateData` — `virtual void ()`

</details>

<details>
<summary><code>RE/P/PipboyValue.h</code></summary>

## [`RE/P/PipboyValue.h`](../native/lib/commonlibf4/include/RE/P/PipboyValue.h)

- [ ] `CleanDirtyToGame` — `virtual void ()`
- [ ] `GetType` — `virtual SERIALIZATION_DATA_TYPE ()`
- [ ] `Serialize` — `virtual void (Json::Value *)`
- [ ] `SerializeChanges` — `virtual void (BSBinarySerializer &, bool)`
- [ ] `ctor` — `void (PipboyValue *)`

</details>

<details>
<summary><code>RE/P/PipboyWorkshopData.h</code></summary>

## [`RE/P/PipboyWorkshopData.h`](../native/lib/commonlibf4/include/RE/P/PipboyWorkshopData.h)

- [ ] `DoClearData` — `virtual void ()`
- [ ] `DoClearSink` — `virtual void ()`
- [ ] `Populate` — `virtual void (bool)`
- [ ] `ProcessEvent` — `virtual BSEventNotifyControl (const ActorValueEvents::ActorValueChangedEvent &, BSTEventSource<ActorValueEvents::ActorValueChangedEvent> *)`
- [ ] `ProcessEvent` — `virtual BSEventNotifyControl (const Workshop::WorkshopModeEvent &, BSTEventSource<Workshop::WorkshopModeEvent> *)`

</details>

<details>
<summary><code>RE/P/PipboyWorkshopMenu.h</code></summary>

## [`RE/P/PipboyWorkshopMenu.h`](../native/lib/commonlibf4/include/RE/P/PipboyWorkshopMenu.h)

- [ ] `UpdateData` — `virtual void ()`

</details>

<details>
<summary><code>RE/P/PlayerCamera.h</code></summary>

## [`RE/P/PlayerCamera.h`](../native/lib/commonlibf4/include/RE/P/PlayerCamera.h)

- [ ] `GetCameraCurrentState` — `BSTSmartPointer<TESCameraState> () const`
- [ ] `GetCameraPosition` — `bool (NiPoint3 &, bool) const`
- [ ] `GetSingleton` — `static PlayerCamera *()`
- [ ] `GetState` — `BSTSmartPointer<TESCameraState> (CameraState) const`
- [ ] `GetState` — `template: BSTSmartPointer<T> () const`
- [ ] `PopState` — `TESCameraState *()`
- [ ] `PushState` — `TESCameraState *(CameraState)`
- [ ] `QCameraEquals` — `bool (CameraState) const`
- [ ] `SetState` — `void (TESCameraState *)`
- [ ] `StartFurnitureMode` — `void (TESObjectREFR *)`
- [ ] `StartPipboyMode` — `void (bool)`
- [ ] `StopPipboyMode` — `void ()`
- [ ] `ToggleFreeCameraMode` — `void (bool)`

</details>

<details>
<summary><code>RE/P/PlayerCharacter.h</code></summary>

## [`RE/P/PlayerCharacter.h`](../native/lib/commonlibf4/include/RE/P/PlayerCharacter.h)

- [ ] `RE::IsPlayerInDialogue` — `bool ()`
- [ ] `ClearAllCrimeGold` — `virtual void (TESFaction *)`
- [ ] `ClearPrison` — `void ()`
- [ ] `EnableRadio` — `void (bool)`
- [ ] `GetDifficultyLevel` — `DifficultyLevel ()`
- [ ] `GetNonViolentCrimeGoldValue` — `virtual std::uint32_t (const TESFaction *)`
- [ ] `GetPlayerHandle` — `static ActorHandle ()`
- [ ] `GetSingleton` — `static PlayerCharacter *()`
- [ ] `GetViolentCrimeGoldValue` — `virtual std::uint32_t (const TESFaction *)`
- [ ] `HandlePositionPlayerRequest` — `bool ()`
- [ ] `HasLOSToTarget` — `bool (Actor *, bool *)`
- [ ] `InitiateSpectator` — `virtual void (Actor *)`
- [ ] `IsGodMode` — `bool ()`
- [ ] `IsHolotapePlaying` — `bool (BGSNote *)`
- [ ] `IsImmortal` — `bool ()`
- [ ] `IsLockedOutOfTerminal` — `bool (ObjectRefHandle)`
- [ ] `IsPipboyLightOn` — `bool ()`
- [ ] `LockOutOfTerminal` — `void (ObjectRefHandle)`
- [ ] `PauseHolotape` — `void (BGSNote *)`
- [ ] `PlayHolotape` — `void (BGSNote *)`
- [ ] `QueueFastTravel` — `void (ObjectRefHandle, bool)`
- [ ] `ReloadWeapon` — `bool (const BGSObjectInstanceT<TESObjectWEAP> *, BGSEquipIndex)`
- [ ] `RemoveLastUsedPowerArmor` — `void ()`
- [ ] `SelectPerk` — `void (TESFormID, std::int8_t)`
- [ ] `SetAIControlledPackage` — `void (bool)`
- [ ] `SetEscaping` — `void (bool, bool)`
- [ ] `SetLastDialogueInput` — `void (uint32_t)`
- [ ] `SetPerkCount` — `void (std::uint8_t)`
- [ ] `SetVATSCriticalCount` — `void (uint32_t)`
- [ ] `ShowPipboyLight` — `void (bool, bool)`
- [ ] `UpdateAnimation` — `virtual void (float)`

</details>

<details>
<summary><code>RE/P/PlayerControls.h</code></summary>

## [`RE/P/PlayerControls.h`](../native/lib/commonlibf4/include/RE/P/PlayerControls.h)

- [ ] `DoAction` — `bool (DEFAULT_OBJECT, ActionInput::ACTIONPRIORITY)`
- [ ] `GetSingleton` — `static PlayerControls *()`
- [ ] `RegisterHandler` — `void (HeldStateHandler *)`
- [ ] `RegisterHandler` — `void (PlayerInputHandler *)`

</details>

<details>
<summary><code>RE/P/PlayerCrosshairModeEvent.h</code></summary>

## [`RE/P/PlayerCrosshairModeEvent.h`](../native/lib/commonlibf4/include/RE/P/PlayerCrosshairModeEvent.h)

- [ ] `GetEventSource` — `static EventSource_t *()`

</details>

<details>
<summary><code>RE/P/PlayerInputHandler.h</code></summary>

## [`RE/P/PlayerInputHandler.h`](../native/lib/commonlibf4/include/RE/P/PlayerInputHandler.h)

- [ ] `PerFrameUpdate` — `virtual void ()`

</details>

<details>
<summary><code>RE/P/PowerArmor.h</code></summary>

## [`RE/P/PowerArmor.h`](../native/lib/commonlibf4/include/RE/P/PowerArmor.h)

- [ ] `ActorInPowerArmor` — `bool (const Actor &)`
- [ ] `GetArmorKeyword` — `BGSKeyword *()`
- [ ] `GetBatteryKeyword` — `BGSKeyword *()`
- [ ] `GetDefaultBatteryObject` — `TESAmmo *()`
- [ ] `GetNewBatteryCapacity` — `SettingT<GameSettingCollection> *()`
- [ ] `IsPowerArmorBattery` — `bool (const TESBoundObject *)`
- [ ] `PlayerInPowerArmor` — `bool ()`
- [ ] `SyncFurnitureVisualsToInventory` — `void (TESObjectREFR *, bool, BGSInventoryItem *, bool)`

</details>

<details>
<summary><code>RE/P/PowerArmorGeometry.h</code></summary>

## [`RE/P/PowerArmorGeometry.h`](../native/lib/commonlibf4/include/RE/P/PowerArmorGeometry.h)

- [ ] `BackgroundTaskFinishedLoading` — `virtual void ()`
- [ ] `GetSingleton` — `static PowerArmorGeometry *()`
- [ ] `HidePipboyPAGeometry` — `void ()`
- [ ] `ProcessEvent` — `virtual BSEventNotifyControl (const ExitPowerArmor::Event &, BSTEventSource<ExitPowerArmor::Event> *)`
- [ ] `ProcessEvent` — `virtual BSEventNotifyControl (const PreloadPowerArmor::Event &, BSTEventSource<PreloadPowerArmor::Event> *)`
- [ ] `ShowPipboyPAGeometry` — `void ()`

</details>

<details>
<summary><code>RE/P/PowerArmorLightData.h</code></summary>

## [`RE/P/PowerArmorLightData.h`](../native/lib/commonlibf4/include/RE/P/PowerArmorLightData.h)

- [ ] `GetEventSource` — `static EventSource_t *()`

</details>

<details>
<summary><code>RE/P/PowerArmorModMenu.h</code></summary>

## [`RE/P/PowerArmorModMenu.h`](../native/lib/commonlibf4/include/RE/P/PowerArmorModMenu.h)

- [ ] `BuildCanceled` — `virtual void ()`
- [ ] `BuildConfirmed` — `virtual void (bool)`
- [ ] `CreateModdedInventoryItem` — `virtual void ()`
- [ ] `GetBuildConfirmButtonLabel` — `virtual const char *()`
- [ ] `GetBuildConfirmQuestion` — `virtual void (char *, std::uint32_t)`
- [ ] `GetCanRepairSelectedItem` — `virtual bool ()`
- [ ] `GetCurrent3D` — `virtual NiAVObject *()`
- [ ] `GetCurrent3DLoaded` — `virtual bool ()`
- [ ] `GetInventoryEntryEquipState` — `virtual EQUIP_TYPE (const InventoryUserUIInterfaceEntry &)`
- [ ] `GetIsValidInventoryItem` — `virtual bool (const BGSInventoryItem &, std::uint32_t)`
- [ ] `GetMenuName` — `virtual const char *()`
- [ ] `GetWorkbenchHasInventory` — `virtual bool ()`
- [ ] `HighlightWeaponPart` — `virtual void ()`
- [ ] `OnSwitchBaseItem` — `virtual void ()`
- [ ] `PopulateInventoryItemObj` — `virtual void (ObjectRefHandle, const InventoryUserUIInterfaceEntry &, Scaleform::GFx::Value &)`
- [ ] `PreDisplay` — `virtual void ()`
- [ ] `QCurrentModChoiceData` — `virtual const ModChoiceData *()`
- [ ] `RegisterMenuComponents` — `virtual void (const Scaleform::GFx::FunctionHandler::Params &)`
- [ ] `RepairSelectedItem` — `virtual void ()`
- [ ] `ResetHighlight` — `virtual void ()`
- [ ] `SetFilter` — `virtual void ()`
- [ ] `ShowBuildFailureMessage` — `virtual void ()`
- [ ] `ShowCurrent3D` — `virtual void ()`
- [ ] `ToggleItemEquipped` — `virtual void ()`
- [ ] `UpdateModChoiceList` — `virtual void ()`

</details>

<details>
<summary><code>RE/P/PowerUtils.h</code></summary>

## [`RE/P/PowerUtils.h`](../native/lib/commonlibf4/include/RE/P/PowerUtils.h)

- [ ] `RE::BSCRC32<PowerUtils::GridConnection>::operator()` — `std::uint32_t (const PowerUtils::GridConnection &) const noexcept`
- [ ] `ItemIsPowerConnection` — `bool (const TESObjectREFR *)`
- [ ] `ItemIsPowerReceiver` — `bool (const TESObjectREFR *)`

</details>

<details>
<summary><code>RE/P/ProcessLists.h</code></summary>

## [`RE/P/ProcessLists.h`](../native/lib/commonlibf4/include/RE/P/ProcessLists.h)

- [ ] `AreHostileActorsNear` — `bool (BSScrapArray<ActorHandle> *)`
- [ ] `ForEachMagicTempEffect` — `void (std::function<BSContainer::ForEachResult (BSTempEffect *)>)`
- [ ] `ForEachModelEffect` — `void (std::function<BSContainer::ForEachResult (ModelReferenceEffect *)>)`
- [ ] `ForEachShaderEffect` — `void (std::function<BSContainer::ForEachResult (ShaderReferenceEffect *)>)`
- [ ] `GetSingleton` — `static ProcessLists *()`
- [ ] `IsActorTargetingREFinPackage` — `bool (const TESObjectREFR *, PTYPE, bool)`
- [ ] `ProcessEvent` — `virtual BSEventNotifyControl (const PositionPlayerEvent &, BSTEventSource<PositionPlayerEvent> *)`
- [ ] `RequestHighestDetectionLevelAgainstActor` — `std::int16_t (Actor *, std::uint32_t &)`

</details>

<details>
<summary><code>RE/P/Projectile.h</code></summary>

## [`RE/P/Projectile.h`](../native/lib/commonlibf4/include/RE/P/Projectile.h)

- [ ] `AddImpact` — `virtual std::uint32_t (const ImpactCreation &)`
- [ ] `AddInitialVelocity` — `virtual void ()`
- [ ] `CleanUpPointersOnDisable` — `virtual void ()`
- [ ] `GetAllowMovement` — `virtual bool () const`
- [ ] `GetCollisionGroup` — `virtual std::uint32_t () const`
- [ ] `GetCollisionShape` — `virtual hknpShape *()`
- [ ] `GetGravity` — `virtual float () const`
- [ ] `GetKillOnCollision` — `virtual bool () const`
- [ ] `GetPowerSpeedMult` — `virtual float () const`
- [ ] `GetStopMainSoundAfterImpact` — `virtual bool () const`
- [ ] `GetWeaponSpeedMult` — `virtual float () const`
- [ ] `Handle3DLoaded` — `virtual void ()`
- [ ] `HandleHits` — `virtual bool (const hknpAllHitsCollector &, const NiPoint3 &, const NiPoint3 &)`
- [ ] `InitializeImpl` — `virtual void ()`
- [ ] `IsBarrierProjectile` — `virtual bool () const`
- [ ] `IsBeamProjectile` — `virtual bool () const`
- [ ] `IsFlameProjectile` — `virtual bool () const`
- [ ] `IsFogProjectile` — `virtual bool () const`
- [ ] `IsGrenadeProjectile` — `virtual bool () const`
- [ ] `IsMine` — `virtual bool () const`
- [ ] `IsMissileProjectile` — `virtual bool () const`
- [ ] `IsPermanent` — `virtual bool ()`
- [ ] `OnEnterTrigger` — `virtual void ()`
- [ ] `OnKill` — `virtual void ()`
- [ ] `PostLoad3D` — `virtual void (NiAVObject *)`
- [ ] `Process3D` — `virtual void ()`
- [ ] `ProcessImpacts` — `virtual bool ()`
- [ ] `Relaunch` — `virtual void ()`
- [ ] `ReportHavokDeactivation` — `virtual void ()`
- [ ] `RunTargetPick` — `virtual bool ()`
- [ ] `ShouldBeLimited` — `virtual bool () const`
- [ ] `ShouldUseDesiredTarget` — `virtual bool ()`
- [ ] `TargetsWholeBody` — `virtual bool () const`
- [ ] `TurnOff` — `virtual bool (Actor *, bool)`
- [ ] `Update3D` — `virtual void (CELLJobs::AnimatedRefJobData *)`
- [ ] `UpdateImpl` — `virtual void (float)`

</details>

<details>
<summary><code>RE/R/REFR_LOCK.h</code></summary>

## [`RE/R/REFR_LOCK.h`](../native/lib/commonlibf4/include/RE/R/REFR_LOCK.h)

- [ ] `GetLockLevel` — `LOCK_LEVEL (TESObjectREFR *)`
- [ ] `IsBroken` — `bool ()`
- [ ] `NumericValueToEnum` — `static LOCK_LEVEL (std::int32_t)`
- [ ] `SetLocked` — `void (bool)`

</details>

<details>
<summary><code>RE/R/RadioManager.h</code></summary>

## [`RE/R/RadioManager.h`](../native/lib/commonlibf4/include/RE/R/RadioManager.h)

- [ ] `EnablePlayerRadio` — `void (bool, bool)`
- [ ] `QCurrentPlayerFreq` — `float ()`
- [ ] `QPlayerRadioEnabled` — `bool ()`

</details>

<details>
<summary><code>RE/R/ReferenceEffect.h</code></summary>

## [`RE/R/ReferenceEffect.h`](../native/lib/commonlibf4/include/RE/R/ReferenceEffect.h)

- [ ] `ClearTarget` — `virtual void ()`
- [ ] `DetachImpl` — `virtual void ()`
- [ ] `GetAttachRoot` — `virtual NiAVObject *()`
- [ ] `GetAttached` — `virtual bool ()`
- [ ] `Init` — `virtual bool ()`
- [ ] `Resume` — `virtual void ()`
- [ ] `Suspend` — `virtual void ()`
- [ ] `Update3D` — `virtual void ()`
- [ ] `UpdateParentCell` — `virtual void (NiAVObject *)`
- [ ] `UpdatePosition` — `virtual void ()`

</details>

<details>
<summary><code>RE/R/ReferenceEffectController.h</code></summary>

## [`RE/R/ReferenceEffectController.h`](../native/lib/commonlibf4/include/RE/R/ReferenceEffectController.h)

- [ ] `EffectAttachesToCamera` — `virtual bool ()`
- [ ] `EffectRotatesWithCamera` — `virtual bool ()`
- [ ] `EffectShouldFaceTarget` — `virtual bool ()`
- [ ] `GetAllowNo3D` — `virtual bool ()`
- [ ] `GetAllowTargetRoot` — `virtual bool ()`
- [ ] `GetAttachRoot` — `virtual NiAVObject *()`
- [ ] `GetClearWhenCellIsUnloaded` — `virtual bool ()`
- [ ] `GetDoParticles` — `virtual bool ()`
- [ ] `GetEffectPersists` — `virtual bool ()`
- [ ] `GetElapsedTime` — `virtual float ()`
- [ ] `GetFacingTarget` — `virtual TESObjectREFR *()`
- [ ] `GetGoryVisuals` — `virtual bool ()`
- [ ] `GetHitEffectArt` — `virtual BGSArtObject *()`
- [ ] `GetHitEffectShader` — `virtual TESEffectShader *()`
- [ ] `GetIsRootActor` — `virtual bool ()`
- [ ] `GetManagerHandlesSaveLoad` — `virtual bool ()`
- [ ] `GetNoInitialFlare` — `virtual bool ()`
- [ ] `GetParticleAttachExtent` — `virtual float ()`
- [ ] `GetParticlesUseLocalSpace` — `virtual bool ()`
- [ ] `GetScale` — `virtual float ()`
- [ ] `GetShaderUseParentCell` — `virtual bool ()`
- [ ] `GetSourcePosition` — `virtual const NiPoint3 &()`
- [ ] `GetTargetReference` — `virtual TESObjectREFR *()`
- [ ] `GetUseParticleAttachExtent` — `virtual bool ()`
- [ ] `GetUseRootWorldRotate` — `virtual bool ()`
- [ ] `GetUseSourcePosition` — `virtual bool ()`
- [ ] `GetWindPoint` — `virtual const NiPoint3 &()`
- [ ] `HandleEvent` — `virtual void (const BSFixedString &)`
- [ ] `IsReadyForAttach` — `virtual bool ()`
- [ ] `LoadGame` — `virtual void (BGSLoadGameBuffer *)`
- [ ] `RemoveHitEffect` — `virtual void (ReferenceEffect *)`
- [ ] `SaveGame` — `virtual void (BGSSaveGameBuffer *)`
- [ ] `SetWindPoint` — `virtual void (const NiPoint3 &)`
- [ ] `SwitchAttachedRoot` — `virtual void (NiNode *, NiNode *)`

</details>

<details>
<summary><code>RE/R/RepairFailureCallback.h</code></summary>

## [`RE/R/RepairFailureCallback.h`](../native/lib/commonlibf4/include/RE/R/RepairFailureCallback.h)

- [ ] `OnAccept` — `virtual void ()`

</details>

<details>
<summary><code>RE/RTTI.h</code></summary>

## [`RE/RTTI.h`](../native/lib/commonlibf4/include/RE/RTTI.h)

- [ ] `RE::RTDynamicCast` — `void *(void *, std::int32_t, void *, void *, std::int32_t)`
- [ ] `RE::fallout_cast` — `template: To (From *)`
- [ ] `RE::RTTI::RVA<T>::get` — `pointer () const`
- [ ] `RE::RTTI::RVA<T>::offset` — `std::uint32_t () const noexcept`
- [ ] `RE::RTTI::RVA<T>::operator bool` — `bool () const noexcept`
- [ ] `RE::RTTI::RVA<T>::operator*` — `reference () const`
- [ ] `RE::RTTI::RVA<T>::operator->` — `pointer () const`

</details>

<details>
<summary><code>RE/S/SCRIPT_FUNCTION.h</code></summary>

## [`RE/S/SCRIPT_FUNCTION.h`](../native/lib/commonlibf4/include/RE/S/SCRIPT_FUNCTION.h)

- [ ] `GetConsoleFunctions` — `static std::span<RE::SCRIPT_FUNCTION, 523ULL> ()`
- [ ] `GetScriptFunctions` — `static std::span<RE::SCRIPT_FUNCTION, 818ULL> ()`
- [ ] `LocateConsoleCommand` — `static SCRIPT_FUNCTION *(const std::string_view)`
- [ ] `LocateScriptCommand` — `static SCRIPT_FUNCTION *(const std::string_view)`
- [ ] `SetParameters` — `template: void (SCRIPT_PARAMETER (&)[SIZE])`
- [ ] `SetParameters` — `void ()`

</details>

<details>
<summary><code>RE/S/SEX.h</code></summary>

## [`RE/S/SEX.h`](../native/lib/commonlibf4/include/RE/S/SEX.h)

- [ ] `formatter<RE::SEX>::format` — `template: auto (const RE::SEX &, FormatContext &) const`
- [ ] `formatter<RE::SEX>::parse` — `template: auto (ParseContext &)`

</details>

<details>
<summary><code>RE/S/SWFToCodeFunctionHandler.h</code></summary>

## [`RE/S/SWFToCodeFunctionHandler.h`](../native/lib/commonlibf4/include/RE/S/SWFToCodeFunctionHandler.h)

- [ ] `Call` — `virtual void (const Params &)`
- [ ] `MapCodeMethodToASFunction` — `void (const char *, std::int32_t)`
- [ ] `MapCodeObjectFunctions` — `virtual void ()`
- [ ] `RegisterCodeObject` — `void (Scaleform::GFx::Movie &, Scaleform::GFx::Value &)`

</details>

<details>
<summary><code>RE/S/SavefileMetadata.h</code></summary>

## [`RE/S/SavefileMetadata.h`](../native/lib/commonlibf4/include/RE/S/SavefileMetadata.h)

- [ ] `FillDataFromFileName` — `void (const char *)`

</details>

<details>
<summary><code>RE/S/ScrapHeap.h</code></summary>

## [`RE/S/ScrapHeap.h`](../native/lib/commonlibf4/include/RE/S/ScrapHeap.h)

- [ ] `Allocate` — `void *(std::size_t, std::size_t)`
- [ ] `AllocateAlignImpl` — `virtual void *(std::size_t, std::uint32_t)`
- [ ] `ContainsBlockImpl` — `virtual bool (const void *) const`
- [ ] `Deallocate` — `void (void *)`
- [ ] `DeallocateAlignImpl` — `virtual void (void *&)`
- [ ] `GetMemoryStats` — `virtual void (MemoryStats *)`
- [ ] `Size` — `virtual std::size_t (const void *) const`

</details>

<details>
<summary><code>RE/S/ScrapItemCallback.h</code></summary>

## [`RE/S/ScrapItemCallback.h`](../native/lib/commonlibf4/include/RE/S/ScrapItemCallback.h)

- [ ] `OnAccept` — `virtual void ()`

</details>

<details>
<summary><code>RE/S/ScreenSplatter.h</code></summary>

## [`RE/S/ScreenSplatter.h`](../native/lib/commonlibf4/include/RE/S/ScreenSplatter.h)

- [ ] `Clear` — `void ()`
- [ ] `Update` — `void ()`

</details>

<details>
<summary><code>RE/S/Script.h</code></summary>

## [`RE/S/Script.h`](../native/lib/commonlibf4/include/RE/S/Script.h)

- [ ] `CompileAndRun` — `void (ScriptCompiler *, COMPILER_NAME, TESObjectREFR *)`
- [ ] `GetProcessScripts` — `static bool ()`
- [ ] `ParseParameters` — `template: bool (const SCRIPT_PARAMETER *, const char *, std::uint32_t &, TESObjectREFR *, TESObjectREFR *, Script *, ScriptLocals *, Args...)`
- [ ] `SetProcessScripts` — `static void (bool)`
- [ ] `SetText` — `void (std::string_view)`

</details>

<details>
<summary><code>RE/S/SendHUDMessage.h</code></summary>

## [`RE/S/SendHUDMessage.h`](../native/lib/commonlibf4/include/RE/S/SendHUDMessage.h)

- [ ] `PopHUDMode` — `void (const HUDModeType &)`
- [ ] `PushHUDMode` — `void (const HUDModeType &)`
- [ ] `SetPowerArmorMode` — `void (bool)`
- [ ] `ShowHUDMessage` — `void (const char *, const char *, bool, bool)`

</details>

<details>
<summary><code>RE/S/Setting.h</code></summary>

## [`RE/S/Setting.h`](../native/lib/commonlibf4/include/RE/S/Setting.h)

- [x] `RE::GetINISetting` — `Setting *(std::string_view)`
- [x] `RE::GameSettingCollection::GetSetting` — `Setting *(std::string_view)`
- [x] `RE::GameSettingCollection::GetSingleton` — `static GameSettingCollection *()`
- [x] `RE::GameSettingCollection::InitCollection` — `static void ()`
- [x] `RE::INIPrefSettingCollection::GetSingleton` — `static INIPrefSettingCollection *()`
- [x] `RE::INISettingCollection::GetSetting` — `Setting *(std::string_view)`
- [x] `RE::INISettingCollection::GetSingleton` — `static INISettingCollection *()`
- [x] `GetBinary` — `bool () const noexcept`
- [x] `GetChar` — `char () const noexcept`
- [x] `GetFloat` — `float () const noexcept`
- [x] `GetInt` — `std::int32_t () const noexcept`
- [x] `GetKey` — `std::string_view () const noexcept`
- [x] `GetRGB` — `std::span<const std::uint8_t, 3> () const noexcept`
- [x] `GetRGBA` — `std::span<const std::uint8_t, 4> () const noexcept`
- [x] `GetString` — `std::string_view () const noexcept`
- [x] `GetType` — `SETTING_TYPE () const noexcept`
- [x] `GetUChar` — `std::uint8_t () const noexcept`
- [x] `GetUInt` — `std::uint32_t () const noexcept`
- [x] `IsPrefSetting` — `virtual bool ()`
- [x] `SetBinary` — `void (bool) noexcept`
- [x] `SetChar` — `void (char) noexcept`
- [x] `SetFloat` — `void (float) noexcept`
- [x] `SetInt` — `void (std::int32_t) noexcept`
- [x] `SetRGB` — `void (std::span<const std::uint8_t, 3>) noexcept`
- [x] `SetRGBA` — `void (std::span<const std::uint8_t, 4>) noexcept`
- [x] `SetString` — `void (char *) noexcept`
- [x] `SetUChar` — `void (std::uint8_t) noexcept`
- [x] `SetUInt` — `void (std::uint32_t) noexcept`
- [x] `RE::SettingCollection<T>::Add` — `virtual void (T *)`
- [x] `RE::SettingCollection<T>::Close` — `virtual bool ()`
- [x] `RE::SettingCollection<T>::Open` — `virtual bool (bool)`
- [x] `RE::SettingCollection<T>::ReadSetting` — `virtual bool (T &)`
- [x] `RE::SettingCollection<T>::ReadSettings` — `virtual bool ()`
- [x] `RE::SettingCollection<T>::ReadSettingsFromProfile` — `virtual bool ()`
- [x] `RE::SettingCollection<T>::Remove` — `virtual void (T *)`
- [x] `RE::SettingCollection<T>::WriteSetting` — `virtual bool (T &)`
- [x] `RE::SettingCollection<T>::WriteSettings` — `virtual bool ()`
- [x] `RE::detail::SettingCollectionMapCompare::operator()` — `bool (const RE::BSFixedString &, const RE::BSFixedString &) const noexcept`

</details>

<details>
<summary><code>RE/S/SimpleAnimationGraphManagerHolder.h</code></summary>

## [`RE/S/SimpleAnimationGraphManagerHolder.h`](../native/lib/commonlibf4/include/RE/S/SimpleAnimationGraphManagerHolder.h)

- [ ] `BackgroundTaskFinishedLoading` — `virtual void ()`

</details>

<details>
<summary><code>RE/S/SitWaitMenu.h</code></summary>

## [`RE/S/SitWaitMenu.h`](../native/lib/commonlibf4/include/RE/S/SitWaitMenu.h)

- [ ] `Call` — `virtual void (const Params &)`
- [ ] `MapCodeObjectFunctions` — `virtual void ()`
- [ ] `OnEnterFurniture` — `static void (ObjectRefHandle)`
- [ ] `OnExitFurniture` — `static void ()`
- [ ] `OnMenuStackChanged` — `virtual void (const BSFixedString &, bool)`
- [ ] `ProcessMessage` — `virtual UI_MESSAGE_RESULTS (UIMessage &)`

</details>

<details>
<summary><code>RE/S/Sky.h</code></summary>

## [`RE/S/Sky.h`](../native/lib/commonlibf4/include/RE/S/Sky.h)

- [ ] `ForceWeather` — `void (TESWeather *, bool)`
- [ ] `GetSingleton` — `static Sky *()`
- [ ] `ReleaseWeatherOverride` — `void ()`
- [ ] `ResetWeather` — `void ()`

</details>

<details>
<summary><code>RE/S/SkyEffectController.h</code></summary>

## [`RE/S/SkyEffectController.h`](../native/lib/commonlibf4/include/RE/S/SkyEffectController.h)

- [ ] `EffectAttachesToCamera` — `virtual bool ()`
- [ ] `EffectRotatesWithCamera` — `virtual bool ()`
- [ ] `GetAttachRoot` — `virtual NiAVObject *()`
- [ ] `GetHitEffectArt` — `virtual BGSArtObject *()`
- [ ] `GetHitEffectShader` — `virtual TESEffectShader *()`
- [ ] `GetManagerHandlesSaveLoad` — `virtual bool ()`
- [ ] `GetTargetReference` — `virtual TESObjectREFR *()`
- [ ] `RemoveHitEffect` — `virtual void (ReferenceEffect *)`

</details>

<details>
<summary><code>RE/S/SkyObject.h</code></summary>

## [`RE/S/SkyObject.h`](../native/lib/commonlibf4/include/RE/S/SkyObject.h)

- [ ] `GetRoot` — `virtual NiNode *()`
- [ ] `Update` — `virtual void (Sky *, float)`

</details>

<details>
<summary><code>RE/S/SplineUtils.h</code></summary>

## [`RE/S/SplineUtils.h`](../native/lib/commonlibf4/include/RE/S/SplineUtils.h)

- [ ] `ConnectSpline` — `void (TESObjectREFR *, int32_t, TESObjectREFR *, int32_t, TESObjectREFR *)`
- [ ] `DisconnectSpline` — `void (TESObjectREFR &)`

</details>

<details>
<summary><code>RE/S/StartMenuBase.h</code></summary>

## [`RE/S/StartMenuBase.h`](../native/lib/commonlibf4/include/RE/S/StartMenuBase.h)

- [ ] `DoLoadGame` — `virtual void (std::int32_t)`
- [ ] `GetIsMenuReady` — `virtual bool ()`
- [ ] `GetMenuDifficultyLevel` — `DifficultyLevel ()`
- [ ] `InitMainList` — `virtual void ()`
- [ ] `SaveSettings_Derived` — `virtual void ()`
- [ ] `SetMenuColor` — `virtual void ()`

</details>

<details>
<summary><code>RE/S/SubtitleManager.h</code></summary>

## [`RE/S/SubtitleManager.h`](../native/lib/commonlibf4/include/RE/S/SubtitleManager.h)

- [ ] `GetRWLock` — `static BSReadWriteLock &()`
- [ ] `GetSingleton` — `static SubtitleManager *()`

</details>

<details>
<summary><code>RE/T/TBO_InstanceData.h</code></summary>

## [`RE/T/TBO_InstanceData.h`](../native/lib/commonlibf4/include/RE/T/TBO_InstanceData.h)

- [ ] `CreateBlockBashData` — `virtual void ()`
- [ ] `CreateEnchantmentArray` — `virtual void ()`
- [ ] `CreateKeywordData` — `virtual void ()`
- [ ] `CreateMaterialSwapArray` — `virtual void ()`
- [ ] `DeleteBlockBashData` — `virtual void ()`
- [ ] `DeleteEnchantmentArray` — `virtual void ()`
- [ ] `DeleteKeywordData` — `virtual void ()`
- [ ] `DeleteMaterialSwapArray` — `virtual void ()`
- [ ] `GetBlockBashData` — `virtual BGSBlockBashData *() const`
- [ ] `GetColorRemappingIndex` — `virtual float () const`
- [ ] `GetEnchantmentArray` — `virtual BSTArray<EnchantmentItem *> *() const`
- [ ] `GetHealth` — `virtual std::uint32_t () const`
- [ ] `GetKeywordData` — `virtual BGSKeywordForm *() const`
- [ ] `GetMaterialSwapArray` — `virtual BSTArray<BGSMaterialSwap *> *() const`
- [ ] `GetValue` — `virtual std::int32_t () const`
- [ ] `GetWeight` — `virtual float () const`
- [ ] `PostApplyMods` — `virtual void (const TESBoundObject *)`
- [ ] `PostAttach3D` — `virtual void (NiAVObject *, TESObjectREFR *) const`

</details>

<details>
<summary><code>RE/T/TES.h</code></summary>

## [`RE/T/TES.h`](../native/lib/commonlibf4/include/RE/T/TES.h)

- [ ] `ForEachReference` — `void (std::function<BSContainer::ForEachResult (TESObjectREFR *)>)`
- [ ] `ForEachReferenceInRange` — `void (const NiPoint3 &, const float, std::function<BSContainer::ForEachResult (TESObjectREFR *)>)`
- [ ] `ForEachReferenceInRange` — `void (const TESObjectREFR *, const float, std::function<BSContainer::ForEachResult (TESObjectREFR *)>)`
- [ ] `GetSingleton` — `static TES *()`
- [ ] `ProcessEvent` — `virtual BSEventNotifyControl (const BSResource::Archive2::StreamOpenedEvent &, BSTEventSource<BSResource::Archive2::StreamOpenedEvent> *)`
- [ ] `ProcessEvent` — `virtual BSEventNotifyControl (const PositionPlayerEvent &, BSTEventSource<PositionPlayerEvent> *)`
- [ ] `UpdateMultiBoundVisibility` — `void (BSCullingProcess *)`

</details>

<details>
<summary><code>RE/T/TESActivateEvent.h</code></summary>

## [`RE/T/TESActivateEvent.h`](../native/lib/commonlibf4/include/RE/T/TESActivateEvent.h)

- [ ] `GetEventSource` — `static BSTEventSource<TESActivateEvent> *()`

</details>

<details>
<summary><code>RE/T/TESActorBase.h</code></summary>

## [`RE/T/TESActorBase.h`](../native/lib/commonlibf4/include/RE/T/TESActorBase.h)

- [ ] `GetAsForm` — `virtual TESForm *()`
- [ ] `GetCombatStyle` — `virtual TESCombatStyle *()`
- [ ] `GetHasPLSpecTex` — `virtual bool () const`
- [ ] `SetCombatStyle` — `virtual void (TESCombatStyle *)`

</details>

<details>
<summary><code>RE/T/TESActorBaseData.h</code></summary>

## [`RE/T/TESActorBaseData.h`](../native/lib/commonlibf4/include/RE/T/TESActorBaseData.h)

- [ ] `AffectsStealthMeter` — `bool () const noexcept`
- [ ] `Bleeds` — `bool () const noexcept`
- [ ] `CopyFromTemplateForms` — `virtual void (TESActorBase **)`
- [ ] `GetInvulnerable` — `virtual bool () const`
- [ ] `GetIsGhost` — `virtual bool () const`
- [ ] `GetLevel` — `std::uint16_t () const`
- [ ] `HasAutoCalcStats` — `bool () const noexcept`
- [ ] `HasBleedoutOverride` — `bool () const noexcept`
- [ ] `HasPCLevelMult` — `bool () const noexcept`
- [ ] `IsEssential` — `bool () const noexcept`
- [ ] `IsFemale` — `bool () const noexcept`
- [ ] `IsGhost` — `bool () const`
- [ ] `IsInvulnerable` — `bool () const`
- [ ] `IsPreset` — `bool () const noexcept`
- [ ] `IsProtected` — `bool () const noexcept`
- [ ] `IsSimpleActor` — `bool () const noexcept`
- [ ] `IsSummonable` — `bool () const noexcept`
- [ ] `IsUnique` — `bool () const noexcept`
- [ ] `Respawns` — `bool () const noexcept`
- [ ] `UsesOppositeGenderAnims` — `bool () const noexcept`
- [ ] `UsesTemplate` — `bool () const noexcept`

</details>

<details>
<summary><code>RE/T/TESAmmo.h</code></summary>

## [`RE/T/TESAmmo.h`](../native/lib/commonlibf4/include/RE/T/TESAmmo.h)

- [ ] `GetReloadsWithAmmoRef` — `static bool (const TESAmmo *)`

</details>

<details>
<summary><code>RE/T/TESAudio.h</code></summary>

## [`RE/T/TESAudio.h`](../native/lib/commonlibf4/include/RE/T/TESAudio.h)

- [ ] `RE::TESAudio::ScriptedMusicState::GetSingleton` — `static ScriptedMusicState *()`
- [ ] `RE::TESAudio::ScriptedMusicState::Remove` — `void (BGSMusicType *)`

</details>

<details>
<summary><code>RE/T/TESBoundObject.h</code></summary>

## [`RE/T/TESBoundObject.h`](../native/lib/commonlibf4/include/RE/T/TESBoundObject.h)

- [ ] `ApplyMods` — `void (BSTSmartPointer<TBO_InstanceData> &, const BGSObjectInstanceExtra *) const`
- [ ] `CalculateDoFavor` — `virtual COMMAND_REFUSAL_TYPE (Actor *, bool, TESObjectREFR *, float) const`
- [ ] `Clone3D` — `virtual void (TESObjectREFR *, NiPointer<NiAVObject> &)`
- [ ] `CreateInstanceData` — `virtual TBO_InstanceData *(const TBO_InstanceData *) const`
- [ ] `GetActivateText` — `virtual bool (TESObjectREFR *, BSString &)`
- [ ] `GetAttachedMarkersVisible` — `virtual bool (NiAVObject *) const`
- [ ] `GetBaseInstanceData` — `virtual const TBO_InstanceData *() const`
- [ ] `GetObjectVoiceType` — `virtual BGSVoiceType *() const`
- [ ] `GetSoundForTag` — `virtual BGSSoundDescriptorForm *(const BSFixedString &) const`
- [ ] `HandleRemoveItemFromContainer` — `virtual void (TESObjectREFR *)`
- [ ] `OnCheckModels` — `virtual void ()`
- [ ] `OnCopyReference` — `virtual void ()`
- [ ] `OnFinishScale` — `virtual void ()`
- [ ] `OnRemove3D` — `virtual void (NiAVObject *)`
- [ ] `QSupportsCountPerInstance` — `virtual bool () const`
- [ ] `ReplaceModel` — `virtual bool (const char *)`
- [ ] `SetAttachedMarkersVisible` — `virtual void (NiAVObject *, bool) const`
- [ ] `SetObjectVoiceType` — `virtual void (BGSVoiceType *)`

</details>

<details>
<summary><code>RE/T/TESCamera.h</code></summary>

## [`RE/T/TESCamera.h`](../native/lib/commonlibf4/include/RE/T/TESCamera.h)

- [ ] `SetCameraRoot` — `virtual void (NiNode *)`
- [ ] `SetEnabled` — `virtual void (bool)`
- [ ] `Update` — `virtual void ()`

</details>

<details>
<summary><code>RE/T/TESCameraState.h</code></summary>

## [`RE/T/TESCameraState.h`](../native/lib/commonlibf4/include/RE/T/TESCameraState.h)

- [ ] `Begin` — `virtual void ()`
- [ ] `End` — `virtual void ()`
- [ ] `GetRotation` — `virtual void (NiQuaternion &) const`
- [ ] `GetTranslation` — `virtual void (NiPoint3 &) const`
- [ ] `LoadGame` — `virtual void (BGSLoadFormBuffer *)`
- [ ] `Revert` — `virtual void (BGSLoadFormBuffer *)`
- [ ] `SaveGame` — `virtual void (BGSSaveFormBuffer *)`
- [ ] `Update` — `virtual void (BSTSmartPointer<TESCameraState> &)`

</details>

<details>
<summary><code>RE/T/TESCellAttachDetachEvent.h</code></summary>

## [`RE/T/TESCellAttachDetachEvent.h`](../native/lib/commonlibf4/include/RE/T/TESCellAttachDetachEvent.h)

- [ ] `GetEventSource` — `static BSTEventSource<TESCellAttachDetachEvent> *()`

</details>

<details>
<summary><code>RE/T/TESCellFullyLoadedEvent.h</code></summary>

## [`RE/T/TESCellFullyLoadedEvent.h`](../native/lib/commonlibf4/include/RE/T/TESCellFullyLoadedEvent.h)

- [ ] `GetEventSource` — `static BSTEventSource<TESCellFullyLoadedEvent> *()`

</details>

<details>
<summary><code>RE/T/TESChildCell.h</code></summary>

## [`RE/T/TESChildCell.h`](../native/lib/commonlibf4/include/RE/T/TESChildCell.h)

- [ ] `GetSaveParentCell` — `virtual TESObjectCELL *() const`

</details>

<details>
<summary><code>RE/T/TESCondition.h</code></summary>

## [`RE/T/TESCondition.h`](../native/lib/commonlibf4/include/RE/T/TESCondition.h)

- [ ] `ClearAllConditionItems` — `void () const`
- [ ] `IsTrue` — `bool (TESObjectREFR *, TESObjectREFR *) const`
- [ ] `IsTrueForAllButFunction` — `bool (ConditionCheckParams &, SCRIPT_OUTPUT) const`
- [ ] `operator bool` — `bool () const noexcept`
- [ ] `operator()` — `bool (TESObjectREFR *, TESObjectREFR *) const`

</details>

<details>
<summary><code>RE/T/TESConditionItem.h</code></summary>

## [`RE/T/TESConditionItem.h`](../native/lib/commonlibf4/include/RE/T/TESConditionItem.h)

- [ ] `GetComparisonValue` — `float ()`
- [ ] `IsTrue` — `bool (ConditionCheckParams &)`
- [ ] `IsTrue` — `bool (TESObjectREFR *, TESObjectREFR *)`

</details>

<details>
<summary><code>RE/T/TESContainer.h</code></summary>

## [`RE/T/TESContainer.h`](../native/lib/commonlibf4/include/RE/T/TESContainer.h)

- [x] `AddObject` — `bool (TESBoundObject *, std::int32_t, TESForm *)`
- [x] `AddObjectsToContainer` — `bool (std::map<TESBoundObject *, std::int32_t> &, TESForm *)`
- [x] `CopyObjectList` — `void (const std::vector<ContainerObject *> &)`
- [x] `ForEachContainerObject` — `void (std::function<bool (ContainerObject &)>) const`

</details>

<details>
<summary><code>RE/T/TESContainerChangedEvent.h</code></summary>

## [`RE/T/TESContainerChangedEvent.h`](../native/lib/commonlibf4/include/RE/T/TESContainerChangedEvent.h)

- [x] `GetEventSource` — `static BSTEventSource<TESContainerChangedEvent> *()`

</details>

<details>
<summary><code>RE/T/TESDataHandler.h</code></summary>

## [`RE/T/TESDataHandler.h`](../native/lib/commonlibf4/include/RE/T/TESDataHandler.h)

- [ ] `AddFormToDataHandler` — `bool (TESForm *)`
- [ ] `CheckModsLoaded` — `bool (bool)`
- [ ] `CreateReferenceAtLocation` — `ObjectRefHandle (NEW_REFR_DATA &)`
- [ ] `GetFormArray` — `template: BSTArray<T *> &() noexcept`
- [ ] `GetLoadedLightModIndex` — `std::optional<std::uint16_t> (std::string_view)`
- [ ] `GetLoadedModIndex` — `std::optional<std::uint8_t> (std::string_view)`
- [ ] `GetModIndex` — `std::optional<std::uint8_t> (std::string_view)`
- [ ] `GetSingleton` — `static TESDataHandler *()`
- [ ] `IsFormIDInuse` — `bool (TESFormID)`
- [ ] `LookupForm` — `TESForm *(TESFormID, std::string_view)`
- [ ] `LookupForm` — `template: T *(TESFormID, std::string_view)`
- [ ] `LookupFormID` — `TESFormID (TESFormID, std::string_view)`
- [ ] `LookupLoadedLightModByIndex` — `const TESFile *(std::uint16_t)`
- [ ] `LookupLoadedLightModByName` — `const TESFile *(std::string_view)`
- [ ] `LookupLoadedModByIndex` — `const TESFile *(std::uint8_t)`
- [ ] `LookupLoadedModByName` — `const TESFile *(std::string_view)`
- [ ] `LookupModByName` — `const TESFile *(std::string_view)`

</details>

<details>
<summary><code>RE/T/TESDeathEvent.h</code></summary>

## [`RE/T/TESDeathEvent.h`](../native/lib/commonlibf4/include/RE/T/TESDeathEvent.h)

- [ ] `GetEventSource` — `static BSTEventSource<TESDeathEvent> *()`

</details>

<details>
<summary><code>RE/T/TESDescription.h</code></summary>

## [`RE/T/TESDescription.h`](../native/lib/commonlibf4/include/RE/T/TESDescription.h)

- [ ] `ClearDataComponent` — `virtual void ()`
- [ ] `CopyComponent` — `virtual void (BaseFormComponent *)`
- [ ] `GetDescription` — `void (BSString &, const TESForm *)`
- [ ] `InitializeDataComponent` — `virtual void ()`

</details>

<details>
<summary><code>RE/T/TESEnchantableForm.h</code></summary>

## [`RE/T/TESEnchantableForm.h`](../native/lib/commonlibf4/include/RE/T/TESEnchantableForm.h)

- [ ] `GetBaseCharge` — `std::uint16_t () const noexcept`
- [ ] `GetBaseEnchanting` — `EnchantmentItem *() const noexcept`
- [ ] `GetCastingType` — `virtual MagicSystem::CastingType () const`
- [ ] `SetBaseCharge` — `void (std::uint16_t) noexcept`
- [ ] `SetBaseEnchanting` — `void (EnchantmentItem *) noexcept`

</details>

<details>
<summary><code>RE/T/TESEnterSneakingEvent.h</code></summary>

## [`RE/T/TESEnterSneakingEvent.h`](../native/lib/commonlibf4/include/RE/T/TESEnterSneakingEvent.h)

- [ ] `GetEventSource` — `static BSTEventSource<TESEnterSneakingEvent> *()`

</details>

<details>
<summary><code>RE/T/TESFile.h</code></summary>

## [`RE/T/TESFile.h`](../native/lib/commonlibf4/include/RE/T/TESFile.h)

- [ ] `CloseTES` — `bool (bool)`
- [ ] `GetChunkData` — `bool (char *)`
- [ ] `GetChunkData` — `bool (void *, std::uint32_t)`
- [ ] `GetCompileIndex` — `std::uint8_t () const noexcept`
- [ ] `GetFilename` — `std::string_view () const noexcept`
- [ ] `GetSmallFileCompileIndex` — `std::uint16_t () const noexcept`
- [ ] `GetTESChunk` — `std::uint32_t ()`
- [ ] `IsActive` — `bool () const noexcept`
- [ ] `IsFormInMod` — `bool (TESFormID) const`
- [ ] `IsLight` — `bool () const noexcept`
- [ ] `NextChunk` — `bool ()`
- [ ] `NextForm` — `bool (bool)`
- [ ] `NextGroup` — `bool ()`
- [ ] `OpenTES` — `bool (NiFile::OpenMode, bool)`
- [ ] `OpenTES` — `bool (char *, const char *, NiFile::OpenMode, bool)`

</details>

<details>
<summary><code>RE/T/TESForm.h</code></summary>

## [`RE/T/TESForm.h`](../native/lib/commonlibf4/include/RE/T/TESForm.h)

- [ ] `Activate` — `virtual bool (TESObjectREFR *, TESObjectREFR *, TESBoundObject *, std::int32_t)`
- [ ] `AddChange` — `virtual bool (std::uint32_t)`
- [ ] `AddCompileIndex` — `static void (std::uint32_t &, TESFile *)`
- [ ] `As` — `template: T *() noexcept`
- [ ] `As` — `template: const T *() const noexcept`
- [ ] `BelongsInGroup` — `virtual bool (FORM *, bool, bool)`
- [ ] `CheckSaveGame` — `virtual bool (BGSSaveFormBuffer *) const`
- [ ] `ClearData` — `virtual void ()`
- [ ] `ClearDataComponent` — `virtual void ()`
- [ ] `Copy` — `virtual void (TESForm *)`
- [ ] `CopyComponent` — `virtual void (BaseFormComponent *)`
- [ ] `CreateDuplicateForm` — `virtual TESForm *(bool, BSTHashMap<TESForm *, TESForm *> *)`
- [ ] `CreateGroupData` — `virtual void (FORM *, FORM_GROUP *)`
- [ ] `FindInFileFast` — `virtual bool (TESFile *)`
- [ ] `FinishLoadGame` — `virtual void (BGSLoadFormBuffer *)`
- [ ] `GetAllForms` — `static auto () -> std::pair<BSTHashMap<std::uint32_t, TESForm *> *, std::reference_wrapper<BSReadWriteLock>>`
- [ ] `GetAllFormsByEditorID` — `static auto () -> std::pair<BSTHashMap<BSFixedString, TESForm *> *, std::reference_wrapper<BSReadWriteLock>>`
- [ ] `GetDangerous` — `virtual bool () const`
- [ ] `GetDelete` — `bool ()`
- [ ] `GetDescriptionOwnerFile` — `virtual TESFile *() const`
- [ ] `GetDesirability` — `virtual float (TBO_InstanceData *, const TESForm *) const`
- [ ] `GetFile` — `TESFile *(std::int32_t) const`
- [ ] `GetFilledSlots` — `virtual std::uint32_t () const`
- [ ] `GetFilledSlotsImpl` — `virtual std::uint32_t () const`
- [ ] `GetFormByEditorID` — `static TESForm *(const BSFixedString &)`
- [ ] `GetFormByEditorID` — `template: T *(const BSFixedString &)`
- [ ] `GetFormByID` — `static TESForm *(TESFormID)`
- [ ] `GetFormByID` — `template: T *(TESFormID)`
- [ ] `GetFormByNumericID` — `static TESForm *(std::uint32_t)`
- [ ] `GetFormCode` — `static std::uint32_t (ENUM_FORM_ID)`
- [ ] `GetFormCode` — `std::uint32_t () const`
- [ ] `GetFormDetailedString` — `virtual void (char *, std::uint32_t) const`
- [ ] `GetFormEditorID` — `virtual const char *() const`
- [ ] `GetFormEditorIDLength` — `virtual std::uint32_t () const`
- [ ] `GetFormEnumString` — `static std::span<FORM_ENUM_STRING, 159> ()`
- [ ] `GetFormFlags` — `std::uint32_t () const noexcept`
- [ ] `GetFormID` — `TESFormID () const noexcept`
- [ ] `GetFormType` — `ENUM_FORM_ID () const noexcept`
- [x] `GetFormTypeFromString` — `static ENUM_FORM_ID (const char *)`
- [ ] `GetFormTypeString` — `const char *() const`
- [ ] `GetFormTypeString` — `static const char *(ENUM_FORM_ID)`
- [ ] `GetIgnoredBySandbox` — `virtual bool () const`
- [ ] `GetKnown` — `virtual bool () const`
- [ ] `GetLocalFormID` — `TESFormID ()`
- [ ] `GetMustUpdate` — `virtual bool () const`
- [ ] `GetObjectTemplate` — `virtual BGSMod::Template::Items *()`
- [ ] `GetObjectTypeName` — `virtual const char *() const`
- [ ] `GetObstacle` — `virtual bool () const`
- [ ] `GetOnLocalMap` — `virtual bool () const`
- [ ] `GetPlayable` — `virtual bool (const TBO_InstanceData *) const`
- [ ] `GetPreviewTransform` — `virtual BGSPreviewTransform *()`
- [ ] `GetRandomAnim` — `virtual bool () const`
- [ ] `GetRefCount` — `virtual std::uint32_t () const`
- [ ] `GetRevertFile` — `virtual TESFile *() const`
- [ ] `GetSavedFormType` — `virtual ENUM_FORM_ID () const`
- [ ] `GetSoundTagComponent` — `virtual BGSSoundTagComponent *()`
- [ ] `GetTextForParsedSubTag` — `virtual const char *(const BSFixedString &) const`
- [ ] `InitItemImpl` — `virtual void ()`
- [ ] `InitLoadGame` — `virtual void (BGSLoadFormBuffer *)`
- [ ] `InitializeData` — `virtual void ()`
- [ ] `InitializeDataComponent` — `virtual void ()`
- [ ] `Is` — `bool (ENUM_FORM_ID) const noexcept`
- [ ] `Is` — `template: bool () const noexcept`
- [ ] `Is` — `template: bool (Args...) const noexcept`
- [ ] `IsActor` — `bool () const noexcept`
- [ ] `IsAlchemyItem` — `bool () const noexcept`
- [ ] `IsBoundObject` — `virtual bool () const`
- [ ] `IsCreated` — `bool () const noexcept`
- [ ] `IsDeleted` — `bool () noexcept`
- [ ] `IsDisabled` — `bool () noexcept`
- [ ] `IsFormTypeChild` — `virtual bool (std::uint8_t)`
- [ ] `IsHeadingMarker` — `virtual bool () const`
- [ ] `IsHeadtrackMarker` — `virtual bool () const`
- [ ] `IsInitialized` — `bool () const noexcept`
- [ ] `IsMagicItem` — `virtual bool () const`
- [ ] `IsNot` — `bool (ENUM_FORM_ID) const noexcept`
- [ ] `IsNot` — `template: bool (Args...) const noexcept`
- [ ] `IsObject` — `virtual bool () const`
- [ ] `IsParentForm` — `virtual bool ()`
- [ ] `IsParentFormTree` — `virtual bool ()`
- [ ] `IsPlayer` — `bool () const noexcept`
- [ ] `IsPlayerRef` — `bool () const noexcept`
- [ ] `IsReference` — `virtual TESObjectREFR *()`
- [ ] `IsReference` — `virtual const TESObjectREFR *() const`
- [ ] `IsWater` — `virtual bool () const`
- [ ] `IsWeapon` — `bool () const noexcept`
- [ ] `Load` — `virtual bool (TESFile *)`
- [ ] `LoadEdit` — `virtual bool (TESFile *)`
- [ ] `LoadGame` — `virtual void (BGSLoadFormBuffer *)`
- [ ] `LoadObjectBound` — `virtual void (TESFile *)`
- [ ] `LoadPartial` — `virtual bool (TESFile *)`
- [ ] `LoadPreviewTransform` — `virtual void (TESFile *)`
- [ ] `LoopingActivate` — `virtual bool (TESObjectREFR *, TESObjectREFR *)`
- [ ] `QAvailableInGame` — `virtual bool () const`
- [ ] `QHasCurrents` — `virtual bool () const`
- [ ] `QIsLODLandObject` — `virtual bool () const`
- [ ] `RemoveChange` — `virtual void (std::uint32_t)`
- [ ] `Revert` — `virtual void (BGSLoadFormBuffer *)`
- [ ] `SaveGame` — `virtual void (BGSSaveFormBuffer *)`
- [ ] `SaveObjectBound` — `virtual void ()`
- [ ] `SavePreviewTransform` — `virtual void (CHUNK_ID)`
- [ ] `SetAltered` — `virtual void (bool)`
- [ ] `SetDelete` — `virtual void (bool)`
- [ ] `SetFormEditorID` — `virtual bool (const char *)`
- [ ] `SetFormID` — `virtual void (TESFormID, bool)`
- [ ] `SetInGameFormFlags` — `void (std::uint16_t, bool)`
- [ ] `SetOnLocalMap` — `virtual void (bool)`
- [ ] `SetTemporary` — `void ()`
- [ ] `RE::TESForm::FormSortFunc::operator()` — `std::int32_t (const TESForm *, const TESForm *)`
- [ ] `std::to_string` — `std::string (RE::ENUM_FORM_ID)`
- [ ] `std::formatter<RE::ENUM_FORM_ID, CharT>::format` — `template: auto (RE::ENUM_FORM_ID, FormatContext &)`

</details>

<details>
<summary><code>RE/T/TESFormDeleteEvent.h</code></summary>

## [`RE/T/TESFormDeleteEvent.h`](../native/lib/commonlibf4/include/RE/T/TESFormDeleteEvent.h)

- [ ] `GetEventSource` — `static BSTEventSource<TESFormDeleteEvent> *()`

</details>

<details>
<summary><code>RE/T/TESFullName.h</code></summary>

## [`RE/T/TESFullName.h`](../native/lib/commonlibf4/include/RE/T/TESFullName.h)

- [ ] `GetFullName` — `static std::string_view (const TESForm &, bool)`
- [ ] `GetFullName` — `virtual const char *() const`
- [ ] `GetFullNameLength` — `virtual std::uint32_t () const`
- [ ] `GetSparseFullNameMap` — `static auto () -> BSTHashMap<const TESForm *, BGSLocalizedString> &`
- [ ] `SetFullName` — `static void (TESForm &, std::string_view)`

</details>

<details>
<summary><code>RE/T/TESFurniture.h</code></summary>

## [`RE/T/TESFurniture.h`](../native/lib/commonlibf4/include/RE/T/TESFurniture.h)

- [ ] `GetContainer` — `TESContainer *()`

</details>

<details>
<summary><code>RE/T/TESFurnitureEvent.h</code></summary>

## [`RE/T/TESFurnitureEvent.h`](../native/lib/commonlibf4/include/RE/T/TESFurnitureEvent.h)

- [ ] `GetEventSource` — `static BSTEventSource<TESFurnitureEvent> *()`
- [ ] `IsEnter` — `bool () const noexcept`
- [ ] `IsExit` — `bool () const noexcept`

</details>

<details>
<summary><code>RE/T/TESGlobal.h</code></summary>

## [`RE/T/TESGlobal.h`](../native/lib/commonlibf4/include/RE/T/TESGlobal.h)

- [ ] `GetValue` — `float () const noexcept`

</details>

<details>
<summary><code>RE/T/TESGrass.h</code></summary>

## [`RE/T/TESGrass.h`](../native/lib/commonlibf4/include/RE/T/TESGrass.h)

- [ ] `GetColorRange` — `virtual float () const`
- [ ] `GetDensity` — `virtual std::int8_t () const`
- [ ] `GetDistanceFromWaterLevel` — `virtual std::uint16_t () const`
- [ ] `GetFitToSlope` — `virtual bool () const`
- [ ] `GetHeightRange` — `virtual float () const`
- [ ] `GetMaxSlope` — `virtual float () const`
- [ ] `GetMaxSlopeDegrees` — `virtual std::int8_t () const`
- [ ] `GetMinSlope` — `virtual float () const`
- [ ] `GetMinSlopeDegrees` — `virtual std::int8_t () const`
- [ ] `GetPositionRange` — `virtual float () const`
- [ ] `GetUnderwaterState` — `virtual GRASS_WATER_STATE () const`
- [ ] `GetUniformScaling` — `virtual bool () const`
- [ ] `GetVertexLighting` — `virtual bool () const`
- [ ] `GetWavePeriod` — `virtual float () const`
- [ ] `SetColorRange` — `virtual bool (float)`
- [ ] `SetDensity` — `virtual bool (std::int8_t)`
- [ ] `SetDistanceFromWaterLevel` — `virtual void (const std::uint16_t)`
- [ ] `SetFitToSlope` — `virtual void (bool) const`
- [ ] `SetHeightRange` — `virtual bool (float)`
- [ ] `SetMaxSlopeDegrees` — `virtual bool (std::int8_t)`
- [ ] `SetMinSlopeDegrees` — `virtual bool (std::int8_t)`
- [ ] `SetPositionRange` — `virtual bool (float)`
- [ ] `SetUnderwaterState` — `virtual void (const GRASS_WATER_STATE)`
- [ ] `SetUniformScaling` — `virtual void (bool)`
- [ ] `SetVertexLighting` — `virtual void (bool)`
- [ ] `SetWavePeriod` — `virtual bool (float)`

</details>

<details>
<summary><code>RE/T/TESHarvestEvent.h</code></summary>

## [`RE/T/TESHarvestEvent.h`](../native/lib/commonlibf4/include/RE/T/TESHarvestEvent.h)

- [ ] `RE::TESHarvestEvent::ItemHarvested::GetEventSource` — `static BSTEventSource<ItemHarvested> *()`

</details>

<details>
<summary><code>RE/T/TESHealthForm.h</code></summary>

## [`RE/T/TESHealthForm.h`](../native/lib/commonlibf4/include/RE/T/TESHealthForm.h)

- [ ] `ClearDataComponent` — `virtual void ()`
- [ ] `CopyComponent` — `virtual void (BaseFormComponent *)`
- [ ] `GetFormHealth` — `static std::uint32_t (const TESForm *, const TBO_InstanceData *)`
- [ ] `InitializeDataComponent` — `virtual void ()`

</details>

<details>
<summary><code>RE/T/TESHitEvent.h</code></summary>

## [`RE/T/TESHitEvent.h`](../native/lib/commonlibf4/include/RE/T/TESHitEvent.h)

- [ ] `GetEventSource` — `static BSTEventSource<TESHitEvent> *()`

</details>

<details>
<summary><code>RE/T/TESIdleForm.h</code></summary>

## [`RE/T/TESIdleForm.h`](../native/lib/commonlibf4/include/RE/T/TESIdleForm.h)

- [ ] `CheckConditions` — `bool (TESObjectREFR *, TESObjectREFR *, bool)`

</details>

<details>
<summary><code>RE/T/TESInitScriptEvent.h</code></summary>

## [`RE/T/TESInitScriptEvent.h`](../native/lib/commonlibf4/include/RE/T/TESInitScriptEvent.h)

- [ ] `GetEventSource` — `static BSTEventSource<TESInitScriptEvent> *()`

</details>

<details>
<summary><code>RE/T/TESLeveledList.h</code></summary>

## [`RE/T/TESLeveledList.h`](../native/lib/commonlibf4/include/RE/T/TESLeveledList.h)

- [ ] `AddLeveledObject` — `LEVELED_OBJECT *(std::uint16_t, std::uint16_t, std::int8_t, TESForm *, ContainerItemExtra *)`
- [ ] `CalculateCurrentFormList` — `void (std::uint16_t, std::uint16_t, BSScrapArray<CALCED_OBJECT> &, LeveledListAllBelowForce, bool, INSTANCE_FILTER *, const char *)`
- [ ] `CalculateCurrentFormListForRef` — `void (TESObjectREFR *, BSScrapArray<CALCED_OBJECT> &, bool)`
- [ ] `GetCanContainFormsOfType` — `virtual bool (ENUM_FORM_ID) const`
- [ ] `GetChanceNone` — `virtual std::int8_t ()`
- [ ] `GetMaxLevelDifference` — `virtual std::int32_t ()`
- [ ] `GetMultCalc` — `virtual bool ()`
- [ ] `GetOverrideName` — `virtual const char *()`
- [ ] `GetUseAll` — `bool ()`

</details>

<details>
<summary><code>RE/T/TESLoadGameEvent.h</code></summary>

## [`RE/T/TESLoadGameEvent.h`](../native/lib/commonlibf4/include/RE/T/TESLoadGameEvent.h)

- [ ] `GetEventSource` — `static BSTEventSource<TESLoadGameEvent> *()`

</details>

<details>
<summary><code>RE/T/TESLocationClearedEvent.h</code></summary>

## [`RE/T/TESLocationClearedEvent.h`](../native/lib/commonlibf4/include/RE/T/TESLocationClearedEvent.h)

- [ ] `GetEventSource` — `static BSTEventSource<TESLocationClearedEvent> *()`

</details>

<details>
<summary><code>RE/T/TESMagicEffectApplyEvent.h</code></summary>

## [`RE/T/TESMagicEffectApplyEvent.h`](../native/lib/commonlibf4/include/RE/T/TESMagicEffectApplyEvent.h)

- [ ] `GetEventSource` — `static BSTEventSource<TESMagicEffectApplyEvent> *()`

</details>

<details>
<summary><code>RE/T/TESModel.h</code></summary>

## [`RE/T/TESModel.h`](../native/lib/commonlibf4/include/RE/T/TESModel.h)

- [ ] `ClearDataComponent` — `virtual void ()`
- [ ] `CopyComponent` — `virtual void (BaseFormComponent *)`
- [ ] `GetAsModelMaterialSwap` — `virtual BGSModelMaterialSwap *()`
- [ ] `GetModel` — `virtual const char *() const`
- [ ] `InitializeDataComponent` — `virtual void ()`
- [ ] `SetModel` — `virtual void (const char *)`

</details>

<details>
<summary><code>RE/T/TESNPC.h</code></summary>

## [`RE/T/TESNPC.h`](../native/lib/commonlibf4/include/RE/T/TESNPC.h)

- [ ] `AddPerk` — `bool (BGSPerk *, std::int8_t)`
- [ ] `AddPerks` — `bool (const std::vector<BGSPerk *> &, std::int8_t)`
- [ ] `ContainsKeyword` — `bool (std::string_view) const`
- [ ] `CopyPerkRankArray` — `void (const std::vector<PerkRankData> &)`
- [ ] `GetAlternateHeadPartListMap` — `static BSTHashMap<const TESNPC *, BSTArray<BGSHeadPart *>> &()`
- [ ] `GetFacialBoneMorphIntensity` — `float ()`
- [ ] `GetHeadParts` — `std::span<BGSHeadPart *> (bool) const`
- [ ] `GetPerkIndex` — `std::optional<std::uint32_t> (BGSPerk *) const`
- [ ] `GetRootFaceNPC` — `TESNPC *() noexcept`
- [ ] `GetRootFaceNPC` — `const TESNPC *() const noexcept`
- [ ] `GetSex` — `SEX () noexcept`
- [ ] `GetShortName` — `const char *() noexcept`
- [ ] `GetSpellList` — `TESSpellList::SpellData *()`
- [ ] `HasApplicableKeywordString` — `bool (std::string_view) const`
- [ ] `IsInFaction` — `bool (const TESFaction *)`
- [ ] `RemovePerks` — `bool (const std::vector<BGSPerk *> &)`
- [ ] `SetHairColor` — `void (BGSColorForm *)`
- [ ] `UsingAlternateHeadPartList` — `bool () const`

</details>

<details>
<summary><code>RE/T/TESObject.h</code></summary>

## [`RE/T/TESObject.h`](../native/lib/commonlibf4/include/RE/T/TESObject.h)

- [ ] `Clone3D` — `virtual void (TESObjectREFR *, NiPointer<NiAVObject> &, bool)`
- [ ] `DecRef` — `virtual std::uint32_t ()`
- [ ] `GetWaterType` — `virtual TESWaterForm *() const`
- [ ] `IncRef` — `virtual std::uint32_t ()`
- [ ] `IsAutoCalc` — `virtual bool () const`
- [ ] `IsBoundAnimObject` — `virtual bool ()`
- [ ] `IsMarker` — `virtual bool ()`
- [ ] `IsOcclusionMarker` — `virtual bool ()`
- [ ] `LoadGraphics` — `virtual NiAVObject *(TESObjectREFR *)`
- [ ] `ReplaceModel` — `virtual bool ()`
- [ ] `SetAutoCalc` — `virtual void (bool)`
- [ ] `UnClone3D` — `virtual void (TESObjectREFR *)`

</details>

<details>
<summary><code>RE/T/TESObjectARMO.h</code></summary>

## [`RE/T/TESObjectARMO.h`](../native/lib/commonlibf4/include/RE/T/TESObjectARMO.h)

- [ ] `Protects` — `bool (const ActorValueInfo *, bool)`

</details>

<details>
<summary><code>RE/T/TESObjectCELL.h</code></summary>

## [`RE/T/TESObjectCELL.h`](../native/lib/commonlibf4/include/RE/T/TESObjectCELL.h)

- [ ] `AttatchReference3D` — `void (TESObjectREFR *, bool, bool)`
- [ ] `ForEachReference` — `void (std::function<BSContainer::ForEachResult (TESObjectREFR *)>)`
- [ ] `ForEachReferenceInRange` — `void (const NiPoint3 &, float, std::function<BSContainer::ForEachResult (TESObjectREFR *)>)`
- [ ] `GetCantWaitHere` — `bool ()`
- [ ] `GetCoordinates` — `EXTERIOR_DATA *() const`
- [ ] `GetDataX` — `std::int32_t ()`
- [ ] `GetDataY` — `std::int32_t ()`
- [ ] `GetEncounterZone` — `BGSEncounterZone *() const`
- [ ] `GetLocation` — `BGSLocation *() const`
- [ ] `GetOwner` — `TESForm *()`
- [ ] `GetRegionList` — `TESRegionList *(bool)`
- [ ] `GetWaterType` — `TESWaterForm *() const noexcept`
- [ ] `GetbhkWorld` — `bhkWorldM *() const`
- [ ] `HasWater` — `bool () const noexcept`
- [ ] `IsAttached` — `bool () const noexcept`
- [ ] `IsExterior` — `bool () const noexcept`
- [ ] `IsInterior` — `bool () const noexcept`
- [ ] `Pick` — `NiAVObject *(bhkPickData &)`
- [ ] `RemoveReference` — `void (TESObjectREFR *)`
- [ ] `SetCullCellMarkers` — `void (bool)`
- [ ] `UpdateAllDecals` — `void ()`
- [ ] `UpdateAllRefsLoaded` — `void ()`

</details>

<details>
<summary><code>RE/T/TESObjectLoadedEvent.h</code></summary>

## [`RE/T/TESObjectLoadedEvent.h`](../native/lib/commonlibf4/include/RE/T/TESObjectLoadedEvent.h)

- [x] `GetEventSource` — `static BSTEventSource<TESObjectLoadedEvent> *()`

</details>

<details>
<summary><code>RE/T/TESObjectMISC.h</code></summary>

## [`RE/T/TESObjectMISC.h`](../native/lib/commonlibf4/include/RE/T/TESObjectMISC.h)

- [ ] `IsLooseMod` — `bool () const noexcept`
- [ ] `LoadImpl` — `virtual void (TESFile *, CHUNK_ID)`
- [ ] `SaveImpl` — `virtual void ()`

</details>

<details>
<summary><code>RE/T/TESObjectREFR.h</code></summary>

## [`RE/T/TESObjectREFR.h`](../native/lib/commonlibf4/include/RE/T/TESObjectREFR.h)

- [ ] `ActivateRef` — `bool (TESObjectREFR *, TESBoundObject *, std::int32_t, bool, bool, bool)`
- [ ] `AddDynamicIdleCRC` — `virtual void (std::uint32_t)`
- [x] `AddInventoryItem` — `void (TESBoundObject *, BSTSmartPointer<ExtraDataList>, std::uint32_t, TESObjectREFR *, const INSTANCE_FILTER *, TESObjectREFR *)`
- [ ] `AddKeyword` — `void (BGSKeyword *)`
- [ ] `AddLockChange` — `void ()`
- [x] `AddObjectToContainer` — `virtual void (TESBoundObject *, BSTSmartPointer<ExtraDataList>, std::int32_t, TESObjectREFR *, ITEM_REMOVE_REASON)`
- [x] `AddWornItem` — `virtual bool (TESBoundObject *, BSTSmartPointer<ExtraDataList>, std::int32_t, bool, BGSEquipIndex)`
- [ ] `AddWornOutfitImpl` — `virtual void (BGSOutfit *, bool)`
- [x] `AdjustItemWeight` — `virtual float (TESBoundObject &, const BGSInventoryItem::Stack &, float, bool *)`
- [ ] `ApplyArtObject` — `ModelReferenceEffect *(BGSArtObject *, float, TESObjectREFR *, bool, bool, NiAVObject *, bool)`
- [ ] `ApplyCurrent` — `virtual bool (float, const hkVector4f &, const hkVector4f &)`
- [ ] `ApplyEffectShader` — `ShaderReferenceEffect *(TESEffectShader *, float, TESObjectREFR *, bool, bool, NiAVObject *, bool)`
- [ ] `ApplyMovementDelta` — `virtual void (float, const NiPoint3A &, const NiPoint3 &)`
- [ ] `AttachWeapon` — `virtual void (const BGSObjectInstanceT<TESObjectWEAP> &, BGSEquipIndex)`
- [ ] `CanBeMoved` — `bool ()`
- [ ] `CheckAndFixSkinAndBoneOrder` — `virtual bool (NiNode &)`
- [ ] `CheckForCurrentAliasPackage` — `virtual TESPackage *()`
- [ ] `ClampToGround` — `virtual bool ()`
- [ ] `ClearAll3DUpdateFlags` — `virtual void ()`
- [ ] `CollectPickNodes` — `virtual void ()`
- [x] `CreateInventoryList` — `virtual void (const TESContainer *)`
- [x] `DestroyInventoryList` — `virtual void ()`
- [ ] `DetachHavok` — `virtual bool (NiAVObject *)`
- [ ] `Disable` — `virtual void ()`
- [ ] `DoMoveToHigh` — `virtual void ()`
- [ ] `DoTrap` — `virtual void (TrapData &)`
- [ ] `DoTrap` — `virtual void (TrapEntry *, TargetEntry *)`
- [ ] `DoesFloat` — `virtual bool () const`
- [ ] `Enable` — `void (bool)`
- [ ] `FadeCurrentDialogue` — `virtual void ()`
- [x] `FindAndWriteStackDataForInventoryItem` — `void (TESBoundObject *, BGSInventoryItem::StackDataCompareFunctor &, BGSInventoryItem::StackDataWriteFunctor &, bool (*)(TESBoundObject *, TESBoundObject *), bool)`
- [ ] `FindReferenceFor3D` — `static TESObjectREFR *(const NiAVObject *)`
- [ ] `ForceEditorLocation` — `virtual void (BGSLocation *)`
- [ ] `Get3D` — `virtual NiAVObject *() const`
- [ ] `Get3D` — `virtual NiAVObject *(bool) const`
- [ ] `GetActorCause` — `virtual ActorCause *() const`
- [ ] `GetActorHeightOrRefBound` — `virtual float () const`
- [ ] `GetActorWidthOrRefDiameter` — `virtual float () const`
- [ ] `GetAllowPromoteToPersistent` — `virtual bool () const`
- [ ] `GetBehaviorRootData` — `virtual bool (bool, BSScrapArray<BGSBehaviorRootData> &) const`
- [ ] `GetBehaviorRootNameOverrides` — `virtual bool (BSScrapArray<BSFixedString> &) const`
- [ ] `GetBehaviorRootNameReplacement` — `virtual bool (BSFixedString &) const`
- [ ] `GetBiped` — `virtual const BSTSmartPointer<BipedAnim> &() const`
- [ ] `GetBiped` — `virtual const BSTSmartPointer<BipedAnim> &(bool) const`
- [ ] `GetBoundMax` — `virtual NiPoint3 () const`
- [ ] `GetBoundMin` — `virtual NiPoint3 () const`
- [ ] `GetCurrent3D` — `virtual NiAVObject *() const`
- [ ] `GetCurrentBiped` — `virtual const BSTSmartPointer<BipedAnim> &() const`
- [ ] `GetCurrentLocation` — `BGSLocation *() const`
- [ ] `GetCurrentScene` — `virtual BGSScene *() const`
- [ ] `GetDecalGroup` — `virtual BGSDecalGroup *() const`
- [ ] `GetDisplayFullName` — `const char *()`
- [ ] `GetDistanceFromPoint` — `float (const NiPoint3 &) const`
- [ ] `GetDistanceFromReference` — `float (const TESObjectREFR *, bool, bool) const`
- [ ] `GetDistanceSqFromPoint` — `float (const NiPoint3 &) const`
- [ ] `GetDistanceSqFromReference` — `float (const TESObjectREFR *, bool, bool, bool) const`
- [ ] `GetEditorDead` — `bool () const`
- [ ] `GetEditorLocation` — `virtual BGSLocation *() const`
- [ ] `GetEditorLocation` — `virtual bool (NiPoint3 &, NiPoint3 &, TESForm *&, TESForm *)`
- [ ] `GetExclusiveBranch` — `virtual BGSDialogueBranch *() const`
- [ ] `GetFaceNode` — `virtual BSFaceGenNiNode *()`
- [ ] `GetFaceNodeSkinned` — `virtual BSFaceGenNiNode *()`
- [ ] `GetFullLODRef` — `virtual bool () const`
- [ ] `GetFullyLoaded3D` — `virtual NiAVObject *() const`
- [x] `GetGoldAmount` — `std::int64_t ()`
- [ ] `GetHandle` — `ObjectRefHandle ()`
- [ ] `GetHasOwner` — `bool ()`
- [x] `GetInventoryObjectCount` — `std::uint32_t (const TESBoundObject *)`
- [x] `GetItemCount` — `bool (uint32_t &, TESForm *, bool)`
- [ ] `GetLinearVelocity` — `virtual void (NiPoint3 &) const`
- [ ] `GetLinkedRef` — `TESObjectREFR *(BGSKeyword *)`
- [ ] `GetLock` — `REFR_LOCK *()`
- [ ] `GetLookingAtLocation` — `virtual NiPoint3 () const`
- [ ] `GetMagicCaster` — `virtual MagicCaster *(MagicSystem::CastingSource)`
- [ ] `GetMagicTarget` — `virtual MagicTarget *()`
- [ ] `GetMapMarkerData` — `MapMarkerData *()`
- [ ] `GetObjectCenter` — `void (NiPoint3 &)`
- [ ] `GetObjectReference` — `TESBoundObject *() const noexcept`
- [ ] `GetOwner` — `TESForm *()`
- [ ] `GetParentCell` — `TESObjectCELL *() const noexcept`
- [ ] `GetPhysicsTransform` — `virtual void (NiTransform &) const`
- [ ] `GetPosition` — `NiPoint3 () const noexcept`
- [ ] `GetPositionX` — `float () const noexcept`
- [ ] `GetPositionY` — `float () const noexcept`
- [ ] `GetPositionZ` — `float () const noexcept`
- [ ] `GetPreviousDynamicIdleCRCS` — `virtual void (std::uint32_t *, std::uint32_t) const`
- [ ] `GetRelevantWaterHeight` — `float ()`
- [ ] `GetSaveParentCell` — `virtual TESObjectCELL *() const`
- [ ] `GetSequencer` — `virtual BGSAnimationSequencer *() const`
- [ ] `GetStartingAngle` — `virtual NiPoint3 ()`
- [ ] `GetStartingLocation` — `virtual NiPoint3 ()`
- [ ] `GetTESModel` — `virtual TESModel *() const`
- [ ] `GetTemplateActorBase` — `virtual TESActorBase *()`
- [ ] `GetVisualsRace` — `virtual TESRace *() const`
- [x] `GetWeightInContainer` — `float ()`
- [x] `HasContainer` — `BaseFormComponent *()`
- [x] `HasKeywordHelper` — `virtual bool (const BGSKeyword *, const TBO_InstanceData *) const`
- [ ] `InitDefaultWornImpl` — `virtual void (bool, bool)`
- [ ] `InitHavok` — `virtual void ()`
- [ ] `InitNonNPCAnimation` — `virtual bool (NiNode &)`
- [ ] `Is3rdPersonVisible` — `virtual bool () const`
- [ ] `IsAnOwner` — `bool (Actor *, bool, bool)`
- [ ] `IsChild` — `virtual bool () const`
- [ ] `IsCrimeToActivate` — `bool ()`
- [ ] `IsDead` — `virtual bool (bool) const`
- [ ] `IsDecalRef` — `bool ()`
- [ ] `IsExplosion` — `virtual Explosion *()`
- [ ] `IsExplosion` — `virtual const Explosion *() const`
- [ ] `IsInWater` — `bool ()`
- [ ] `IsLeveledCreature` — `bool ()`
- [ ] `IsMarker` — `bool ()`
- [ ] `IsProjectile` — `virtual Projectile *()`
- [ ] `IsProjectile` — `virtual const Projectile *() const`
- [ ] `IsReadyForAttach` — `virtual bool (const IO_TASK_PRIORITY &) const`
- [ ] `IsTalking` — `virtual bool () const`
- [ ] `Load3D` — `virtual NiAVObject *(bool)`
- [ ] `MarkAsDeleted` — `void ()`
- [ ] `ModifyAnimationUpdateData` — `virtual void (BSAnimationUpdateData &)`
- [ ] `MoveHavok` — `virtual void (bool)`
- [ ] `MoveRefToNewSpace` — `void (TESObjectCELL *, TESWorldSpace *)`
- [ ] `OnAddCellPerformQueueReference` — `virtual bool (TESObjectCELL &) const`
- [ ] `OnHeadInitialized` — `virtual void ()`
- [ ] `PauseCurrentDialogue` — `virtual void ()`
- [ ] `PopulateGraphProjectsToLoad` — `virtual bool (const NiAVObject *, BSScrapArray<BSStaticStringT<260>> &) const`
- [ ] `PostRemoveWornObject` — `virtual void (const BGSObjectInstance &, const BGSEquipSlot *)`
- [ ] `PreModelLoaderQueueing` — `virtual void ()`
- [ ] `Predestroy` — `virtual void ()`
- [ ] `ProcessInWater` — `virtual bool (hknpBodyId, float, float)`
- [ ] `QCanUpdateSync` — `virtual bool () const`
- [ ] `RebuildBendableSpline` — `void (bool, NiAVObject *)`
- [ ] `Release3DRelatedData` — `virtual void ()`
- [x] `RemoveAllObjectsWorn` — `virtual void ()`
- [x] `RemoveItem` — `virtual ObjectRefHandle (RemoveItemData &)`
- [ ] `RemoveKeyword` — `void (BGSKeyword *)`
- [ ] `RemoveWeapon` — `virtual void (const BGSObjectInstanceT<TESObjectWEAP> &, BGSEquipIndex, bool)`
- [x] `ResetInventory` — `virtual void (bool)`
- [ ] `ResumeCurrentDialogue` — `virtual void ()`
- [ ] `SaveGameTest` — `virtual void ()`
- [x] `SendContainerChangedEvent` — `virtual void (const TESObjectREFR *, const TESObjectREFR *, const TESBoundObject *, std::int32_t, std::uint32_t, std::uint16_t) const`
- [ ] `Set3D` — `virtual void (NiAVObject *, bool)`
- [ ] `Set3DUpdateFlag` — `virtual void (RESET_3D_FLAGS)`
- [ ] `SetActionComplete` — `virtual void (bool)`
- [ ] `SetActorCause` — `virtual void (ActorCause *)`
- [ ] `SetAngleOnReference` — `void (const NiPoint3 &)`
- [ ] `SetBiped` — `virtual void (const BSTSmartPointer<BipedAnim> &)`
- [ ] `SetCurrentScene` — `virtual void (BGSScene *)`
- [ ] `SetDialoguewithPlayer` — `virtual bool (bool, bool, TESTopicInfo *)`
- [ ] `SetDisplayGeometry` — `virtual void (bool)`
- [x] `SetEquipStateLocked` — `virtual void (TESBoundObject *, bool)`
- [ ] `SetExclusiveBranch` — `virtual void (BGSDialogueBranch *)`
- [ ] `SetFullLODRef` — `virtual void (bool)`
- [ ] `SetLinkedRef` — `void (TESObjectREFR *, BGSKeyword *)`
- [ ] `SetLocationOnReference` — `void (const NiPoint3 &)`
- [ ] `SetMovementComplete` — `virtual void (bool)`
- [ ] `SetObjectReference` — `virtual void (TESBoundObject *)`
- [ ] `SetParentCell` — `virtual void (TESObjectCELL *)`
- [ ] `SetRunsInLow` — `virtual void (bool)`
- [ ] `SetScale` — `void (float)`
- [ ] `SetStartingPosition` — `virtual void (const NiPoint3 &)`
- [ ] `SetTemplateActorBase` — `virtual void (TESActorBase *)`
- [ ] `SetWantsDelete` — `void (bool)`
- [ ] `ShouldBackgroundClone` — `virtual bool () const`
- [ ] `ShouldPerformRevert` — `virtual bool () const`
- [ ] `ShouldSaveAnimationOnSaving` — `virtual bool () const`
- [ ] `ShouldSaveAnimationOnUnloading` — `virtual bool () const`
- [ ] `StopCurrentDialogue` — `virtual void (bool)`
- [ ] `TryChangeSkyCellActorsProcessLevel` — `virtual bool ()`
- [ ] `TryMoveToMiddleLow` — `virtual void ()`
- [ ] `TryUpdateActorLastSeenTime` — `virtual void ()`
- [ ] `UnequipArmorFromSlot` — `virtual void (BIPED_OBJECT, bool)`
- [ ] `Update3DPosition` — `virtual void (bool)`
- [ ] `UpdateAnimation` — `virtual void (float)`
- [ ] `UpdateDynamicNavmesh` — `void (bool)`
- [ ] `UpdateInDialogue` — `virtual bool (DialogueResponse *, bool)`
- [ ] `UpdateRefLight` — `virtual void (float)`
- [ ] `UpdateReference3D` — `void ()`
- [ ] `UpdateSoundCallBack` — `virtual void (bool)`

</details>

<details>
<summary><code>RE/T/TESObjectWEAP.h</code></summary>

## [`RE/T/TESObjectWEAP.h`](../native/lib/commonlibf4/include/RE/T/TESObjectWEAP.h)

- [ ] `GetMeleeAttackSpeed` — `MELEE_ATTACK_SPEED ()`
- [ ] `GetMeleeAttackSpeedLabel` — `static const char *(MELEE_ATTACK_SPEED)`
- [ ] `IsBoundWeapon` — `bool () const`
- [ ] `IsEmbeddedWeapon` — `bool () const`
- [ ] `IsGunWeapon` — `bool () const`
- [ ] `IsMeleeWeapon` — `bool () const`
- [ ] `IsOneHandedWeapon` — `bool () const`
- [ ] `IsRangedWeapon` — `bool () const`
- [ ] `IsThrownWeapon` — `bool () const`
- [ ] `IsTwoHandedWeapon` — `bool () const`

</details>

<details>
<summary><code>RE/T/TESPackage.h</code></summary>

## [`RE/T/TESPackage.h`](../native/lib/commonlibf4/include/RE/T/TESPackage.h)

- [ ] `IsActorAtLocation` — `virtual bool (Actor *, bool, float, bool)`
- [ ] `IsActorAtRefTarget` — `virtual bool (Actor *, std::int32_t)`
- [ ] `IsActorAtSecondLocation` — `virtual bool (Actor *, Actor *, bool, float, bool)`
- [ ] `IsPackageOwner` — `virtual bool (Actor *)`
- [ ] `IsTargetAtLocation` — `virtual bool (Actor *, std::int32_t)`

</details>

<details>
<summary><code>RE/T/TESQuest.h</code></summary>

## [`RE/T/TESQuest.h`](../native/lib/commonlibf4/include/RE/T/TESQuest.h)

- [ ] `GetAliasedRef` — `ObjectRefHandle *(ObjectRefHandle *, std::uint32_t)`
- [ ] `SetStage` — `bool (std::uint16_t)`

</details>

<details>
<summary><code>RE/T/TESRaceForm.h</code></summary>

## [`RE/T/TESRaceForm.h`](../native/lib/commonlibf4/include/RE/T/TESRaceForm.h)

- [ ] `GetFormRace` — `TESRace *() const noexcept`
- [ ] `SetFormRace` — `void (TESRace *) noexcept`
- [ ] `SwitchRace` — `virtual bool (TESRace *)`

</details>

<details>
<summary><code>RE/T/TESRegion.h</code></summary>

## [`RE/T/TESRegion.h`](../native/lib/commonlibf4/include/RE/T/TESRegion.h)

- [ ] `Validate` — `virtual bool ()`

</details>

<details>
<summary><code>RE/T/TESRegionData.h</code></summary>

## [`RE/T/TESRegionData.h`](../native/lib/commonlibf4/include/RE/T/TESRegionData.h)

- [ ] `Blend` — `virtual TESRegionData *()`
- [ ] `BlendInto` — `virtual void (const TESRegionData *, std::uint32_t)`
- [ ] `Copy` — `virtual TESRegionData *()`
- [ ] `GetID` — `virtual REGION_DATA_ID ()`
- [ ] `Initialize` — `virtual void (TESRegion *)`
- [ ] `LoadRegionData` — `virtual bool (REGION_DATA_BASE *)`
- [ ] `Validate` — `virtual bool ()`

</details>

<details>
<summary><code>RE/T/TESResponse.h</code></summary>

## [`RE/T/TESResponse.h`](../native/lib/commonlibf4/include/RE/T/TESResponse.h)

- [ ] `GetResponseText` — `const char *()`
- [ ] `GetSpeakerIdle` — `TESIdleForm *()`

</details>

<details>
<summary><code>RE/T/TESSpellList.h</code></summary>

## [`RE/T/TESSpellList.h`](../native/lib/commonlibf4/include/RE/T/TESSpellList.h)

- [ ] `AddSpell` — `bool (TESForm *)`
- [ ] `RE::TESSpellList::SpellData::AddLevSpells` — `bool (const std::vector<TESLevSpell *> &)`
- [ ] `RE::TESSpellList::SpellData::AddSpells` — `bool (const std::vector<SpellItem *> &)`
- [ ] `RE::TESSpellList::SpellData::CopySpellList` — `void (const std::vector<SpellItem *> &)`
- [ ] `RE::TESSpellList::SpellData::CopySpellList` — `void (const std::vector<TESLevSpell *> &)`
- [ ] `RE::TESSpellList::SpellData::GetIndex` — `std::optional<std::uint32_t> (const SpellItem *) const`
- [ ] `RE::TESSpellList::SpellData::GetIndex` — `std::optional<std::uint32_t> (const TESLevSpell *) const`
- [ ] `RE::TESSpellList::SpellData::RemoveLevSpells` — `bool (const std::vector<TESLevSpell *> &)`
- [ ] `RE::TESSpellList::SpellData::RemoveSpells` — `bool (const std::vector<SpellItem *> &)`

</details>

<details>
<summary><code>RE/T/TESSwitchRaceCompleteEvent.h</code></summary>

## [`RE/T/TESSwitchRaceCompleteEvent.h`](../native/lib/commonlibf4/include/RE/T/TESSwitchRaceCompleteEvent.h)

- [ ] `GetEventSource` — `static BSTEventSource<TESSwitchRaceCompleteEvent> *()`

</details>

<details>
<summary><code>RE/T/TESTexture.h</code></summary>

## [`RE/T/TESTexture.h`](../native/lib/commonlibf4/include/RE/T/TESTexture.h)

- [ ] `ClearDataComponent` — `virtual void ()`
- [ ] `CopyComponent` — `virtual void (BaseFormComponent *)`
- [ ] `GetAsNormalFile` — `virtual const char *(BSString &) const`
- [ ] `GetDefaultPath` — `virtual const char *() const`
- [ ] `GetMaxAllowedSize` — `virtual std::uint32_t ()`
- [ ] `InitializeDataComponent` — `virtual void ()`

</details>

<details>
<summary><code>RE/T/TESTexture1024.h</code></summary>

## [`RE/T/TESTexture1024.h`](../native/lib/commonlibf4/include/RE/T/TESTexture1024.h)

- [ ] `GetMaxAllowedSize` — `virtual std::uint32_t ()`

</details>

<details>
<summary><code>RE/T/TESTopic.h</code></summary>

## [`RE/T/TESTopic.h`](../native/lib/commonlibf4/include/RE/T/TESTopic.h)

- [ ] `InitDialogueItem` — `bool (DialogueItem &, TESObjectREFR *, TESObjectREFR *, TESTopicInfo *, TESTopic *, BSSimpleList<DialogueItem *> *)`

</details>

<details>
<summary><code>RE/T/TESTopicInfo.h</code></summary>

## [`RE/T/TESTopicInfo.h`](../native/lib/commonlibf4/include/RE/T/TESTopicInfo.h)

- [ ] `GetChallengeLevel` — `CHARISMA_CHALLENGE_DIFFICULTY ()`
- [ ] `GetParentInfoGroup` — `TESTopicInfo *()`
- [ ] `GetScene` — `BGSScene *()`
- [ ] `GetSpeaker` — `TESActorBase *()`
- [ ] `GetSuccessLevel` — `CHARISMA_CHALLENGE_SUCCESS ()`
- [ ] `IsEndRunningScene` — `bool () const noexcept`
- [ ] `IsForceGreet` — `bool () const noexcept`
- [ ] `IsRandom` — `bool () const noexcept`
- [ ] `IsRandomEnd` — `bool () const noexcept`
- [ ] `IsSayOnce` — `bool () const noexcept`
- [ ] `IsStartSceneOnEnd` — `bool () const noexcept`
- [ ] `StartScene` — `void (TESObjectREFR *)`
- [ ] `StartSceneOnEnd` — `BGSScene *(BSPointerHandle<TESObjectREFR, BSUntypedPointerHandle<21, 5>>)`

</details>

<details>
<summary><code>RE/T/TESValueForm.h</code></summary>

## [`RE/T/TESValueForm.h`](../native/lib/commonlibf4/include/RE/T/TESValueForm.h)

- [ ] `GetFormValue` — `static std::uint32_t (const TESForm *, const TBO_InstanceData *)`
- [ ] `GetFormValue` — `std::int32_t () const noexcept`
- [ ] `SetFormValue` — `static void (TESForm &, std::int32_t)`

</details>

<details>
<summary><code>RE/T/TESWeightForm.h</code></summary>

## [`RE/T/TESWeightForm.h`](../native/lib/commonlibf4/include/RE/T/TESWeightForm.h)

- [ ] `GetFormWeight` — `float () const noexcept`
- [x] `GetFormWeight` — `static float (const TESForm *, const TBO_InstanceData *)`
- [ ] `SetFormWeight` — `void (float) noexcept`

</details>

<details>
<summary><code>RE/T/TESWorldSpace.h</code></summary>

## [`RE/T/TESWorldSpace.h`](../native/lib/commonlibf4/include/RE/T/TESWorldSpace.h)

- [ ] `AdjustMapMarkerCoord` — `void (NiPoint3 *, bool)`
- [ ] `GetParentWorld` — `TESWorldSpace *(PARENT_USE_FLAG) const noexcept`
- [ ] `GetSkyCell` — `TESObjectCELL *() const`
- [ ] `GetWaterType` — `TESWaterForm *() const noexcept`

</details>

<details>
<summary><code>RE/T/TLS.h</code></summary>

## [`RE/T/TLS.h`](../native/lib/commonlibf4/include/RE/T/TLS.h)

- [ ] `GetSingleton` — `static TLS *()`

</details>

<details>
<summary><code>RE/T/TaskQueueInterface.h</code></summary>

## [`RE/T/TaskQueueInterface.h`](../native/lib/commonlibf4/include/RE/T/TaskQueueInterface.h)

- [ ] `GetSingleton` — `static TaskQueueInterface *()`
- [ ] `QueueClosePipboy` — `void ()`
- [ ] `QueueRebuildBendableSpline` — `void (TESObjectREFR &, bool, NiAVObject *)`
- [ ] `QueueShow1stPerson` — `void (bool)`
- [ ] `QueueShowPipboy` — `void (DEFAULT_OBJECT)`
- [ ] `QueueUpdate3D` — `void (TESObjectREFR *, std::uint32_t)`
- [ ] `QueueWeaponFire` — `void (TESObjectWEAP *, TESObjectREFR *, BGSEquipIndex, TESAmmo *)`
- [ ] `TaskUnpackFunc` — `void (const BSPackedTask *)`

</details>

<details>
<summary><code>RE/T/TerminalHacked.h</code></summary>

## [`RE/T/TerminalHacked.h`](../native/lib/commonlibf4/include/RE/T/TerminalHacked.h)

- [ ] `GetEventSource` — `static BSTEventSource<TerminalHacked::Event> *()`

</details>

<details>
<summary><code>RE/T/TerminalHolotapeMenu.h</code></summary>

## [`RE/T/TerminalHolotapeMenu.h`](../native/lib/commonlibf4/include/RE/T/TerminalHolotapeMenu.h)

- [ ] `ProcessCancel` — `virtual void ()`
- [ ] `ProcessChatterImpl` — `virtual void (const Params &)`

</details>

<details>
<summary><code>RE/T/TerminalMenu.h</code></summary>

## [`RE/T/TerminalMenu.h`](../native/lib/commonlibf4/include/RE/T/TerminalMenu.h)

- [ ] `AdvanceMovie` — `virtual void (float, std::uint64_t)`
- [ ] `Call` — `virtual void (const Params &)`
- [ ] `CanHandleWhenDisabled` — `virtual bool (const ButtonEvent *)`
- [ ] `MapCodeObjectFunctions` — `virtual void ()`
- [ ] `OnButtonEvent` — `virtual void (const ButtonEvent *)`
- [ ] `OnButtonEventRelease` — `virtual bool (const BSFixedString &)`
- [ ] `ProcessMessage` — `virtual UI_MESSAGE_RESULTS (UIMessage &)`
- [ ] `ShouldHandleEvent` — `virtual bool (const InputEvent *)`

</details>

<details>
<summary><code>RE/T/TerminalMenuButtons.h</code></summary>

## [`RE/T/TerminalMenuButtons.h`](../native/lib/commonlibf4/include/RE/T/TerminalMenuButtons.h)

- [ ] `Call` — `virtual void (const Params &)`
- [ ] `MapCodeObjectFunctions` — `virtual void ()`
- [ ] `ProcessMessage` — `virtual UI_MESSAGE_RESULTS (UIMessage &)`

</details>

<details>
<summary><code>RE/T/TextureUpdateDone.h</code></summary>

## [`RE/T/TextureUpdateDone.h`](../native/lib/commonlibf4/include/RE/T/TextureUpdateDone.h)

- [ ] `Update` — `virtual bool ()`

</details>

<details>
<summary><code>RE/T/TextureUpdateStage.h</code></summary>

## [`RE/T/TextureUpdateStage.h`](../native/lib/commonlibf4/include/RE/T/TextureUpdateStage.h)

- [ ] `Update` — `virtual bool ()`

</details>

<details>
<summary><code>RE/T/TextureUpdateStart.h</code></summary>

## [`RE/T/TextureUpdateStart.h`](../native/lib/commonlibf4/include/RE/T/TextureUpdateStart.h)

- [ ] `Update` — `virtual bool ()`

</details>

<details>
<summary><code>RE/T/ThirdPersonState.h</code></summary>

## [`RE/T/ThirdPersonState.h`](../native/lib/commonlibf4/include/RE/T/ThirdPersonState.h)

- [ ] `GetFreeRotationMode` — `virtual bool () const`
- [ ] `HandleLookInput` — `virtual void (const NiPoint2 &)`
- [ ] `ProcessWeaponDrawnChange` — `virtual void (bool)`
- [ ] `SetFreeRotationMode` — `virtual void (bool, bool)`
- [ ] `UpdateRotation` — `virtual void ()`

</details>

<details>
<summary><code>RE/U/UI.h</code></summary>

## [`RE/U/UI.h`](../native/lib/commonlibf4/include/RE/U/UI.h)

- [ ] `CustomRendererHasQuads` — `bool (const BSFixedString &)`
- [ ] `GetEventSource` — `template: BSTEventSource<T> *()`
- [ ] `GetMenu` — `Scaleform::Ptr<IMenu> (const BSFixedString &) const`
- [ ] `GetMenu` — `template: Scaleform::Ptr<T> () const`
- [ ] `GetMenuMapRWLock` — `static BSReadWriteLock &()`
- [ ] `GetMenuOpen` — `bool (const BSFixedString &) const`
- [ ] `GetMenuOpen` — `template: bool () const`
- [ ] `GetSingleton` — `static UI *()`
- [ ] `RefreshCursor` — `void ()`
- [ ] `RegisterMenu` — `void (const char *, Create_t *, StaticUpdate_t *)`
- [ ] `RegisterSink` — `template: void (BSTEventSink<T> *)`
- [ ] `UnregisterSink` — `template: void (BSTEventSink<T> *)`
- [ ] `UpdateControllerType` — `void ()`

</details>

<details>
<summary><code>RE/U/UIAdvanceMenusFunctionCompleteEvent.h</code></summary>

## [`RE/U/UIAdvanceMenusFunctionCompleteEvent.h`](../native/lib/commonlibf4/include/RE/U/UIAdvanceMenusFunctionCompleteEvent.h)

- [ ] `GetEventSource` — `static EventSource_t *()`

</details>

<details>
<summary><code>RE/U/UIMessage.h</code></summary>

## [`RE/U/UIMessage.h`](../native/lib/commonlibf4/include/RE/U/UIMessage.h)

- [ ] `QData` — `virtual IUIMessageData *()`
- [ ] `QData` — `virtual const IUIMessageData *() const`

</details>

<details>
<summary><code>RE/U/UIMessageQueue.h</code></summary>

## [`RE/U/UIMessageQueue.h`](../native/lib/commonlibf4/include/RE/U/UIMessageQueue.h)

- [ ] `AddMessage` — `void (const BSFixedString &, UI_MESSAGE_TYPE)`
- [ ] `GetSingleton` — `static UIMessageQueue *()`

</details>

<details>
<summary><code>RE/U/UIUtils.h</code></summary>

## [`RE/U/UIUtils.h`](../native/lib/commonlibf4/include/RE/U/UIUtils.h)

- [ ] `GetComparisonItems` — `void (const TESBoundObject *, ComparisonItems &)`
- [ ] `HasRequiredInventoryForCraftingMenu` — `bool (TESObjectREFR *)`
- [ ] `PlayMenuSound` — `void (const char *)`
- [ ] `PlayPipboySound` — `void (const char *)`
- [ ] `ShowCraftingMenu` — `void (TESObjectREFR *)`
- [ ] `UpdateGamepadDependentButtonCodes` — `void (bool)`

</details>

<details>
<summary><code>RE/V/VATS.h</code></summary>

## [`RE/V/VATS.h`](../native/lib/commonlibf4/include/RE/V/VATS.h)

- [ ] `GetSingleton` — `static VATS *()`
- [ ] `ProcessEvent` — `virtual BSEventNotifyControl (const ProjectileBeginUpdateEvent &, BSTEventSource<ProjectileBeginUpdateEvent> *)`
- [ ] `ProcessEvent` — `virtual BSEventNotifyControl (const TESDeathEvent &, BSTEventSource<TESDeathEvent> *)`
- [ ] `ProcessEvent` — `virtual BSEventNotifyControl (const TESHitEvent &, BSTEventSource<TESHitEvent> *)`
- [ ] `ProcessEvent` — `virtual BSEventNotifyControl (const WeaponFiredEvent &, BSTEventSource<WeaponFiredEvent> *)`

</details>

<details>
<summary><code>RE/W/WeaponAnimationGraphManagerHolder.h</code></summary>

## [`RE/W/WeaponAnimationGraphManagerHolder.h`](../native/lib/commonlibf4/include/RE/W/WeaponAnimationGraphManagerHolder.h)

- [ ] `ProcessEvent` — `virtual BSEventNotifyControl (const BSAnimationGraphEvent &, BSTEventSource<BSAnimationGraphEvent> *)`

</details>

<details>
<summary><code>RE/W/WorkbenchMenuBase.h</code></summary>

## [`RE/W/WorkbenchMenuBase.h`](../native/lib/commonlibf4/include/RE/W/WorkbenchMenuBase.h)

- [ ] `BuildCanceled` — `virtual void ()`
- [ ] `BuildConfirmed` — `virtual void (bool)`
- [ ] `Call` — `virtual void (const Params &)`
- [ ] `GetWorkbenchHasInventory` — `virtual bool ()`
- [ ] `MapCodeObjectFunctions` — `virtual void ()`
- [ ] `OnButtonEvent` — `virtual void (const ButtonEvent *)`
- [ ] `OnCursorMoveEvent` — `virtual void (const CursorMoveEvent *)`
- [ ] `OnHideMenu` — `virtual void ()`
- [ ] `OnMenuStackChanged` — `virtual void (const BSFixedString &, bool)`
- [ ] `OnThumbstickEvent` — `virtual void (const ThumbstickEvent *)`
- [ ] `PreDisplay` — `virtual void ()`
- [ ] `QCurrentModChoiceData` — `virtual const ModChoiceData *()`
- [ ] `ShouldHandleEvent` — `virtual bool (const InputEvent *)`
- [ ] `ShowBuildFailureMessage` — `virtual void ()`
- [ ] `TryCreate` — `virtual bool ()`
- [ ] `UpdateMenu` — `virtual void ()`
- [ ] `UpdateOptimizedAutoBuildInv` — `void ()`

</details>

<details>
<summary><code>RE/W/Workshop.h</code></summary>

## [`RE/W/Workshop.h`](../native/lib/commonlibf4/include/RE/W/Workshop.h)

- [ ] `FindNearestValidWorkshop` — `TESObjectREFR *(const TESObjectREFR &)`
- [ ] `FreeBuild` — `bool ()`
- [ ] `GetCurrentPlacementItemData` — `PlacementItemData *()`
- [ ] `GetCurrentRow` — `std::uint16_t *()`
- [ ] `GetPlacementItem` — `ObjectRefHandle *()`
- [ ] `GetSelectedWorkshopMenuNode` — `WorkshopMenuNode *(std::uint32_t, std::uint32_t &)`
- [ ] `InitializePlacementReference` — `void (const ContextData &, TESBoundObject &)`
- [ ] `IsLocationWithinBuildableArea` — `bool (const TESObjectREFR &, const NiPoint3 &)`
- [ ] `PlaceCurrentReference` — `bool (const ContextData &)`
- [ ] `RegisterForItemDestroyed` — `void (BSTEventSink<ItemDestroyedEvent> *)`
- [ ] `RegisterForItemMoved` — `void (BSTEventSink<ItemMovedEvent> *)`
- [ ] `RegisterForItemPlaced` — `void (BSTEventSink<ItemPlacedEvent> *)`
- [ ] `RegisterForWorkshopModeEvent` — `void (BSTEventSink<WorkshopModeEvent> *)`
- [ ] `RequestExitWorkshop` — `void (bool)`
- [ ] `ScrapReference` — `void (const ContextData &, BSPointerHandleSmartPointer<BSPointerHandleManagerInterface<TESObjectREFR, HandleManager>> &, BSTArray<BSTTuple<TESBoundObject *, std::uint32_t>> *)`
- [ ] `SetSelectedEditItem` — `void (ObjectRefHandle)`
- [ ] `StartWorkshop` — `void (TESObjectREFR *)`
- [ ] `ToggleEditMode` — `void (const ContextData &)`
- [ ] `UnregisterForItemDestroyed` — `void (BSTEventSink<ItemDestroyedEvent> *)`
- [ ] `UnregisterForItemMoved` — `void (BSTEventSink<ItemMovedEvent> *)`
- [ ] `UnregisterForItemPlaced` — `void (BSTEventSink<ItemPlacedEvent> *)`
- [ ] `UnregisterForWorkshopModeEvent` — `void (BSTEventSink<WorkshopModeEvent> *)`
- [ ] `UpdateActiveEdit` — `void (const ContextData &, bool)`
- [ ] `WorkshopCanShowRecipe` — `bool (BGSConstructibleObject *, BGSKeyword *)`
- [ ] `RE::Workshop::PlacementItemData::Set` — `void (TESObjectREFR &)`
- [ ] `RE::Workshop::WorkshopMenuNode::Clear` — `void ()`
- [ ] `RE::Workshop::WorkshopMenuNode::FindAndSetSelectedNode` — `bool (std::uint16_t, std::uint32_t, std::uint16_t &)`

</details>

<details>
<summary><code>RE/W/WorkshopMenu.h</code></summary>

## [`RE/W/WorkshopMenu.h`](../native/lib/commonlibf4/include/RE/W/WorkshopMenu.h)

- [ ] `CheckAndSetItemForPlacement` — `void ()`
- [ ] `UpdateButtonText` — `void ()`

</details>

## CommonLibF4 event candidates

Payload types discovered through `BSTEventSource<T>`, `BSTGlobalEvent::EventSource<T>`, `BSTValueEventSource<T>`,
or `BSTEventSink<T>` base classes visible through `RE/Fallout.h`. Payload headers may contain only a forward declaration.
Source declarations are listed where found; a declaration does not guarantee that a source can be subscribed to at runtime.
Check an event when it is implemented. Regeneration preserves marks by qualified payload name.

<details>
<summary>Candidates (172)</summary>

- [ ] `RE::ActorCPMEvent` — [`RE/A/Actor.h`](../native/lib/commonlibf4/include/RE/A/Actor.h)
  - Source: `RE::Actor (base)` — [`RE/A/Actor.h`](../native/lib/commonlibf4/include/RE/A/Actor.h)
- [x] `RE::ActorEquipManagerEvent::Event` — [`RE/A/ActorEquipManagerEvent.h`](../native/lib/commonlibf4/include/RE/A/ActorEquipManagerEvent.h)
  - Source: `RE::ActorEquipManager (base)` — [`RE/A/ActorEquipManager.h`](../native/lib/commonlibf4/include/RE/A/ActorEquipManager.h)
- [ ] `RE::ActorInventoryEvent` — [`RE/M/MiddleHighProcessData.h`](../native/lib/commonlibf4/include/RE/M/MiddleHighProcessData.h)
  - Source: `RE::MiddleHighProcessData::inventoryEventSource` — [`RE/M/MiddleHighProcessData.h`](../native/lib/commonlibf4/include/RE/M/MiddleHighProcessData.h)
- [ ] `RE::ActorItemEquipped::Event` — [`RE/A/ActorItemEquipped.h`](../native/lib/commonlibf4/include/RE/A/ActorItemEquipped.h)
- [ ] `RE::ActorValueEvents::ActorValueChangedEvent` — [`RE/A/ActorValueEvents.h`](../native/lib/commonlibf4/include/RE/A/ActorValueEvents.h)
  - Source: `RE::TESObjectREFR (base)` — [`RE/T/TESObjectREFR.h`](../native/lib/commonlibf4/include/RE/T/TESObjectREFR.h)
- [ ] `RE::AnimationDataCleanupEvent` — [`RE/B/BGSSynchronizedAnimationManager.h`](../native/lib/commonlibf4/include/RE/B/BGSSynchronizedAnimationManager.h)
- [ ] `RE::AnimationDataSetupEvent` — [`RE/B/BGSSynchronizedAnimationManager.h`](../native/lib/commonlibf4/include/RE/B/BGSSynchronizedAnimationManager.h)
- [ ] `RE::ApplyColorUpdateEvent` — [`RE/A/ApplyColorUpdateEvent.h`](../native/lib/commonlibf4/include/RE/A/ApplyColorUpdateEvent.h)
  - Source: `RE::ApplyColorUpdateEvent::GetEventSource` — [`RE/A/ApplyColorUpdateEvent.h`](../native/lib/commonlibf4/include/RE/A/ApplyColorUpdateEvent.h)
- [ ] `RE::BGSActorCellEvent` — [`RE/B/BGSActorCellEvent.h`](../native/lib/commonlibf4/include/RE/B/BGSActorCellEvent.h)
  - Source: `RE::PlayerCharacter (base)` — [`RE/P/PlayerCharacter.h`](../native/lib/commonlibf4/include/RE/P/PlayerCharacter.h)
- [ ] `RE::BGSActorDeathEvent` — [`RE/B/BGSActorDeathEvent.h`](../native/lib/commonlibf4/include/RE/B/BGSActorDeathEvent.h)
  - Source: `RE::PlayerCharacter (base)` — [`RE/P/PlayerCharacter.h`](../native/lib/commonlibf4/include/RE/P/PlayerCharacter.h)
- [ ] `RE::BGSHotloadCompletedEvent` — [`RE/T/TESDataHandler.h`](../native/lib/commonlibf4/include/RE/T/TESDataHandler.h)
  - Source: `RE::TESDataHandler (base)` — [`RE/T/TESDataHandler.h`](../native/lib/commonlibf4/include/RE/T/TESDataHandler.h)
- [ ] `RE::BGSInventoryItemEvent::Event` — [`RE/B/BGSInventoryItemEvent.h`](../native/lib/commonlibf4/include/RE/B/BGSInventoryItemEvent.h)
- [x] `RE::BGSInventoryListEvent::Event` — [`RE/B/BGSInventoryListEvent.h`](../native/lib/commonlibf4/include/RE/B/BGSInventoryListEvent.h)
  - Source: `RE::BGSInventoryList (base)` — [`RE/B/BGSInventoryList.h`](../native/lib/commonlibf4/include/RE/B/BGSInventoryList.h)
- [ ] `RE::BGSLocationLoadedEvent` — [`RE/G/GameScript.h`](../native/lib/commonlibf4/include/RE/G/GameScript.h)
- [ ] `RE::BGSOnPlayerCompanionDismiss` — [`RE/G/GameScript.h`](../native/lib/commonlibf4/include/RE/G/GameScript.h)
- [ ] `RE::BGSOnPlayerCreateRobotEvent` — [`RE/G/GameScript.h`](../native/lib/commonlibf4/include/RE/G/GameScript.h)
- [ ] `RE::BGSOnPlayerEnterVertibirdEvent` — [`RE/G/GameScript.h`](../native/lib/commonlibf4/include/RE/G/GameScript.h)
- [ ] `RE::BGSOnPlayerFallLongDistances` — [`RE/G/GameScript.h`](../native/lib/commonlibf4/include/RE/G/GameScript.h)
- [ ] `RE::BGSOnPlayerFireWeaponEvent` — [`RE/G/GameScript.h`](../native/lib/commonlibf4/include/RE/G/GameScript.h)
- [ ] `RE::BGSOnPlayerHealTeammateEvent` — [`RE/G/GameScript.h`](../native/lib/commonlibf4/include/RE/G/GameScript.h)
- [ ] `RE::BGSOnPlayerModArmorWeaponEvent` — [`RE/G/GameScript.h`](../native/lib/commonlibf4/include/RE/G/GameScript.h)
- [ ] `RE::BGSOnPlayerModRobotEvent` — [`RE/G/GameScript.h`](../native/lib/commonlibf4/include/RE/G/GameScript.h)
- [ ] `RE::BGSOnPlayerSwimmingEvent` — [`RE/G/GameScript.h`](../native/lib/commonlibf4/include/RE/G/GameScript.h)
- [ ] `RE::BGSOnPlayerUseWorkBenchEvent` — [`RE/G/GameScript.h`](../native/lib/commonlibf4/include/RE/G/GameScript.h)
- [ ] `RE::BGSOnSpeechChallengeAvailable` — [`RE/G/GameScript.h`](../native/lib/commonlibf4/include/RE/G/GameScript.h)
- [ ] `RE::BGSRadiationDamageEvent` — [`RE/G/GameScript.h`](../native/lib/commonlibf4/include/RE/G/GameScript.h)
- [ ] `RE::BSActiveGraphIfInactiveEvent` — [`RE/T/TESObjectREFR.h`](../native/lib/commonlibf4/include/RE/T/TESObjectREFR.h)
- [ ] `RE::BSAnimationGraphEvent` — [`RE/B/BSAnimationGraphEvent.h`](../native/lib/commonlibf4/include/RE/B/BSAnimationGraphEvent.h)
- [ ] `RE::BSMovementDataChangedEvent` — [`RE/A/Actor.h`](../native/lib/commonlibf4/include/RE/A/Actor.h)
- [ ] `RE::BSProceduralGeomEvent` — [`RE/B/BeamProjectile.h`](../native/lib/commonlibf4/include/RE/B/BeamProjectile.h)
- [ ] `RE::BSResource::Archive2::ClearRegistryEvent` — [`RE/B/BSResource_Archive2_ClearRegistryEvent.h`](../native/lib/commonlibf4/include/RE/B/BSResource_Archive2_ClearRegistryEvent.h)
- [ ] `RE::BSResource::Archive2::RegisteredEvent` — [`RE/B/BSResource_Archive2_RegisteredEvent.h`](../native/lib/commonlibf4/include/RE/B/BSResource_Archive2_RegisteredEvent.h)
- [ ] `RE::BSResource::Archive2::StreamOpenedEvent` — [`RE/B/BSResource_Archive2_StreamOpenedEvent.h`](../native/lib/commonlibf4/include/RE/B/BSResource_Archive2_StreamOpenedEvent.h)
- [ ] `RE::BSScript::LogEvent` — [`RE/B/BSScript_LogEvent.h`](../native/lib/commonlibf4/include/RE/B/BSScript_LogEvent.h)
  - Source: `RE::BSScript::ErrorLogger (base)` — [`RE/B/BSScript_ErrorLogger.h`](../native/lib/commonlibf4/include/RE/B/BSScript_ErrorLogger.h)
- [ ] `RE::BSScript::StatsEvent` — [`RE/B/BSScript_StatsEvent.h`](../native/lib/commonlibf4/include/RE/B/BSScript_StatsEvent.h)
  - Source: `RE::BSScript::Internal::VirtualMachine (base)` — [`RE/B/BSScript_Internal_VirtualMachine.h`](../native/lib/commonlibf4/include/RE/B/BSScript_Internal_VirtualMachine.h)
- [ ] `RE::BSSubGraphActivationUpdate` — [`RE/A/Actor.h`](../native/lib/commonlibf4/include/RE/A/Actor.h)
- [ ] `RE::BSTGlobalEvent::KillSDMEvent` — [`RE/B/BSTEvent.h`](../native/lib/commonlibf4/include/RE/B/BSTEvent.h)
  - Source: `RE::BSTGlobalEvent::KillSDMEventSource (base)` — [`RE/B/BSTEvent.h`](../native/lib/commonlibf4/include/RE/B/BSTEvent.h)
- [ ] `RE::BSTransformDeltaEvent` — [`RE/B/BSTransformDeltaEvent.h`](../native/lib/commonlibf4/include/RE/B/BSTransformDeltaEvent.h)
- [ ] `RE::BeamProjectileImpactEvent` — [`RE/B/BeamProjectile.h`](../native/lib/commonlibf4/include/RE/B/BeamProjectile.h)
  - Source: `RE::BeamProjectile (base)` — [`RE/B/BeamProjectile.h`](../native/lib/commonlibf4/include/RE/B/BeamProjectile.h)
- [ ] `RE::CanDisplayNextHUDMessage` — [`RE/C/CanDisplayNextHUDMessage.h`](../native/lib/commonlibf4/include/RE/C/CanDisplayNextHUDMessage.h)
  - Source: `RE::CanDisplayNextHUDMessage::GetEventSource` — [`RE/C/CanDisplayNextHUDMessage.h`](../native/lib/commonlibf4/include/RE/C/CanDisplayNextHUDMessage.h)
- [ ] `RE::CellAttachDetachEvent` — [`RE/C/CellAttachDetachEvent.h`](../native/lib/commonlibf4/include/RE/C/CellAttachDetachEvent.h)
  - Source: `RE::CellAttachDetachEventSource::CellAttachDetachEventSourceSingleton::source` — [`RE/C/CellAttachDetachEventSource.h`](../native/lib/commonlibf4/include/RE/C/CellAttachDetachEventSource.h)
- [ ] `RE::CharGenCharacterUpdateEvent` — [`RE/B/BGSChargenUtils.h`](../native/lib/commonlibf4/include/RE/B/BGSChargenUtils.h)
  - Source: `RE::BGSChargenUtils (base)` — [`RE/B/BGSChargenUtils.h`](../native/lib/commonlibf4/include/RE/B/BGSChargenUtils.h)
- [ ] `RE::ChargenCharacterUpdateEvent` — [`RE/L/LooksMenu.h`](../native/lib/commonlibf4/include/RE/L/LooksMenu.h)
- [ ] `RE::ColorUpdateEvent` — [`RE/C/ColorUpdateEvent.h`](../native/lib/commonlibf4/include/RE/C/ColorUpdateEvent.h)
  - Source: `RE::ColorUpdateEvent::GetEventSource` — [`RE/C/ColorUpdateEvent.h`](../native/lib/commonlibf4/include/RE/C/ColorUpdateEvent.h)
- [ ] `RE::ConditionBoyEvent` — [`RE/P/PipboyStatsData.h`](../native/lib/commonlibf4/include/RE/P/PipboyStatsData.h)
- [ ] `RE::CurrentRadiationSourceCount` — [`RE/C/CurrentRadiationSourceCount.h`](../native/lib/commonlibf4/include/RE/C/CurrentRadiationSourceCount.h)
  - Source: `RE::CurrentRadiationSourceCount::GetEventSource` — [`RE/C/CurrentRadiationSourceCount.h`](../native/lib/commonlibf4/include/RE/C/CurrentRadiationSourceCount.h)
- [ ] `RE::CustomMarkerUpdate::Event` — [`RE/C/CustomMarkerUpdate.h`](../native/lib/commonlibf4/include/RE/C/CustomMarkerUpdate.h)
- [ ] `RE::DoBeforeNewOrLoadCompletedEvent` — [`RE/D/DoBeforeNewOrLoadCompletedEvent.h`](../native/lib/commonlibf4/include/RE/D/DoBeforeNewOrLoadCompletedEvent.h)
  - Source: `RE::DoBeforeNewOrLoadCompletedEvent::GetEventSource` — [`RE/D/DoBeforeNewOrLoadCompletedEvent.h`](../native/lib/commonlibf4/include/RE/D/DoBeforeNewOrLoadCompletedEvent.h)
- [ ] `RE::ExitPowerArmor::Event` — [`RE/P/PowerArmorGeometry.h`](../native/lib/commonlibf4/include/RE/P/PowerArmorGeometry.h)
- [ ] `RE::FavoriteMgr_Events::ComponentFavoriteEvent` — [`RE/F/FavoriteMgr_Events.h`](../native/lib/commonlibf4/include/RE/F/FavoriteMgr_Events.h)
  - Source: `RE::FavoritesManager (base)` — [`RE/F/FavoritesManager.h`](../native/lib/commonlibf4/include/RE/F/FavoritesManager.h)
- [ ] `RE::GameScript::StatsEvent` — [`RE/G/GameScript.h`](../native/lib/commonlibf4/include/RE/G/GameScript.h)
  - Source: `RE::GameVM (base)` — [`RE/G/GameScript.h`](../native/lib/commonlibf4/include/RE/G/GameScript.h)
- [ ] `RE::HUDModeEvent` — [`RE/H/HUDModeEvent.h`](../native/lib/commonlibf4/include/RE/H/HUDModeEvent.h)
  - Source: `RE::HUDModeEvent::GetEventSource` — [`RE/H/HUDModeEvent.h`](../native/lib/commonlibf4/include/RE/H/HUDModeEvent.h)
- [ ] `RE::HUDSubtitleDisplayEvent` — [`RE/H/HUDSubtitleDisplayEvent.h`](../native/lib/commonlibf4/include/RE/H/HUDSubtitleDisplayEvent.h)
  - Source: `RE::SubtitleManager::subtitleDisplayData` — [`RE/S/SubtitleManager.h`](../native/lib/commonlibf4/include/RE/S/SubtitleManager.h)
- [ ] `RE::HolotapeStateChanged::Event` — [`RE/H/HolotapeStateChanged.h`](../native/lib/commonlibf4/include/RE/H/HolotapeStateChanged.h)
- [ ] `RE::HourPassed::Event` — [`RE/H/HourPassed.h`](../native/lib/commonlibf4/include/RE/H/HourPassed.h)
- [ ] `RE::IdleInputEvent` — [`RE/I/IdleInputEvent.h`](../native/lib/commonlibf4/include/RE/I/IdleInputEvent.h)
  - Source: `RE::BSIdleInputWatcher (base)` — [`RE/B/BSIdleInputWatcher.h`](../native/lib/commonlibf4/include/RE/B/BSIdleInputWatcher.h)
- [ ] `RE::InputEnableLayerDestroyedEvent` — [`RE/B/BSInputEnableManager.h`](../native/lib/commonlibf4/include/RE/B/BSInputEnableManager.h)
  - Source: `RE::BSInputEnableManager (base)` — [`RE/B/BSInputEnableManager.h`](../native/lib/commonlibf4/include/RE/B/BSInputEnableManager.h)
- [ ] `RE::InvInterfaceStateChangeEvent` — [`RE/I/InventoryUserUIInterface.h`](../native/lib/commonlibf4/include/RE/I/InventoryUserUIInterface.h)
  - Source: `RE::InventoryUserUIInterface (base)` — [`RE/I/InventoryUserUIInterface.h`](../native/lib/commonlibf4/include/RE/I/InventoryUserUIInterface.h)
- [ ] `RE::InventoryInterface::CountChangedEvent` — [`RE/I/InventoryInterface.h`](../native/lib/commonlibf4/include/RE/I/InventoryInterface.h)
  - Source: `RE::BGSInventoryInterface (base)` — [`RE/B/BGSInventoryInterface.h`](../native/lib/commonlibf4/include/RE/B/BGSInventoryInterface.h)
- [ ] `RE::InventoryInterface::FavoriteChangedEvent` — [`RE/I/InventoryInterface.h`](../native/lib/commonlibf4/include/RE/I/InventoryInterface.h)
  - Source: `RE::BGSInventoryInterface (base)` — [`RE/B/BGSInventoryInterface.h`](../native/lib/commonlibf4/include/RE/B/BGSInventoryInterface.h)
- [ ] `RE::IsPipboyActiveEvent` — [`RE/I/IsPipboyActiveEvent.h`](../native/lib/commonlibf4/include/RE/I/IsPipboyActiveEvent.h)
  - Source: `RE::PipboyManager::pipboyActive` — [`RE/P/PipboyManager.h`](../native/lib/commonlibf4/include/RE/P/PipboyManager.h)
- [ ] `RE::LevelIncrease::Event` — [`RE/L/LevelIncrease.h`](../native/lib/commonlibf4/include/RE/L/LevelIncrease.h)
  - Source: `RE::LevelIncrease::GetEventSource` — [`RE/L/LevelIncrease.h`](../native/lib/commonlibf4/include/RE/L/LevelIncrease.h)
- [ ] `RE::LoadingStatusChanged::Event` — [`RE/L/LoadingStatusChanged.h`](../native/lib/commonlibf4/include/RE/L/LoadingStatusChanged.h)
- [ ] `RE::LocalMapCameraUpdate::Event` — [`RE/L/LocalMapCameraUpdate.h`](../native/lib/commonlibf4/include/RE/L/LocalMapCameraUpdate.h)
- [ ] `RE::LocationMarkerArrayUpdate::Event` — [`RE/L/LocationMarkerArrayUpdate.h`](../native/lib/commonlibf4/include/RE/L/LocationMarkerArrayUpdate.h)
- [ ] `RE::LocksPicked::Event` — [`RE/L/LocksPicked.h`](../native/lib/commonlibf4/include/RE/L/LocksPicked.h)
  - Source: `RE::LocksPicked::GetEventSource` — [`RE/L/LocksPicked.h`](../native/lib/commonlibf4/include/RE/L/LocksPicked.h)
- [ ] `RE::MenuModeChangeEvent` — [`RE/M/MenuModeChangeEvent.h`](../native/lib/commonlibf4/include/RE/M/MenuModeChangeEvent.h)
  - Source: `RE::UI (base)` — [`RE/U/UI.h`](../native/lib/commonlibf4/include/RE/U/UI.h)
- [ ] `RE::MenuModeCounterChangedEvent` — [`RE/M/MenuModeCounterChangedEvent.h`](../native/lib/commonlibf4/include/RE/M/MenuModeCounterChangedEvent.h)
  - Source: `RE::UI (base)` — [`RE/U/UI.h`](../native/lib/commonlibf4/include/RE/U/UI.h)
- [ ] `RE::MenuOpenCloseEvent` — [`RE/M/MenuOpenCloseEvent.h`](../native/lib/commonlibf4/include/RE/M/MenuOpenCloseEvent.h)
  - Source: `RE::UI (base)` — [`RE/U/UI.h`](../native/lib/commonlibf4/include/RE/U/UI.h)
- [ ] `RE::MovementMessageUpdateRequestImmediate` — [`RE/A/Actor.h`](../native/lib/commonlibf4/include/RE/A/Actor.h)
  - Source: `RE::Actor (base)` — [`RE/A/Actor.h`](../native/lib/commonlibf4/include/RE/A/Actor.h)
- [ ] `RE::OtherEventEnabledEvent` — [`RE/B/BSInputEnableManager.h`](../native/lib/commonlibf4/include/RE/B/BSInputEnableManager.h)
  - Source: `RE::BSInputEnableManager (base)` — [`RE/B/BSInputEnableManager.h`](../native/lib/commonlibf4/include/RE/B/BSInputEnableManager.h)
- [ ] `RE::PerkPointIncreaseEvent` — [`RE/P/PerkPointIncreaseEvent.h`](../native/lib/commonlibf4/include/RE/P/PerkPointIncreaseEvent.h)
  - Source: `RE::PerkPointIncreaseEvent::GetEventSource` — [`RE/P/PerkPointIncreaseEvent.h`](../native/lib/commonlibf4/include/RE/P/PerkPointIncreaseEvent.h)
- [ ] `RE::PerkValueEvents::PerkEntryUpdatedEvent` — [`RE/P/PerkValueEvents.h`](../native/lib/commonlibf4/include/RE/P/PerkValueEvents.h)
  - Source: `RE::Actor (base)` — [`RE/A/Actor.h`](../native/lib/commonlibf4/include/RE/A/Actor.h)
- [ ] `RE::PerkValueEvents::PerkValueChangedEvent` — [`RE/P/PerkValueEvents.h`](../native/lib/commonlibf4/include/RE/P/PerkValueEvents.h)
  - Source: `RE::Actor (base)` — [`RE/A/Actor.h`](../native/lib/commonlibf4/include/RE/A/Actor.h)
- [ ] `RE::PickRefUpdateEvent` — [`RE/P/PlayerCharacter.h`](../native/lib/commonlibf4/include/RE/P/PlayerCharacter.h)
  - Source: `RE::PlayerCharacter (base)` — [`RE/P/PlayerCharacter.h`](../native/lib/commonlibf4/include/RE/P/PlayerCharacter.h)
- [ ] `RE::PipboyLightEvent` — [`RE/P/PipboyLightEvent.h`](../native/lib/commonlibf4/include/RE/P/PipboyLightEvent.h)
  - Source: `RE::PipboyLightEvent::GetEventSource` — [`RE/P/PipboyLightEvent.h`](../native/lib/commonlibf4/include/RE/P/PipboyLightEvent.h)
- [ ] `RE::PipboyValueChangedEvent` — [`RE/P/PipboyDataGroup.h`](../native/lib/commonlibf4/include/RE/P/PipboyDataGroup.h)
  - Source: `RE::PipboyDataGroup (base)` — [`RE/P/PipboyDataGroup.h`](../native/lib/commonlibf4/include/RE/P/PipboyDataGroup.h)
- [ ] `RE::PlayerActiveEffectChanged::Event` — [`RE/P/PlayerActiveEffectChanged.h`](../native/lib/commonlibf4/include/RE/P/PlayerActiveEffectChanged.h)
- [ ] `RE::PlayerAutoAimActorEvent` — [`RE/P/PlayerAutoAimActorEvent.h`](../native/lib/commonlibf4/include/RE/P/PlayerAutoAimActorEvent.h)
  - Source: `RE::PlayerCharacter::autoAimActor` — [`RE/P/PlayerCharacter.h`](../native/lib/commonlibf4/include/RE/P/PlayerCharacter.h)
- [ ] `RE::PlayerCharacterQuestEvent::Event` — [`RE/P/PlayerCharacterQuestEvent.h`](../native/lib/commonlibf4/include/RE/P/PlayerCharacterQuestEvent.h)
- [ ] `RE::PlayerCommandTypeEvent` — [`RE/P/PlayerCommandTypeEvent.h`](../native/lib/commonlibf4/include/RE/P/PlayerCommandTypeEvent.h)
  - Source: `RE::PlayerCharacter::playerCurrentCommandType` — [`RE/P/PlayerCharacter.h`](../native/lib/commonlibf4/include/RE/P/PlayerCharacter.h)
- [ ] `RE::PlayerCrosshairModeEvent` — [`RE/P/PlayerCrosshairModeEvent.h`](../native/lib/commonlibf4/include/RE/P/PlayerCrosshairModeEvent.h)
  - Source: `RE::PlayerCrosshairModeEvent::GetEventSource` — [`RE/P/PlayerCrosshairModeEvent.h`](../native/lib/commonlibf4/include/RE/P/PlayerCrosshairModeEvent.h)
- [ ] `RE::PlayerDifficultySettingChanged::Event` — [`RE/P/PlayerDifficultySettingChanged.h`](../native/lib/commonlibf4/include/RE/P/PlayerDifficultySettingChanged.h)
- [ ] `RE::PlayerInDialogueChanged::Event` — [`RE/P/PlayerInDialogueChanged.h`](../native/lib/commonlibf4/include/RE/P/PlayerInDialogueChanged.h)
- [ ] `RE::PlayerLifeStateChanged::Event` — [`RE/P/PlayerLifeStateChanged.h`](../native/lib/commonlibf4/include/RE/P/PlayerLifeStateChanged.h)
- [ ] `RE::PlayerUpdateEvent` — [`RE/P/PlayerUpdateEvent.h`](../native/lib/commonlibf4/include/RE/P/PlayerUpdateEvent.h)
- [ ] `RE::PositionPlayerEvent` — [`RE/P/PositionPlayerEvent.h`](../native/lib/commonlibf4/include/RE/P/PositionPlayerEvent.h)
  - Source: `RE::PlayerCharacter (base)` — [`RE/P/PlayerCharacter.h`](../native/lib/commonlibf4/include/RE/P/PlayerCharacter.h)
- [ ] `RE::PowerArmorLightData` — [`RE/P/PowerArmorLightData.h`](../native/lib/commonlibf4/include/RE/P/PowerArmorLightData.h)
  - Source: `RE::PowerArmorLightData::GetEventSource` — [`RE/P/PowerArmorLightData.h`](../native/lib/commonlibf4/include/RE/P/PowerArmorLightData.h)
- [ ] `RE::PreloadPowerArmor::Event` — [`RE/P/PowerArmorGeometry.h`](../native/lib/commonlibf4/include/RE/P/PowerArmorGeometry.h)
- [ ] `RE::ProjectileBeginUpdateEvent` — [`RE/V/VATS.h`](../native/lib/commonlibf4/include/RE/V/VATS.h)
- [ ] `RE::QueueSurvivalBumpDownMessage` — [`RE/G/GameUIModel.h`](../native/lib/commonlibf4/include/RE/G/GameUIModel.h)
- [ ] `RE::QuickContainerStateEvent` — [`RE/Q/QuickContainerStateEvent.h`](../native/lib/commonlibf4/include/RE/Q/QuickContainerStateEvent.h)
- [ ] `RE::RadioManager::PipboyFrequencyDetectionEvent` — [`RE/P/PipboyRadioData.h`](../native/lib/commonlibf4/include/RE/P/PipboyRadioData.h)
- [ ] `RE::RadioManager::PipboyRadioTuningEvent` — [`RE/P/PipboyRadioData.h`](../native/lib/commonlibf4/include/RE/P/PipboyRadioData.h)
- [ ] `RE::RadioManager::PipboyTransmitterDetectionEvent` — [`RE/G/GameScript.h`](../native/lib/commonlibf4/include/RE/G/GameScript.h)
- [ ] `RE::RequestHUDModesEvent` — [`RE/H/HUDMenu.h`](../native/lib/commonlibf4/include/RE/H/HUDMenu.h)
- [ ] `RE::RevertPlayerCharacterEvent` — [`RE/G/GameUIModel.h`](../native/lib/commonlibf4/include/RE/G/GameUIModel.h)
- [ ] `RE::SFRendererInitializedEvent` — [`RE/S/SFRendererInitializedEvent.h`](../native/lib/commonlibf4/include/RE/S/SFRendererInitializedEvent.h)
  - Source: `RE::BSScaleformRenderer (base)` — [`RE/B/BSScaleformRenderer.h`](../native/lib/commonlibf4/include/RE/B/BSScaleformRenderer.h)
- [ ] `RE::SPECIALMenuEvent::NameChangedEvent` — [`RE/S/SPECIALMenuEvent.h`](../native/lib/commonlibf4/include/RE/S/SPECIALMenuEvent.h)
- [ ] `RE::SaveLoadMessageTypeEvent` — [`RE/G/GameUIModel.h`](../native/lib/commonlibf4/include/RE/G/GameUIModel.h)
- [ ] `RE::ShowingDialogueSpeechChallengeAnim` — [`RE/S/ShowingDialogueSpeechChallengeAnim.h`](../native/lib/commonlibf4/include/RE/S/ShowingDialogueSpeechChallengeAnim.h)
  - Source: `RE::DialogueMenu::showingSpeechChallenge` — [`RE/D/DialogueMenu.h`](../native/lib/commonlibf4/include/RE/D/DialogueMenu.h)
- [ ] `RE::TESActivateEvent` — [`RE/T/TESActivateEvent.h`](../native/lib/commonlibf4/include/RE/T/TESActivateEvent.h)
  - Source: `RE::TESActivateEvent::GetEventSource` — [`RE/T/TESActivateEvent.h`](../native/lib/commonlibf4/include/RE/T/TESActivateEvent.h)
- [ ] `RE::TESActiveEffectApplyRemoveEvent` — [`RE/G/GameScript.h`](../native/lib/commonlibf4/include/RE/G/GameScript.h)
- [ ] `RE::TESActorLocationChangeEvent` — [`RE/G/GameScript.h`](../native/lib/commonlibf4/include/RE/G/GameScript.h)
- [ ] `RE::TESBookReadEvent` — [`RE/G/GameScript.h`](../native/lib/commonlibf4/include/RE/G/GameScript.h)
- [ ] `RE::TESCellAttachDetachEvent` — [`RE/T/TESCellAttachDetachEvent.h`](../native/lib/commonlibf4/include/RE/T/TESCellAttachDetachEvent.h)
  - Source: `RE::TESCellAttachDetachEvent::GetEventSource` — [`RE/T/TESCellAttachDetachEvent.h`](../native/lib/commonlibf4/include/RE/T/TESCellAttachDetachEvent.h)
- [ ] `RE::TESCellFullyLoadedEvent` — [`RE/T/TESCellFullyLoadedEvent.h`](../native/lib/commonlibf4/include/RE/T/TESCellFullyLoadedEvent.h)
  - Source: `RE::TESCellFullyLoadedEvent::GetEventSource` — [`RE/T/TESCellFullyLoadedEvent.h`](../native/lib/commonlibf4/include/RE/T/TESCellFullyLoadedEvent.h)
- [ ] `RE::TESCombatEvent` — [`RE/G/GameScript.h`](../native/lib/commonlibf4/include/RE/G/GameScript.h)
- [ ] `RE::TESCommandModeCompleteCommandEvent` — [`RE/G/GameScript.h`](../native/lib/commonlibf4/include/RE/G/GameScript.h)
- [ ] `RE::TESCommandModeEnterEvent` — [`RE/G/GameScript.h`](../native/lib/commonlibf4/include/RE/G/GameScript.h)
- [ ] `RE::TESCommandModeExitEvent` — [`RE/G/GameScript.h`](../native/lib/commonlibf4/include/RE/G/GameScript.h)
- [ ] `RE::TESCommandModeGiveCommandEvent` — [`RE/G/GameScript.h`](../native/lib/commonlibf4/include/RE/G/GameScript.h)
- [ ] `RE::TESConsciousnessEvent` — [`RE/G/GameScript.h`](../native/lib/commonlibf4/include/RE/G/GameScript.h)
- [x] `RE::TESContainerChangedEvent` — [`RE/T/TESContainerChangedEvent.h`](../native/lib/commonlibf4/include/RE/T/TESContainerChangedEvent.h)
  - Source: `RE::TESContainerChangedEvent::GetEventSource` — [`RE/T/TESContainerChangedEvent.h`](../native/lib/commonlibf4/include/RE/T/TESContainerChangedEvent.h)
- [ ] `RE::TESDeathEvent` — [`RE/T/TESDeathEvent.h`](../native/lib/commonlibf4/include/RE/T/TESDeathEvent.h)
  - Source: `RE::TESDeathEvent::GetEventSource` — [`RE/T/TESDeathEvent.h`](../native/lib/commonlibf4/include/RE/T/TESDeathEvent.h)
- [ ] `RE::TESDeferredKillEvent` — [`RE/G/GameScript.h`](../native/lib/commonlibf4/include/RE/G/GameScript.h)
- [ ] `RE::TESDestructionStageChangedEvent` — [`RE/G/GameScript.h`](../native/lib/commonlibf4/include/RE/G/GameScript.h)
- [ ] `RE::TESEnterBleedoutEvent` — [`RE/G/GameScript.h`](../native/lib/commonlibf4/include/RE/G/GameScript.h)
- [ ] `RE::TESEnterSneakingEvent` — [`RE/T/TESEnterSneakingEvent.h`](../native/lib/commonlibf4/include/RE/T/TESEnterSneakingEvent.h)
  - Source: `RE::TESEnterSneakingEvent::GetEventSource` — [`RE/T/TESEnterSneakingEvent.h`](../native/lib/commonlibf4/include/RE/T/TESEnterSneakingEvent.h)
- [ ] `RE::TESEscortWaitStartEvent` — [`RE/G/GameScript.h`](../native/lib/commonlibf4/include/RE/G/GameScript.h)
- [ ] `RE::TESEscortWaitStopEvent` — [`RE/G/GameScript.h`](../native/lib/commonlibf4/include/RE/G/GameScript.h)
- [ ] `RE::TESExitFurnitureEvent` — [`RE/G/GameScript.h`](../native/lib/commonlibf4/include/RE/G/GameScript.h)
- [ ] `RE::TESFormDeleteEvent` — [`RE/T/TESFormDeleteEvent.h`](../native/lib/commonlibf4/include/RE/T/TESFormDeleteEvent.h)
  - Source: `RE::TESFormDeleteEvent::GetEventSource` — [`RE/T/TESFormDeleteEvent.h`](../native/lib/commonlibf4/include/RE/T/TESFormDeleteEvent.h)
- [ ] `RE::TESFormIDRemapEvent` — [`RE/G/GameScript.h`](../native/lib/commonlibf4/include/RE/G/GameScript.h)
- [ ] `RE::TESFurnitureEvent` — [`RE/T/TESFurnitureEvent.h`](../native/lib/commonlibf4/include/RE/T/TESFurnitureEvent.h)
  - Source: `RE::TESFurnitureEvent::GetEventSource` — [`RE/T/TESFurnitureEvent.h`](../native/lib/commonlibf4/include/RE/T/TESFurnitureEvent.h)
- [ ] `RE::TESGrabReleaseEvent` — [`RE/G/GameScript.h`](../native/lib/commonlibf4/include/RE/G/GameScript.h)
- [ ] `RE::TESHarvestEvent::ItemHarvested` — [`RE/T/TESHarvestEvent.h`](../native/lib/commonlibf4/include/RE/T/TESHarvestEvent.h)
  - Source: `RE::TESHarvestEvent::ItemHarvested::GetEventSource` — [`RE/T/TESHarvestEvent.h`](../native/lib/commonlibf4/include/RE/T/TESHarvestEvent.h)
- [ ] `RE::TESHitEvent` — [`RE/T/TESHitEvent.h`](../native/lib/commonlibf4/include/RE/T/TESHitEvent.h)
  - Source: `RE::TESHitEvent::GetEventSource` — [`RE/T/TESHitEvent.h`](../native/lib/commonlibf4/include/RE/T/TESHitEvent.h)
- [ ] `RE::TESInitScriptEvent` — [`RE/T/TESInitScriptEvent.h`](../native/lib/commonlibf4/include/RE/T/TESInitScriptEvent.h)
  - Source: `RE::TESInitScriptEvent::GetEventSource` — [`RE/T/TESInitScriptEvent.h`](../native/lib/commonlibf4/include/RE/T/TESInitScriptEvent.h)
- [ ] `RE::TESLimbCrippleEvent` — [`RE/G/GameScript.h`](../native/lib/commonlibf4/include/RE/G/GameScript.h)
- [ ] `RE::TESLoadGameEvent` — [`RE/T/TESLoadGameEvent.h`](../native/lib/commonlibf4/include/RE/T/TESLoadGameEvent.h)
  - Source: `RE::TESLoadGameEvent::GetEventSource` — [`RE/T/TESLoadGameEvent.h`](../native/lib/commonlibf4/include/RE/T/TESLoadGameEvent.h)
- [ ] `RE::TESLocationClearedEvent` — [`RE/T/TESLocationClearedEvent.h`](../native/lib/commonlibf4/include/RE/T/TESLocationClearedEvent.h)
  - Source: `RE::TESLocationClearedEvent::GetEventSource` — [`RE/T/TESLocationClearedEvent.h`](../native/lib/commonlibf4/include/RE/T/TESLocationClearedEvent.h)
- [ ] `RE::TESLockChangedEvent` — [`RE/G/GameScript.h`](../native/lib/commonlibf4/include/RE/G/GameScript.h)
- [ ] `RE::TESMagicEffectApplyEvent` — [`RE/T/TESMagicEffectApplyEvent.h`](../native/lib/commonlibf4/include/RE/T/TESMagicEffectApplyEvent.h)
  - Source: `RE::TESMagicEffectApplyEvent::GetEventSource` — [`RE/T/TESMagicEffectApplyEvent.h`](../native/lib/commonlibf4/include/RE/T/TESMagicEffectApplyEvent.h)
- [x] `RE::TESObjectLoadedEvent` — [`RE/T/TESObjectLoadedEvent.h`](../native/lib/commonlibf4/include/RE/T/TESObjectLoadedEvent.h)
  - Source: `RE::TESObjectLoadedEvent::GetEventSource` — [`RE/T/TESObjectLoadedEvent.h`](../native/lib/commonlibf4/include/RE/T/TESObjectLoadedEvent.h)
- [ ] `RE::TESObjectREFRTranslationEvent` — [`RE/G/GameScript.h`](../native/lib/commonlibf4/include/RE/G/GameScript.h)
- [ ] `RE::TESOnPCDialogueTargetEvent` — [`RE/G/GameScript.h`](../native/lib/commonlibf4/include/RE/G/GameScript.h)
- [ ] `RE::TESOpenCloseEvent` — [`RE/G/GameScript.h`](../native/lib/commonlibf4/include/RE/G/GameScript.h)
- [ ] `RE::TESPickpocketFailedEvent` — [`RE/G/GameScript.h`](../native/lib/commonlibf4/include/RE/G/GameScript.h)
- [ ] `RE::TESQuestEvent::Event` — [`RE/T/TESQuestEvent.h`](../native/lib/commonlibf4/include/RE/T/TESQuestEvent.h)
- [ ] `RE::TESQuestInitEvent` — [`RE/G/GameScript.h`](../native/lib/commonlibf4/include/RE/G/GameScript.h)
- [ ] `RE::TESResetEvent` — [`RE/G/GameScript.h`](../native/lib/commonlibf4/include/RE/G/GameScript.h)
- [ ] `RE::TESResolveNPCTemplatesEvent` — [`RE/G/GameScript.h`](../native/lib/commonlibf4/include/RE/G/GameScript.h)
- [ ] `RE::TESSellEvent` — [`RE/G/GameScript.h`](../native/lib/commonlibf4/include/RE/G/GameScript.h)
- [ ] `RE::TESSpellCastEvent` — [`RE/G/GameScript.h`](../native/lib/commonlibf4/include/RE/G/GameScript.h)
- [ ] `RE::TESSwitchRaceCompleteEvent` — [`RE/T/TESSwitchRaceCompleteEvent.h`](../native/lib/commonlibf4/include/RE/T/TESSwitchRaceCompleteEvent.h)
  - Source: `RE::TESSwitchRaceCompleteEvent::GetEventSource` — [`RE/T/TESSwitchRaceCompleteEvent.h`](../native/lib/commonlibf4/include/RE/T/TESSwitchRaceCompleteEvent.h)
- [ ] `RE::TESTrackedStatsEvent` — [`RE/T/TESTrackedStatsEvent.h`](../native/lib/commonlibf4/include/RE/T/TESTrackedStatsEvent.h)
- [ ] `RE::TESTrapHitEvent` — [`RE/G/GameScript.h`](../native/lib/commonlibf4/include/RE/G/GameScript.h)
- [ ] `RE::TESTriggerEnterEvent` — [`RE/G/GameScript.h`](../native/lib/commonlibf4/include/RE/G/GameScript.h)
- [ ] `RE::TESTriggerLeaveEvent` — [`RE/G/GameScript.h`](../native/lib/commonlibf4/include/RE/G/GameScript.h)
- [ ] `RE::TESUniqueIDChangeEvent` — [`RE/G/GameScript.h`](../native/lib/commonlibf4/include/RE/G/GameScript.h)
- [ ] `RE::TerminalHacked::Event` — [`RE/T/TerminalHacked.h`](../native/lib/commonlibf4/include/RE/T/TerminalHacked.h)
  - Source: `RE::TerminalHacked::GetEventSource` — [`RE/T/TerminalHacked.h`](../native/lib/commonlibf4/include/RE/T/TerminalHacked.h)
- [ ] `RE::TravelMarkerStateChange::Event` — [`RE/T/TravelMarkerStateChange.h`](../native/lib/commonlibf4/include/RE/T/TravelMarkerStateChange.h)
- [ ] `RE::TutorialEvent` — [`RE/T/TutorialEvent.h`](../native/lib/commonlibf4/include/RE/T/TutorialEvent.h)
  - Source: `RE::UI (base)` — [`RE/U/UI.h`](../native/lib/commonlibf4/include/RE/U/UI.h)
- [ ] `RE::UIAdvanceMenusFunctionCompleteEvent` — [`RE/U/UIAdvanceMenusFunctionCompleteEvent.h`](../native/lib/commonlibf4/include/RE/U/UIAdvanceMenusFunctionCompleteEvent.h)
  - Source: `RE::UIAdvanceMenusFunctionCompleteEvent::GetEventSource` — [`RE/U/UIAdvanceMenusFunctionCompleteEvent.h`](../native/lib/commonlibf4/include/RE/U/UIAdvanceMenusFunctionCompleteEvent.h)
- [ ] `RE::UserEventEnabledEvent` — [`RE/U/UserEventEnabledEvent.h`](../native/lib/commonlibf4/include/RE/U/UserEventEnabledEvent.h)
  - Source: `RE::BSInputEnableManager (base)` — [`RE/B/BSInputEnableManager.h`](../native/lib/commonlibf4/include/RE/B/BSInputEnableManager.h)
- [ ] `RE::VATSEvents::ModeChange` — [`RE/V/VATSEvents.h`](../native/lib/commonlibf4/include/RE/V/VATSEvents.h)
- [ ] `RE::WeaponFiredEvent` — [`RE/V/VATS.h`](../native/lib/commonlibf4/include/RE/V/VATS.h)
- [ ] `RE::Workshop::BuildableAreaEvent` — [`RE/W/Workshop.h`](../native/lib/commonlibf4/include/RE/W/Workshop.h)
- [ ] `RE::Workshop::ItemDestroyedEvent` — [`RE/W/Workshop.h`](../native/lib/commonlibf4/include/RE/W/Workshop.h)
- [ ] `RE::Workshop::ItemGrabbedEvent` — [`RE/G/GameScript.h`](../native/lib/commonlibf4/include/RE/G/GameScript.h)
- [ ] `RE::Workshop::ItemMovedEvent` — [`RE/W/Workshop.h`](../native/lib/commonlibf4/include/RE/W/Workshop.h)
- [ ] `RE::Workshop::ItemPlacedEvent` — [`RE/W/Workshop.h`](../native/lib/commonlibf4/include/RE/W/Workshop.h)
- [ ] `RE::Workshop::ItemRepairedEvent` — [`RE/G/GameScript.h`](../native/lib/commonlibf4/include/RE/G/GameScript.h)
- [ ] `RE::Workshop::PlacementStatusEvent` — [`RE/W/Workshop.h`](../native/lib/commonlibf4/include/RE/W/Workshop.h)
- [ ] `RE::Workshop::PowerOffEvent` — [`RE/G/GameScript.h`](../native/lib/commonlibf4/include/RE/G/GameScript.h)
- [ ] `RE::Workshop::PowerOnEvent` — [`RE/G/GameScript.h`](../native/lib/commonlibf4/include/RE/G/GameScript.h)
- [ ] `RE::Workshop::WorkshopModeEvent` — [`RE/W/Workshop.h`](../native/lib/commonlibf4/include/RE/W/Workshop.h)
- [ ] `RE::WorkshopNPCTransferEvent` — [`RE/G/GameScript.h`](../native/lib/commonlibf4/include/RE/G/GameScript.h)
- [ ] `RE::bhkCharacterMoveFinishEvent` — [`RE/A/Actor.h`](../native/lib/commonlibf4/include/RE/A/Actor.h)
  - Source: `RE::bhkCharacterController (base)` — [`RE/B/bhkCharacterController.h`](../native/lib/commonlibf4/include/RE/B/bhkCharacterController.h)
- [ ] `RE::bhkCharacterStateChangeEvent` — [`RE/A/Actor.h`](../native/lib/commonlibf4/include/RE/A/Actor.h)
  - Source: `RE::bhkCharacterController (base)` — [`RE/B/bhkCharacterController.h`](../native/lib/commonlibf4/include/RE/B/bhkCharacterController.h)
- [ ] `RE::bhkNonSupportContactEvent` — [`RE/A/Actor.h`](../native/lib/commonlibf4/include/RE/A/Actor.h)
  - Source: `RE::bhkCharacterController (base)` — [`RE/B/bhkCharacterController.h`](../native/lib/commonlibf4/include/RE/B/bhkCharacterController.h)

</details>

## SDK events

Public `IGameEvent` contracts in `F4Forge.Net`, sorted by channel name. Native payloads are listed only for explicit associations.

<details>
<summary>Event contracts (23)</summary>

| Channel name | C# type | Native payload |
| --- | --- | --- |
| `game.actor.died` | `F4Forge.Net.Actors.Events.ActorDiedEvent` | `RE::TESDeathEvent` |
| `game.actor.equip.changed` | `F4Forge.Net.Actors.Events.ActorEquipChangedEvent` | — |
| `game.container.changed` | `F4Forge.Net.Inventory.Events.ContainerChangedEvent` | — |
| `game.data.ready` | `F4Forge.Net.Game.Events.GameDataReadyEvent` | — |
| `game.input.key.down` | `F4Forge.Net.Input.Events.KeyDownEvent` | — |
| `game.input.key.press` | `F4Forge.Net.Input.Events.KeyPressEvent` | — |
| `game.input.key.up` | `F4Forge.Net.Input.Events.KeyUpEvent` | — |
| `game.inventory.changed` | `F4Forge.Net.Inventory.Events.InventoryChangedEvent` | — |
| `game.item.crafted` | `F4Forge.Net.Crafting.Events.ItemCraftedEvent` | — |
| `game.item.modded` | `F4Forge.Net.UI.Events.ItemModdedEvent` | — |
| `game.menu.changed` | `F4Forge.Net.UI.Events.MenuChangedEvent` | `RE::MenuOpenCloseEvent` |
| `game.menu.mode.changed` | `F4Forge.Net.UI.Events.MenuModeChangedEvent` | — |
| `game.menu.mode.counter.changed` | `F4Forge.Net.UI.Events.MenuModeCounterChangedEvent` | — |
| `game.new` | `F4Forge.Net.Game.Events.NewGameEvent` | — |
| `game.object.loaded` | `F4Forge.Net.Actors.Events.ObjectLoadedEvent` | — |
| `game.player.cell.changed` | `F4Forge.Net.Player.Events.PlayerCellChangedEvent` | `RE::BGSActorCellEvent` |
| `game.player.location.changed` | `F4Forge.Net.Player.Events.PlayerLocationChangedEvent` | `RE::TESActorLocationChangeEvent` |
| `game.runtime.loaded` | `F4Forge.Net.Game.Events.RuntimeLoadedEvent` | — |
| `game.save.loaded` | `F4Forge.Net.Saves.Events.SaveLoadedEvent` | — |
| `game.save.loading` | `F4Forge.Net.Saves.Events.SaveLoadingEvent` | — |
| `game.save.saved` | `F4Forge.Net.Saves.Events.SaveSavedEvent` | — |
| `game.save.saving` | `F4Forge.Net.Saves.Events.SaveSavingEvent` | — |
| `game.ui.tutorial` | `F4Forge.Net.UI.Events.TutorialEvent` | — |

</details>
