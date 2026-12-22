using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

// Оформление красивой версии: свет, небо, вода, туман, пост-обработка.
public static partial class BuildAll
{
    static void DecoratePolished(Game game, GameObject world)
    {
        var urp = AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>("Assets/URP.asset");
        var renderer = AssetDatabase.LoadAssetAtPath<UniversalRendererData>("Assets/URP_Renderer.asset");
        renderer.copyDepthMode = CopyDepthMode.AfterOpaques; EditorUtility.SetDirty(renderer);   // воде нужна глубина дна до её рисования
        urp.supportsCameraDepthTexture = true; urp.supportsHDR = true; EditorUtility.SetDirty(urp);

        var ground = Lit("IslandB", Color.white, .05f);
        ground.mainTexture = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Models/T_Island_BC.png");
        foreach (var r in world.GetComponentsInChildren<Renderer>())
        {
            if (r.name == "Island") r.sharedMaterial = ground;
            if (r.name == "GrassField") r.shadowCastingMode = ShadowCastingMode.Off;
        }
        var gold = Lit("GoldB", Palette.Gold, .85f); gold.SetFloat("_Metallic", .55f);
        gold.EnableKeyword("_EMISSION"); gold.SetColor("_EmissionColor", Palette.Gold.linear * .55f);
        foreach (var c in game.coins) c.GetComponentInChildren<Renderer>().sharedMaterial = gold;

        var sun = RenderSettings.sun; sun.color = Palette.Sun; sun.intensity = 1.35f; sun.shadowStrength = .8f; sun.transform.rotation = Quaternion.Euler(42, -48, 0);
        RenderSettings.ambientMode = AmbientMode.Trilight;
        RenderSettings.ambientSkyColor = Palette.Shade; RenderSettings.ambientEquatorColor = Color.Lerp(Palette.Shade, Palette.Horizon, .5f) * .8f; RenderSettings.ambientGroundColor = Palette.Earth * .7f;
        RenderSettings.fog = true; RenderSettings.fogMode = FogMode.Linear; RenderSettings.fogColor = Palette.Horizon; RenderSettings.fogStartDistance = 35; RenderSettings.fogEndDistance = 260;

        var sky = new Material(Shader.Find("Ostrov/Sky")); sky.SetColor("_Top", Palette.SkyTop); sky.SetColor("_Horizon", Palette.Horizon);
        AssetDatabase.CreateAsset(sky, "Assets/SkyB.mat"); RenderSettings.skybox = sky;
        var water = new Material(Shader.Find("Ostrov/Water")); AssetDatabase.CreateAsset(water, "Assets/WaterB.mat");
        var sea = GameObject.CreatePrimitive(PrimitiveType.Plane); sea.name = "Sea"; Object.DestroyImmediate(sea.GetComponent<Collider>());
        sea.transform.localScale = Vector3.one * 60; sea.GetComponent<Renderer>().sharedMaterial = water; sea.GetComponent<Renderer>().shadowCastingMode = ShadowCastingMode.Off;

        var profile = ScriptableObject.CreateInstance<VolumeProfile>(); AssetDatabase.CreateAsset(profile, "Assets/LookB.asset");
        T Add<T>() where T : VolumeComponent { var c = profile.Add<T>(); AssetDatabase.AddObjectToAsset(c, profile); return c; }
        Add<Tonemapping>().mode.Override(TonemappingMode.Neutral);
        var bloom = Add<Bloom>(); bloom.intensity.Override(.35f); bloom.threshold.Override(1.1f);
        Add<Vignette>().intensity.Override(.2f);
        var color = Add<ColorAdjustments>(); color.saturation.Override(12); color.contrast.Override(8); color.postExposure.Override(.1f);
        EditorUtility.SetDirty(profile); AssetDatabase.SaveAssets();
        var volume = new GameObject("Look").AddComponent<Volume>(); volume.isGlobal = true; volume.sharedProfile = profile;
        var view = Camera.main.gameObject.AddComponent<UniversalAdditionalCameraData>(); view.renderPostProcessing = true; view.requiresDepthTexture = true;

        var dust = new Material(Shader.Find("Sprites/Default")) { mainTexture = AssetDatabase.GetBuiltinExtraResource<Texture2D>("Default-Particle.psd") };
        AssetDatabase.CreateAsset(dust, "Assets/ParticleB.mat");
        game.gameObject.AddComponent<Juice>().particleMaterial = dust;
    }
}
