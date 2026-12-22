using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;

// Правила: собери все монетки. R = заново, Tab = другая версия, Esc = выход.
public class Game : MonoBehaviour
{
    public Player player;
    public List<Transform> coins;
    public string otherScene;

    public event Action<Vector3> CoinTaken;
    public event Action Won;
    public int Total { get; private set; }
    public int Taken => Total - coins.Count;
    public float Seconds { get; private set; }

    void Awake() => Total = coins.Count;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape)) Application.Quit();
        if (Input.GetKeyDown(KeyCode.R)) SceneManager.LoadScene(gameObject.scene.name);
        if (Input.GetKeyDown(KeyCode.Tab)) SceneManager.LoadScene(otherScene);
        if (coins.Count == 0) return;

        Seconds += Time.deltaTime;
        foreach (Transform coin in coins.ToArray())
        {
            coin.Rotate(0, 120 * Time.deltaTime, 0, Space.World);
            if (Vector3.Distance(coin.position, player.transform.position + Vector3.up * 0.7f) > 1.1f) continue;
            coins.Remove(coin);
            Vector3 where = coin.position;
            Destroy(coin.gameObject);
            CoinTaken?.Invoke(where);
            if (coins.Count == 0) Won?.Invoke();
        }
    }
}
