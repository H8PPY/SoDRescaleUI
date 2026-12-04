using SquadTactics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace SoD_UITweaks.Tweaks
{
    internal class UIFixes
    {
        public static void FixOptionsMenu(UiOptions currentOptions)
        {
            if (currentOptions == null || Main.FixOptionsMenu != true) return;

            // Scaling down the UI reveals the "Server Types" buttons: ("DEV", "QA", "Staging")
            // Pressing on these buttons causes SoD to be unable to connect to SoDOff servers. So we disable them.
            Transform ServerTypeGroupTransform = currentOptions.transform.GetChild(0).Find("ServerTypeGroup");
            if (ServerTypeGroupTransform) ServerTypeGroupTransform.gameObject.SetActive(false);
        }

        #region SquadTacticsHUD Fixes
        // ================================ SquadTacticsHUD Fixes ================================
        // All of these functions use function overloading, mostly to make it convenient.
        // UiSquadTacticsHUD
        public static void FixSquadTacticsHUD(UiSquadTacticsHUD currentHUD)
        {
            if (currentHUD == null || Main.FixSquadTacticsHUD != true) return;
            Main.BepLogger.LogInfo($"UITweaks: Fixing UiSquadTacticsHUD for: {currentHUD.GetInstanceID()}");

            // === Objectives ===
            Transform ObjectivesDBTransform = currentHUD.transform.GetChild(0).GetChild(0);
            ObjectivesDBTransform.Find("HeaderTemplate")?.gameObject.SetActive(false);
            ObjectivesDBTransform.Find("ObjectiveTemplate")?.gameObject.SetActive(false);
            ObjectivesDBTransform.Find("SubObjectiveTemplate")?.gameObject.SetActive(false);

            // === CharactersInfo ===

            Transform CharactersInfoTransformTL = currentHUD.transform.GetChild(2).GetChild(0);
            Transform CharactersInfoTransformB = currentHUD.transform.GetChild(2).GetChild(1);
            CharactersInfoTransformB.Find("AniUnitTemplate")?.gameObject.SetActive(false);
            CharactersInfoTransformB.Find("AniUnitIncapitatedTemplate")?.gameObject.SetActive(false);
            CharactersInfoTransformB.Find("BtnAbilityTemplate")?.gameObject.SetActive(false);

            // Position fixes.
            if (Main.SquadTacticFixes_RecalculateOffsets)
            {
                float scaleDelta = Main.GameplayUIScaleFactor - 1f;
                float offsetX = (524f * scaleDelta) * 0.5f;
                float offsetY = (226f * scaleDelta) * 0.5f;

                Vector3 RetrievedPositionTL = CharactersInfoTransformTL.localPosition;
                CharactersInfoTransformTL.localPosition = new Vector3(
                                  RetrievedPositionTL.x + offsetX,
                                  RetrievedPositionTL.y, 
                                  RetrievedPositionTL.z);

                Vector3 RetrievedPositionB = CharactersInfoTransformB.localPosition;
                CharactersInfoTransformB.localPosition = new Vector3(
                                  RetrievedPositionB.x, 
                                  RetrievedPositionB.y + offsetY, 
                                  RetrievedPositionB.z);
            }
        }

        // UiLevelSelection
        public static void FixSquadTacticsHUD(UiLevelSelection currentHUD)
        {
            if (currentHUD == null || Main.FixSquadTacticsHUD != true) return;
            Main.BepLogger.LogInfo($"UITweaks: Fixing UiLevelSelection for: {currentHUD.GetInstanceID()}");

            Transform RealmTemplateButton = currentHUD.transform.GetChild(0).Find("UiRealmMenu/Panel/RealmTemplate");
            if (RealmTemplateButton) RealmTemplateButton.gameObject.SetActive(false);
        }

        // UiTeamSelection
        public static void FixSquadTacticsHUD(UiTeamSelection currentHUD)
        {
            if (currentHUD == null || Main.FixSquadTacticsHUD != true) return;
            Main.BepLogger.LogInfo($"UITweaks: Fixing UiTeamSelection for: {currentHUD.GetInstanceID()}");

            Transform AnchorCenter = currentHUD.transform.GetChild(0);
            AnchorCenter.Find("TeamTemplate")?.gameObject.SetActive(false);
            AnchorCenter.Find("TeamTemplateSelected")?.gameObject.SetActive(false);
        }

        // UiObjectivesEnd
        public static void FixSquadTacticsHUD(KAUIGenericDB currentHUD)
        {
            if (currentHUD == null || Main.FixSquadTacticsHUD != true) return;
            Main.BepLogger.LogInfo($"UITweaks: Fixing UiObjectivesEnd for: {currentHUD.GetInstanceID()}");

            Transform AnchorCenter = currentHUD.transform.GetChild(0);
            AnchorCenter.Find("ObjectiveTemplate")?.gameObject.SetActive(false);
            AnchorCenter.Find("SubObjectiveTemplate")?.gameObject.SetActive(false);
            AnchorCenter.Find("HeaderTemplate")?.gameObject.SetActive(false);
        }

        public static void FixSquadTacticsHUD(UiEndDB currentHUD)
        {
            if (currentHUD == null || Main.FixSquadTacticsHUD != true) return;
            Main.BepLogger.LogInfo($"UITweaks: Fixing UiEndDB for: {currentHUD.GetInstanceID()}/{currentHUD.name}");

            Transform transform = currentHUD.transform;
            transform.Find("ItemTemplate")?.gameObject.SetActive(false);
            transform.Find("ChestMenu/Panel")?.gameObject.SetActive(false);
        }
        // ================================ SquadTacticsHUD Fixes ================================
        #endregion
    }
}
