using BepInEx;
using BepInEx.Logging;
using HarmonyLib;
using Rhythm;
using TMPro;
using UnityEngine;

namespace CriticalComboDisplay
{
    [BepInPlugin(PLUGIN_GUID, PLUGIN_NAME, PLUGIN_VERSION)]
    [BepInProcess("UNBEATABLE.exe")]
    public class CriticalComboDisplay : BaseUnityPlugin
    {
        public const string PLUGIN_GUID = "net.zachava.criticalcombodisplay";
        public const string PLUGIN_NAME = "Critical Combo Display";
        public const string PLUGIN_VERSION = "1.0.0";
        internal static new ManualLogSource Logger;

        private void Awake()
        {
            Logger = base.Logger;
            Logger.LogInfo($"Plugin {PLUGIN_GUID} is loaded!");
            var harmony = new Harmony(PLUGIN_GUID);
			harmony.PatchAll(typeof(RhythmFullComboDisplayPatches));

        }
    }

    [HarmonyPatch(typeof(RhythmFullComboDisplay))]
    [HarmonyPatch("FixedUpdate")]
    class RhythmFullComboDisplayPatches
    {
        static bool Prefix(ref RhythmFullComboDisplay __instance, ref RhythmController ___rhythm, ref TextMeshProUGUI ___display, ref Vector3 ___initialLocalScale, ref Vector3 ___scaleVelocity, ref string ___prevText)
		{
			if (___rhythm.score == null)
			{
				return false;
			}
			RhythmController.SongInfo song = ___rhythm.song;
			bool perfectCombo = (song.missCount == 0) && (song.barelyCount == 0) && (song.okCount == 0) && (song.goodCount == 0) && (song.greatCount == 0);
			bool fullCombo = (song.missCount == 0);
            bool critCombo = perfectCombo && (song.perfectCount == 0) && FileStorage.beatmapOptions.useCriticalMode;
			___display.text = critCombo ? "CRITICAL\nCOMBO" : (perfectCombo ? "PERFECT\nCOMBO" : (fullCombo ? "FULL\nCOMBO" : ("<size=70%>MAX COMBO\n</size>" + string.Format("<size=70%>x</size>{0}",song.maxCombo))));
			___display.transform.localScale = Vector3.SmoothDamp(___display.transform.localScale, ___initialLocalScale, ref ___scaleVelocity, 0.05f);
			if (___display.text != ___prevText)
			{
				___prevText = ___display.text;
				___display.transform.localScale = new Vector3(___initialLocalScale.x, ___initialLocalScale.y * 1.3f, ___initialLocalScale.z);
			}
            return false;
		}
    }
}
