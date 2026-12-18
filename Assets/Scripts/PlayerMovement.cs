using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

public class PlayerMovement : MonoBehaviour
{
    float speed = 5f;

    Rigidbody2D rb;
    public Vector3 boxSize;
    public float maxDistance;
    public LayerMask layerMask;
    public Sprite pangolinSprite;
    public Sprite newSprite;
    [HideInInspector] public Vector3 movement;
    public GameManager gameManager;
    public Animator animator;
    public Rigidbody2D playerCollider;
    public float x;
    public KillPlayer won;
    // Start is called before the first frame update

    void Awake()
    {
        animator = GetComponent<Animator>();
        playerCollider = GetComponent<Rigidbody2D>();
    }
    void Start()
    {
        playerCollider.collisionDetectionMode = CollisionDetectionMode2D.Continuous; 
        playerCollider.interpolation = RigidbodyInterpolation2D.Extrapolate;
    }

    // Update is called once per frame
    void Update()
    {
        if (isGrounded())
        {
            if (!gameManager.isDragging)
            {
                x = Input.GetAxis("Horizontal");
                transform.Translate(movement * speed * Time.deltaTime);
            }
            else
            {
                x = 0;
                movement = Vector3.zero;
            }
        } else
            {
                x = 0;
                transform.Translate(movement * speed * Time.deltaTime);
            }
        if (!won.won)
        {
            movement = new Vector3(x, 0, 0);
        }
        animator.SetFloat("speed",Math.Abs(movement.x));
        animator.SetBool("grounded",isGrounded());
    }

    void OnDrawGizmos()
    {
        Gizmos.DrawWireCube(transform.position-transform.up * maxDistance, boxSize);
    }
    public bool isGrounded()
    {
        if(Physics2D.BoxCast(transform.position, boxSize, 0, -transform.up, maxDistance, layerMask))
        {
            this.GetComponent<SpriteRenderer>().sprite = pangolinSprite;
            return true;
        } else
        {
            this.GetComponent<SpriteRenderer>().sprite = newSprite;
            return false;
        }
    }
}
