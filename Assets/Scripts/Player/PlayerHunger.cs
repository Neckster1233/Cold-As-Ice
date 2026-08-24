using System;
using UnityEngine;

public class Hunger : MonoBehaviour
{
    // Integers to track hunger level and max hunger level
    public int maxFood = 100;
    public int currentHunger;

    // Float to track how often hunger drains (in seconds)
    public float drainInterval = 5f;
    
    // Timer to track how long since the last hunger drain
    private float drainTimer;

    // Sets current hunger to full at the start of the game
    public void Start()
    {
        currentHunger = maxFood;
    }

    // Timer to track how often hunger drains
    void Update()
    {
        // Drains hunger over time
        drainTimer += Time.deltaTime;
        
        // Check if it's time to drain hunger
        if (drainTimer >= drainInterval)
        {
            // Reset the timer and decrease hunger
            drainTimer = 0f;
            currentHunger -= 1;
            
            // Ensure that hunger doesn't go below 0
            if (currentHunger < 0)
            {
                currentHunger = 0;
            }
        }
    }
}
