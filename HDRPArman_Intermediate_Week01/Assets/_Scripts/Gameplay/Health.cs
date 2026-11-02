using UnityEngine;

public class Health : MonoBehaviour
{
    public HealthConfig config;
    public int currentHealth;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (config != null)
        {
            currentHealth = config.maxHealth;
        }
        else
        {
            Debug.LogWarning(gameObject.name + " has no HealthConfig assigned.");
        }
    }

    // Update is called once per frame
    void Update()
    {
        if(currentHealth <= 0)
        {
            Die();
        }
    }

    void Die()
    {
        Destroy(gameObject);
    }

    public void TakeDamage(int damageAmount)
    {
        currentHealth -= damageAmount;
        Debug.Log(gameObject.name + " Health: " + currentHealth);
    }
}
