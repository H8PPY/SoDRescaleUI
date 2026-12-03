using BepInEx;
using HarmonyLib;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ConfigTweaks;
using JSGames.UI;
using UnityEngine;


namespace SoD_RescaleUI
{
    [BepInPlugin("com.h8ppy.SoDRescaleUI", "RescaleUI", "1.0.0")]
    [BepInDependency("com.aidanamite.ConfigTweaks")] // Get: https://github.com/Aidanamite/ConfigTweaks
    public class Main : BaseUnityPlugin
    {
        internal static BepInEx.Logging.ManualLogSource BepLogger;

        #region UI Instances
        //  ========================== UI Instances ==========================
        internal static UICursorManager cursorManager;
        internal static UIGenericDB genericDB;
        internal static UiToolbar toolbar;
        internal static UiAvatarControls avatarControls;
        //internal static UiChatHistory chatHistory;
        internal static UiOptions options;
        //  ========================== UI Instances ==========================
        #endregion

        #region Configuration
        // ========================== Configuration ==========================
        [ConfigField]
        public static bool EnableRescale = true;
        [ConfigField]
        public static float CursorScaleFactor = 1.234286f;
        [ConfigField]
        public static float PopupScaleFactor = 1.234286f;
        [ConfigField]
        public static float GameplayUIScaleFactor = 1f;
        [ConfigField]
        public static float ChatboxUIScaleFactor = 0.6f; // Modified for QoL. (Default: 1f)
        // ========================== Configuration ==========================
        #endregion

        public void Awake()
        {
            Logger.LogInfo("RescaleUI: Awoken.");
            BepLogger = Logger;

            Config.ConfigReloaded += (x, y) =>
            {
                Logger.LogInfo("RescaleUI: Configuration was reloaded!");
                if (EnableRescale)
                {
                    // Basic Scaling
                    if (cursorManager != null) cursorManager.pScaleFactor = CursorScaleFactor;
                    if (genericDB != null) genericDB.pScaleFactor = PopupScaleFactor;

                    // Gameplay UI Scaling
                    if (toolbar != null) toolbar.transform.SetLocalScaleForChildren(GameplayUIScaleFactor);
                    if (avatarControls != null) avatarControls.transform.SetLocalScaleForChildren(GameplayUIScaleFactor);
                    //if (chatHistory != null) chatHistory.transform.SetLocalScaleForChildren(GameplayUIScaleFactor);
                    if (options != null) options.transform.SetLocalScaleForChildren(GameplayUIScaleFactor);
                }
            };

            Harmony harmony = new Harmony("com.H8PPY.SoDRescaleUI");
            harmony.PatchAll();

            Logger.LogInfo("RescaleUI: Harmony patches applied!");
        }
    }
}
