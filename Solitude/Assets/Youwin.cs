using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Youwin : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D other)
    {
        if(other.CompareTag("Player") && Time.timeScale > 0f)
        {
            SolitudeDisplay.Install();
            var light = other.GetComponentInParent<LightSystem>();
            if (!light) light = FindObjectOfType<LightSystem>();
            if (light) SolitudeDisplay.FinishJourney(light.Hearts, light.totalTime);
            Time.timeScale = 1f;
            SceneManager.LoadScene("final");
        }
    }
}
