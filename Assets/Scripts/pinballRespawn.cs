using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class pinballRespawn : MonoBehaviour {

    private Vector3 initialPosition;
    //public GameObject respawnBall;

	// Use this for initialization
	void Start () {
        initialPosition = transform.position;
	}
	
	// Update is called once per frame
	void Update () {

        if (transform.position.x < -3 || transform.position.z < -3)
        {
            transform.position = initialPosition;
            this.GetComponent<Rigidbody>().velocity = Vector3.zero;
            this.GetComponent<Rigidbody>().angularVelocity = Vector3.zero;
        }
		
	}
}
