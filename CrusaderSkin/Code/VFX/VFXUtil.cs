using Godot;
using MegaCrit.Sts2.Core.Assets;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.Nodes.Rooms;
using MegaCrit.Sts2.Core.TestSupport;
using System.Collections.Concurrent;

namespace CrusaderSkin.Code.VFX;

public static class VFXUtil
{
    public static readonly ConcurrentDictionary<string, string> EffectPaths = new()  //一共12个不重复的特效路径
    {
        ["CardPlay/Smite"] = "res://crusader_assets/Effects/SmiteEffect.tscn",
        ["CardPlay/Smite_Recover"] = "res://crusader_assets/Effects/SmiteRecoverEffect.tscn",
        ["CardPlay/Accus_Recover"] = "res://crusader_assets/Effects/ScriptureRecoverEffect.tscn",
        ["CardPlay/Heal_Recover"] = "res://crusader_assets/Effects/ScriptureRecoverEffect.tscn",
        ["CardPlay/Holy_Recover"] = "res://crusader_assets/Effects/HolyRecoverEffect.tscn",
        ["CardPlay/Reap"] = "res://crusader_assets/Effects/ReapEffect.tscn",
        ["CardPlay/Bulwark"] = "res://crusader_assets/Effects/BulwarkEffect.tscn",
        ["CardPlay/Tenacity"] = "res://crusader_assets/Effects/BulwarkEffect.tscn",
        ["CardPlay/Tenacity_Recover"] = "res://crusader_assets/Effects/BannerRecoverEffect.tscn",
        ["CardPlay/Insp"] = "res://crusader_assets/Effects/InspEffect.tscn",
        ["CardPlay/Insp_Recover"] = "res://crusader_assets/Effects/BannerRecoverEffect.tscn",
        ["CardPlay/Rally"] = "res://crusader_assets/Effects/RallyEffect.tscn",
        ["CardPlay/Rally_Recover"] = "res://crusader_assets/Effects/BannerRecoverEffect.tscn",
        ["CardPlay/Stun"] = "res://crusader_assets/Effects/StunEffect.tscn",
        ["CardPlay/Stun_Recover"] = "res://crusader_assets/Effects/StunRecoverEffect.tscn",
        ["CardPlay/Mercy"] = "res://crusader_assets/Effects/MercyEffect.tscn"
    };

    // Mod 独立的场景缓存（避免被 PreloadManager 清理）
    public static readonly ConcurrentDictionary<string, PackedScene> ModSceneCache = new();

    public static Node2D GetVFXNode(string scenePath)
    {
        return GetVFXNode<Node2D>(scenePath);
    }

    public static T GetVFXNode<T>(string scenePath) where T : Node2D
    {
        if (ModSceneCache.TryGetValue(scenePath, out var modScene))
        {
            return modScene.Instantiate<T>();
        }
        return PreloadManager.Cache.GetScene(scenePath).Instantiate<T>();
    }

    //Just for example. Not used.
    public static Node2D? PlaySimple(string scenePath, Vector2 position, float lifetime = 5f)
    {
        if (!TestMode.IsOn && NCombatRoom.Instance != null)
        {
            Node2D node2D = GetVFXNode(scenePath);
            NCombatRoom.Instance.CombatVfxContainer.AddChildSafely(node2D);
            node2D.GlobalPosition = position;

            // 创建定时器，超时后销毁
            SceneTreeTimer timer = node2D.GetTree().CreateTimer(lifetime);
            timer.Timeout += () => {
                if (GodotObject.IsInstanceValid(node2D))
                {
                    node2D.QueueFreeSafely();
                }
            };
            return node2D;
        }
        return null;
    }
}