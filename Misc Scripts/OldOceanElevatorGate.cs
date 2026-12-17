using HarmonyLib;
using UnityEngine.Events;

namespace ACTAP.Misc_Scripts;

static class OldOceanElevatorGate
{
    static bool IsElevatorSeat(InteractableEntity entity)
    {
        UnityEvent evt = entity.onInteract;
        if (evt == null)
        {
            return false;
        }
        for (int i = 0; i < evt.GetPersistentEventCount(); i++)
        {
            if (evt.GetPersistentTarget(i) is BleachedElevatorScene
                && evt.GetPersistentMethodName(i) == nameof(BleachedElevatorScene.StartDescent))
            {
                return true;
            }
        }
        return false;
    }

    public static bool ShouldBlock(InteractableEntity entity)
    {
        if (!IsElevatorSeat(entity))
        {
            return false;
        }

        if (!CrabFile.current.GetBool("conchShell") || APCustomGate.HasAll(APCustomGate.OldOceanRequirements))
        {
            return false;
        }

        APCustomGate.Notify("The elevator doesn't respond. (Missing: Conch's Shell)");
        return true;
    }
}

[HarmonyPatch(typeof(SaveStateInteractableEntity), nameof(SaveStateInteractableEntity.Interact))]
class OldOceanElevatorGatePatch
{
    [HarmonyPrefix]
    static bool Prefix(SaveStateInteractableEntity __instance)
    {
        return !OldOceanElevatorGate.ShouldBlock(__instance);
    }
}
