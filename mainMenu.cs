using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class mainMenu : MonoBehaviour
{
    public GameObject playButton;
    public GameObject continueButton;
    public GameObject exitButton;

    public void PlayButton(string mainmenu)
    {
        SceneManager.LoadScene(mainmenu);
    }
    public void ContinueButton()
    {
        string LastScene = PlayerPrefs.GetString("LastScene", "game");
        SceneManager.LoadScene(LastScene);
    }
    public void ExitButton()
    {
        Application.Quit();
        Debug.Log("quit");
    }
}

//public GameObject BackButton;
//    public void BackToMenu(string mainmenu)
//{
//    SceneManager.LoadScene(mainmenu);
//}