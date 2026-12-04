using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyMovement : MonoBehaviour
{
    public Vector3 spawnPos;
    float speed = -3f;
    int direction = -1;
    Rigidbody2D rb;
    public Vector3 boxSize;
    public float maxDistance;
    public LayerMask layerMask;
    [HideInInspector] public Vector3 movement;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        movement = new Vector3(speed, 0, 0);
        transform.Translate(movement * Time.deltaTime * direction);
        if (!isGrounded())
        {
            direction *= -1;
        }
    }
    void OnDrawGizmos()
    {
        Gizmos.DrawWireCube(transform.position-transform.up * maxDistance, boxSize);
    }
      public bool isGrounded()
    {
        if(Physics2D.BoxCast(transform.position, boxSize, 0, -transform.up, maxDistance, layerMask))
        {
            return true;
        } else
        {

            return false;
        }
    }
    void OnCollisionEnter2D(Collision2D other)
    {
        if(other.gameObject.layer == 6 && other.contacts[0].normal == Vector2.up)
        {
            direction *= -1;
        }
    }
    public void Respawn()
    {
        transform.position = spawnPos;
    }
}
