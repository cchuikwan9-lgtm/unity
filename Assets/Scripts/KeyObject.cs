using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class KeyObject : MonoBehaviour
{
    public GameObject Door;
    public bool isEnable;
    // Start is called before the first frame update
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.tag == "Player")
        {
            if (isEnable)
            {
                Door.SetActive(true);
            }
            else
            {
                Door.SetActive(false);
            }
            gameObject.SetActive(false);
        }
    }

}
