using UnityEngine;

[CreateAssetMenu(fileName = "New Inventory Item", menuName = "Inventory/InventoryItemData")]
public class InventoryItemData : ScriptableObject
{
    public string itemName;
    public Sprite icon;

    public enum ItemType
    {
        Tool,
        Resource
    }
    
    public ItemType itemType;
    public string resourceName;
    public int maxStackSize = 20;
}
