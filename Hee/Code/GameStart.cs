using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameStart : MonoBehaviour
{
    private void Start()
    {
        SoundManager.Instance.Play("MENUBGM");

    }

    public void StartGame()
    {
        FadeManager.instance.FadeSceneChange("Hee 1", 1);
        SoundManager.Instance.Play("START");
        SoundManager.Instance.Stop("MENUBGM");



    }

    public void QuitGame()
    {
        Application.Quit();
    }
}
