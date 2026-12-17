using HarmonyLib;
using UnityEngine;

namespace ACTAP.Misc_Scripts;

static class OldOceanKingGateState
{
    public static bool IsBlocked()
    {
        return CrabFile.current.GetBool("crownKing") && !APCustomGate.HasAll(APCustomGate.OldOceanKingRequirements);
    }
}

[HarmonyPatch(typeof(Enemy), nameof(Enemy.Aggro))]
class OldOceanKingGate
{
    [HarmonyPrefix]
    static bool Prefix(Enemy __instance)
    {
        if (__instance is not BleachedKing)
        {
            return true;
        }

        if (OldOceanKingGateState.IsBlocked())
        {
            APCustomGate.Notify("The Bleached King is uninterested and sleeps. (Missing: Crown of a Bleached King)");
            return false;
        }
        return true;
    }
}

[HarmonyPatch(typeof(Character), "TestStartThonk")]
class OldOceanKingStopThonk
{
    [HarmonyPrefix]
    static bool Prefix(Character __instance)
    {
        if (__instance is not BleachedKing || !OldOceanKingGateState.IsBlocked())
        {
            return true;
        }
        
        Enemy king = (Enemy)__instance;
        Player player = Player.singlePlayer;
        if (player != null && !player.dead
            && Vector3.Distance(king.transform.position, player.transform.position) <= king.aggroRadius)
        {
            APCustomGate.Notify("The Bleached King is uninterested and sleeps. (Missing: Crown of a Bleached King)");
        }

        AIState state = __instance.currentAIState;
        if (state != null && state is not CutsceneState)
        {
            __instance.BreakAI();
        }
        return false;
    }
}
