using System;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;

// Автопроверка: запуск с "-bot ПАПКА" сам проходит обе версии и сохраняет кадры.
public class Bot : MonoBehaviour
{
    string folder;
    int frame;
    float stuck, side, wonAt;
    Vector3 last;

    [RuntimeInitializeOnLoadMethod]
    static void Launch()
    {
        string[] args = Environment.GetCommandLineArgs();
        int i = Array.IndexOf(args, "-bot");
        if (i < 0) return;
        Bot bot = new GameObject("Bot").AddComponent<Bot>();
        bot.folder = args[i + 1];
        DontDestroyOnLoad(bot);
        Time.captureFramerate = 30;
    }

    void Update()
    {
        Game game = FindAnyObjectByType<Game>();
        if (!game) return;
        string scene = SceneManager.GetActiveScene().name;
        frame++;
        if (frame % 3 == 0) ScreenCapture.CaptureScreenshot(Path.Combine(folder, $"{scene}_{frame / 3:0000}.png"));

        Vector3 me = game.player.transform.position;
        if (frame < 45) return;                               // сначала постоять и помахать
        if (game.coins.Count > 0 && frame < 30 * 120)
        {
            Transform next = game.coins.OrderBy(c => Vector3.Distance(c.position, me)).First();
            Vector3 to = Vector3.ProjectOnPlane(next.position - me, Vector3.up).normalized;
            stuck = Vector3.Distance(me, last) < 0.05f ? stuck + 1 : stuck;
            if (stuck > 8) { side = 25; stuck = 0; }           // упёрся в препятствие: обойти сбоку
            if (side-- > 0) to = Quaternion.Euler(0, 75, 0) * to;
            game.player.botDirection = to;
            last = me;
            return;
        }
        game.player.botDirection = Vector3.zero;
        if (++wonAt < 75) return;
        Debug.Log($"BOT {scene}: {game.Taken}/{game.Total} coins, {game.Seconds:0.0} s");
        bool done = scene == "Polished";
        frame = 0; wonAt = 0;
        if (done) Application.Quit(); else SceneManager.LoadScene(game.otherScene);
    }
}
