// Compiled only into the disposable smoke-test player on an isolated Windows runner.
using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public partial class MainMenu
{
    private IEnumerator Start()
    {
        if (!Application.isBatchMode) yield break;
        if (SceneManager.GetActiveScene().name != "Menu") throw new Exception("Menu ausente.");
        DontDestroyOnLoad(transform.root.gameObject);
        PlayGame();
        yield return null;
        yield return null;
        var light = FindObjectOfType<LightSystem>();
        if (SceneManager.GetActiveScene().name != "SampleScene" || !light || !FindObjectOfType<PlayerMovement>())
            throw new Exception("A fase não carregou os componentes de Sol.");
        if (light.IsGameOver || light.totalTime <= 0) throw new Exception("A partida começou sem luz.");
        float before = light.totalTime;
        light.TakeDamage(2f);
        if (!Mathf.Approximately(light.totalTime, before - 2f)) throw new Exception("Dano incorreto.");
        light.SendMessage("OnApplicationPause", true);
        light.SendMessage("OnApplicationPause", false);
        float paused = light.totalTime;
        light.TakeDamage(3f);
        yield return null;
        if (Time.timeScale != 0 || light.totalTime != paused) throw new Exception("Luz perdida em pausa.");
        light.SendMessage("SetPaused", false);
        light.TakeDamage(1000f);
        if (light.totalTime != 0 || !light.IsGameOver || Time.timeScale != 0)
            throw new Exception("Fim de partida incorreto.");
        Time.timeScale = 1;
        SceneManager.LoadScene("final");
        yield return null;
        yield return null;
        if (SceneManager.GetActiveScene().name != "final") throw new Exception("Cena final ausente.");
        Debug.Log("PLAYER_CHECK_OK Menu, movimento, luz, pausa, dano, derrota e carregamento da cena final");
        Application.Quit(0);
    }
}
