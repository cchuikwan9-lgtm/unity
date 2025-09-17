using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyController : MonoBehaviour
{
    public float MoveSpeed;
    private Rigidbody2D Rigidbody;
    public bool canMove;

    // Start is called before the first frame update
    void Start()
    {
        Rigidbody = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        if(canMove)
        {
            Rigidbody.velocity = new Vector3(-MoveSpeed,Rigidbody.velocity.y,0);
        }
    }

    public void OnBecameVisible()
    {
        canMove = true;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.tag == "Hit") //if kena player Hit Box will disappear
        {
            Destroy(gameObject);
        }
        if (other.tag == "DeadZone") //if  kena DeadZone will disappear
        {
            Destroy(gameObject);
        }
    }
}
