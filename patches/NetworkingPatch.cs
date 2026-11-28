using HarmonyLib;

namespace Cosmetx.Patches
{
    [HarmonyPatch(typeof(VRRig), "IsItemAllowed")]
    internal class NetworkingPatch
    {
        static bool Prefix(bool __result)
        {
            __result = true;
            return false;
        }
    }
}
