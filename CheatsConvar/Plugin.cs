using BepInEx;
using BepInEx.Logging;
using HarmonyLib;
using System;
using System.Linq;
using System.Reflection;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace CheatsConvar;

[BepInProcess("CasualtiesUnknown.exe")]
[BepInPlugin(MyPluginInfo.PLUGIN_GUID, MyPluginInfo.PLUGIN_NAME, MyPluginInfo.PLUGIN_VERSION)]
public class Plugin : BaseUnityPlugin
{
    internal static new ManualLogSource Logger;
    internal static Harmony Harmony;

    private void Awake()
    {
        // Plugin startup logic
        Logger = base.Logger;

        Harmony = new Harmony(MyPluginInfo.PLUGIN_GUID);
        CommandPatcher.Patch();

        Logger.LogInfo($"Plugin {MyPluginInfo.PLUGIN_GUID} is loaded!");
        
    }
}

public static class CommandPatcher
{
    public static bool CheatsEnabled = false;
    public static bool God = false;
    public static bool GodAllowDismember = false;
    public static bool Buddha = false;
    public static bool DisableShaders = false;

    private static bool Prefix(ConsoleScript __instance)
    {
        // if in sandbox/tutorial then let this continue (cheats are allowed in tutorial)
        if (WorldGeneration.world.biomeOverride == WorldGeneration.OverrideSceneType.Tutorial) return true;

        if (!CommandPatcher.CheatsEnabled)
        {
            throw new System.Exception("Cheats are not enabled. Run \"allowcheats true\" and try again.");
        }
        return true;
    }

    private static void RegisterPostfix(ConsoleScript __instance)
    {
        // add allowcheats command
        ConsoleScript.Commands.Add(new Command("allowcheats", "Changes if cheats can be executed. This command is ignored in sandbox and tutorial and has to be set again when loading.\n<color=#ff006a>Remember executing a cheat command will disable achievements for your run!</color>", delegate (string[] args)
        {
            // this thing is already short enough so i probably dont need to use traverse for it
            if (!PlayerCamera.main) { throw new Exception("No world is loaded. Try starting a game?"); }
            if (!CheckArgumentCount(args, 1, out string exc)) throw new Exception(exc);
            bool flag3 = ParseBool(args[1]);
            CommandPatcher.CheatsEnabled = flag3;
            LogToConsole("Cheats are now " + (flag3 ? "enabled." : "disabled."), __instance);
        }, null, new ValueTuple<string, string>[]
        {
            new ValueTuple<string, string>("bool", "Allow cheats?")
        }));

        ConsoleScript.Commands.Add(new Command("god", "Makes you immune to basically everything if true. You will never die.", delegate (string[] args)
        {
            Traverse.Create(ConsoleScript.instance).Method("CheckForCheats").GetValue();
            if (!PlayerCamera.main) { throw new Exception("No world is loaded. Try starting a game?"); }

            if (!CheckArgumentCount(args, 1, out _))
            {
                CommandPatcher.God = !CommandPatcher.God;
                LogToConsole("Godmode is now " + (CommandPatcher.God ? "enabled." : "disabled."), __instance);
            } else
            {
                bool flag3 = ParseBool(args[1]);
                CommandPatcher.God = flag3;
                LogToConsole("Godmode is now " + (flag3 ? "enabled." : "disabled."), __instance);
            }

            
        }, null, new ValueTuple<string, string>[]
        {
            new ValueTuple<string, string>("bool", "Enable godmode? (optional)")
        }));

        ConsoleScript.Commands.Add(new Command("godallowdismember", "While in godmode, if this is true, allows for dismemberment.", delegate (string[] args)
        {
            Traverse.Create(ConsoleScript.instance).Method("CheckForCheats").GetValue();
            if (!PlayerCamera.main) { throw new Exception("No world is loaded. Try starting a game?"); }

            if (!CheckArgumentCount(args, 1, out _))
            {
                CommandPatcher.GodAllowDismember = !CommandPatcher.GodAllowDismember;
                LogToConsole("Dismemberment while in godmode is now " + (CommandPatcher.GodAllowDismember ? "enabled." : "disabled."), __instance);
            }
            else
            {
                bool flag3 = ParseBool(args[1]);
                CommandPatcher.GodAllowDismember = flag3;
                LogToConsole("Dismemberment while in godmode is now " + (flag3 ? "enabled." : "disabled."), __instance);
            }
        }, null, new ValueTuple<string, string>[]
        {
            new ValueTuple<string, string>("bool", "Enable godmode dismemberment? (optional)")
        }));

        ConsoleScript.Commands.Add(new Command("buddha", "Similar to godmode. You can take damage, but will never go unconscious, run out of stamina or energy, or die.", delegate (string[] args)
        {
            Traverse.Create(ConsoleScript.instance).Method("CheckForCheats").GetValue();
            if (!PlayerCamera.main) { throw new Exception("No world is loaded. Try starting a game?"); }

            if (!CheckArgumentCount(args, 1, out _))
            {
                CommandPatcher.Buddha = !CommandPatcher.Buddha;
                LogToConsole("Buddha is now " + (CommandPatcher.Buddha ? "enabled." : "disabled."), __instance);
            }
            else
            {
                bool flag3 = ParseBool(args[1]);
                CommandPatcher.Buddha = flag3;
                LogToConsole("Buddha is now " + (flag3 ? "enabled." : "disabled."), __instance);
            }
        }, null, new ValueTuple<string, string>[]
        {
            new ValueTuple<string, string>("bool", "Enable buddha? (optional)")
        }));

        ConsoleScript.Commands.Add(new Command("disableshaders", "Disables all conditional visual effects.", delegate (string[] args)
        {
            Traverse.Create(ConsoleScript.instance).Method("CheckForCheats").GetValue();
            if (!PlayerCamera.main) { throw new Exception("No world is loaded. Try starting a game?"); }

            if (!CheckArgumentCount(args, 1, out _))
            {
                CommandPatcher.DisableShaders = !CommandPatcher.DisableShaders;
                LogToConsole("Shaders are now " + (CommandPatcher.DisableShaders ? "disabled." : "enabled."), __instance);
            }
            else
            {
                bool flag3 = ParseBool(args[1]);
                CommandPatcher.DisableShaders = flag3;
                LogToConsole("Shaders are now " + (flag3 ? "disabled." : "enabled."), __instance);
            }
        }, null, new ValueTuple<string, string>[]
        {
            new ValueTuple<string, string>("bool", "Disable screen shaders? (optional)")
        }));

        ConsoleScript.Commands.Add(new Command("achievementscheck", "Tells you if achievements are enabled or not on this current run / session, since sometimes the warning can disappear.", delegate (string[] args)
        {
            if (!CheckArgumentCount(args, 0, out string exc)) throw new Exception(exc);
            LogToConsole("Achievements are currently " + (SteamManager.disableAchievements ? "<color=#ff006a>disabled.</color>" : "<color=#50f04a>enabled.</color>"), __instance);
        }, null, new ValueTuple<string, string>[]
        {}));
    }

    private static void SceneChanged(Scene scene, Scene scene2, ConsoleScript __instance)
    {
        CommandPatcher.Buddha = false;
        CommandPatcher.God = false;
        CommandPatcher.GodAllowDismember = false;
        CommandPatcher.DisableShaders = false;
        CommandPatcher.CheatsEnabled = false;
    }

    private static bool ParseBool(string s)
    {
        bool flag;
        if (!bool.TryParse(s, out flag))
        {
            throw new Exception("\"" + s + "\" is not a valid boolean value! (true/false)");
        }
        return flag;
    }

    private static bool CheckArgumentCount(string[] args, int desired, out string exception)
    {
        exception = "";
        if (args.Length <= desired)
        {
            exception = (string.Format("Expected at least {0} argument{1}, but got {2}.", desired, (desired > 1) ? "s" : "", args.Length - 1));
            return false;
        }
        return true;
    }

    private static void LogToConsole(string text, ConsoleScript cs)
    {
        TimeSpan timeSpan = TimeSpan.FromSeconds((double)Time.realtimeSinceStartup);
        cs.logs.Add("[<alpha=#55>" + timeSpan.ToString("mm\\:ss") + "<alpha=#FF>] " + text);
        if (cs.logs.Count > 100)
        {
            cs.logs.RemoveAt(0);
        }
        if (cs.active)
        {
            cs.logText.text = string.Join("\n", cs.logs);
        }
    }

    private static void UpdatePostfix(ConsoleScript __instance)
    {
        if (CommandPatcher.God)
        {
            DoGodProcedure(PlayerCamera.main.body);
        }
        if (CommandPatcher.Buddha)
        {
            DoBuddhaProcedure(PlayerCamera.main.body);
        }
    }

    private static void ScreenShadersPostfix(PlayerCamera __instance)
    {
        if (!DisableShaders) return;

        __instance.mainScreenPass.SetFloat("_Pain", 0f);
        __instance.mainScreenPass.SetFloat("_LowOxyAmt", 0f);
        __instance.mainScreenPass.SetFloat("_BloodAmount", 1f);
        __instance.mainScreenPass.SetFloat("_Stamina", 1f);
        __instance.mainScreenPass.SetFloat("_Consciousness", 1f);
        __instance.mainScreenPass.SetFloat("_FrostAmount", 0f);
        __instance.mainScreenPass.SetFloat("_OverheatAmount", 0f);
        __instance.mainScreenPass.SetFloat("_BadFocusAmount", 0f);
        __instance.mainScreenPass.SetFloat("_InsanityFX", 0f);
        __instance.mainScreenPass.SetFloat("_Dirtyness", 0f);

        __instance.blurPass.SetFloat("_BlurIntensity", 0f);
        __instance.blurPass.SetFloat("_HungerIntensity", 0f);
        __instance.blurPass.SetFloat("_DropletAmount", 0f);
        __instance.blurPass.SetFloat("_SicknessAmount", 0f);
        __instance.blurPass.SetFloat("_Insanity", 0f);

        __instance.bonusPass.SetFloat("_Intensity", 0f);
        __instance.bonusPass.SetFloat("_Distort", 0f);
        __instance.bonusPass.SetFloat("_FlipScreen", 0f);

        __instance.damagePass.SetFloat("_EyeDamage", 0f);
        __instance.damagePass.SetFloat("_BrainDamage", 0f);
        __instance.damagePass.SetFloat("_Bloodloss", 0f);
        __instance.damagePass.SetFloat("_RadAmount", 0f);
    }

    // these commands act very similarly to those of the same names in Half-Life
    // godmode basically makes you invincible while buddha lets you take as much damage as you want but never go unconscious or die
    // also makes you have at least 30 stamina and energy and at least 50 brain health
    private static void DoBuddhaProcedure(Body body)
    {
        if (body.brainHealth < 50f) body.brainHealth = 50f;
        if (body.energy < 30f) body.energy = 30f;
        if (body.stamina < 30f) body.stamina = 30f;

        // so you dont go unconscious
        if (body.painShock > 60f) body.painShock = 60f;
        if (body.consciousness < 60f) body.consciousness = 60f;
        var head = body.LimbByName("Head");

        // if head muscle health is low enough (0 i think) you go unconscious from concussion so make it at least 10
        if (head.muscleHealth < 10f) head.muscleHealth = 10f;

        body.triedRollingLastStand = false;
        body.succesfullyRolledLastStand = false;
    }

    private static void DoGodProcedure(Body body)
    {
        foreach (Limb limb in body.limbs)
        {
            limb.Heal();
            if (limb.dismembered && !CommandPatcher.GodAllowDismember)
            {
                limb.Reattach();
            }
        }

        if (!CommandPatcher.GodAllowDismember)
        {
            body.disfigured = false;
            body.eyeGone = false;
        }

        body.brainHealth = 100f;
        body.bloodVolume = 100f;
        body.bloodOxygen = 100f;
        body.bloodPressure = 120f;
        body.heartRate = 70f;
        body.bloodVesselSize = 1f;
        body.bloodViscosity = 0f;
        body.respiratoryRate = 100f;
        body.strokeAmount = 0f;
        body.hasPulmonaryEmbolism = false;
        body.fibrillationProgress = 0f;
        body.hunger = 100f;
        body.thirst = 100f;
        body.septicShock = 0f;
        body.temperature = 37f;
        body.sicknessAmount = 0f;
        body.consciousness = 100f;
        body.stamina = 100f;
        body.energy = 100f;
        body.happiness = 0f;
        body.weightOffset = 0f;
        body.radiationSickness = 0f;
        body.internalBleeding = 0f;
        body.hemothorax = 0f;
        body.traumaAmount = 0f;
        body.dirtyness = 0f;
        body.wetness = 0f;
        body.badSleepAmount = 0f;
        body.hearingLoss = 0f;
        body.antidepressantHappiness = 0f;
        body.antibioticImmunityTime = 0f;
        body.brainGrowSickness = 0f;
        body.triedRollingLastStand = false;
        body.succesfullyRolledLastStand = false;
        body.lastStandTime = -1000f;
        body.adrenaline = 0f;
        body.curAdrenaline = 0f;
        body.venomCurrent = 0f;
        body.venomTotal = 0f;
        body.shock = 0f;
        body.clawHealth = 100f;
        body.bloodPressureChangeFromMedicine = 0f;
        body.caffeinated = 0f;
        body.clawRegrowTime = 0f;
        body.venomFake = 0f;
        body.barotrauma = 0f;
    }

    public static void Patch()
    {
        MethodInfo method = AccessTools.Method(typeof(ConsoleScript), "CheckForCheats");
        if (method != null)
        {
            Plugin.Harmony.Patch(method, prefix: new HarmonyMethod(typeof(CommandPatcher), nameof(Prefix)));
            Traverse.Create(ConsoleScript.instance).Method("LogToConsole", [$"{MyPluginInfo.PLUGIN_GUID}: Patched ConsoleScript.CheckForCheats"]).GetValue();
        } else
        {
            Plugin.Logger.LogError("Method ConsoleScript.CheckForCheats wasn't found / couldn't be patched");
            Traverse.Create(ConsoleScript.instance).Method("LogToConsole", [$"{MyPluginInfo.PLUGIN_GUID}: Method ConsoleScript.CheckForCheats wasn't found / couldn't be patched"]).GetValue();
        }

        MethodInfo stmethod = AccessTools.Method(typeof(ConsoleScript), "RegisterAllCommands");
        if (stmethod != null)
        {
            Plugin.Harmony.Patch(stmethod, postfix: new HarmonyMethod(typeof(CommandPatcher), nameof(RegisterPostfix)));
            Traverse.Create(ConsoleScript.instance).Method("LogToConsole", [$"{MyPluginInfo.PLUGIN_GUID}: Patched ConsoleScript.RegisterAllCommands"]).GetValue();
        }
        else
        {
            Plugin.Logger.LogError("Method ConsoleScript.RegisterAllCommands wasn't found / couldn't be patched");
            Traverse.Create(ConsoleScript.instance).Method("LogToConsole", [$"{MyPluginInfo.PLUGIN_GUID}: Method ConsoleScript.RegisterAllCommands wasn't found / couldn't be patched"]).GetValue();
        }

        MethodInfo upd = AccessTools.Method(typeof(ConsoleScript), "Update");
        if (upd != null)
        {
            Plugin.Harmony.Patch(upd, postfix: new HarmonyMethod(typeof(CommandPatcher), nameof(UpdatePostfix)));
            Traverse.Create(ConsoleScript.instance).Method("LogToConsole", [$"{MyPluginInfo.PLUGIN_GUID}: Patched ConsoleScript.Update"]).GetValue();
        }
        else
        {
            Plugin.Logger.LogError("Method ConsoleScript.Update wasn't found / couldn't be patched");
            Traverse.Create(ConsoleScript.instance).Method("LogToConsole", [$"{MyPluginInfo.PLUGIN_GUID}: Method ConsoleScript.Update wasn't found / couldn't be patched"]).GetValue();
        }

        MethodInfo sce = AccessTools.Method(typeof(ConsoleScript), "SceneChanged");
        if (sce != null)
        {
            Plugin.Harmony.Patch(sce, postfix: new HarmonyMethod(typeof(CommandPatcher), nameof(SceneChanged)));
            Traverse.Create(ConsoleScript.instance).Method("LogToConsole", [$"{MyPluginInfo.PLUGIN_GUID}: Patched ConsoleScript.SceneChanged"]).GetValue();
        }
        else
        {
            Plugin.Logger.LogError("Method ConsoleScript.SceneChanged wasn't found / couldn't be patched");
            Traverse.Create(ConsoleScript.instance).Method("LogToConsole", [$"{MyPluginInfo.PLUGIN_GUID}: Method ConsoleScript.SceneChanged wasn't found / couldn't be patched"]).GetValue();
        }

        MethodInfo sha = AccessTools.Method(typeof(PlayerCamera), "HandleScreenShaders");
        if (sha != null)
        {
            Plugin.Harmony.Patch(sha, postfix: new HarmonyMethod(typeof(CommandPatcher), nameof(ScreenShadersPostfix)));
            Traverse.Create(ConsoleScript.instance).Method("LogToConsole", [$"{MyPluginInfo.PLUGIN_GUID}: Patched PlayerCamera.HandleScreenShaders"]).GetValue();
        }
        else
        {
            Plugin.Logger.LogError("Method PlayerCamera.HandleScreenShaders wasn't found / couldn't be patched");
            Traverse.Create(ConsoleScript.instance).Method("LogToConsole", [$"{MyPluginInfo.PLUGIN_GUID}: Method PlayerCamera.HandleScreenShaders wasn't found / couldn't be patched"]).GetValue();
        }
    }
}
