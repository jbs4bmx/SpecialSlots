using System;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using UnityEngine;

namespace VersionChecker
{
    [AttributeUsage(AttributeTargets.Assembly, AllowMultiple = false)]
    public class TarkovVersion : Attribute
    {
        private readonly int version;
        public TarkovVersion() : this(0) { }
        public TarkovVersion(int version)
        {
            this.version = version;
        }

        public static int BuildVersion
        {
            get
            {
                return Assembly.GetExecutingAssembly()
                    .GetCustomAttributes(typeof(TarkovVersion), false)
                    ?.Cast<TarkovVersion>()?.FirstOrDefault()?.version ?? 0;
            }
        }

        public static bool CheckEftVersion(ManualLogSource Logger, BepInPlugin metadata, ConfigFile? Config = null)
        {
            int currentVersion = FileVersionInfo.GetVersionInfo(Environment.ProcessPath).FilePrivatePart;
            int buildVersion = BuildVersion;
            if (currentVersion != buildVersion)
            {
                string pluginName = metadata != null ? metadata.Name : "SpecialSlots";
                string pluginVer = metadata != null ? metadata.Version.ToString() : "5.0.0";
                string errorMessage = $"ERROR: This version of {pluginName} v{pluginVer} was built for Tarkov {buildVersion}, but you are running {currentVersion}. Please download the correct plugin version.";
                Logger.LogError(errorMessage);

                if (Config != null)
                {
                    Config.Bind("", "TarkovVersion", "", new ConfigDescription(
                        errorMessage, null, new ConfigurationManagerAttributes
                        {
                            CustomDrawer = ErrorLabelDrawer,
                            ReadOnly = true,
                            HideDefaultButton = true,
                            HideSettingName = true,
                            Category = null
                        }
                    ));
                }
                return false;
            }

            return true;
        }

        static void ErrorLabelDrawer(ConfigEntryBase entry)
        {
            GUIStyle styleNormal = new GUIStyle(GUI.skin.label);
            styleNormal.wordWrap = true;
            styleNormal.stretchWidth = true;

            GUIStyle styleError = new GUIStyle(GUI.skin.label);
            styleError.stretchWidth = true;
            styleError.alignment = TextAnchor.MiddleCenter;
            styleError.normal.textColor = Color.red;
            styleError.fontStyle = FontStyle.Bold;

            GUILayout.BeginVertical();
            GUILayout.Label(entry.Description.Description, styleNormal, new GUILayoutOption[] { GUILayout.ExpandWidth(true) });
            GUILayout.Label("Plugin has been disabled!", styleError, new GUILayoutOption[] { GUILayout.ExpandWidth(true) });
            GUILayout.EndVertical();
        }
    }
}