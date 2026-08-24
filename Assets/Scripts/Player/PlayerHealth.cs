using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    //integers that track players health
    public int maxHealth = 100;
    public int currentHealth;
    
    // Sets current health to max health at the start of the game
    private void Start()
    {
        currentHealth = maxHealth;
    }
    
    // Method to take damage and reduce health
    public void TakeDamage(int amount)
    {
        currentHealth -= amount;
        
        if (currentHealth <= 0)
        {
            currentHealth = 0;
            Die();
        }
    }
    
    //Method to kill the player if health reaches zero
    private void Die()
    {
        // Handle player death (e.g., reload scene, show game over screen, etc.)
        Debug.Log("Player has died.");
    }

    //Heals the player by a certain amount, but not above max health
    public void Heal(int amount)
    {
        currentHealth += amount;

        if (currentHealth > maxHealth)
        {
            currentHealth = maxHealth;
        }
    }
}
