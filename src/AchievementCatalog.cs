using System;
using Il2Cpp;

namespace AchievementUnlocker;

internal static class AchievementCatalog
{
    private static readonly AchievementBinding[] bindings =
    {
        new(Achievement.Survival_10_Days, nameof(AchievementUnlockerSettings.survival10Days)),
        new(Achievement.Survival_50_Days, nameof(AchievementUnlockerSettings.survival50Days)),
        new(Achievement.LakeCoastalInteriors, nameof(AchievementUnlockerSettings.lakeCoastalInteriors)),
        new(Achievement.Harvest_10_Deer, nameof(AchievementUnlockerSettings.harvest10Deer)),
        new(Achievement.Survival_1_Night, nameof(AchievementUnlockerSettings.survival1Night)),
        new(Achievement.Survival_3_Nights, nameof(AchievementUnlockerSettings.survival3Nights)),
        new(Achievement.NoGun_50_Days, nameof(AchievementUnlockerSettings.noGun50Days)),
        new(Achievement.NoKill_25_Days, nameof(AchievementUnlockerSettings.noKill25Days)),
        new(Achievement.Wrapped_Fur, nameof(AchievementUnlockerSettings.wrappedFur)),
        new(Achievement.Big_Fish, nameof(AchievementUnlockerSettings.bigFish)),
        new(Achievement.Living_Off_Land, nameof(AchievementUnlockerSettings.livingOffLand)),
        new(Achievement.Natural_Healer, nameof(AchievementUnlockerSettings.naturalHealer)),
        new(Achievement.Happy_Harvester, nameof(AchievementUnlockerSettings.happyHarvester)),
        new(Achievement.Survival_1_Days, nameof(AchievementUnlockerSettings.survival1Day)),
        new(Achievement.Survival_100_Days, nameof(AchievementUnlockerSettings.survival100Days)),
        new(Achievement.Survival_500_Days, nameof(AchievementUnlockerSettings.survival500Days)),
        new(Achievement.StoneAgeSniper, nameof(AchievementUnlockerSettings.stoneAgeSniper)),
        new(Achievement.SkilledSurvivor, nameof(AchievementUnlockerSettings.skilledSurvivor)),
        new(Achievement.TasteTheImpossible, nameof(AchievementUnlockerSettings.tasteTheImpossible)),
        new(Achievement.WellNourished, nameof(AchievementUnlockerSettings.wellNourished)),
        new(Achievement.FaithfulCartographer, nameof(AchievementUnlockerSettings.faithfulCartographer)),
        new(Achievement.ResoluteOutfitter, nameof(AchievementUnlockerSettings.resoluteOutfitter)),
        new(Achievement.PenitentScholar, nameof(AchievementUnlockerSettings.penitentScholar)),
        new(Achievement.TimberwolfMountain, nameof(AchievementUnlockerSettings.timberwolfMountain)),
        new(Achievement.DesolationPoint, nameof(AchievementUnlockerSettings.desolationPoint)),
        new(Achievement.DeepForest, nameof(AchievementUnlockerSettings.deepForest)),
        new(Achievement.EP1_YourJourneyBegins, nameof(AchievementUnlockerSettings.ep1YourJourneyBegins)),
        new(Achievement.EP1_ParadiseLost, nameof(AchievementUnlockerSettings.ep1ParadiseLost)),
        new(Achievement.EP1_TheLongWinter, nameof(AchievementUnlockerSettings.ep1TheLongWinter)),
        new(Achievement.EP1_LosingAChildIsLike, nameof(AchievementUnlockerSettings.ep1LosingAChildIsLike)),
        new(Achievement.EP1_LeavingTheOldWorldBehind, nameof(AchievementUnlockerSettings.ep1LeavingTheOldWorldBehind)),
        new(Achievement.EP2_TheOldTrapper, nameof(AchievementUnlockerSettings.ep2TheOldTrapper)),
        new(Achievement.EP2_LightsInTheSky, nameof(AchievementUnlockerSettings.ep2LightsInTheSky)),
        new(Achievement.EP2_GraduationDay, nameof(AchievementUnlockerSettings.ep2GraduationDay)),
        new(Achievement.EP2_FreightTrainOfHateAndHunger, nameof(AchievementUnlockerSettings.ep2FreightTrainOfHateAndHunger)),
        new(Achievement.EP2_YouWillBeWithHerSoon, nameof(AchievementUnlockerSettings.ep2YouWillBeWithHerSoon)),
        new(Achievement.SM_UnlockAllMiltonDepositBoxes, nameof(AchievementUnlockerSettings.smUnlockAllMiltonDepositBoxes)),
        new(Achievement.SM_FoundAllForestTalkerCaches, nameof(AchievementUnlockerSettings.smFoundAllForestTalkerCaches)),
        new(Achievement.SM_FoundAllHiddenCaches, nameof(AchievementUnlockerSettings.smFoundAllHiddenCaches)),
        new(Achievement.ChallengeMastery, nameof(AchievementUnlockerSettings.challengeMastery)),
        new(Achievement.EP3_HadBarnCall, nameof(AchievementUnlockerSettings.ep3HadBarnCall)),
        new(Achievement.EP3_EnterCrashSite, nameof(AchievementUnlockerSettings.ep3EnterCrashSite)),
        new(Achievement.EP3_RescuedAllSurvivors, nameof(AchievementUnlockerSettings.ep3RescuedAllSurvivors)),
        new(Achievement.EP3_HeardMackenzieOnRadio, nameof(AchievementUnlockerSettings.ep3HeardMackenzieOnRadio)),
        new(Achievement.EP3_Completed, nameof(AchievementUnlockerSettings.ep3Completed)),
        new(Achievement.SM_TallTales, nameof(AchievementUnlockerSettings.smTallTales)),
        new(Achievement.SM_FoundAllPVCollectibles, nameof(AchievementUnlockerSettings.smFoundAllPvCollectibles)),
        new(Achievement.ThereWillBeBlood, nameof(AchievementUnlockerSettings.thereWillBeBlood)),
        new(Achievement.EP4_WelcomeToTheShitShow, nameof(AchievementUnlockerSettings.ep4WelcomeToTheShitShow)),
        new(Achievement.EP4_JustLikeNew, nameof(AchievementUnlockerSettings.ep4JustLikeNew)),
        new(Achievement.EP4_SomethingStinks, nameof(AchievementUnlockerSettings.ep4SomethingStinks)),
        new(Achievement.EP4_EnemyForLife, nameof(AchievementUnlockerSettings.ep4EnemyForLife)),
        new(Achievement.EP4_LeapOfFaith, nameof(AchievementUnlockerSettings.ep4LeapOfFaith)),
        new(Achievement.EP4_BlackBlackHeart, nameof(AchievementUnlockerSettings.ep4BlackBlackHeart)),
        new(Achievement.EP4_HardTimes, nameof(AchievementUnlockerSettings.ep4HardTimes)),
        new(Achievement.EP4_NoHalfMeasures, nameof(AchievementUnlockerSettings.ep4NoHalfMeasures)),
        new(Achievement.SomethingWicked, nameof(AchievementUnlockerSettings.somethingWicked)),
        new(Achievement.ExpertAngler, nameof(AchievementUnlockerSettings.expertAngler)),
        new(Achievement.BrokenBody, nameof(AchievementUnlockerSettings.brokenBody)),
        new(Achievement.TackleBox, nameof(AchievementUnlockerSettings.tackleBox)),
        new(Achievement.ThanksForTheMemories, nameof(AchievementUnlockerSettings.thanksForTheMemories)),
        new(Achievement.Hotshot, nameof(AchievementUnlockerSettings.hotshot)),
        new(Achievement.DownBelow, nameof(AchievementUnlockerSettings.downBelow)),
        new(Achievement.DLC01_TooGreedilyTooDeep, nameof(AchievementUnlockerSettings.dlc01TooGreedilyTooDeep)),
        new(Achievement.DLC01_ToTheTeeth, nameof(AchievementUnlockerSettings.dlc01ToTheTeeth)),
        new(Achievement.DLC01_TastingMenu, nameof(AchievementUnlockerSettings.dlc01TastingMenu)),
        new(Achievement.DLC01_RudigersDream, nameof(AchievementUnlockerSettings.dlc01RudigersDream)),
        new(Achievement.DLC01_SomethingWarmToDrink, nameof(AchievementUnlockerSettings.dlc01SomethingWarmToDrink)),
        new(Achievement.DLC01_QuickDraw, nameof(AchievementUnlockerSettings.dlc01QuickDraw)),
        new(Achievement.DLC01_Exposure, nameof(AchievementUnlockerSettings.dlc01Exposure)),
        new(Achievement.DLC01_ShutterBug, nameof(AchievementUnlockerSettings.dlc01ShutterBug)),
        new(Achievement.DLC01_OnTheLookout, nameof(AchievementUnlockerSettings.dlc01OnTheLookout)),
        new(Achievement.DLC01_EndOfTheEarth, nameof(AchievementUnlockerSettings.dlc01EndOfTheEarth)),
        new(Achievement.DLC01_GoodAndServices, nameof(AchievementUnlockerSettings.dlc01GoodAndServices)),
        new(Achievement.DLC01_ToughEnough, nameof(AchievementUnlockerSettings.dlc01ToughEnough)),
        new(Achievement.EP5_Quarantine, nameof(AchievementUnlockerSettings.ep5Quarantine)),
        new(Achievement.EP5_SearchParty, nameof(AchievementUnlockerSettings.ep5SearchParty)),
        new(Achievement.EP5_ToTheBone, nameof(AchievementUnlockerSettings.ep5ToTheBone)),
        new(Achievement.EP5_Adrift, nameof(AchievementUnlockerSettings.ep5Adrift)),
        new(Achievement.EP5_DeadWake, nameof(AchievementUnlockerSettings.ep5DeadWake)),
        new(Achievement.EP5_TheHardSciences, nameof(AchievementUnlockerSettings.ep5TheHardSciences)),
        new(Achievement.EP5_SongOfTheEarth, nameof(AchievementUnlockerSettings.ep5SongOfTheEarth)),
        new(Achievement.EP5_WildAtHeart, nameof(AchievementUnlockerSettings.ep5WildAtHeart)),
        new(Achievement.EP5_FinelyTuned, nameof(AchievementUnlockerSettings.ep5FinelyTuned)),
        new(Achievement.EP5_BendingTheRail, nameof(AchievementUnlockerSettings.ep5BendingTheRail)),
        new(Achievement.EP5_TheLastLight, nameof(AchievementUnlockerSettings.ep5TheLastLight)),
        new(Achievement.EP5_TheNewWorld, nameof(AchievementUnlockerSettings.ep5TheNewWorld))
    };

    internal static ReadOnlySpan<AchievementBinding> Bindings => bindings;
}

internal readonly struct AchievementBinding
{
    internal AchievementBinding(Achievement achievement, string fieldName)
    {
        Achievement = achievement;
        FieldName = fieldName;
        ApiName = achievement.ToString();
    }

    internal Achievement Achievement { get; }

    internal string FieldName { get; }

    internal string ApiName { get; }
}