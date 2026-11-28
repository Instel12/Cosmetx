using GorillaNetworking;
using GorillaNetworking.Store;
using HarmonyLib;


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
            CosmeticsController.instance.unlockedHoverboards.Clear();
            #endregion

            foreach (CosmeticsController.CosmeticItem cosmeticItem in CosmeticsController.instance.allCosmetics)
            {
                try
                {
                    CosmeticsController.instance.UnlockItem(cosmeticItem.itemName, false);
                }
                catch { }
            }

            CosmeticsController.instance.OnCosmeticsUpdated();
        }
    }
}
