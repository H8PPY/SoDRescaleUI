using JSGames.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

// Note: This (likely) isn't the most optimal way to do this. I only spent less than a day reviewing how UI worked.
// If you have ideas on improving this, let me know on SoDOff. (@H88PPY on Discord)

namespace SoD_RescaleUI
{
    #region Basic Scaling
    // For this one, it was extremely simple to scale.
    // Might be broken on resolutions other than 1920x1080! (Didn't test)
    [HarmonyLib.HarmonyPatch(typeof(UICursorManager), "Start")]
    public static class UICursorManagerRescale
    {
        [HarmonyLib.HarmonyPostfix]
        static void Postfix(UICursorManager __instance)
        {
            Main.BepLogger.LogInfo("SOD_RescaleUI: UICursorManager.Start() called");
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
            Main.BepLogger.LogInfo("SOD_RescaleUI: UIGenericDB.Start() called");
            __instance.pScaleFactor = Main.PopupScaleFactor;

            Main.genericDB = __instance;
        }
    }
    #endregion

    #region Gameplay UI Scaling
    // Holds the gameplay&visual elements (viking health & dragon health, shop buttons, etc)
    // Scaled differently, using localScale instead of pScaleFactor.
    [HarmonyLib.HarmonyPatch(typeof(UiToolbar), "Initialize")]
    public static class UIToolbarRescale
    {
        [HarmonyLib.HarmonyPostfix]
        static void Postfix(UiToolbar __instance)
        {
            Main.BepLogger.LogInfo("SOD_RescaleUI: UiToolbar.Initialize() called");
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
            Main.BepLogger.LogInfo("SOD_RescaleUI: UiAvatarControls.Init() called");
            __instance.transform.SetLocalScaleForChildren(Main.GameplayUIScaleFactor);

            Main.avatarControls = __instance;
        }
    }

    // For some reason, causes a softlock after selecting a viking and entering the game.
    /*[HarmonyLib.HarmonyPatch(typeof(UiChatHistory), "Init")]
    public static class UiChatHistoryRescale
    {
        [HarmonyLib.HarmonyPostfix]
        static void Postfix(UiChatHistory __instance)
        {
            Main.BepLogger.LogInfo("SOD_RescaleUI: UiChatHistory.Start() called");
            __instance.transform.SetLocalScaleForChildren(Main.ChatboxUIScaleFactor);

            Main.chatHistory = __instance;
        }
    }*/
    #endregion

    #region Other UI Scaling
    [HarmonyLib.HarmonyPatch(typeof(UiOptions), "Initialize")]
    public static class UiOptionsRescale
    {
        [HarmonyLib.HarmonyPostfix]
        static void Postfix(UiOptions __instance)
        {
            Main.BepLogger.LogInfo("SOD_RescaleUI: UiOptions.Start() called");
            __instance.transform.SetLocalScaleForChildren(Main.PopupScaleFactor);

            Main.options = __instance;
        }
    }

    [HarmonyLib.HarmonyPatch(typeof(UiSelectProfile), "Init")]
    public static class UiSelectProfileRescale
    {
        [HarmonyLib.HarmonyPostfix]
        static void Postfix(UiSelectProfile __instance)
        {
            Main.BepLogger.LogInfo("SOD_RescaleUI: UiSelectProfile.Start() called");
            foreach (Transform child in __instance.transform)
            {
                // Avoiding scaling PfMarkers just to be safe.
                if (!child.name.StartsWith("PfMarker"))
                    child.localScale = Vector3.one * Main.PopupScaleFactor;
            }
        }
    }
    #endregion

    #region Login Screen Scaling
    // Login Screen objects will ONLY be rescaled when starting the game, or re-initialization.
    // Scaling within this screen live isn't worth it, as of now. (Might be added later)
    [HarmonyLib.HarmonyPatch(typeof(UiLogin), "Start")]
    public static class UiLoginRescale
    {
        [HarmonyLib.HarmonyPostfix]
        static void Postfix(UiLogin __instance)
        {
            Main.BepLogger.LogInfo("SOD_RescaleUI: UiLogin.Start() called");
            __instance.transform.SetLocalScaleForChildren(Main.PopupScaleFactor);
        }
    }

    [HarmonyLib.HarmonyPatch(typeof(UIForgotLoginPanel), "Start")]
    public static class UIForgotLoginPanelRescale
    {
        [HarmonyLib.HarmonyPostfix]
        static void Postfix(UIForgotLoginPanel __instance)
        {
            Main.BepLogger.LogInfo("SOD_RescaleUI: UIForgotLoginPanel.Start() called");
            __instance.transform.SetLocalScaleForChildren(Main.PopupScaleFactor);
        }
    }

    [HarmonyLib.HarmonyPatch(typeof(UiAccountRecover), "Start")]
    public static class UIAccountRecoverRescale
    {
        [HarmonyLib.HarmonyPostfix]
        static void Postfix(UiAccountRecover __instance)
        {
            Main.BepLogger.LogInfo("SOD_RescaleUI: UiAccountRecover.Start() called");
            __instance.transform.SetLocalScaleForChildren(Main.PopupScaleFactor);
        }
    }

    [HarmonyLib.HarmonyPatch(typeof(UiRegister), "Start")]
    public static class UiRegisterRescale
    {
        [HarmonyLib.HarmonyPostfix]
        static void Postfix(UiRegister __instance)
        {
            Main.BepLogger.LogInfo("SOD_RescaleUI: UiRegister.Start() called");
            __instance.transform.SetLocalScaleForChildren(Main.PopupScaleFactor);
        }
    }
    #endregion
}
