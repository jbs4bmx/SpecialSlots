using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using BepInEx.Unity.IL2CPP;
using EFT;
using Il2CppInterop.Runtime.Injection;
using SpecialSlots_Client.Utilities;
using UnityEngine;
using VersionChecker;

[assembly: TarkovVersion(48982)]

namespace SpecialSlots_Client
{
    [BepInPlugin("com.jbs4bmx.specialslots", "SpecialSlots", "5.0.0")]
    [BepInDependency("com.sptushonka.core", "~5.0.0")]
    public class SlotsPlugin : BasePlugin
    {
        public static SlotsPlugin Instance { get; private set; }
        public ConfigEntry<bool> Enable { get; private set; }
        public ConfigEntry<int> FramesToWait { get; private set; }

        internal static ManualLogSource? Logger { get; set; }

        internal static bool IsRaid(GameWorld gameWorld)
        {
            return gameWorld != null && (Comfort.Common.Singleton<IBotGame>.Instantiated
                || (gameWorld.TryCast<HideoutGameWorld>() == null && gameWorld.TryCast<NarrateGameWorld>() == null));
        }

        public override void Load()
        {
            Logger = Log;

            // Verify EFT version is correct.
            if (!TarkovVersion.CheckEftVersion(Logger, MetadataHelper.GetMetadata(this), Config))
            {
                return;
            }

            SlotsPlugin.Instance = this;
            ClassInjector.RegisterTypeInIl2Cpp<SlotsBehaviour>();

            Enable = Config.Bind<bool>(
                "General",
                "Enable",
                true,
                new ConfigDescription
                (
                    "Enable or disable this service.",
                    null,
                    new ConfigurationManagerAttributes
                    {
                        Order = 2,
                    }
                )
            );
            FramesToWait = Config.Bind<int>(
                "General",
                "Frames To Wait",
                1,
                new ConfigDescription
                (
                    "Time (in seconds) to wait before the service processes.",
                    null,
                    new ConfigurationManagerAttributes
                    {
                        Order = 1,
                    }
                )
            );

            new SlotItemViewPatch().Enable();
        }
    }

    public class SlotsBehaviour : MonoBehaviour
    {
        private sealed class ScheduledAction
        {
            public ScheduledAction(Action callback, int framesRemaining)
            {
                Callback = callback;
                FramesRemaining = framesRemaining;
            }

            public Action Callback { get; }
            public int FramesRemaining { get; set; }
        }

        private readonly List<ScheduledAction> _scheduledActions = new();

        public SlotsBehaviour(IntPtr ptr) : base(ptr) { }

        public void Schedule(Action callback, int framesToWait)
        {
            _scheduledActions.Add(new ScheduledAction(callback, framesToWait));
        }

        private void Update()
        {
            for (var i = _scheduledActions.Count - 1; i >= 0; i--)
            {
                var scheduledAction = _scheduledActions[i];
                scheduledAction.FramesRemaining--;
                if (scheduledAction.FramesRemaining <= 0)
                {
                    _scheduledActions.RemoveAt(i);
                    scheduledAction.Callback();
                }
            }
        }
    }
}
