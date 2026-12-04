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
using SquadTactics;


namespace SoD_UITweaks
{
    [BepInPlugin("com.h8ppy.SoDUITweaks", "UITweaks", "1.0.1")]
    [BepInDependency("com.aidanamite.ConfigTweaks")] // Get: https://github.com/Aidanamite/ConfigTweaks
    [BepInIncompatibility("com.h8ppy.SoDRescaleUI")] // Because I decided to change the name.
    public class Main : BaseUnityPlugin
    {
        internal static BepInEx.Logging.ManualLogSource BepLogger;

        #region UI Instances
        //  ========================== UI Instances ==========================
        internal static UICursorManager cursorManager;
        internal static UIGenericDB genericDB;
        internal static KAUIGenericDB kaGenericDB;
        internal static UiToolbar toolbar;
        internal static UiAvatarControls avatarControls;
        internal static UiOptions options;
        internal static UiSquadTacticsHUD squadTacticsHUD;
        //  ========================== UI Instances ==========================
        #endregion

        #region Configuration
        // ========================== Configuration ==========================
        // UI Scaling
        [ConfigField]
        public static bool EnableRescale = true;
        [ConfigField(Description = "How large or small the cursor is. Based on a multiplier, lower is smaller.")]
        public static float CursorScaleFactor = 1f;
        [ConfigField(Description = "How large or small popups are (Daily Rewards, Connection Notifications, etc.). Based on a multiplier, lower is smaller.")]
        public static float PopupScaleFactor = 1f;
        [ConfigField(Description = "The scale of Gameplay UI (Dragon Tactics, Toolbar, General Gameplay, etc.). Based on a multiplier, lower is smaller.")]
        public static float GameplayUIScaleFactor = 1f;

        // UI Fixes
        [ConfigField(Description = "Certain elements may be visible within the options menu which could potentially break your game. This option fixes them. Recommended to be enabled!")]
        public static bool FixOptionsMenu = true;
        [ConfigField(Description = "Fixes certain elements within Dragon Tactics (internally, SquadTacticsHUD) and scaling. Recommended to be enabled!")]
        public static bool FixSquadTacticsHUD = true;
        [ConfigField(Description = "Readjusts the offsets of elements within the UI to make it scale correctly. Disabling this gives a letterboxing-like effect" )]
        public static bool SquadTacticFixes_RecalculateOffsets = true;


        // ========================== Configuration ==========================
        #endregion

        public void Awake()
        {
            Logger.LogInfo("UITweaks: Awoken.");
            BepLogger = Logger;

            Config.ConfigReloaded += (x, y) =>
            {
                Logger.LogInfo("UITweaks: Configuration was reloaded!");
                if (EnableRescale)
                {
                    // Basic Scaling
                    if (cursorManager != null) cursorManager.pScaleFactor = CursorScaleFactor;
                    if (genericDB != null) genericDB.pScaleFactor = PopupScaleFactor;
                    if (kaGenericDB != null) kaGenericDB.transform.GetChild(0).SetLocalScale(PopupScaleFactor);

                    // Gameplay UI Scaling
                    if (toolbar != null) toolbar.transform.SetLocalScaleForChildren(GameplayUIScaleFactor);
                    if (avatarControls != null) avatarControls.transform.SetLocalScaleForChildren(GameplayUIScaleFactor);
                    if (options != null) options.transform.SetLocalScaleForChildren(GameplayUIScaleFactor);
                    if (squadTacticsHUD != null) squadTacticsHUD.transform.SetLocalScaleForChildren(GameplayUIScaleFactor);
                }
            };

            Harmony harmony = new Harmony("com.H8PPY.SoDRescaleUI");
            harmony.PatchAll();

            Logger.LogInfo("UITweaks: Harmony patches applied!");
        }

        public void OnFixedUpdate()
        {
            // For some reason, 
        }
    }
}
