using System.Collections.Generic;
using System.Reflection;
using ModSettings;

namespace AchievementUnlocker;

internal sealed class AchievementUnlockerSettings : JsonModSettings
{
    internal static readonly AchievementUnlockerSettings Instance = new();

    private static readonly Dictionary<string, FieldInfo> stateFieldsByName = CreateStateFieldsByName();

    private AchievementUnlockerSettings() : base("AchievementUnlocker")
    {
    }

    [Section("Action")]
    [Name("Action")]
    [Description("Choose what should happen when the settings are confirmed.")]
    [Choice("Apply Listed States", "Lock All", "Unlock All", "Refresh From Steam")]
    public AchievementSettingsAction action = AchievementSettingsAction.ApplyListedStates;

    [Section("Achievement States")]
    [Name("Survival 10 Days")]
    public AchievementStateSetting survival10Days = AchievementStateSetting.Locked;

    [Name("Survival 50 Days")]
    public AchievementStateSetting survival50Days = AchievementStateSetting.Locked;

    [Name("Lake And Coastal Interiors")]
    public AchievementStateSetting lakeCoastalInteriors = AchievementStateSetting.Locked;

    [Name("Harvest 10 Deer")]
    public AchievementStateSetting harvest10Deer = AchievementStateSetting.Locked;

    [Name("Survival 1 Night")]
    public AchievementStateSetting survival1Night = AchievementStateSetting.Locked;

    [Name("Survival 3 Nights")]
    public AchievementStateSetting survival3Nights = AchievementStateSetting.Locked;

    [Name("No Gun 50 Days")]
    public AchievementStateSetting noGun50Days = AchievementStateSetting.Locked;

    [Name("No Kill 25 Days")]
    public AchievementStateSetting noKill25Days = AchievementStateSetting.Locked;

    [Name("Wrapped In Fur")]
    public AchievementStateSetting wrappedFur = AchievementStateSetting.Locked;

    [Name("Big Fish")]
    public AchievementStateSetting bigFish = AchievementStateSetting.Locked;

    [Name("Living Off The Land")]
    public AchievementStateSetting livingOffLand = AchievementStateSetting.Locked;

    [Name("Natural Healer")]
    public AchievementStateSetting naturalHealer = AchievementStateSetting.Locked;

    [Name("Happy Harvester")]
    public AchievementStateSetting happyHarvester = AchievementStateSetting.Locked;

    [Name("Survival 1 Day")]
    public AchievementStateSetting survival1Day = AchievementStateSetting.Locked;

    [Name("Survival 100 Days")]
    public AchievementStateSetting survival100Days = AchievementStateSetting.Locked;

    [Name("Survival 500 Days")]
    public AchievementStateSetting survival500Days = AchievementStateSetting.Locked;

    [Name("Stone Age Sniper")]
    public AchievementStateSetting stoneAgeSniper = AchievementStateSetting.Locked;

    [Name("Skilled Survivor")]
    public AchievementStateSetting skilledSurvivor = AchievementStateSetting.Locked;

    [Name("Taste The Impossible")]
    public AchievementStateSetting tasteTheImpossible = AchievementStateSetting.Locked;

    [Name("Well Nourished")]
    public AchievementStateSetting wellNourished = AchievementStateSetting.Locked;

    [Name("Faithful Cartographer")]
    public AchievementStateSetting faithfulCartographer = AchievementStateSetting.Locked;

    [Name("Resolute Outfitter")]
    public AchievementStateSetting resoluteOutfitter = AchievementStateSetting.Locked;

    [Name("Penitent Scholar")]
    public AchievementStateSetting penitentScholar = AchievementStateSetting.Locked;

    [Name("Timberwolf Mountain")]
    public AchievementStateSetting timberwolfMountain = AchievementStateSetting.Locked;

    [Name("Desolation Point")]
    public AchievementStateSetting desolationPoint = AchievementStateSetting.Locked;

    [Name("Deep Forest")]
    public AchievementStateSetting deepForest = AchievementStateSetting.Locked;

    [Name("Episode 1 - Your Journey Begins")]
    public AchievementStateSetting ep1YourJourneyBegins = AchievementStateSetting.Locked;

    [Name("Episode 1 - Paradise Lost")]
    public AchievementStateSetting ep1ParadiseLost = AchievementStateSetting.Locked;

    [Name("Episode 1 - The Long Winter")]
    public AchievementStateSetting ep1TheLongWinter = AchievementStateSetting.Locked;

    [Name("Episode 1 - Losing A Child Is Like")]
    public AchievementStateSetting ep1LosingAChildIsLike = AchievementStateSetting.Locked;

    [Name("Episode 1 - Leaving The Old World Behind")]
    public AchievementStateSetting ep1LeavingTheOldWorldBehind = AchievementStateSetting.Locked;

    [Name("Episode 2 - The Old Trapper")]
    public AchievementStateSetting ep2TheOldTrapper = AchievementStateSetting.Locked;

    [Name("Episode 2 - Lights In The Sky")]
    public AchievementStateSetting ep2LightsInTheSky = AchievementStateSetting.Locked;

    [Name("Episode 2 - Graduation Day")]
    public AchievementStateSetting ep2GraduationDay = AchievementStateSetting.Locked;

    [Name("Episode 2 - Freight Train Of Hate And Hunger")]
    public AchievementStateSetting ep2FreightTrainOfHateAndHunger = AchievementStateSetting.Locked;

    [Name("Episode 2 - You Will Be With Her Soon")]
    public AchievementStateSetting ep2YouWillBeWithHerSoon = AchievementStateSetting.Locked;

    [Name("Milton Deposit Boxes")]
    public AchievementStateSetting smUnlockAllMiltonDepositBoxes = AchievementStateSetting.Locked;

    [Name("Forest Talker Caches")]
    public AchievementStateSetting smFoundAllForestTalkerCaches = AchievementStateSetting.Locked;

    [Name("Hidden Caches")]
    public AchievementStateSetting smFoundAllHiddenCaches = AchievementStateSetting.Locked;

    [Name("Challenge Mastery")]
    public AchievementStateSetting challengeMastery = AchievementStateSetting.Locked;

    [Name("Episode 3 - Had Barn Call")]
    public AchievementStateSetting ep3HadBarnCall = AchievementStateSetting.Locked;

    [Name("Episode 3 - Enter Crash Site")]
    public AchievementStateSetting ep3EnterCrashSite = AchievementStateSetting.Locked;

    [Name("Episode 3 - Rescued All Survivors")]
    public AchievementStateSetting ep3RescuedAllSurvivors = AchievementStateSetting.Locked;

    [Name("Episode 3 - Heard Mackenzie On Radio")]
    public AchievementStateSetting ep3HeardMackenzieOnRadio = AchievementStateSetting.Locked;

    [Name("Episode 3 - Completed")]
    public AchievementStateSetting ep3Completed = AchievementStateSetting.Locked;

    [Name("Tall Tales")]
    public AchievementStateSetting smTallTales = AchievementStateSetting.Locked;

    [Name("Pleasant Valley Collectibles")]
    public AchievementStateSetting smFoundAllPvCollectibles = AchievementStateSetting.Locked;

    [Name("There Will Be Blood")]
    public AchievementStateSetting thereWillBeBlood = AchievementStateSetting.Locked;

    [Name("Episode 4 - Welcome To The Shitshow")]
    public AchievementStateSetting ep4WelcomeToTheShitShow = AchievementStateSetting.Locked;

    [Name("Episode 4 - Just Like New")]
    public AchievementStateSetting ep4JustLikeNew = AchievementStateSetting.Locked;

    [Name("Episode 4 - Something Stinks")]
    public AchievementStateSetting ep4SomethingStinks = AchievementStateSetting.Locked;

    [Name("Episode 4 - Enemy For Life")]
    public AchievementStateSetting ep4EnemyForLife = AchievementStateSetting.Locked;

    [Name("Episode 4 - Leap Of Faith")]
    public AchievementStateSetting ep4LeapOfFaith = AchievementStateSetting.Locked;

    [Name("Episode 4 - Black Black Heart")]
    public AchievementStateSetting ep4BlackBlackHeart = AchievementStateSetting.Locked;

    [Name("Episode 4 - Hard Times")]
    public AchievementStateSetting ep4HardTimes = AchievementStateSetting.Locked;

    [Name("Episode 4 - No Half Measures")]
    public AchievementStateSetting ep4NoHalfMeasures = AchievementStateSetting.Locked;

    [Name("Something Wicked")]
    public AchievementStateSetting somethingWicked = AchievementStateSetting.Locked;

    [Name("Expert Angler")]
    public AchievementStateSetting expertAngler = AchievementStateSetting.Locked;

    [Name("Broken Body")]
    public AchievementStateSetting brokenBody = AchievementStateSetting.Locked;

    [Name("Tackle Box")]
    public AchievementStateSetting tackleBox = AchievementStateSetting.Locked;

    [Name("Thanks For The Memories")]
    public AchievementStateSetting thanksForTheMemories = AchievementStateSetting.Locked;

    [Name("Hotshot")]
    public AchievementStateSetting hotshot = AchievementStateSetting.Locked;

    [Name("Down Below")]
    public AchievementStateSetting downBelow = AchievementStateSetting.Locked;

    [Name("DLC 01 - Too Greedily Too Deep")]
    public AchievementStateSetting dlc01TooGreedilyTooDeep = AchievementStateSetting.Locked;

    [Name("DLC 01 - To The Teeth")]
    public AchievementStateSetting dlc01ToTheTeeth = AchievementStateSetting.Locked;

    [Name("DLC 01 - Tasting Menu")]
    public AchievementStateSetting dlc01TastingMenu = AchievementStateSetting.Locked;

    [Name("DLC 01 - Rudiger's Dream")]
    public AchievementStateSetting dlc01RudigersDream = AchievementStateSetting.Locked;

    [Name("DLC 01 - Something Warm To Drink")]
    public AchievementStateSetting dlc01SomethingWarmToDrink = AchievementStateSetting.Locked;

    [Name("DLC 01 - Quick Draw")]
    public AchievementStateSetting dlc01QuickDraw = AchievementStateSetting.Locked;

    [Name("DLC 01 - Exposure")]
    public AchievementStateSetting dlc01Exposure = AchievementStateSetting.Locked;

    [Name("DLC 01 - Shutter Bug")]
    public AchievementStateSetting dlc01ShutterBug = AchievementStateSetting.Locked;

    [Name("DLC 01 - On The Lookout")]
    public AchievementStateSetting dlc01OnTheLookout = AchievementStateSetting.Locked;

    [Name("DLC 01 - End Of The Earth")]
    public AchievementStateSetting dlc01EndOfTheEarth = AchievementStateSetting.Locked;

    [Name("DLC 01 - Goods And Services")]
    public AchievementStateSetting dlc01GoodAndServices = AchievementStateSetting.Locked;

    [Name("DLC 01 - Tough Enough")]
    public AchievementStateSetting dlc01ToughEnough = AchievementStateSetting.Locked;

    [Name("Episode 5 - Quarantine")]
    public AchievementStateSetting ep5Quarantine = AchievementStateSetting.Locked;

    [Name("Episode 5 - Search Party")]
    public AchievementStateSetting ep5SearchParty = AchievementStateSetting.Locked;

    [Name("Episode 5 - To The Bone")]
    public AchievementStateSetting ep5ToTheBone = AchievementStateSetting.Locked;

    [Name("Episode 5 - Adrift")]
    public AchievementStateSetting ep5Adrift = AchievementStateSetting.Locked;

    [Name("Episode 5 - Dead Wake")]
    public AchievementStateSetting ep5DeadWake = AchievementStateSetting.Locked;

    [Name("Episode 5 - The Hard Sciences")]
    public AchievementStateSetting ep5TheHardSciences = AchievementStateSetting.Locked;

    [Name("Episode 5 - Song Of The Earth")]
    public AchievementStateSetting ep5SongOfTheEarth = AchievementStateSetting.Locked;

    [Name("Episode 5 - Wild At Heart")]
    public AchievementStateSetting ep5WildAtHeart = AchievementStateSetting.Locked;

    [Name("Episode 5 - Finely Tuned")]
    public AchievementStateSetting ep5FinelyTuned = AchievementStateSetting.Locked;

    [Name("Episode 5 - Bending The Rail")]
    public AchievementStateSetting ep5BendingTheRail = AchievementStateSetting.Locked;

    [Name("Episode 5 - The Last Light")]
    public AchievementStateSetting ep5TheLastLight = AchievementStateSetting.Locked;

    [Name("Episode 5 - The New World")]
    public AchievementStateSetting ep5TheNewWorld = AchievementStateSetting.Locked;

    protected override void OnConfirm()
    {
        var selectedAction = action;
        AchievementStateService.Apply(this, selectedAction);
        action = AchievementSettingsAction.ApplyListedStates;
        base.OnConfirm();
        RefreshGUI();
    }

    internal AchievementStateSetting GetState(string fieldName)
    {
        return stateFieldsByName.TryGetValue(fieldName, out var field)
            ? (AchievementStateSetting)field.GetValue(this)
            : AchievementStateSetting.Locked;
    }

    internal void SetState(string fieldName, AchievementStateSetting state)
    {
        if (stateFieldsByName.TryGetValue(fieldName, out var field))
        {
            field.SetValue(this, state);
        }
    }

    internal void SetAll(AchievementStateSetting state)
    {
        foreach (var binding in AchievementCatalog.Bindings)
        {
            SetState(binding.FieldName, state);
        }
    }

    private static Dictionary<string, FieldInfo> CreateStateFieldsByName()
    {
        var fieldsByName = new Dictionary<string, FieldInfo>();

        foreach (var field in typeof(AchievementUnlockerSettings).GetFields(BindingFlags.Instance | BindingFlags.Public))
        {
            if (field.FieldType == typeof(AchievementStateSetting))
            {
                fieldsByName[field.Name] = field;
            }
        }

        return fieldsByName;
    }
}

internal enum AchievementSettingsAction
{
    ApplyListedStates,
    LockAll,
    UnlockAll,
    RefreshFromSteam
}

internal enum AchievementStateSetting
{
    Locked,
    Unlocked
}