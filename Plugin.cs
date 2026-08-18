using HarmonyLib;
using BepInEx;

namespace Cosmetx
{
    [BepInPlugin(PluginInfo.Identifier, PluginInfo.Title, PluginInfo.Version)]
    public class Plugin : BaseUnityPlugin
    {
        void Awake()
        {
            Harmony harmony = new Harmony(PluginInfo.Identifier);
            harmony.PatchAll();
        }
    }
}
