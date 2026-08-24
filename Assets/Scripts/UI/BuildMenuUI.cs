using UnityEngine;

public class BuildMenuUI : MonoBehaviour
{
    // Gets position of the button container to spawn buttons in
    public Transform buttonContainer;
    
    // Prefab of the button to spawn for each building
    public GameObject buildingButtonPrefab;

    // Reference to the current plot that the player is interacting with
    private BuildablePlot currentPlot;
    
    public void Open(BuildingData[] buildings, BuildablePlot plot)
    {
        currentPlot = plot;

        foreach (Transform child in buttonContainer)
        {
            Destroy(child.gameObject);
        }

        foreach (BuildingData building in buildings)
        {
            GameObject buttonObj = Instantiate(buildingButtonPrefab, buttonContainer);
            BuildingButtonUI buttonUI = buttonObj.GetComponent<BuildingButtonUI>();
            buttonUI.Setup(building, OnBuildingSelected);
        }
    }

    private void OnBuildingSelected(BuildingData data)
    {
        // if resource manager doesn't have enough resources, return
        if (!ResourceManager.Instance.HasEnough(data.costs))
        {
            Debug.Log("Not enough resources to build " + data.buildingName);
            return;
        }
        
        // Spend the resources and construct the building
        ResourceManager.Instance.SpendResources(data.costs);
        currentPlot.ConstructBuilding(data);
    }
}
