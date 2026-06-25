using MelonLoader;
using ModSettings;

[assembly: MelonInfo(typeof(AchievementUnlocker.AchievementUnlockerMod), "Achievement Unlocker", "1.0.0", "mustafachyi")]
[assembly: MelonGame("Hinterland", "TheLongDark")]

namespace AchievementUnlocker;

public sealed class AchievementUnlockerMod : MelonMod
{
    public override void OnInitializeMelon()
    {
        AchievementStateService.Initialize(message => LoggerInstance.Msg(message));
        AchievementUnlockerSettings.Instance.AddToModSettings("Achievement Unlocker", MenuType.Both);
        LoggerInstance.Msg("Achievement Unlocker loaded.");
    }

    public override void OnUpdate()
    {
        AchievementStateService.Update(AchievementUnlockerSettings.Instance);
    }
}