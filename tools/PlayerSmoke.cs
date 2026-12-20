// Compiled only into the disposable smoke-test player on an isolated Windows runner.
using System;
using System.Collections;
using System.Reflection;
using UnityEngine;
using UnityEngine.SceneManagement;

public partial class MainMenu
{
    private static bool checking;

    private static void CheckMovement(PlayerMovement motor)
    {
        var body = motor.GetComponent<Rigidbody2D>();
        var fields = BindingFlags.Instance | BindingFlags.NonPublic;
        var type = typeof(PlayerMovement);
        var original = body.velocity;
        type.GetField("horizontal", fields).SetValue(motor, 1f);
        type.GetField("lastGrounded", fields).SetValue(motor, Time.time - .04f);
        type.GetField("lastJumpPressed", fields).SetValue(motor, Time.time);
        motor.SendMessage("FixedUpdate");
        if (body.velocity.x <= 0f || body.velocity.y <= 0f)
            throw new Exception("Movimento ou salto na borda falhou.");
        float rising = body.velocity.y;
        type.GetField("lastJumpPressed", fields).SetValue(motor, Time.time);
        motor.SendMessage("FixedUpdate");
        if (body.velocity.y != rising) throw new Exception("Salto duplo indevido.");
        var pending = type.GetField("lastJumpPressed", fields);
        var portrait = new Rect(0, 0, 390, 844);
        motor.CheckInputArea(portrait);
        motor.QueueJump(true);
        motor.CheckInputArea(portrait);
        if ((float)pending.GetValue(motor) != Time.time) throw new Exception("Área estável cancelou salto de toque.");
        motor.CheckInputArea(new Rect(0, 0, 844, 390));
        if (!float.IsNegativeInfinity((float)pending.GetValue(motor))) throw new Exception("Salto antigo sobreviveu à rotação.");
        motor.QueueJump(false);
        motor.CheckInputArea(portrait);
        if ((float)pending.GetValue(motor) != Time.time) throw new Exception("A rotação cancelou um salto de teclado.");
        motor.ClearInput();
        if (motor.ReadAxis(1f) != 0f || motor.ReadAxis(-.5f) != 0f || motor.ReadAxis(.03f) != 0f ||
            motor.ReadAxis(-.35f) != -.35f) throw new Exception("O controle não voltou ao centro após a pausa.");
        body.velocity = original;
    }

    private IEnumerator Start()
    {
        if (!Application.isBatchMode || checking) yield break;
        checking = true;
        Application.logMessageReceived += (message, trace, type) =>
        {
            if (type == LogType.Exception) Application.Quit(1);
        };
        if (SceneManager.GetActiveScene().name != "Menu") throw new Exception("Menu ausente.");
        transform.SetParent(null, false);
        DontDestroyOnLoad(gameObject);
        PlayGame();
        yield return null;
        yield return null;
        var light = FindObjectOfType<LightSystem>();
        if (SceneManager.GetActiveScene().name != "SampleScene" || !light || !FindObjectOfType<PlayerMovement>())
            throw new Exception("A fase não carregou os componentes de Sol.");
        if (light.IsGameOver || light.totalTime <= 0) throw new Exception("A partida começou sem luz.");
        CheckMovement(FindObjectOfType<PlayerMovement>());
        var heart = GameObject.FindGameObjectWithTag("Heart").GetComponent<Collider2D>();
        // Sol starts with 10 units of light. Collect while alive and below the cap.
        float depleted = light.totalTime;
        if (depleted + light.heartRecovery > light.maxTime)
            throw new Exception("A cena não permite observar uma recuperação completa.");
        light.SendMessage("OnTriggerEnter2D", heart);
        light.SendMessage("OnTriggerEnter2D", heart);
        if (!Mathf.Approximately(light.totalTime, depleted + light.heartRecovery) || heart.gameObject.activeSelf)
            throw new Exception("Coleta de coração duplicada ou ausente.");
        float before = light.totalTime;
        light.AnimateLamp(.425f);
        if (light.PulseWeight < .99f || light.totalTime != before)
            throw new Exception("O brilho da coleta deve atingir o pico sem consumir luz.");
        light.AnimateLamp(.5f);
        if (light.PulseWeight != 0f) throw new Exception("O brilho não voltou ao normal.");
        light.TakeDamage(float.NaN);
        light.TakeDamage(float.PositiveInfinity);
        if (light.totalTime != before || light.IsGameOver) throw new Exception("Dano inválido corrompeu a partida.");
        light.TakeDamage(2f);
        if (!Mathf.Approximately(light.totalTime, before - 2f)) throw new Exception("Dano incorreto.");
        light.totalTime = light.maxTime - 1;
        light.SendMessage("RecoverHeart");
        if (light.Hearts != 2 || light.Protection != 5f || light.totalTime != light.maxTime)
            throw new Exception("A sobra do coração não gerou proteção.");
        light.TakeDamage(3f);
        if (light.Protection != 2f || light.totalTime != light.maxTime)
            throw new Exception("A proteção não absorveu o impacto.");
        light.SendMessage("OnApplicationPause", true);
        light.SendMessage("OnApplicationPause", false);
        float paused = light.totalTime;
        float glow = light.PulseWeight;
        light.AnimateLamp(.4f);
        if (glow != light.PulseWeight) throw new Exception("O brilho avançou durante a pausa.");
        light.TakeDamage(3f);
        if (light.GentlePace) throw new Exception("Perfil novo fora do ritmo normal.");
        light.TogglePace();
        light.AdvanceLight(4f);
        yield return null;
        if (Time.timeScale != 0 || light.totalTime != paused) throw new Exception("Luz perdida em pausa.");
        light.SendMessage("SetPaused", false);
        if (light.Protection != 2f) throw new Exception("A pausa gastou a proteção.");
        light.TakeDamage(4f);
        if (light.Protection != 0f || light.totalTime != light.maxTime - 2f)
            throw new Exception("Cálculo incorreto da proteção parcial.");
        light.TogglePace();
        light.AdvanceLight(4f);
        if (!light.GentlePace || light.totalTime != light.maxTime - 4f || Time.timeScale != 1f)
            throw new Exception("Ritmo tranquilo alterou o dano ou a física.");
        light.TakeDamage(1000f);
        if (light.totalTime != 0 || !light.IsGameOver || Time.timeScale != 0)
            throw new Exception("Fim de partida incorreto.");
        var afterLoss = GameObject.FindGameObjectWithTag("Heart").GetComponent<Collider2D>();
        light.SendMessage("OnTriggerEnter2D", afterLoss);
        if (!afterLoss.gameObject.activeSelf || light.totalTime != 0f)
            throw new Exception("A derrota não bloqueou a coleta.");
        light.SendMessage("Restart");
        yield return null;
        yield return null;
        if (Time.timeScale != 1 || !FindObjectOfType<LightSystem>() || FindObjectOfType<LightSystem>().IsGameOver)
            throw new Exception("A nova tentativa não restaurou a luz.");
        light = FindObjectOfType<LightSystem>();
        if (!light.GentlePace) throw new Exception("Preferência de ritmo perdida ao tentar de novo.");
        light.SendMessage("SetPaused", true);
        light.TogglePace();
        light.SendMessage("SetPaused", false);
        float lit = light.totalTime;
        light.AdvanceLight(2f);
        if (!Mathf.Approximately(light.totalTime, lit - 2f)) throw new Exception("Ritmo normal não restaurado.");
        var exit = FindObjectOfType<Youwin>();
        var player = GameObject.FindGameObjectWithTag("Player");
        exit.SendMessage("OnTriggerEnter2D", player.GetComponent<Collider2D>());
        yield return null;
        yield return null;
        if (SceneManager.GetActiveScene().name != "final") throw new Exception("Cena final ausente.");
        var title = FindObjectOfType<TMPro.TMP_Text>();
        if (!title || !title.enableAutoSizing || title.rectTransform.anchorMax.y > 1f)
            throw new Exception("Mensagem de vitória fora do painel.");
        var display = FindObjectOfType<SolitudeDisplay>();
        var summary = (string)typeof(SolitudeDisplay).GetField("journey", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(display);
        if (string.IsNullOrEmpty(summary) || !summary.Contains("· 0 "))
            throw new Exception("Resumo da nova partida ausente ou com corações antigos.");
        display.SendMessage("LeaveEnding", "Menu");
        yield return null;
        yield return null;
        if (SceneManager.GetActiveScene().name != "Menu" || FindObjectsOfType<SolitudeDisplay>().Length != 1)
            throw new Exception("Falha ao voltar ao menu.");
        Debug.Log("PLAYER_CHECK_OK Menu, movimento, salto, coração, pausa, dois ritmos de luz, dano, derrota, reinício, vitória e volta ao menu");
        Application.Quit(0);
    }
}
