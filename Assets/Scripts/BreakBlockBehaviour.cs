using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BreakBlockBehaviour : MonoBehaviour
{
    public LayerMask layersToCheck;
    public Collider2D killCollider;
    private bool destroying = false;
    public int tick = 0;
    public GameObject breakBrick;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        DetectTouch();
        if (destroying)
        {
                tick += 1;
                if (tick >= 300)
                {
                    breakBrick.SetActive(false);
                }
            }
    }

    void DetectTouch()
    {
        if (killCollider.IsTouchingLayers(layersToCheck))
        {
            if (!destroying)
            {
                destroying = true;
            }
        }
    }
    public void Respawn()
    {
        destroying = false;
        gameObject.SetActive(true);
        tick = 0;
    }
}
