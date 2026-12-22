using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

// Собирает обе сцены и игру. Меню: Ostrov > Build.
public static partial class BuildAll
{
    static readonly Vector2[] Coins = { new(0,-8), new(6,-5), new(11,1), new(8,8), new(1,12), new(-6,9), new(-5,4), new(-12,3), new(-13,-5), new(-7,-10), new(3,-14), new(14,-7) };

    class ModelSettings : AssetPostprocessor
    {
        void OnPreprocessModel()
        {
            ModelImporter m = (ModelImporter)assetImporter;
            bool boy = assetPath.EndsWith("Boy.fbx");
            m.animationType = boy ? ModelImporterAnimationType.Legacy : ModelImporterAnimationType.None;
            m.isReadable = true;
            if (boy) m.generateAnimations = ModelImporterGenerateAnimations.GenerateAnimations;
        }
        void OnPostprocessAnimation(GameObject root, AnimationClip clip)
        {
            clip.name = clip.name.Split('|').Last();
            clip.wrapMode = WrapMode.Loop;
        }
    }

    [MenuItem("Ostrov/Build")]
    public static void Run()
    {
        SetupProject();
        MakeScene("Plain", "Polished", "A", DecoratePlain);
        MakeScene("Polished", "Plain", "B", DecoratePolished);
        string[] scenes = { "Assets/Plain.unity", "Assets/Polished.unity" };
        EditorBuildSettings.scenes = scenes.Select(s => new EditorBuildSettingsScene(s, true)).ToArray();
        BuildReport r = BuildPipeline.BuildPlayer(scenes, "Build/OstrovMonet.exe", BuildTarget.StandaloneWindows64, BuildOptions.None);
        Debug.Log($"BUILD {r.summary.result} {r.summary.totalErrors} errors");
        if (r.summary.result != BuildResult.Succeeded && Application.isBatchMode) EditorApplication.Exit(1);
    }

    static void SetupProject()
    {
        PlayerSettings.companyName = "Abdulloh"; PlayerSettings.productName = "Ostrov Monet";
        PlayerSettings.colorSpace = ColorSpace.Linear;
        PlayerSettings.fullScreenMode = FullScreenMode.Windowed;
        PlayerSettings.defaultScreenWidth = 1280; PlayerSettings.defaultScreenHeight = 720;
        PlayerSettings.resizableWindow = true; PlayerSettings.runInBackground = true;
        if (!AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>("Assets/URP.asset"))
        {
            var data = ScriptableObject.CreateInstance<UniversalRendererData>();
            AssetDatabase.CreateAsset(data, "Assets/URP_Renderer.asset");
            data.postProcessData = AssetDatabase.LoadAssetAtPath<PostProcessData>("Packages/com.unity.render-pipelines.universal/Runtime/Data/PostProcessData.asset");
            ResourceReloader.ReloadAllNullIn(data, UniversalRenderPipelineAsset.packagePath);
            AssetDatabase.CreateAsset(UniversalRenderPipelineAsset.Create(data), "Assets/URP.asset");
        }
        var urp = AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>("Assets/URP.asset");
        urp.shadowDistance = 60; urp.msaaSampleCount = 4; EditorUtility.SetDirty(urp);
        GraphicsSettings.defaultRenderPipeline = urp; QualitySettings.renderPipeline = urp;
        AssetDatabase.SaveAssets();
        AssetDatabase.ImportAsset("Assets/Models", ImportAssetOptions.ImportRecursive | ImportAssetOptions.ForceUpdate);
    }

    static GameObject Spawn(string path, Vector3 at = default)
    {
        var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
        if (!prefab) throw new System.Exception("No model " + path);
        var o = (GameObject)PrefabUtility.InstantiatePrefab(prefab); o.transform.position = at; return o;
    }

    static Vector3 Ground(float x, float z)
    {
        // Ищем именно землю, а не верхушку пальмы.
        foreach (var h in Physics.RaycastAll(new Vector3(x, 50, z), Vector3.down, 100).OrderBy(h => h.distance))
            if (h.collider.name.StartsWith("Island")) return h.point;
        throw new System.Exception($"No ground at {x}, {z}");
    }

    static void MakeScene(string name, string other, string version, System.Action<Game, GameObject> decorate)
    {
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene);
        var world = Spawn($"Assets/Models/World{version}.fbx");
        foreach (var f in world.GetComponentsInChildren<MeshFilter>())
        {
            f.gameObject.isStatic = true;
            if (f.name.StartsWith("Island") || f.name.StartsWith("Rock")) f.gameObject.AddComponent<MeshCollider>();
            if (f.name.StartsWith("Palm"))
            {
                Bounds b = f.GetComponent<Renderer>().bounds;
                var trunk = new GameObject("Trunk").AddComponent<CapsuleCollider>();
                // низ ствола: средняя точка самых нижних вершин
                var low = f.sharedMesh.vertices.Select(v => f.transform.TransformPoint(v)).Where(v => v.y < b.min.y + .3f).ToArray();
                trunk.transform.position = low.Aggregate(Vector3.zero, (s, v) => s + v) / low.Length;
                trunk.center = Vector3.up * 1.5f; trunk.height = 4; trunk.radius = .28f;
            }
        }
        Physics.SyncTransforms();

        var player = new GameObject("Player"); player.transform.position = Ground(0, -5) + Vector3.up * .1f;
        player.transform.rotation = Quaternion.Euler(0, 180, 0);
        var cc = player.AddComponent<CharacterController>(); cc.height = 1.5f; cc.radius = .3f; cc.center = Vector3.up * .78f; cc.slopeLimit = 55;
        var boy = Spawn("Assets/Models/Boy.fbx"); boy.transform.SetParent(player.transform, false); boy.transform.localScale *= 1.15f;
        var p = player.AddComponent<Player>();

        var game = new GameObject("Game").AddComponent<Game>(); game.player = p; game.otherScene = other; game.coins = new List<Transform>();
        foreach (var c in Coins)
        {
            var coin = Spawn($"Assets/Models/Coin{version}.fbx", Ground(c.x, c.y) + Vector3.up * .8f); coin.name = "Coin";
            if (coin.transform.position.y < .9f) Debug.LogWarning("LOWCOIN " + c);
            game.coins.Add(coin.transform);
        }
        var cam = new GameObject("Main Camera") { tag = "MainCamera" }.AddComponent<Camera>(); cam.gameObject.AddComponent<AudioListener>();
        var follow = cam.gameObject.AddComponent<FollowCamera>(); follow.target = player.transform;
        cam.transform.position = player.transform.position + follow.offset; cam.fieldOfView = 55;
        var sun = new GameObject("Sun").AddComponent<Light>(); sun.type = LightType.Directional; sun.shadows = LightShadows.Soft; sun.transform.rotation = Quaternion.Euler(50, -30, 0);
        RenderSettings.sun = sun;
        decorate(game, world);
        EditorSceneManager.SaveScene(scene, $"Assets/{name}.unity");
    }

    static Material Lit(string name, Color color, float smooth)
    {
        var m = new Material(Shader.Find("Universal Render Pipeline/Lit")) { color = color }; m.SetFloat("_Smoothness", smooth);
        AssetDatabase.CreateAsset(m, $"Assets/{name}.mat"); return m;
    }

    static void DecoratePlain(Game game, GameObject world)
    {
        game.gameObject.AddComponent<PlainHud>();
        var sea = GameObject.CreatePrimitive(PrimitiveType.Plane); sea.name = "Sea"; Object.DestroyImmediate(sea.GetComponent<Collider>());
        sea.transform.localScale = Vector3.one * 60; sea.GetComponent<Renderer>().sharedMaterial = Lit("SeaA", new Color(.1f, .4f, .65f), .8f);
        RenderSettings.skybox = AssetDatabase.GetBuiltinExtraResource<Material>("Default-Skybox.mat");
    }
}
