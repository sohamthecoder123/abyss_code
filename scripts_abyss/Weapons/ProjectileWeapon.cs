using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ProjectileWeapon : MonoBehaviour
{
    //the bullet
    public GameObject bullet;

    //player movement
    public PlayerMove pm;

    //bullet force
    public float shootForce, upwardForce;

    public float timeBetweenShooting, spread, timeBetweenShots;
    public int bulletsPerTap;
    int bulletsShot;
    public bool allowButtonHold;
    public bool isShotgun;
    public float pelletsPerShot;


    bool shooting, readyToShoot;

    //camera and muzzle
    public GameObject fpsCamObj;
    public Transform muzzle;

    //the camera
    Camera fpsCam;

    public bool AllowInvoke = true;

    private void Awake()
    {
        readyToShoot = true;
        fpsCam = fpsCamObj.GetComponent<Camera>();
    }

    private void Update()
    {
        MyInput();
    }

    void MyInput()
    {
        if (allowButtonHold)
        {
            shooting = Input.GetKey(KeyCode.Mouse0);
        }
        else
        {
            shooting = Input.GetKeyDown(KeyCode.Mouse0);
        }

        if(readyToShoot && shooting)
        {
            Shoot();
        }
    }

    void Shoot()
    {
        readyToShoot = false;

        //Find the exact hit position using a raycast
        Ray ray = fpsCam.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0)); //Just a ray through the middle of your current view
        RaycastHit hit;

        //check if ray hits something
        Vector3 targetPoint;
        if (Physics.Raycast(ray, out hit))
            targetPoint = hit.point;
        else
            targetPoint = ray.GetPoint(75); //Just a point far away from the player

        //Calculate direction from attackPoint to targetPoint
        Vector3 directionWithoutSpread = targetPoint - muzzle.position;
        Vector3 directionWithSpread = Vector3.zero;

        if (isShotgun)
        {
            List<GameObject> pellets = new List<GameObject>();

            for (int i = 0; i < pelletsPerShot; i++)
            {
                //Calculate spread
                float x = Random.Range(-spread, spread);
                float y = Random.Range(-spread, spread);
                float z = Random.Range(-spread, spread);

                //Calculate new direction with spread
                directionWithSpread = directionWithoutSpread + new Vector3(x, y, z); //Just add spread to last direction

                //Instantiate bullet/projectile
                GameObject currentBullet = Instantiate(bullet, muzzle.position, Quaternion.identity); //store instantiated bullet in currentBullet

                currentBullet.transform.forward = directionWithSpread.normalized;

                pellets.Add(currentBullet);
            }

            //Debug.Log(pellets);

            for (int i = 0; i < pellets.Count; i++)
            {
                GameObject pellet = pellets[i];

                //Add forces to bullet
                pellet.GetComponent<Rigidbody>().AddForce(pellet.transform.forward * shootForce, ForceMode.Impulse);
                pellet.GetComponent<Rigidbody>().AddForce(fpsCam.transform.up * upwardForce, ForceMode.Impulse);
            }
        }
        else
        {
            //Calculate spread
            float x = Random.Range(-spread, spread);
            float y = Random.Range(-spread, spread);
            float z = Random.Range(-spread, spread);

            //Calculate new direction with spread
            directionWithSpread = directionWithoutSpread + new Vector3(x, y, z); //Just add spread to last direction

            //Instantiate bullet/projectile
            GameObject currentBullet = Instantiate(bullet, muzzle.position, Quaternion.identity); //store instantiated bullet in currentBullet

            currentBullet.transform.forward = directionWithSpread.normalized;

            //Add forces to bullet
            currentBullet.GetComponent<Rigidbody>().AddForce(directionWithSpread.normalized * shootForce, ForceMode.Impulse);
            currentBullet.GetComponent<Rigidbody>().AddForce(fpsCam.transform.up * upwardForce, ForceMode.Impulse);
        }
        bulletsShot++;

        if (AllowInvoke)
        {
            Invoke(nameof(ResetShot), timeBetweenShooting);
            AllowInvoke = false;
        }

        if(bulletsShot < bulletsPerTap)
        {
            Invoke(nameof(Shoot), timeBetweenShots);
        }
    }

    void ResetShot()
    {
        readyToShoot = true;
        AllowInvoke = true;
    }
}
