using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyController_Pat : MonoBehaviour
{
    public float MoveSpeed;
    private Rigidbody2D Rigidbody;

    public Transform leftPoint;
    public Transform rightPoint;
    public bool MoveRight;
    // Start is called before the first frame update
    void Start()
    {
        Rigidbody = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        if (MoveRight && Rigidbody.position.x > rightPoint.position.x)
        {
            MoveRight = false;
        }
        if (!MoveRight && Rigidbody.position.x < leftPoint.position.x)
        {
            MoveRight = true;
        }
        if (MoveRight)
        {
            Rigidbody.velocity = new Vector3(MoveSpeed, Rigidbody.velocity.y, 0);
            transform.localScale = new Vector3(1, 1, 1);
        }
        else
        {
            Rigidbody.velocity = new Vector3(-MoveSpeed, Rigidbody.velocity.y, 0);
            transform.localScale = new Vector3(-1, 1, 1);
        }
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
