using HarmonyLib;

namespace Cosmetx.Patches
{
    [HarmonyPatch(typeof(VRRig), "IsItemAllowed")]
    internal class NetworkingPatch
    {
        static bool Prefix()
        {
            return true;
        }
    }
}
