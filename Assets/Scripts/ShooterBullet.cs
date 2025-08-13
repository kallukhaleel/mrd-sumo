using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public class ShooterBullet : MonoBehaviour
{
    [SerializeField] GameObject shooter, bullets;

    Rigidbody rb;
    public float movingSpeed, shotSpeed;
    float xInput, yInput;
    public Transform bulletPosition;

    bool hasShot = false;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }
    void Update()
    {
        xInput = Input.GetAxis("Horizontal");
        yInput = Input.GetAxis("Vertical");

        if (Input.GetMouseButtonDown(0))
        {
            hasShot = true;
        }
    }

    private void FixedUpdate()
    {
        rb.GetComponent<Rigidbody>().velocity = new Vector3(xInput * movingSpeed, rb.velocity.y, yInput * movingSpeed);
        if (hasShot )
        {
            ShootBullet();
            hasShot = false;
        }
    }

    void ShootBullet()
    {
        GameObject newBullet = Instantiate(bullets, bulletPosition.transform.position, bulletPosition.rotation);
        newBullet.GetComponent<Rigidbody>().velocity = bulletPosition.forward * shotSpeed;
        Destroy(newBullet, 3f);
    }
}
