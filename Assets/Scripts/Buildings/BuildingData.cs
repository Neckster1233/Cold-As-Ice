using UnityEngine;

[CreateAssetMenu(fileName = "NewBuildingData", menuName = "Building/BuildingData")]
public class BuildingData : ScriptableObject
{
    //Name of Building
    public string buildingName;

    //Prefab of Building
    public GameObject prefab;

    //Array of available buildings
    public BuildingData[] availableBuildings;
    
    //allows class to be edited in the inspector
    [System.Serializable]
    
    //Class that holds the resouce name and amount
    public class ResourceCost
    {
        public string resourceName;
        public int amount;
    }
    
    //Array of ResourceCost that holds the cost of the building
    public ResourceCost[] costs;
}
