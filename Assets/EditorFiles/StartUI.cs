using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class StartUI : MonoBehaviour
{
    //This is for the main menu
    public void SetScene(string scene)
    {
        SceneManager.LoadScene(scene);
    }

    public void Quit()
    {
        Application.Quit();
        Debug.Log("Closing app");
    }
    
    //This is for the menu in game
    public GameObject EndUI;

    public void SetCursor()
    {
        Cursor.lockState = CursorLockMode.Locked;
    }
    void Start()
    {

    }

    void Update()
    {
        
    }
}
