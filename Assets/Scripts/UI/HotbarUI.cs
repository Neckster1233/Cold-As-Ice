using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class HotbarUI : MonoBehaviour
{
    // Reference to the position of the slot container in the hotbar
    public Transform slotContainer;
    
    // Reference to the slot prefab to instantiate for each hotbar slot
    public GameObject slotPrefab;

    // Array to hold the icon images for each hotbar slot
    private Image[] iconImages = new Image[9];
    
    // Array to hold the quantity text for each hotbar slot
    private TMP_Text[] quantityTexts = new TMP_Text[9];
    
    // Array to hold the selected outline images for each hotbar slot
    private GameObject[] selectedOutlines = new GameObject[9];

    void Start()
    {
        // For loop to get all the references to the icon images, quantity texts, and selected outlines for each hotbar slot
        for (int i = 0; i < 9; i++)
        {
            // Instantiate a new slot prefab and set its parent to the slot container
            GameObject slotObj = Instantiate(slotPrefab, slotContainer);
            
            // Get the positions of the icon, outline, and quantity text in the slot prefab
            Transform iconTransform = slotObj.transform.Find("SlotIcon");
            Transform outlineTransform = slotObj.transform.Find("SelectedOutline");
            Transform quantityTransform = iconTransform.transform.Find("QuantityText");
            
            // Store the references to the icon image, selected outline, and quantity text in their respective arrays
            iconImages[i] = iconTransform.GetComponent<Image>();
            selectedOutlines[i] = outlineTransform.gameObject;
            quantityTexts[i] = quantityTransform.GetComponent<TMP_Text>();
        }
    }

    void Update()
    {
        // for loop to go through each hotbar slot and update its icon, quantity text, and selected outline based on the inventory data
        for (int i = 0; i < 9; i++)
        {
            // Get the inventory slot data for the current index
            InventorySlot slot = InventoryManager.Instance.slots[i];

            // If the slot is empty (no item), disable the icon image and clear the quantity text
            if (slot.item == null)
            {
                iconImages[i].enabled = false;
                quantityTexts[i].text = "";
            }
            // If the slot has an item, enable the icon image, set its sprite to the item's icon, and update the quantity text based on the item type
            else
            {
                iconImages[i].enabled = true;
                iconImages[i].sprite = slot.item.icon;

                if (slot.item.itemType == InventoryItemData.ItemType.Resource)
                {
                    quantityTexts[i].text = slot.amount.ToString();

                }
                else
                {
                    quantityTexts[i].text = "";
                }
            }

            // Check if the current slot index is the selected slot index and update the selected outline accordingly
            bool isSelected = (i == InventoryManager.Instance.selectedSlotIndex);
            selectedOutlines[i].SetActive(isSelected);
        }
    }
}
