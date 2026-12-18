using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class CutsceneStuff : MonoBehaviour
{
    public List<Sprite> cutsceneSprites;
    private int cutscene = 0;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(Input.GetMouseButtonDown(0))
        {
            if ((cutscene + 1) < cutsceneSprites.Count)
            {
                GetComponent<SpriteRenderer>().sprite = cutsceneSprites[cutscene + 1];
                cutscene++;
            } else
            {
                LoadLevelOne();
            }
            
        }
        if (Input.GetKeyDown(KeyCode.Space))
        {
            LoadLevelOne();
        }
    }
    void LoadLevelOne()
    {
        SceneManager.LoadScene("level1");
    }
}
