using UnityEngine;

public class PlainHud : MonoBehaviour
{
    void OnGUI()
    {
        Game game = GetComponent<Game>();
        GUIStyle text = new GUIStyle(GUI.skin.label) { fontSize = Screen.height / 28 };
        GUI.Label(new Rect(20, 15, 900, 60), $"Монеты: {game.Taken} / {game.Total}    Время: {game.Seconds:0}", text);
        GUI.Label(new Rect(20, Screen.height - 50, 1200, 60), "WASD - идти, пробел - прыжок, R - заново, Tab - другая версия", text);
        if (game.coins.Count > 0) return;
        text.alignment = TextAnchor.MiddleCenter;
        text.fontSize = Screen.height / 12;
        GUI.Label(new Rect(0, 0, Screen.width, Screen.height), $"Победа! {game.Seconds:0.0} сек", text);
    }
}
