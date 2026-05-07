using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    public GameManager gm;

    public float maxHealth;
    float currentHealth;

    private void Start()
    {
        currentHealth = maxHealth;
    }

    public void AlterHealth(float amt)
    {
        currentHealth += amt;
        Debug.Log(currentHealth);
    }

    public void IncreaseMaxHealth(float amt)
    {
        maxHealth += amt;
        currentHealth += amt;
    }

    private void Update()
    {
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);

        if(currentHealth == 0 || Input.GetKeyDown(KeyCode.R))
        {
            gm.ReloadScene();
        }

        if (Input.GetKeyDown(KeyCode.X))
        {
            AlterHealth(-5);
        }
    }
}
