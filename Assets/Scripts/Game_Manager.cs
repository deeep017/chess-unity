using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Game_Manager : MonoBehaviour
{
    public GameObject gameOverUI;
    // public bool gameOver;

    //private bool isLost = false;
    //public Controller controller;
    void Start()
    {
        
    }

    void Update()
    {
        
        
    }

    public void GameOverUI()
    {
        gameOverUI.SetActive(true);

    }

    public void Restart()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void Quit()
    {
        Application.Quit();
        Debug.Log("Game quit");
    }

    public void Mainmenu()
    {
        Debug.Log("Main menu scene loaded!!");
    }

}
