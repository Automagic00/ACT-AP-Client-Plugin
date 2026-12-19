using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using System.Text;
using HarmonyLib;
using UnityEngine;
using UnityEngine.SceneManagement;


namespace ACTAP
{
    static class FishingLineLocationState
    {
        private const long LocationId = 483021702;

        public static bool IsModActive()
        {
            return (Plugin.connection != null && Plugin.connection.session != null) || Plugin.debugMode;
        }

        public static bool IsChecked()
        {
            if (CrabFile.current.GetInt("LocationChecked-" + LocationId) == 1)
            {
                return true;
            }

            var session = Plugin.connection != null ? Plugin.connection.session : null;
            return session != null && session.Locations.AllLocationsChecked.Contains(LocationId);
        }
    }

    [HarmonyPatch(typeof(ProgressReaderBase), "CheckProgressData")]
    class FishingLineProgressPatch
    {
        // Tie the card stack's visibility to its location check rather than fishing-line receipt.
        [HarmonyPrefix]
        static bool ProgressPatch(ProgressReaderBase __instance)
        {
            if (!FishingLineLocationState.IsModActive() || __instance.gameObject.name != "House of Cards")
            {
                return true;
            }

            if (FishingLineLocationState.IsChecked())
            {
                __instance.isUnlocked.Invoke();
            }
            else
            {
                __instance.isNotUnlocked.Invoke();
            }

            return false;
        }
    }

    [HarmonyPatch(typeof(UnlockReaderBase), "CheckUnlockData")]
    class FishingLineUnlockPatch
    {
        // Keep the pickup and card stack visible until the fishing line location is checked.
        [HarmonyPrefix]
        static bool UnlockPatch(ProgressReaderBase __instance)
        {
            if (!FishingLineLocationState.IsModActive())
            {
                return true;
            }

            if (__instance.gameObject.name != "House of Cards" && __instance.gameObject.name != "FishingLineUnlock")
            {
                return true;
            }

            if (FishingLineLocationState.IsChecked())
            {
                __instance.isUnlocked.Invoke();
            }
            else
            {
                __instance.isNotUnlocked.Invoke();
            }

            return false;
        }
    }
}
