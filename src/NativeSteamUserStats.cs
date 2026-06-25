using System;
using System.IO;
using System.Runtime.InteropServices;

namespace AchievementUnlocker;

internal sealed class NativeSteamUserStats
{
    private readonly IntPtr userStatsPointer;
    private readonly SteamUserStatsBooleanFunction requestCurrentStats;
    private readonly SteamUserStatsGetAchievementFunction getAchievement;
    private readonly SteamUserStatsStringFunction setAchievement;
    private readonly SteamUserStatsStringFunction clearAchievement;
    private readonly SteamUserStatsBooleanFunction storeStats;

    private NativeSteamUserStats(
        IntPtr userStatsPointer,
        SteamUserStatsBooleanFunction requestCurrentStats,
        SteamUserStatsGetAchievementFunction getAchievement,
        SteamUserStatsStringFunction setAchievement,
        SteamUserStatsStringFunction clearAchievement,
        SteamUserStatsBooleanFunction storeStats)
    {
        this.userStatsPointer = userStatsPointer;
        this.requestCurrentStats = requestCurrentStats;
        this.getAchievement = getAchievement;
        this.setAchievement = setAchievement;
        this.clearAchievement = clearAchievement;
        this.storeStats = storeStats;
    }

    internal bool IsReady =>
        userStatsPointer != IntPtr.Zero &&
        requestCurrentStats != null &&
        getAchievement != null &&
        setAchievement != null &&
        clearAchievement != null &&
        storeStats != null;

    internal static bool TryCreate(out NativeSteamUserStats steamUserStats, out string failureReason)
    {
        steamUserStats = null;
        failureReason = string.Empty;

        if (!TryLoadSteamApiModule(out var moduleHandle))
        {
            failureReason = "Steam API module was not available.";
            return false;
        }

        var accessor = ResolveAccessor(moduleHandle);

        if (accessor == null)
        {
            failureReason = "Steam user stats accessor was not available.";
            return false;
        }

        IntPtr userStatsPointer;

        try
        {
            userStatsPointer = accessor();
        }
        catch
        {
            failureReason = "Steam user stats accessor failed.";
            return false;
        }

        if (userStatsPointer == IntPtr.Zero)
        {
            failureReason = "Steam user stats pointer was not available.";
            return false;
        }

        if (!TryResolveRequiredDelegate(moduleHandle, "SteamAPI_ISteamUserStats_RequestCurrentStats", "Steam current stats function was not available.", out SteamUserStatsBooleanFunction requestCurrentStats, out failureReason))
        {
            return false;
        }

        if (!TryResolveRequiredDelegate(moduleHandle, "SteamAPI_ISteamUserStats_GetAchievement", "Steam achievement read function was not available.", out SteamUserStatsGetAchievementFunction getAchievement, out failureReason))
        {
            return false;
        }

        if (!TryResolveRequiredDelegate(moduleHandle, "SteamAPI_ISteamUserStats_SetAchievement", "Steam achievement unlock function was not available.", out SteamUserStatsStringFunction setAchievement, out failureReason))
        {
            return false;
        }

        if (!TryResolveRequiredDelegate(moduleHandle, "SteamAPI_ISteamUserStats_ClearAchievement", "Steam achievement lock function was not available.", out SteamUserStatsStringFunction clearAchievement, out failureReason))
        {
            return false;
        }

        if (!TryResolveRequiredDelegate(moduleHandle, "SteamAPI_ISteamUserStats_StoreStats", "Steam stats storage function was not available.", out SteamUserStatsBooleanFunction storeStats, out failureReason))
        {
            return false;
        }

        steamUserStats = new NativeSteamUserStats(
            userStatsPointer,
            requestCurrentStats,
            getAchievement,
            setAchievement,
            clearAchievement,
            storeStats);

        return true;
    }

    internal bool RequestCurrentStats()
    {
        if (!IsReady)
        {
            return false;
        }

        try
        {
            return requestCurrentStats(userStatsPointer);
        }
        catch
        {
            return false;
        }
    }

    internal bool TryGetAchievement(string apiName, out bool unlocked)
    {
        unlocked = false;

        if (!IsReady || string.IsNullOrWhiteSpace(apiName))
        {
            return false;
        }

        try
        {
            return getAchievement(userStatsPointer, apiName, out unlocked);
        }
        catch
        {
            unlocked = false;
            return false;
        }
    }

    internal bool SetAchievement(string apiName)
    {
        if (!IsReady || string.IsNullOrWhiteSpace(apiName))
        {
            return false;
        }

        try
        {
            return setAchievement(userStatsPointer, apiName);
        }
        catch
        {
            return false;
        }
    }

    internal bool ClearAchievement(string apiName)
    {
        if (!IsReady || string.IsNullOrWhiteSpace(apiName))
        {
            return false;
        }

        try
        {
            return clearAchievement(userStatsPointer, apiName);
        }
        catch
        {
            return false;
        }
    }

    internal bool StoreStats()
    {
        if (!IsReady)
        {
            return false;
        }

        try
        {
            return storeStats(userStatsPointer);
        }
        catch
        {
            return false;
        }
    }

    private static bool TryLoadSteamApiModule(out IntPtr moduleHandle)
    {
        var candidates = new[]
        {
            Path.Combine(AppContext.BaseDirectory, "steam_api64.dll"),
            Path.Combine(Directory.GetCurrentDirectory(), "steam_api64.dll"),
            "steam_api64.dll",
            "steam_api64"
        };

        foreach (var candidate in candidates)
        {
            if (TryLoadSteamApiModuleCandidate(candidate, out moduleHandle))
            {
                return true;
            }
        }

        moduleHandle = IntPtr.Zero;
        return false;
    }

    private static bool TryLoadSteamApiModuleCandidate(string candidate, out IntPtr moduleHandle)
    {
        try
        {
            return NativeLibrary.TryLoad(candidate, out moduleHandle);
        }
        catch
        {
            moduleHandle = IntPtr.Zero;
            return false;
        }
    }

    private static SteamUserStatsAccessorFunction ResolveAccessor(IntPtr moduleHandle)
    {
        var names = new[]
        {
            "SteamAPI_SteamUserStats_v012",
            "SteamAPI_SteamUserStats_v011",
            "SteamAPI_SteamUserStats_v010",
            "SteamAPI_SteamUserStats_v009",
            "SteamAPI_SteamUserStats_v008",
            "SteamAPI_SteamUserStats_v007",
            "SteamAPI_SteamUserStats"
        };

        foreach (var name in names)
        {
            var function = ResolveDelegate<SteamUserStatsAccessorFunction>(moduleHandle, name);

            if (function != null)
            {
                return function;
            }
        }

        return null;
    }

    private static bool TryResolveRequiredDelegate<T>(
        IntPtr moduleHandle,
        string exportName,
        string unavailableMessage,
        out T function,
        out string failureReason) where T : Delegate
    {
        function = ResolveDelegate<T>(moduleHandle, exportName);

        if (function != null)
        {
            failureReason = string.Empty;
            return true;
        }

        failureReason = unavailableMessage;
        return false;
    }

    private static T ResolveDelegate<T>(IntPtr moduleHandle, string exportName) where T : Delegate
    {
        if (moduleHandle == IntPtr.Zero)
        {
            return null;
        }

        try
        {
            if (!NativeLibrary.TryGetExport(moduleHandle, exportName, out var exportPointer))
            {
                return null;
            }

            return Marshal.GetDelegateForFunctionPointer<T>(exportPointer);
        }
        catch
        {
            return null;
        }
    }

    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    private delegate IntPtr SteamUserStatsAccessorFunction();

    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    [return: MarshalAs(UnmanagedType.I1)]
    private delegate bool SteamUserStatsBooleanFunction(IntPtr instance);

    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    [return: MarshalAs(UnmanagedType.I1)]
    private delegate bool SteamUserStatsStringFunction(IntPtr instance, [MarshalAs(UnmanagedType.LPStr)] string name);

    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    [return: MarshalAs(UnmanagedType.I1)]
    private delegate bool SteamUserStatsGetAchievementFunction(IntPtr instance, [MarshalAs(UnmanagedType.LPStr)] string name, [MarshalAs(UnmanagedType.I1)] out bool achieved);
}