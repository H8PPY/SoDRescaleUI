using JSGames.UI;
using SoD_UITweaks.Tweaks;
using SquadTactics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

// Note: This (likely) isn't the most optimal way to do this. I only spent less than a day reviewing how UI worked.
// If you have ideas on improving this, let me know on SoDOff. (@H88PPY on Discord)

namespace SoD_UITweaks
{
    #region Basic Tweaks
    // For this one, it was extremely simple to scale.
    // Might be broken on resolutions other than 1920x1080! (Didn't test)
    [HarmonyLib.HarmonyPatch(typeof(UICursorManager), "Start")]
    public static class UICursorManagerRescale
    {
        [HarmonyLib.HarmonyPostfix]
        static void Postfix(UICursorManager __instance)
        {
            Main.BepLogger.LogInfo("UITweaks: UICursorManager.Start() called");
            __instance.pScaleFactor = Main.CursorScaleFactor;

            Main.cursorManager = __instance;
        }
    }

    [HarmonyLib.HarmonyPatch(typeof(UIGenericDB), "Start")]
    public static class UIGenericDBRescale
    {
        [HarmonyLib.HarmonyPostfix]
        static void Postfix(UIGenericDB __instance)
        {
            Main.BepLogger.LogInfo("UITweaks: UIGenericDB.Start() called");
            __instance.pScaleFactor = Main.PopupScaleFactor;

            Main.genericDB = __instance;
        }
    }

    [HarmonyLib.HarmonyPatch(typeof(KAUIGenericDB), "Start")]
    public static class KAUIGenericDBRescale
    {
        [HarmonyLib.HarmonyPostfix]
        static void Postfix(KAUIGenericDB __instance)
        {
            Main.BepLogger.LogInfo("UITweaks: KAUIGenericDB.Start() called");
            __instance.transform.GetChild(0).SetLocalScale(Main.PopupScaleFactor);
            UIFixes.FixSquadTacticsHUD(__instance);

            Main.kaGenericDB = __instance;
        }
    }
    #endregion


    #region Gameplay UI Tweaks
    // Holds the gameplay&visual elements (viking health & dragon health, shop buttons, etc)
    // Scaled differently, using localScale instead of pScaleFactor.
    [HarmonyLib.HarmonyPatch(typeof(UiToolbar), "Initialize")]
    public static class UIToolbarRescale
    {
        [HarmonyLib.HarmonyPostfix]
        static void Postfix(UiToolbar __instance)
        {
            Main.BepLogger.LogInfo("UITweaks: UiToolbar.Initialize() called");
            __instance.transform.SetLocalScaleForChildren(Main.GameplayUIScaleFactor);

            Main.toolbar = __instance;
        }
    }

    [HarmonyLib.HarmonyPatch(typeof(UiAvatarControls), "Init")]
    public static class UiAvatarControlsRescale
    {
        [HarmonyLib.HarmonyPostfix]
        static void Postfix(UiAvatarControls __instance)
        {
            Main.BepLogger.LogInfo("UITweaks: UiAvatarControls.Init() called");
            __instance.transform.SetLocalScaleForChildren(Main.GameplayUIScaleFactor);

            Main.avatarControls = __instance;
        }
    }

    // TODO: Change the hud to make it work properly, also remove debug elements.
    // This hud scales, really weirdly, and also has issues with debug elements showing.
    [HarmonyLib.HarmonyPatch(typeof(UiSquadTacticsHUD), "Initialize")]
    public static class UiSquadTacticsHUDRescale
    {
        [HarmonyLib.HarmonyPostfix]
        static void Postfix(UiSquadTacticsHUD __instance, List<Character> __0)
        {
            Main.BepLogger.LogInfo("UITweaks: UiSquadTacticsHUD.Initialize() called");
            __instance.transform.SetLocalScaleForChildren(Main.GameplayUIScaleFactor);
            UIFixes.FixSquadTacticsHUD(__instance);

            Main.squadTacticsHUD = __instance;
        }
    }

    [HarmonyLib.HarmonyPatch(typeof(UiResultXP), "InitUI")]
    public static class UiResultXPRescale
    {
        [HarmonyLib.HarmonyPostfix]
        static void Postfix(UiResultXP __instance, UiEndDB __0)
        {
            Main.BepLogger.LogInfo("UITweaks: UiResultXP.InitUI() called");
            __instance.transform.SetLocalScale(Main.PopupScaleFactor);
        }
    }

    [HarmonyLib.HarmonyPatch(typeof(UiEndDB), "Start")]
    public static class UiEndDBRescale
    {
        [HarmonyLib.HarmonyPostfix]
        static void Postfix(UiEndDB __instance)
        {
            Main.BepLogger.LogInfo("UITweaks: UiEndDB.Start() called");
            __instance.transform.SetLocalScale(Main.PopupScaleFactor);
            UIFixes.FixSquadTacticsHUD(__instance);
        }
    }

    [HarmonyLib.HarmonyPatch(typeof(UiMysteryChestClaim), "Start")]
    public static class UiMysteryChestClaimRescale
    {
        [HarmonyLib.HarmonyPostfix]
        static void Postfix(UiMysteryChestClaim __instance)
        {
            Main.BepLogger.LogInfo("UITweaks: UiMysteryChestClaim.Start() called");
            __instance.transform.SetLocalScale(Main.PopupScaleFactor);
        }
    }
    #endregion

    #region Other UI Tweaks
    // TODO: Remove the debug elements from the UI. Prevents players from breaking their game semi-permanently.
    // Debug buttons on the top ("DEV", "QA", and "Staging") when pressed, cause the connection to the server to break.
    [HarmonyLib.HarmonyPatch(typeof(UiOptions), "Initialize")]
    public static class UiOptionsRescale
    {
        [HarmonyLib.HarmonyPostfix]
        static void Postfix(UiOptions __instance)
        {
            Main.BepLogger.LogInfo("UITweaks: UiOptions.Start() called");
            __instance.transform.SetLocalScaleForChildren(Main.PopupScaleFactor);
            UIFixes.FixOptionsMenu(__instance); // Fixes for debug buttons.

            Main.options = __instance;
        }
    }



    // Specifically for "Squad Tactics" mode.
    [HarmonyLib.HarmonyPatch(typeof(UiLevelSelection), "Initialize")]
    public static class UiLevelSelectionRescale
    {
        [HarmonyLib.HarmonyPostfix]
        static void Postfix(UiLevelSelection __instance)
        {
            Main.BepLogger.LogInfo("UITweaks: UiLevelSelection.Initialize() called");
            __instance.transform.SetLocalScaleForChildren(Main.PopupScaleFactor);
            UIFixes.FixSquadTacticsHUD(__instance);
        }
    }

    // Specifically for "Squad Tactics" mode.
    [HarmonyLib.HarmonyPatch(typeof(UiTeamSelection), "Start")]
    public static class UiTeamSelectionRescale
    {
        [HarmonyLib.HarmonyPostfix]
        static void Postfix(UiTeamSelection __instance)
        {
            Main.BepLogger.LogInfo("UITweaks: UiTeamSelection.Start() called");
            __instance.transform.SetLocalScale(Main.PopupScaleFactor);
            UIFixes.FixSquadTacticsHUD(__instance);
        }
    }

    [HarmonyLib.HarmonyPatch(typeof(UiDailyBonus), "Initialize")]
    public static class UiDailyBonusRescale
    {
        [HarmonyLib.HarmonyPostfix]
        static void Postfix(UiDailyBonus __instance)
        {
            Main.BepLogger.LogInfo("UITweaks: UiDailyBonus.Initialize() called");
            __instance.transform.SetLocalScaleForChildren(Main.PopupScaleFactor);
        }
    }



    [HarmonyLib.HarmonyPatch(typeof(UiSelectProfile), "Init")]
    public static class UiSelectProfileRescale
    {
        [HarmonyLib.HarmonyPostfix]
        static void Postfix(UiSelectProfile __instance)
        {
            Main.BepLogger.LogInfo("UITweaks: UiSelectProfile.Start() called");
            __instance.transform.SetLocalScale(Main.GameplayUIScaleFactor);
        }
    }
    #endregion

    #region Login Screen Tweaks
    // Login Screen objects will ONLY be rescaled when starting the game, or re-initialization.
    // Scaling within this screen live isn't worth it, as of now. (Might be added later)
    [HarmonyLib.HarmonyPatch(typeof(UiLogin), "Start")]
    public static class UiLoginRescale
    {
        [HarmonyLib.HarmonyPostfix]
        static void Postfix(UiLogin __instance)
        {
            Main.BepLogger.LogInfo("UITweaks: UiLogin.Start() called");
            __instance.transform.SetLocalScaleForChildren(Main.PopupScaleFactor);
        }
    }

    [HarmonyLib.HarmonyPatch(typeof(UIForgotLoginPanel), "Start")]
    public static class UIForgotLoginPanelRescale
    {
        [HarmonyLib.HarmonyPostfix]
        static void Postfix(UIForgotLoginPanel __instance)
        {
            Main.BepLogger.LogInfo("UITweaks: UIForgotLoginPanel.Start() called");
            __instance.transform.SetLocalScaleForChildren(Main.PopupScaleFactor);
        }
    }

    [HarmonyLib.HarmonyPatch(typeof(UiAccountRecover), "Start")]
    public static class UIAccountRecoverRescale
    {
        [HarmonyLib.HarmonyPostfix]
        static void Postfix(UiAccountRecover __instance)
        {
            Main.BepLogger.LogInfo("UITweaks: UiAccountRecover.Start() called");
            __instance.transform.SetLocalScaleForChildren(Main.PopupScaleFactor);
        }
    }

    [HarmonyLib.HarmonyPatch(typeof(UiRegister), "Start")]
    public static class UiRegisterRescale
    {
        [HarmonyLib.HarmonyPostfix]
        static void Postfix(UiRegister __instance)
        {
            Main.BepLogger.LogInfo("UITweaks: UiRegister.Start() called");
            __instance.transform.SetLocalScaleForChildren(Main.PopupScaleFactor);
        }
    }
    #endregion
}
