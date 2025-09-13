using HarmonyLib;
using BepInEx;
using ASTRAS_SELF_TRACKER.INFO;

namespace ASTRAS_SELF_TRACKER.pathces
{
    [HarmonyPatch]
    [BepInPlugin(ASTRAS_SELF_TRACKER.INFO.INFO2.GUID, ASTRAS_SELF_TRACKER.INFO.INFO2.NAME, ASTRAS_SELF_TRACKER.INFO.INFO2.VERSION)]
    public class pathcesA : BaseUnityPlugin
    {
        bool _patchforpach = false;
        bool _modpaches = false;

        void Update()
        {
            if (_patchforpach)
            {
                ApplyPatches();
                _patchforpach = true;
            }

            if (_modpaches)
            {
                ApplyModPatches();
                _modpaches = true;
            }
        }


        void ApplyPatches()
        {
            var harmony = new Harmony(ASTRAS_SELF_TRACKER.INFO.INFO2.GUID);
            harmony.PatchAll();
        }

        void ApplyModPatches()
        {
            var harmony = new Harmony(ASTRAS_SELF_TRACKER.INFO.INFO.GUID);
            harmony.PatchAll();
        }
    }
}