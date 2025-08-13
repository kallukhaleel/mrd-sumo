using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InstantiateTest : MonoBehaviour
{

    public GameObject[] gameObjects;
    int randomGeneratorCount;
    //Rigidbody rb;
    void Start()
    {
        /*rb = GetComponent<Rigidbody>();
        rb.useGravity = true;*/
        Invoke("RandomBallGenerator", 3f);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void RandomBallGenerator()
    {
        randomGeneratorCount = Random.Range(0, gameObjects.Length);
        GameObject newBall = Instantiate(gameObjects[randomGeneratorCount], transform.position, Quaternion.identity);
        Rigidbody newBallrb = newBall.GetComponent<Rigidbody>();
        newBallrb.useGravity = true;
        newBallrb.velocity = Vector3.zero;
    }
}
