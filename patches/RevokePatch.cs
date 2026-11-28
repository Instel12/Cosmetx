using GorillaNetworking;
using HarmonyLib;

namespace Cosmetx.Patches
{
    [HarmonyPatch(typeof(GorillaServer), "UpdateUserCosmetics")]
    class RevokePatch
    {
        static bool Prefix()
        {
            return false;
        }
    }
}
