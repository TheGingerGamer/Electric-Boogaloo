using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Shoot : MonoBehaviour
{
    public GameObject bullet;
    public GameObject spawner;

    public float BulletForce = 100.0f;

    public float destroyTime = 3.0f;

    void Start()
    {
        
    }
    // Update is called once per frame
    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            //create a bullet instance
            GameObject currentBullet = Instantiate(bullet, this.transform.position, this.transform.rotation) as GameObject;
            
            //fix scale
            currentBullet.transform.localScale = new Vector3(0.2f, 0.2f, 0.2f);
            //add force to shoot
            currentBullet.GetComponent<Rigidbody>().AddForce(transform.forward * BulletForce);

            //Destroy it after a certain time
            Destroy(currentBullet, destroyTime);
        }
    }
}
