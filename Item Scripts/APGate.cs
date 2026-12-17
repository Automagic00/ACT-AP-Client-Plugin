using System.Linq;
using UnityEngine;
using static ACTAP.ItemSwapData;

namespace ACTAP
{
    static class APCustomGate
    {
        public static readonly CustomItemEnum[] OldOceanRequirements = { CustomItemEnum.ConchShell };
        public static readonly CustomItemEnum[] OldOceanKingRequirements = { CustomItemEnum.CrownOfABleachedKing };
        
        public static bool HasAll(CustomItemEnum[] items)
        {
            return items.All(HasCustomItem);
        }

        static float lastMsg;
        public static void Notify(string text)
        {
            if (Time.time - lastMsg < 5f) return;
            lastMsg = Time.time;
            GUIManager.instance.HUD.itemNotification.Play(text, false, null, "test", 0);
        }
    }
}