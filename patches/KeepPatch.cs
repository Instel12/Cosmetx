using GorillaNetworking;
using HarmonyLib;
using UnityEngine;

namespace Cosmetx.Patches
{
    [HarmonyPatch(typeof(CosmeticsController.CosmeticSet), "LoadFromPlayerPreferences")]
    internal static class KeepPatch
    {
        private static bool Prefix(CosmeticsController.CosmeticSet __instance, CosmeticsController controller)
        {
            for (int i = 0; i < 16; i++)
            {
                var slot = (CosmeticsController.CosmeticSlots)i;
                var saved = PlayerPrefs.GetString(CosmeticsController.CosmeticSet.SlotPlayerPreferenceName(slot), "NOTHING");
                __instance.items[i] = controller.GetItemFromDict(saved);
            }
            return false;
        }
    }
}
