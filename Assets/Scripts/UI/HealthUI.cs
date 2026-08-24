using System;
using UnityEngine;
using UnityEngine.UI;

public class HealthUI : MonoBehaviour
{
    public Image healthFillImage;
    public PlayerHealth playerHealth;

    private void Update()
    {
        healthFillImage.fillAmount = (float)playerHealth.currentHealth / playerHealth.maxHealth;
    }
}
