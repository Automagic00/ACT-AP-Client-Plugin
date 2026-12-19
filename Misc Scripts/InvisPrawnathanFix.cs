using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using HarmonyLib;
using System.Threading.Tasks;
using UnityEngine;

namespace ACTAP
{
    [HarmonyPatch(typeof(NPC_Prawnathan), "Awake")]
    class InvisPrawnathanFix
    {
        [HarmonyPostfix]
        static void Postfix(NPC_Prawnathan __instance)
        {
            if (PrawnathanVisibility.ShouldBeActive(__instance))
            {
                __instance.gameObject.SetActive(true);
            }
        }
    }

    static class PrawnathanVisibility
    {
        public static bool HasSeenOtherShops(NPC_Prawnathan prawnathan)
        {
            return (bool)AccessTools.Method(typeof(NPC_Prawnathan), "SeenOtherShops").Invoke(prawnathan, null);
        }

        public static bool ShouldBeActive(NPC_Prawnathan prawnathan)
        {
            if (!prawnathan.trashDayCutscene || !HasSeenOtherShops(prawnathan))
            {
                return false;
            }

            bool reachedOpenOceanPhase = CrabFile.current.progressData[ProgressData.OpenOceanProgress.GarbageMagnetEelectrocute].unlocked;
            bool seenGarbage = CrabFile.current.progressData[ProgressData.NewCarciniaProgress.SeenGarbageDayScene].unlocked;
            return reachedOpenOceanPhase || seenGarbage;
        }
    }

    [HarmonyPatch(typeof(NPC_Prawnathan), "Interact")]
    class PrawnathanInteractFix
    {
        [HarmonyPrefix]
        static bool Prefix(NPC_Prawnathan __instance)
        {
            bool seenGarbage = CrabFile.current.progressData[ProgressData.NewCarciniaProgress.SeenGarbageDayScene].unlocked;
            bool seenOtherShops = PrawnathanVisibility.HasSeenOtherShops(__instance);

            if (!seenGarbage && !seenOtherShops)
            {
                __instance.nonShopkeepVariant = true;
                return true;
            }

            __instance.nonShopkeepVariant = false;

            Vector3 vector3 = Util.ZeroY(Player.singlePlayer.transform.position - __instance.transform.position);
            if (__instance.facePlayerOnInteract)
                __instance.lookVector = vector3;
            Player.singlePlayer.SnapLook(-vector3);

            string routineName = seenGarbage ? "OpenShopRoutine" : "TrashDayRoutine";
            System.Collections.IEnumerator routine = (System.Collections.IEnumerator)AccessTools.Method(typeof(NPC_Prawnathan), routineName).Invoke(__instance, null);
            __instance.StartCoroutine(routine);

            return false;
        }
    }

    [HarmonyPatch(typeof(CutsceneSpot),"Awake")]
    class CutscenePrawnathanFix
    {
        [HarmonyPostfix]
        static void Postfix(CutsceneSpot __instance)
        {
            if (__instance.name == "PrawnathanSpot")
            {
                Transform child = __instance.transform.GetChild(0);
                if (child)
                {
                    NPC_Prawnathan prawnathan = child.GetComponentInChildren<NPC_Prawnathan>(true);
                    if (prawnathan && PrawnathanVisibility.ShouldBeActive(prawnathan))
                    {
                        child.gameObject.SetActive(true);
                    }
                }
            }
        }
    }
}
