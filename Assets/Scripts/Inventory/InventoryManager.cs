using System;
using UnityEngine;

public class InventoryManager : MonoBehaviour
{
    //Creates one instance of the InventoryManager class that can be accessed from anywhere in the code
    public static InventoryManager Instance;
    
    //Creates an array of InventorySlot objects with a length of 9, representing the player's inventory slots
    public InventorySlot[] slots = new InventorySlot[9];
    
    //Keeps track of the index of the currently selected inventory slot, initialized to 0
    public int selectedSlotIndex = 0;

    void Awake()
    {
        //Instantiates InventoryManager on Awake
        Instance = this;
        
        //for loop that initializes each slot in the slots array with a new InventorySlot object
        for (int i = 0; i < slots.Length; i++)
        {
            slots[i] = new InventorySlot();
        }
    }
    
    // Method to find the index of a slot that contains a specific item, returns -1 if not found
    public bool Withdraw(InventoryItemData resourceItem, int amount)
    {
        // Checks if the item is of type Resource, if not returns false
        if (resourceItem.itemType != InventoryItemData.ItemType.Resource)
        {
            return false;
        }

        // Checks if the resource exists in the ResourceManager's dictionary, if not returns false
        if (!ResourceManager.Instance.resources.ContainsKey(resourceItem.resourceName))
        {
            return false;
        }
            
        // Checks if the player has enough of the resource to withdraw, if not returns false
        if (ResourceManager.Instance.resources[resourceItem.resourceName] < amount)
        {
            return false;
        }
        
        // Finds the index of a slot that already contains the resource item
        int existingSlotIndex = FindSlotWithItem(resourceItem);
        
        // If a slot with the item is found, it calculates how much can be withdrawn and updates the slot and resource manager accordingly
        if (existingSlotIndex != -1)
        {
            // If a slot with the item is found, it calculates how much can be withdrawn and updates the slot and resource manager accordingly
            InventorySlot slot = slots[existingSlotIndex];
            
            // Calculate how much can be withdrawn based on the max stack size and the amount in the slot
            int spaceLeft = resourceItem.maxStackSize - slot.amount;
            int amountToAdd = Mathf.Min(spaceLeft, amount);
            
            // Update the slot and resource manager with the withdrawn amount
            slot.amount += amountToAdd;
            ResourceManager.Instance.resources[resourceItem.resourceName] -= amountToAdd;
            
            return true;
        }
        
        // If no slot with the item is found, it finds an empty slot and adds the resource item to it
        int emptySlotIndex = FindEmptySlot();
        
        // If no empty slot is found, it returns false
        if(emptySlotIndex == -1)
        {
            return false;
        }

        // If an empty slot is found, it calculates how much can be added based on the max stack size and updates the slot and resource manager accordingly
        int amountForNewSlot = Mathf.Min(amount, resourceItem.maxStackSize);
        
        // Update the empty slot and resource manager with the withdrawn amount
        slots[emptySlotIndex].item = resourceItem;
        slots[emptySlotIndex].amount = amountForNewSlot;
        ResourceManager.Instance.resources[resourceItem.resourceName] -= amountForNewSlot;
        return true;
    }

    //Method to find the index of a slot that contains a specific item and has space for more of that item, returns -1 if not found
    private int FindSlotWithItem(InventoryItemData targetItem)
    {
        //for loop that goes through until it finds a slot that contains the specific item it is looking for and has space for more of that item, if it finds one it returns the index of that slot, if not it returns -1
        for (int i = 0; i < slots.Length; i++)
        {
            if (slots[i].item == targetItem && slots[i].amount < targetItem.maxStackSize)
            {
                return i;
            }
            
        }
        return -1;
    }

    // Method to find the index of an empty slot in the inventory, returns -1 if not found
    private int FindEmptySlot()
    {
        // for loop to find the first empty slot in the inventory, if it finds one it returns the index of that slot, if not it returns -1
        for (int i = 0; i < slots.Length; i++)
        {
            if (slots[i].item == null)
            {
                return i;
            }
        }
        return -1;
    }

    //Method to handle input for selecting inventory slots using number keys (1-9)
    private void Update()
    {
        for (int i = 0; i < slots.Length; i++)
        {
            if (Input.GetKeyDown(KeyCode.Alpha1 + i))
            {
                SelectSlot(i);
            }
        }
    }

    //Method to select a specific inventory slot by index, updates the selectedSlotIndex variable
    public void SelectSlot(int index)
    {
        selectedSlotIndex = index;
    }
}
