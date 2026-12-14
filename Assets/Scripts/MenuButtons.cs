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
}
