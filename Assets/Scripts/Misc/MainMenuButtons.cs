using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuButtons : MonoBehaviour
{
    public void startGame() {
        SceneManager.LoadScene("Main World");
    }

    public void credits() {
        SceneManager.LoadScene("Credits");
    }

    public void quitGame() {
        Application.Quit();
    }
}
