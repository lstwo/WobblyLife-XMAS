using BepInEx;
using BepInEx.Logging;
using HarmonyLib;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.SceneManagement;

namespace WobblyLifeXMAS;

[BepInPlugin(MyPluginInfo.PLUGIN_GUID, MyPluginInfo.PLUGIN_NAME, MyPluginInfo.PLUGIN_VERSION)]
public class Plugin : BaseUnityPlugin
{
    internal static new ManualLogSource Logger;

    private void Awake()
    {
        Logger = base.Logger;
        
        new Harmony("net.lstwo.WobblyLifeXMAS").PatchAll(typeof(Patches));

        SceneManager.sceneLoaded += (scene, loadMode) =>
        {
            var holidayObjects = Resources.FindObjectsOfTypeAll<HolidayObject>();
            foreach (var holidayObject in holidayObjects)
            {
                holidayObject.ApplyHoliday(WobblyHoliday.Christmas);
            }

            var holidayLODs = Resources.FindObjectsOfTypeAll<HolidayLODs>();
            foreach (var holidayLOD in holidayLODs)
            {
                holidayLOD.ApplyHoliday(WobblyHoliday.Christmas);
            }

            var holidayObjectLoaders = Resources.FindObjectsOfTypeAll<HolidayObjectLoader>();
            foreach (var holidayObjectLoader in holidayObjectLoaders)
            {
                holidayObjectLoader.ApplyHoliday(WobblyHoliday.Christmas);
            }
        };
        
        Logger.LogInfo($"Plugin {MyPluginInfo.PLUGIN_GUID} is loaded!");
    }
    
    public static class Patches
    {
        [HarmonyPatch(typeof(WeatherTrigger), nameof(WeatherTrigger.GetWeatherRainingType))]
        [HarmonyPrefix]
        public static bool WeatherTrigger_GetWeatherRainingType_Prefix(ref WeatherRainingType __result)
        {
            __result = WeatherRainingType.Snow;
            return false;
        }
        
        [HarmonyPatch(typeof(WeatherSystem), nameof(WeatherSystem.GetDefaultRainingType))]
        [HarmonyPrefix]
        public static bool WeatherSystem_GetDefaultRainingType_Prefix(ref WeatherRainingType __result)
        {
            __result = WeatherRainingType.Snow;
            return false;
        }

        [HarmonyPatch(typeof(HolidaySceneOverride), nameof(HolidaySceneOverride.GetOverrideHoliday))]
        [HarmonyPrefix]
        public static bool HolidaySceneOverride_GetOverrideHoliday_Prefix(ref WobblyHoliday? __result)
        {
            __result = WobblyHoliday.Christmas;
            return false;
        }

        [HarmonyPatch(typeof(WobblyHolidayScriptableObject), nameof(WobblyHolidayScriptableObject.GetCurrentHoliday))]
        [HarmonyPrefix]
        public static bool WobblyHoliday_GetCurrentHoliday_Prefix(ref WobblyHoliday? __result)
        {
            __result = WobblyHoliday.Christmas;
            return false;
        }
        
        [HarmonyPatch(typeof(UnityEngine.Object), "Instantiate", typeof(UnityEngine.Object))]
        [HarmonyPostfix]
        static void Object_Instantiate_Postfix(UnityEngine.Object __result)
        {
            if (__result is GameObject go)
            {
                if (go.TryGetComponent<HolidayObject>(out var h))
                    h.ApplyHoliday(WobblyHoliday.Christmas);

                if (go.TryGetComponent<HolidayLODs>(out var lod))
                    lod.ApplyHoliday(WobblyHoliday.Christmas);
                
                if(go.TryGetComponent<HolidayObjectLoader>(out var loader))
                    loader.ApplyHoliday(WobblyHoliday.Christmas);
            }
        }

        [HarmonyPatch(typeof(WobblyTerrain), "Start")]
        [HarmonyPrefix]
        public static bool WobblyTerrain_Start_Prefix(WobblyTerrain __instance)
        {
            var lods = __instance.GetComponentsInChildren<HolidayLODs>(true);
            print(lods.Length);

            foreach (var lod in lods)
            {
                lod.ApplyHoliday(WobblyHoliday.Christmas);
            }

            return true;
        }

        [HarmonyPatch(typeof(HolidayLODs), MethodType.Constructor)]
        [HarmonyPostfix]
        public static void HolidayLODs_Constructor_Postfix(HolidayLODs __instance)
        {
            __instance.ApplyHoliday(WobblyHoliday.Christmas);
        }
    }
}