using System;
using System.Reflection;
using HarmonyLib;
using UnityEngine;
using Object = UnityEngine.Object;

namespace WaitHoldUp.Patches;

[HarmonyPatch]
internal class AudioTimeSyncControllerPatch
{
    // public [PublicAPI] static property, true while a BeatLeader replay is running
    private static readonly MethodInfo? BeatLeaderIsStartedAsReplay =
        Find("BeatLeader.Replayer.ReplayerLauncher", type => AccessTools.PropertyGetter(type, "IsStartedAsReplay"));

    // ScoreSaber keeps this method under its old name for compatibility with Camera2 and BeatLeader;
    // it returns false while a ScoreSaber replay is playing
    private static readonly MethodInfo? ScoreSaberHmdUnmountedPrefix =
        Find("ScoreSaber.Core.ReplaySystem.HarmonyPatches.PatchHandleHMDUnmounted", type => AccessTools.Method(type, "Prefix"));

    // AccessTools' "Type:Member" overloads throw a NullReferenceException in this Harmony version when the type is
    // missing (BeatLeader or ScoreSaber not installed), which broke this whole patch; look the type up first
    private static MethodInfo? Find(string typeName, Func<Type, MethodInfo?> member)
    {
        var type = AccessTools.TypeByName(typeName);
        return type == null ? null : member(type);
    }

    [HarmonyPatch(typeof(AudioTimeSyncController), "StartSong")]
    // ReSharper disable once InconsistentNaming
    internal static void Postfix()
    {
        // multiplayer also starts the song through AudioTimeSyncController, but it can't be paused
        if (Object.FindFirstObjectByType<MultiplayerController>() != null)
        {
            Plugin.Log.Info("MultiplayerController found, not pausing in multiplayer");
            return;
        }

        if (FpfcState.Enabled)
        {
            Plugin.Log.Info("FPFC is enabled, not pausing");
            return;
        }

        if (Invoke(BeatLeaderIsStartedAsReplay) is true)
        {
            Plugin.Log.Info("BeatLeader replay is running, not pausing");
            return;
        }

        if (Invoke(ScoreSaberHmdUnmountedPrefix) is false)
        {
            Plugin.Log.Info("ScoreSaber replay is running, not pausing");
            return;
        }

        var pauseController = Object.FindFirstObjectByType<PauseController>();
        if (pauseController != null)
        {
            pauseController.Pause();
        }
    }

    private static object? Invoke(MethodInfo? method)
    {
        if (method == null)
        {
            return null;
        }

        try
        {
            return method.Invoke(null, null);
        }
        catch (Exception e)
        {
            Plugin.Log.Warn($"Failed to invoke {method.DeclaringType?.FullName}.{method.Name}: {e.Message}");
            return null;
        }
    }
}