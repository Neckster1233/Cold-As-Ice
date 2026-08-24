using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;

public class BuildingButtonUI : MonoBehaviour
{
    public TMP_Text buildingName;
    
    public Button button;

    public TMP_Text costText1;

    public TMP_Text costText2;
    
    //Asks for a building data, and an action to perform when the button is clicked
    public void Setup(BuildingData data, Action<BuildingData> onClick)
    {
        // Set Text to building name
        buildingName.text = data.buildingName;

        costText1.text = "";
        costText2.text = "";

        if (data.costs.Length > 0)
        {
            costText1.text = data.costs[0].resourceName + ": " + data.costs[0].amount;
        }

        if (data.costs.Length > 1)
        {
            costText2.text = data.costs[1].resourceName + ": " + data.costs[1].amount;
        }

        // Add a listener to the button that calls the onClick action with the building data when clicked
        button.onClick.AddListener(() => onClick(data));
    }
}

