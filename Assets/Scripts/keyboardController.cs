using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class keyboardController : MonoBehaviour {

    public float speed;

    // Use this for initialization
    void Start () {
		
	}

    // Update is called once per frame
    void Update()
    {
        Vector3 pos = transform.position;

        if (Input.GetKey(KeyCode.UpArrow) && transform.position.z < 17)
        {
            pos.z += speed * Time.deltaTime;
        }
        if (Input.GetKey(KeyCode.DownArrow) && transform.position.z > 3)
        {
            pos.z -= speed * Time.deltaTime;
        }
        if (Input.GetKey(KeyCode.RightArrow) && transform.position.x < 17)
        {
            pos.x += speed * Time.deltaTime;
        }
        if (Input.GetKey(KeyCode.LeftArrow) && transform.position.x > 3)
        {
            pos.x -= speed * Time.deltaTime;
        }


        transform.position = pos;
    }
}
