using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuButtons : MonoBehaviour
{
    public int levelID;
    // Update is called once per frame
    void Update()
    {
        
    }
    public void LoadLevel()
    {
        if (levelID == -1)
        {
            SceneManager.LoadScene("Menu");
        } else if (levelID == 0)
        {
            SceneManager.LoadScene("LevelSelect");
        } else if (levelID == 1)
        {
            SceneManager.LoadScene("Intro");
        } else
        {
            SceneManager.LoadScene("level" + levelID);
        }
    }
    public void Settings()
    {
        
    }
    public void Quit()
    {
        Application.Quit();
    }
    public void NextLevel()
    {
        switch(SceneManager.GetActiveScene().name)
        {
            case "level1":
                SceneManager.LoadScene("level2");
                break;
            case "level2":
                SceneManager.LoadScene("level3");
                break;
            case "level3":
                SceneManager.LoadScene("level4");
                break;
            case "level4":
                SceneManager.LoadScene("level5");
                break;
            case "level5":
                SceneManager.LoadScene("level6");
                break;
            case "level6":
                SceneManager.LoadScene("level7");
                break;
            case "level7":
                SceneManager.LoadScene("level8");
                break;
            case "level8":
                SceneManager.LoadScene("level9");
                break;
            case "level9":
                SceneManager.LoadScene("LevelSelect");
                break;
            case "demo":
                SceneManager.LoadScene("Menu");
                break;
        }
    }
}
