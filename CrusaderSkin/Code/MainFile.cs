using CrusaderSkin.Code.ModConfig;
using CrusaderSkin.Code.VFX;
using Godot;
using Godot.Bridge;
using HarmonyLib;
using MegaCrit.Sts2.Core.Logging;
using MegaCrit.Sts2.Core.Modding;

namespace CrusaderSkin.Code;

// 必须要加的属性，用于注册Mod。字符串和初始化函数命名一致。
[ModInitializer(nameof(Init))]
public class Entry
{
    public const string ModId = "CrusaderSkin";
    // 初始化函数
    public static void Init()
    {
        PreloadEffectScenes();
        // 打patch（即修改游戏代码的功能）用
        // 传入参数随意，只要不和其他人撞车即可
        var harmony = new Harmony(ModId);
        harmony.PatchAll();
        // 使得tscn可以加载自定义脚本
        ScriptManagerBridge.LookupScriptsInAssembly(typeof(Entry).Assembly);
        Log.Info("[CrusaderSkin] CrusaderSkinMod initialized!");
    }

    private static void PreloadEffectScenes()
    {
        if (!CrusaderSettings.PreloadVFXOnGameLaunch)
        {
            Log.Info($"[Crusader Skin] VFX will not preload.");
            return;
        }

        int count = 0;
        foreach (var pathPairs in VFXUtil.EffectPaths)
        {
            string path = pathPairs.Value;
            if (string.IsNullOrEmpty(path)) continue;
            if (VFXUtil.ModSceneCache.ContainsKey(path)) continue;

            var scene = ResourceLoader.Load<PackedScene>(path, null, ResourceLoader.CacheMode.Reuse);
            if (scene != null)
            {
                VFXUtil.ModSceneCache[path] = scene;
                count++;
            }
            else
            {
                Log.Warn($"[Crusader Skin] {pathPairs.Key} VFX preload failed.");
            }
        }
        Log.Info($"[CrusaderSkin] successfully preloaded VFXs : {count} (should be 12).");
    }
}