using UnityEngine;
using UnityEngine.UI;
public class FoodUI : MonoBehaviour
{
    public Image foodFillImage;
    public Hunger playerhunger;

    void Update()
    {
        foodFillImage.fillAmount = (float)playerhunger.currentHunger / playerhunger.maxFood;
    }
}
