using GorillaNetworking;
using System.Reflection;
using GorillaNetworking.Store;
using HarmonyLib;
using static GorillaNetworking.CosmeticsController;
using System.Collections.Generic;

namespace Cosmetx.Patches
{
    [HarmonyPatch(typeof(StoreUpdater), "Initialize")]
    public class InitPatch
    {
        static void Postfix()
        {
            #region Start Fresh Thing
            CosmeticsController.instance.unlockedCosmetics.Clear();
            CosmeticsController.instance.unlockedHats.Clear();
            CosmeticsController.instance.unlockedFaces.Clear();
            CosmeticsController.instance.unlockedBadges.Clear();
            CosmeticsController.instance.unlockedPaws.Clear();
            CosmeticsController.instance.unlockedChests.Clear();
            CosmeticsController.instance.unlockedFurs.Clear();
            CosmeticsController.instance.unlockedShirts.Clear();
            CosmeticsController.instance.unlockedPants.Clear();
            CosmeticsController.instance.unlockedBacks.Clear();
            CosmeticsController.instance.unlockedArms.Clear();
            CosmeticsController.instance.unlockedTagFX.Clear();
            CosmeticsController.instance.unlockedThrowables.Clear();
            #endregion

            MethodInfo UnlockItem = typeof(CosmeticsController).GetMethod("UnlockItem", BindingFlags.Instance | BindingFlags.NonPublic);

            foreach (CosmeticsController.CosmeticItem cosmeticItem in CosmeticsController.instance.allCosmetics)
            {
                try
                {
                    UnlockItem.Invoke(CosmeticsController.instance, new object[] { cosmeticItem.itemName, false });
                }
                catch { }
            }

            CosmeticsController.instance.OnCosmeticsUpdated.Invoke();
        }
    }
}
