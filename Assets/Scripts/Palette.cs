using UnityEngine;

// Единственное место, где заданы цвета красивой версии.
public static class Palette
{
    public static readonly Color Sun = Hex("FFE6BC"), SkyTop = Hex("2F8FE0"), Horizon = Hex("CDEBF4"), Shade = Hex("7FA6C9"), Earth = Hex("8B7350"),
        Gold = Hex("FFC83A"), Coral = Hex("FF7B6B"), Cream = Hex("FFF6E0"), Ink = Hex("17364A"), Sand = Hex("F0D49A");
    static Color Hex(string h) { ColorUtility.TryParseHtmlString("#" + h, out Color c); return c; }
    public static Color Fade(Color c, float a) { c.a = a; return c; }
}
