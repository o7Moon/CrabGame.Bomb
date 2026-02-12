using System;
using BepInEx;
using BepInEx.Configuration;
using BepInEx.IL2CPP;
using HarmonyLib;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

namespace bomb
{
    [BepInPlugin(PluginInfo.PLUGIN_GUID, PluginInfo.PLUGIN_NAME, PluginInfo.PLUGIN_VERSION)]
    public class Plugin : BasePlugin
    {
        private static ConfigEntry<string> trigger;
        public override void Load()
        {
            Harmony.CreateAndPatchAll(typeof(Plugin));
            
            SceneManager.sceneLoaded += (UnityAction<Scene,LoadSceneMode>) onSceneLoad;
            
            trigger = Config.Bind("Config", "Trigger", "gg");

            Log.LogInfo($"Plugin {PluginInfo.PLUGIN_GUID} is loaded!");
        }
        
        public void onSceneLoad(Scene s, LoadSceneMode m){
            Config.Reload();
        }

        [HarmonyPatch(typeof(ChatBox), nameof(ChatBox.SendMessage))]
        [HarmonyPostfix]
        public static void ChatBox_SendMessage(ChatBox __instance, string __0)
        {
            if (__0 == trigger.Value)
            {
                try
                {
                    var status = PlayerInput.Instance.GetComponent<PlayerStatus>();
                    status.DamagePlayer(1000, Vector3.zero, 1, 0);
                }
                catch (Exception e)
                {
                }
            }
        }
    }
}