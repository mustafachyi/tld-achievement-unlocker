using System;
using Il2Cpp;
using Il2CppInterop.Runtime;

namespace AchievementUnlocker;

internal static class AchievementStateService
{
    private static readonly Action<string> emptyLogMessage = _ => { };

    private static Action<string> logMessage = emptyLogMessage;
    private static NativeSteamUserStats steam;
    private static AchievementBridgeState state = AchievementBridgeState.NotInitialized;
    private static bool refreshedSettingsAfterReady;

    internal static void Initialize(Action<string> logger)
    {
        logMessage = logger ?? emptyLogMessage;
        steam = null;
        state = AchievementBridgeState.WaitingForGamePlatform;
        refreshedSettingsAfterReady = false;
    }

    internal static void Update(AchievementUnlockerSettings settings)
    {
        if (state != AchievementBridgeState.WaitingForGamePlatform)
        {
            return;
        }

        if (!IsGameAchievementPlatformReady())
        {
            return;
        }

        BindNativeSteam(settings);
    }

    internal static void Apply(AchievementUnlockerSettings settings, AchievementSettingsAction action)
    {
        switch (action)
        {
            case AchievementSettingsAction.RefreshFromSteam:
                RefreshSettingsFromSteam(settings);
                return;
            case AchievementSettingsAction.LockAll:
                LockAll(settings);
                return;
            case AchievementSettingsAction.UnlockAll:
                UnlockAll(settings);
                return;
            default:
                ApplyListedStates(settings);
                return;
        }
    }

    internal static void RefreshSettingsFromSteam(AchievementUnlockerSettings settings)
    {
        if (!EnsureNativeSteamReady(settings))
        {
            logMessage("Achievement controls are not ready.");
            return;
        }

        var readCount = SynchronizeSettingsFromSteam(settings);
        logMessage($"Achievement states refreshed. Read={readCount}.");
    }

    private static void BindNativeSteam(AchievementUnlockerSettings settings)
    {
        state = AchievementBridgeState.BindingNativeSteam;

        if (!NativeSteamUserStats.TryCreate(out var nativeSteamUserStats, out var failureReason))
        {
            steam = null;
            state = AchievementBridgeState.Failed;
            logMessage($"Achievement controls unavailable. {failureReason}");
            return;
        }

        steam = nativeSteamUserStats;

        if (!steam.RequestCurrentStats())
        {
            steam = null;
            state = AchievementBridgeState.Failed;
            logMessage("Achievement controls unavailable. Steam current stats request failed.");
            return;
        }

        state = AchievementBridgeState.Ready;
        logMessage("Achievement controls ready.");

        if (!refreshedSettingsAfterReady)
        {
            refreshedSettingsAfterReady = true;
            SynchronizeSettingsFromSteam(settings);
        }
    }

    private static void LockAll(AchievementUnlockerSettings settings)
    {
        if (!IsGameAchievementPlatformReady())
        {
            logMessage("Lock all skipped. Achievement platform is not ready.");
            return;
        }

        try
        {
            SteamAchievementPlatform.ResetAllAchievements();
            RefreshGameAchievementPlatform();
            settings.SetAll(AchievementStateSetting.Locked);
            settings.RefreshGUI();
            logMessage("All achievements locked.");
        }
        catch (Exception exception)
        {
            logMessage($"Lock all failed. {exception.Message}");
        }
    }

    private static void UnlockAll(AchievementUnlockerSettings settings)
    {
        if (!IsGameAchievementPlatformReady())
        {
            logMessage("Unlock all skipped. Achievement platform is not ready.");
            return;
        }

        var changed = 0;
        var failed = 0;

        foreach (var binding in AchievementCatalog.Bindings)
        {
            try
            {
                AchievementManager.UnlockAchievement(binding.Achievement);
                changed++;
            }
            catch
            {
                failed++;
            }
        }

        if (IsNativeSteamReady())
        {
            steam.StoreStats();
            steam.RequestCurrentStats();
        }

        RefreshGameAchievementPlatform();
        settings.SetAll(AchievementStateSetting.Unlocked);
        settings.RefreshGUI();
        logMessage($"All achievements unlocked. Changed={changed}, Failed={failed}.");
    }

    private static void ApplyListedStates(AchievementUnlockerSettings settings)
    {
        if (!EnsureNativeSteamReady(settings))
        {
            logMessage("Apply listed states skipped. Achievement controls are not ready.");
            return;
        }

        steam.RequestCurrentStats();

        var changed = 0;
        var skipped = 0;
        var failed = 0;

        foreach (var binding in AchievementCatalog.Bindings)
        {
            var targetUnlocked = settings.GetState(binding.FieldName) == AchievementStateSetting.Unlocked;

            if (steam.TryGetAchievement(binding.ApiName, out var currentUnlocked) && currentUnlocked == targetUnlocked)
            {
                skipped++;
                continue;
            }

            var success = targetUnlocked
                ? steam.SetAchievement(binding.ApiName)
                : steam.ClearAchievement(binding.ApiName);

            if (success)
            {
                changed++;
                continue;
            }

            failed++;
        }

        var stored = changed == 0 || steam.StoreStats();

        if (stored)
        {
            steam.RequestCurrentStats();
            RefreshGameAchievementPlatform();
            SynchronizeSettingsFromSteam(settings);
        }

        logMessage($"Achievement states applied. Changed={changed}, Skipped={skipped}, Failed={failed}, Stored={stored}.");
    }

    private static int SynchronizeSettingsFromSteam(AchievementUnlockerSettings settings)
    {
        if (!IsNativeSteamReady())
        {
            return 0;
        }

        steam.RequestCurrentStats();

        var readCount = 0;

        foreach (var binding in AchievementCatalog.Bindings)
        {
            if (!steam.TryGetAchievement(binding.ApiName, out var unlocked))
            {
                continue;
            }

            settings.SetState(binding.FieldName, unlocked ? AchievementStateSetting.Unlocked : AchievementStateSetting.Locked);
            readCount++;
        }

        settings.RefreshGUI();
        return readCount;
    }

    private static bool EnsureNativeSteamReady(AchievementUnlockerSettings settings)
    {
        if (IsNativeSteamReady())
        {
            return true;
        }

        if (state == AchievementBridgeState.WaitingForGamePlatform && IsGameAchievementPlatformReady())
        {
            BindNativeSteam(settings);
        }

        return IsNativeSteamReady();
    }

    private static bool IsNativeSteamReady()
    {
        return state == AchievementBridgeState.Ready && steam != null && steam.IsReady;
    }

    private static bool IsGameAchievementPlatformReady()
    {
        try
        {
            if (!AchievementPlatformManager.AchievementsEnabledOnThisPlatform)
            {
                return false;
            }

            if (!AchievementPlatformManager.IsFullyOperational)
            {
                return false;
            }

            return TryGetSteamPlatform(out _);
        }
        catch
        {
            return false;
        }
    }

    private static bool RefreshGameAchievementPlatform()
    {
        try
        {
            if (!TryGetSteamPlatform(out var steamPlatform))
            {
                return false;
            }

            steamPlatform.RequestStatsAndAchievements();
            return true;
        }
        catch
        {
            return false;
        }
    }

    private static bool TryGetSteamPlatform(out SteamAchievementPlatform steamPlatform)
    {
        steamPlatform = null;

        try
        {
            var platform = AchievementPlatformManager.s_AchievementPlatform;

            if (platform == null)
            {
                return false;
            }

            var pointer = IL2CPP.Il2CppObjectBaseToPtr(platform);

            if (pointer == IntPtr.Zero)
            {
                return false;
            }

            steamPlatform = new SteamAchievementPlatform(pointer);
            return true;
        }
        catch
        {
            return false;
        }
    }

    private enum AchievementBridgeState
    {
        NotInitialized,
        WaitingForGamePlatform,
        BindingNativeSteam,
        Ready,
        Failed
    }
}