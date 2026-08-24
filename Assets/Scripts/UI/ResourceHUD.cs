using System;
using UnityEngine;
using TMPro;

public class ResourceHUD : MonoBehaviour
{
    // References to the text elements in the HUD
    public TMP_Text iceAmountText;
    public TMP_Text foodAmountText;
    public TMP_Text blubberAmountText;

    private void Update()
    {
        // Get current amount of resource and change it to a string
        iceAmountText.text = GetAmount("Ice").ToString();
        foodAmountText.text = GetAmount("Food").ToString();
        blubberAmountText.text = GetAmount("Blubber").ToString();
    }

    private int GetAmount(string resourceName)
    {
        // Check if the resource exists in the ResourceManager's dictionary and return its amount, otherwise return 0
        if (ResourceManager.Instance.resources.ContainsKey(resourceName))
        {
            return ResourceManager.Instance.resources[resourceName];
        }
        else
        {
            return 0;
        }
    }
}
