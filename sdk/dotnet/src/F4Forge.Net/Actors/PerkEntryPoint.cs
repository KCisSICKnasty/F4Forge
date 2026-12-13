namespace F4Forge.Net.Actors;

/// <summary>Entry point IDs from CommonLibF4's BGSEntryPoint.ENTRY_POINT.</summary>
public enum PerkEntryPoint : byte
{
    /// <summary>Mod Breath Timer.</summary>
    ModBreathTimer = 0x0,

    /// <summary>Calculate Critical Hit Chance.</summary>
    CalculateCriticalHitChance = 0x1,

    /// <summary>Calculate Critical Hit Damage Mult.</summary>
    CalculateCriticalHitDamageMult = 0x2,

    /// <summary>Calculate Mine Explode Chance.</summary>
    CalculateMineExplodeChance = 0x3,

    /// <summary>Mod Incoming Limb Damage.</summary>
    ModIncomingLimbDamage = 0x4,

    /// <summary>Adjust Book Actor Value Bonus.</summary>
    AdjustBookActorValueBonus = 0x5,

    /// <summary>Modify Recovered Health.</summary>
    ModifyRecoveredHealth = 0x6,

    /// <summary>Get Should Attack.</summary>
    GetShouldAttack = 0x7,

    /// <summary>Mod Buy Prices.</summary>
    ModBuyPrices = 0x8,

    /// <summary>Add Leveled List On Death.</summary>
    AddLeveledListOnDeath = 0x9,

    /// <summary>Get Max Carry Weight.</summary>
    GetMaxCarryWeight = 0xA,

    /// <summary>Modify Addiction Chance.</summary>
    ModifyAddictionChance = 0xB,

    /// <summary>Modify Addiction Duration.</summary>
    ModifyAddictionDuration = 0xC,

    /// <summary>Modify Positive Chem Duration.</summary>
    ModifyPositiveChemDuration = 0xD,

    /// <summary>Activate.</summary>
    Activate = 0xE,

    /// <summary>Ignore Running During Detection.</summary>
    IgnoreRunningDuringDetection = 0xF,

    /// <summary>Ignore Broken Lock.</summary>
    IgnoreBrokenLock = 0x10,

    /// <summary>Modify Enemy Critical Hit Chance.</summary>
    ModifyEnemyCriticalHitChance = 0x11,

    /// <summary>Modify Sneak Attack Mult.</summary>
    ModifySneakAttackMult = 0x12,

    /// <summary>Modify Max Placeable Mines.</summary>
    ModifyMaxPlaceableMines = 0x13,

    /// <summary>Modify Bow Zoom.</summary>
    ModifyBowZoom = 0x14,

    /// <summary>Modify Recover Arrow Chance.</summary>
    ModifyRecoverArrowChance = 0x15,

    /// <summary>Mod Experience.</summary>
    ModExperience = 0x16,

    /// <summary>Mod Telekinesis Distance.</summary>
    ModTelekinesisDistance = 0x17,

    /// <summary>Mod Telekinesis Damage Mult.</summary>
    ModTelekinesisDamageMult = 0x18,

    /// <summary>Mod Telekinesis Damage.</summary>
    ModTelekinesisDamage = 0x19,

    /// <summary>Mod Bashing Damage.</summary>
    ModBashingDamage = 0x1A,

    /// <summary>Mod Power Attack Action Points.</summary>
    ModPowerAttackActionPoints = 0x1B,

    /// <summary>Mod Power Attack Damage.</summary>
    ModPowerAttackDamage = 0x1C,

    /// <summary>Mod Spell Magnitude.</summary>
    ModSpellMagnitude = 0x1D,

    /// <summary>Mod Spell Duration.</summary>
    ModSpellDuration = 0x1E,

    /// <summary>Mod Secondary Value Weight.</summary>
    ModSecondaryValueWeight = 0x1F,

    /// <summary>Mod Armor Weight.</summary>
    ModArmorWeight = 0x20,

    /// <summary>Mod Incoming Stagger.</summary>
    ModIncomingStagger = 0x21,

    /// <summary>Mod Target Stagger.</summary>
    ModTargetStagger = 0x22,

    /// <summary>Mod Attack Damage.</summary>
    ModAttackDamage = 0x23,

    /// <summary>Mod Incoming Damage.</summary>
    ModIncomingDamage = 0x24,

    /// <summary>Mod Target Damage Resistance.</summary>
    ModTargetDamageResistance = 0x25,

    /// <summary>Mod Spell Cost.</summary>
    ModSpellCost = 0x26,

    /// <summary>Mod Percentage Blocked.</summary>
    ModPercentageBlocked = 0x27,

    /// <summary>Mod Shield Deflect Arrow Chance.</summary>
    ModShieldDeflectArrowChance = 0x28,

    /// <summary>Mod Incoming Spell Magnitude.</summary>
    ModIncomingSpellMagnitude = 0x29,

    /// <summary>Mod Incoming Spell Duration.</summary>
    ModIncomingSpellDuration = 0x2A,

    /// <summary>Mod Player Intimidation.</summary>
    ModPlayerIntimidation = 0x2B,

    /// <summary>Mod Ricochet Chance.</summary>
    ModRicochetChance = 0x2C,

    /// <summary>Mod Ricochet Damage.</summary>
    ModRicochetDamage = 0x2D,

    /// <summary>Mod Bribe Amount.</summary>
    ModBribeAmount = 0x2E,

    /// <summary>Mod Detection Light.</summary>
    ModDetectionLight = 0x2F,

    /// <summary>Mod Detection Movement.</summary>
    ModDetectionMovement = 0x30,

    /// <summary>Mod Scrap Reward Mult.</summary>
    ModScrapRewardMult = 0x31,

    /// <summary>Set Sweep Attack.</summary>
    SetSweepAttack = 0x32,

    /// <summary>Apply Combat Hit Spell.</summary>
    ApplyCombatHitSpell = 0x33,

    /// <summary>Apply Bash Spell.</summary>
    ApplyBashSpell = 0x34,

    /// <summary>Apply Reanimate Spell.</summary>
    ApplyReanimateSpell = 0x35,

    /// <summary>Set Boolean Graph Variable.</summary>
    SetBooleanGraphVariable = 0x36,

    /// <summary>Mod Spell Casting Sound Event.</summary>
    ModSpellCastingSoundEvent = 0x37,

    /// <summary>Mod Pickpocket Chance.</summary>
    ModPickpocketChance = 0x38,

    /// <summary>Mod Detection Sneak Skill.</summary>
    ModDetectionSneakSkill = 0x39,

    /// <summary>Mod Falling Damage.</summary>
    ModFallingDamage = 0x3A,

    /// <summary>Mod Lockpick Sweet Spot.</summary>
    ModLockpickSweetSpot = 0x3B,

    /// <summary>Mod Sell Prices.</summary>
    ModSellPrices = 0x3C,

    /// <summary>Can Pickpocket Equipped Item.</summary>
    CanPickpocketEquippedItem = 0x3D,

    /// <summary>Get Player Gate Lockpick.</summary>
    GetPlayerGateLockpick = 0x3E,

    /// <summary>Set Lockpick Starting Arc.</summary>
    SetLockpickStartingArc = 0x3F,

    /// <summary>Set Lockpick Progression Picking.</summary>
    SetLockpickProgressionPicking = 0x40,

    /// <summary>Set Lockpick Unbreakable.</summary>
    SetLockpickUnbreakable = 0x41,

    /// <summary>Mod Alchemy Effectiveness.</summary>
    ModAlchemyEffectiveness = 0x42,

    /// <summary>Apply Weapon Swing Spell.</summary>
    ApplyWeaponSwingSpell = 0x43,

    /// <summary>Mod Commanded Actor Limit.</summary>
    ModCommandedActorLimit = 0x44,

    /// <summary>Apply Sneaking Spell.</summary>
    ApplySneakingSpell = 0x45,

    /// <summary>Mod Player Magic Slowdown.</summary>
    ModPlayerMagicSlowdown = 0x46,

    /// <summary>Mod Ward Magicka Absorption Percent.</summary>
    ModWardMagickaAbsorptionPercent = 0x47,

    /// <summary>Mod Initial Ingredient Effects Learned.</summary>
    ModInitialIngredientEffectsLearned = 0x48,

    /// <summary>Purify Alchemy Ingredients.</summary>
    PurifyAlchemyIngredients = 0x49,

    /// <summary>Filter Activation.</summary>
    FilterActivation = 0x4A,

    /// <summary>Can Dual Cast Spell.</summary>
    CanDualCastSpell = 0x4B,

    /// <summary>Mod Outgoing Explosion Limb Damage.</summary>
    ModOutgoingExplosionLimbDamage = 0x4C,

    /// <summary>Mod Enchantment Power.</summary>
    ModEnchantmentPower = 0x4D,

    /// <summary>Mod Soul Percent Captured To Weapon.</summary>
    ModSoulPercentCapturedToWeapon = 0x4E,

    /// <summary>Mod VATS Attack AP.</summary>
    ModVATSAttackAP = 0x4F,

    /// <summary>Mod Reflect Damage Chance.</summary>
    ModReflectDamageChance = 0x50,

    /// <summary>Set Activate Label.</summary>
    SetActivateLabel = 0x51,

    /// <summary>Mod Kill Experience.</summary>
    ModKillExperience = 0x52,

    /// <summary>Mod Poison Dose Count.</summary>
    ModPoisonDoseCount = 0x53,

    /// <summary>Should Apply Item.</summary>
    ShouldApplyItem = 0x54,

    /// <summary>Mod Armor Rating.</summary>
    ModArmorRating = 0x55,

    /// <summary>Mod Lockpicking Crime Chance.</summary>
    ModLockpickingCrimeChance = 0x56,

    /// <summary>Mod Ingredients Harvested.</summary>
    ModIngredientsHarvested = 0x57,

    /// <summary>Mod Spell Range.</summary>
    ModSpellRange = 0x58,

    /// <summary>Mod Ricochet Critical Charge Mult.</summary>
    ModRicochetCriticalChargeMult = 0x59,

    /// <summary>Mod Lockpick Reward Key Chance.</summary>
    ModLockpickRewardKeyChance = 0x5A,

    /// <summary>Mod Auto Lockpick Chance.</summary>
    ModAutoLockpickChance = 0x5B,

    /// <summary>Mod Auto Hacking Chance.</summary>
    ModAutoHackingChance = 0x5C,

    /// <summary>Mod Typed Attack Damage.</summary>
    ModTypedAttackDamage = 0x5D,

    /// <summary>Mod Typed Incoming Damage.</summary>
    ModTypedIncomingDamage = 0x5E,

    /// <summary>Mod Charisma Challenge Chance.</summary>
    ModCharismaChallengeChance = 0x5F,

    /// <summary>Mod Sprint AP Drain Rate.</summary>
    ModSprintAPDrainRate = 0x60,

    /// <summary>Mod Drawn Weapon Weight Speed Effect.</summary>
    ModDrawnWeaponWeightSpeedEffect = 0x61,

    /// <summary>Get Player Gate Hacking.</summary>
    GetPlayerGateHacking = 0x62,

    /// <summary>Mod Player Explosion Damage.</summary>
    ModPlayerExplosionDamage = 0x63,

    /// <summary>Mod Player Explosion Scale.</summary>
    ModPlayerExplosionScale = 0x64,

    /// <summary>Set Rads To Health Mult.</summary>
    SetRadsToHealthMult = 0x65,

    /// <summary>Mod Actor Scope Stability.</summary>
    ModActorScopeStability = 0x66,

    /// <summary>Mod Actor Grenade Speed Mult.</summary>
    ModActorGrenadeSpeedMult = 0x67,

    /// <summary>Mod Explosion Force.</summary>
    ModExplosionForce = 0x68,

    /// <summary>Mod VATS Penetration Min Visibility.</summary>
    ModVATSPenetrationMinVisibility = 0x69,

    /// <summary>Mod Rads For Rad Health Max.</summary>
    ModRadsForRadHealthMax = 0x6A,

    /// <summary>Mod VATS Player AP Kill Award Chance.</summary>
    ModVATSPlayerAPKillAwardChance = 0x6B,

    /// <summary>Set VATS Fill Crit On Hit.</summary>
    SetVATSFillCritOnHit = 0x6C,

    /// <summary>Mod VATS Concentrated Fire Bonus.</summary>
    ModVATSConcentratedFireBonus = 0x6D,

    /// <summary>Mod VATS Critical Count.</summary>
    ModVATSCriticalCount = 0x6E,

    /// <summary>Mod VATS Hold Steady Bonus.</summary>
    ModVATSHoldSteadyBonus = 0x6F,

    /// <summary>Mod Typed Spell Magnitude.</summary>
    ModTypedSpellMagnitude = 0x70,

    /// <summary>Mod Typed Incoming Spell Magnitude.</summary>
    ModTypedIncomingSpellMagnitude = 0x71,

    /// <summary>Set VATS Gun Fu Num Targets For Crits.</summary>
    SetVATSGunFuNumTargetsForCrits = 0x72,

    /// <summary>Mod Outgoing Limb Damage.</summary>
    ModOutgoingLimbDamage = 0x73,

    /// <summary>Mod Restore Action Cost Value.</summary>
    ModRestoreActionCostValue = 0x74,

    /// <summary>Mod VATS Reload AP.</summary>
    ModVATSReloadAP = 0x75,

    /// <summary>Mod Incoming Battery Damage.</summary>
    ModIncomingBatteryDamage = 0x76,

    /// <summary>Mod VATS Critical Charge.</summary>
    ModVATSCriticalCharge = 0x77,

    /// <summary>Mod Experience Location.</summary>
    ModExperienceLocation = 0x78,

    /// <summary>Mod Experience Speech.</summary>
    ModExperienceSpeech = 0x79,

    /// <summary>Mod VATS Head Shot Chance.</summary>
    ModVATSHeadShotChance = 0x7A,

    /// <summary>Mod VATS Hit Chance.</summary>
    ModVATSHitChance = 0x7B,

    /// <summary>Mod Incoming Explosion Damage.</summary>
    ModIncomingExplosionDamage = 0x7C,

    /// <summary>Mod Ammo Health Mult.</summary>
    ModAmmoHealthMult = 0x7D,

    /// <summary>Mod Hacking Guesses.</summary>
    ModHackingGuesses = 0x7E,

    /// <summary>Mod Terminal Lockout Time.</summary>
    ModTerminalLockoutTime = 0x7F,

    /// <summary>Set Undetectable.</summary>
    SetUndetectable = 0x80,

    /// <summary>Invest In Vendor.</summary>
    InvestInVendor = 0x81,

    /// <summary>Mod Outgoing Limb Bash Damage.</summary>
    ModOutgoingLimbBashDamage = 0x82,

    /// <summary>Set Run While Over Encumbered.</summary>
    SetRunWhileOverEncumbered = 0x83,

    /// <summary>Get Component Radar Distance.</summary>
    GetComponentRadarDistance = 0x84,

    /// <summary>Show Grenade Trajectory.</summary>
    ShowGrenadeTrajectory = 0x85,

    /// <summary>Mod Cone Of Fire Mult.</summary>
    ModConeOfFireMult = 0x86,

    /// <summary>Mod VATS Concentrated Fire Damage Mult.</summary>
    ModVATSConcentratedFireDamageMult = 0x87,

    /// <summary>Apply Bloody Mess Spell.</summary>
    ApplyBloodyMessSpell = 0x88,

    /// <summary>Mod VATS Crit Fill Chance On Bank.</summary>
    ModVATSCritFillChanceOnBank = 0x89,

    /// <summary>Mod VATS Crit Fill Chance On Use.</summary>
    ModVATSCritFillChanceOnUse = 0x8A,

    /// <summary>Set VATS Crit Fill On AP Reward.</summary>
    SetVATSCritFillOnAPReward = 0x8B,

    /// <summary>Set VATS Crit Fill On Stranger.</summary>
    SetVATSCritFillOnStranger = 0x8C,

    /// <summary>Mod Gun Range Mult.</summary>
    ModGunRangeMult = 0x8D,

    /// <summary>Mod Scope Hold Breath AP Drain Mult.</summary>
    ModScopeHoldBreathAPDrainMult = 0x8E,

    /// <summary>Set Force Decapitate.</summary>
    SetForceDecapitate = 0x8F,

    /// <summary>Mod VATS Shoot Explosive Damage Mult.</summary>
    ModVATSShootExplosiveDamageMult = 0x90,

    /// <summary>Mod Scrounger Fill Ammo Chance.</summary>
    ModScroungerFillAmmoChance = 0x91,

    /// <summary>Set Can Explode Pants.</summary>
    SetCanExplodePants = 0x92,

    /// <summary>Set VATS Penetration Full Damage.</summary>
    SetVATSPenetrationFullDamage = 0x93,

    /// <summary>Mod VATS Gun Fu2nd Target Dmg Mult.</summary>
    ModVATSGunFu2ndTargetDmgMult = 0x94,

    /// <summary>Mod VATS Gun Fu3rd Target Dmg Mult.</summary>
    ModVATSGunFu3rdTargetDmgMult = 0x95,

    /// <summary>Mod VATS Gun Fu4th Plus Dmg Mult.</summary>
    ModVATSGunFu4thPlusDmgMult = 0x96,

    /// <summary>Mod VATS Blitz Max Dist.</summary>
    ModVATSBlitzMaxDist = 0x97,

    /// <summary>Set VATS Blitz Dmg Mult At Max Dist.</summary>
    SetVATSBlitzDmgMultAtMaxDist = 0x98,

    /// <summary>Mod VATS Blitz Dmg Bonus Dist.</summary>
    ModVATSBlitzDmgBonusDist = 0x99,

    /// <summary>Mod Bash Critical Chance.</summary>
    ModBashCriticalChance = 0x9A,

    /// <summary>VATS Apply Paralyzing Palm Spell.</summary>
    VATSApplyParalyzingPalmSpell = 0x9B,

    /// <summary>Mod Fatigue For Fatigue AP Max.</summary>
    ModFatigueForFatigueAPMax = 0x9C,

    /// <summary>Set Fatigue To AP Mult.</summary>
    SetFatigueToAPMult = 0x9D
}
