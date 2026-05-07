using UnityEngine;

public class DefaultBullet : MonoBehaviour
{
    public LayerMask whatCanBeHit;

    public float timeAlive;
    float timer;

    private void Awake()
    {
        timer = timeAlive;
    }

    private void Update() 
    {
        timer -= Time.deltaTime;

        if(Physics.Raycast(transform.position, transform.forward, 2f, whatCanBeHit) || timer <= 0)
        {
            Destroy(gameObject);
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        Destroy(gameObject);
    }
}
