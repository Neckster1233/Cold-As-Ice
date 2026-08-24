using System;
using UnityEngine;
using System.Collections.Generic;

public class ResourceManager : MonoBehaviour
{
    // Creates a singleton instance of the ResourceManager class which makes it so there's only ever one instance
    public static ResourceManager Instance;

    // Dictionary stores key value pairs
    // Stores a string and a matching integer in a dictionary and initializes it to an empty dictionary
    public Dictionary<string, int> resources = new Dictionary<string, int>();

    private void Awake()
    {
        // Makes it so that if there is already an instance of the ResourceManager class other scripts won't make a new one
        Instance = this;
        resources["Ice"] = 100;
        resources["Food"] = 100;
        resources["Blubber"] = 100;
    }

    public bool HasEnough(BuildingData.ResourceCost[] costs)
    {
        // for each resource a building uses, check if the player has enough of that resource
        foreach (BuildingData.ResourceCost cost in costs)
        {
            // if the player doesn't have the resource at all return false
            if (!resources.ContainsKey(cost.resourceName))
            {
                return false;
            }

            // if the player doesn't have enough of a resource, return false
            if (resources[cost.resourceName] < cost.amount)
            {
                return false;
            }
        }

        return true;
    }

    // Checks if the player has enough resources to build a building
    public void SpendResources(BuildingData.ResourceCost[] costs)
    {
        // for each resource a building uses, subtract the amount from the player's resources
        foreach (BuildingData.ResourceCost cost in costs)
        {
            // Subtract the amount of the resource from the player's resources
            resources[cost.resourceName] -= cost.amount;
        }
    }
}
