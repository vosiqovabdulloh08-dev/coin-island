using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

// Отклик красивой версии: звук, искры, прыжок героя, счётчик, баннер победы.
public class Juice : MonoBehaviour
{
    public Material particleMaterial;
    Game game;
    Transform body;
    Vector3 bodyScale;
    AudioSource effects;
    AudioClip blip, sting;
    ParticleSystem sparks, confetti, puffs;
    Text counter, clock, banner;
    RectTransform panel;
    Image flash;
    Vector3 lastStep;

    void Start()
    {
        game = GetComponent<Game>();
        body = game.player.GetComponentInChildren<Animation>().transform;
        bodyScale = body.localScale;
        effects = gameObject.AddComponent<AudioSource>();
        blip = Clip(.16f, t => Mathf.Sin(2 * Mathf.PI * (880 * t + 1375 * t * t)) * Mathf.Exp(-14 * t) * .5f);
        sting = Clip(1.1f, t =>
        {
            float[] notes = { 523, 659, 784, 1047 }; float s = 0;
            for (int i = 0; i < 4; i++) if (t > i * .13f) s += Mathf.Sin(2 * Mathf.PI * notes[i] * (t - i * .13f)) * Mathf.Exp(-4 * (t - i * .13f));
            return s * .25f;
        });
        AudioSource sea = gameObject.AddComponent<AudioSource>();
        float brown = 0; var random = new System.Random(1);
        sea.clip = Clip(8, t => { brown = Mathf.Clamp(brown * .985f + ((float)random.NextDouble() - .5f) * .12f, -1, 1); return brown * (.45f + .4f * Mathf.Sin(2 * Mathf.PI * t / 4)); });
        sea.loop = true; sea.volume = .35f; sea.Play();

        sparks = Particles("Sparks", Palette.Gold, Palette.Cream, .6f, 3.2f, .16f, 1);
        confetti = Particles("Confetti", Palette.Coral, Palette.Gold, 1.4f, 7, .2f, 1);
        puffs = Particles("Puffs", Palette.Sand, Palette.Cream, .4f, .6f, .22f, -.1f);
        BuildHud();
        game.CoinTaken += where =>
        {
            sparks.transform.position = where; sparks.Emit(14);
            effects.pitch = UnityEngine.Random.Range(.95f, 1.08f); effects.PlayOneShot(blip);
            StartCoroutine(Tween(.28f, t => { float k = Mathf.Sin(t * Mathf.PI); body.localScale = Vector3.Scale(bodyScale, new Vector3(1 + .10f * k, 1 + .18f * k, 1 + .10f * k)); panel.localScale = Vector3.one * (1 + .14f * k); }));
        };
        game.Won += () =>
        {
            effects.pitch = 1; effects.PlayOneShot(sting);
            confetti.transform.position = game.player.transform.position + Vector3.up * 1.5f; confetti.Emit(60);
            banner.text = $"Победа!\n<size=44>{game.Seconds:0.0} сек  ·  R – ещё раз</size>";
            StartCoroutine(Tween(.3f, t => flash.color = Palette.Fade(Palette.Gold, .5f * (1 - t))));
            StartCoroutine(Tween(.45f, t => { float u = t - 1; banner.transform.localScale = Vector3.one * (1 + 2.7f * u * u * u + 1.7f * u * u); }));
        };
    }

    void Update()
    {
        counter.text = $"{game.Taken} / {game.Total}";
        clock.text = $"{(int)game.Seconds / 60}:{(int)game.Seconds % 60:00}";
        Vector3 feet = game.player.transform.position;
        if (Vector3.Distance(feet, lastStep) < .9f) return;
        lastStep = feet; puffs.transform.position = feet + Vector3.up * .08f; puffs.Emit(3);
    }

    static IEnumerator Tween(float seconds, Action<float> apply)
    {
        for (float t = 0; t < 1; t += Time.unscaledDeltaTime / seconds) { apply(t); yield return null; }
        apply(1);
    }

    static AudioClip Clip(float seconds, Func<float, float> wave)
    {
        const int rate = 44100; float[] data = new float[(int)(seconds * rate)];
        for (int i = 0; i < data.Length; i++)
        {
            float t = (float)i / rate, edge = Mathf.Min(t, seconds - t) / .005f;   // плавные края, чтобы не щёлкало
            data[i] = wave(t) * Mathf.Clamp01(edge);
        }
        AudioClip clip = AudioClip.Create("synth", data.Length, 1, rate, false); clip.SetData(data, 0); return clip;
    }

    ParticleSystem Particles(string name, Color a, Color b, float life, float speed, float size, float gravity)
    {
        var p = new GameObject(name).AddComponent<ParticleSystem>();
        p.Stop();
        var main = p.main; main.startColor = new ParticleSystem.MinMaxGradient(a, b); main.startLifetime = life; main.gravityModifier = gravity; main.loop = false;
        main.startSpeed = new ParticleSystem.MinMaxCurve(speed * .5f, speed); main.startSize = new ParticleSystem.MinMaxCurve(size * .5f, size); main.simulationSpace = ParticleSystemSimulationSpace.World;
        var emission = p.emission; emission.enabled = false;
        var shape = p.shape; shape.shapeType = ParticleSystemShapeType.Hemisphere; shape.radius = .15f; shape.rotation = new Vector3(-90, 0, 0);
        var shrink = p.sizeOverLifetime; shrink.enabled = true; shrink.size = new ParticleSystem.MinMaxCurve(1, AnimationCurve.Linear(0, 1, 1, 0));
        p.GetComponent<ParticleSystemRenderer>().sharedMaterial = particleMaterial;
        return p;
    }

    void BuildHud()
    {
        var canvas = new GameObject("HUD").AddComponent<Canvas>(); canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        var scaler = canvas.gameObject.AddComponent<CanvasScaler>(); scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize; scaler.referenceResolution = new Vector2(1280, 720); scaler.matchWidthOrHeight = 1;
        Sprite round = RoundSprite();
        flash = Box(canvas.transform, null, Color.clear, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
        Image back = Box(canvas.transform, round, Palette.Fade(Palette.Ink, .78f), new Vector2(0, 1), new Vector2(0, 1), new Vector2(24, -84), new Vector2(304, -24));
        panel = back.rectTransform;
        Box(panel, round, Palette.Gold, new Vector2(0, .5f), new Vector2(0, .5f), new Vector2(14, -18), new Vector2(50, 18));
        counter = Label(panel, 32, Palette.Cream, TextAnchor.MiddleLeft, new Vector2(62, 0), new Vector2(0, 0));
        clock = Label(panel, 26, Palette.Sand, TextAnchor.MiddleRight, Vector2.zero, new Vector2(-22, 0));
        Image tip = Box(canvas.transform, round, Palette.Fade(Palette.Ink, .6f), new Vector2(.5f, 0), new Vector2(.5f, 0), new Vector2(-380, 18), new Vector2(380, 58));
        Label(tip.transform, 19, Palette.Cream, TextAnchor.MiddleCenter, Vector2.zero, Vector2.zero).text = "WASD – идти    Пробел – прыжок    R – заново    Tab – другая версия";
        banner = Label(canvas.transform, 104, Palette.Cream, TextAnchor.MiddleCenter, Vector2.zero, Vector2.zero);
        banner.gameObject.AddComponent<Outline>().effectColor = Palette.Ink; banner.GetComponent<Outline>().effectDistance = new Vector2(3, -3);
        banner.transform.localScale = Vector3.zero;
    }

    static Image Box(Transform parent, Sprite sprite, Color color, Vector2 min, Vector2 max, Vector2 from, Vector2 to)
    {
        var i = new GameObject("Box").AddComponent<Image>(); i.transform.SetParent(parent, false); i.sprite = sprite; i.type = Image.Type.Sliced; i.color = color; i.raycastTarget = false;
        i.rectTransform.anchorMin = min; i.rectTransform.anchorMax = max; i.rectTransform.offsetMin = from; i.rectTransform.offsetMax = to; return i;
    }

    static Text Label(Transform parent, int size, Color color, TextAnchor anchor, Vector2 from, Vector2 to)
    {
        var t = new GameObject("Text").AddComponent<Text>(); t.transform.SetParent(parent, false); t.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        t.fontSize = size; t.fontStyle = FontStyle.Bold; t.color = color; t.alignment = anchor; t.raycastTarget = false;
        t.rectTransform.anchorMin = Vector2.zero; t.rectTransform.anchorMax = Vector2.one; t.rectTransform.offsetMin = from; t.rectTransform.offsetMax = to; return t;
    }

    static Sprite RoundSprite()
    {
        const int n = 64; var t = new Texture2D(n, n, TextureFormat.RGBA32, false);
        for (int y = 0; y < n; y++) for (int x = 0; x < n; x++)
            t.SetPixel(x, y, new Color(1, 1, 1, Mathf.Clamp01(n / 2f - Vector2.Distance(new Vector2(x + .5f, y + .5f), Vector2.one * n / 2f))));
        t.Apply();
        return Sprite.Create(t, new Rect(0, 0, n, n), Vector2.one / 2, 180, 0, SpriteMeshType.FullRect, Vector4.one * 31);
    }
}
