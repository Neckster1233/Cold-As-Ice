using UnityEngine;

public class BuildablePlot : MonoBehaviour
{
    // Is the player in range of the buildable plot
    private bool playerInRange;
    
    // Addable UI to prompt player
    public GameObject promptUI;
    
    // Build menu panel to show when player presses E
    public GameObject buildMenuPanel;
    
    // Reference the BuildMenuUI script
    public BuildMenuUI buildMenuUI;
    
    // Array of available buildings to build on this plot
    public BuildingData[] availableBuildings;
    
    // Reference to the player movement script
    public MonoBehaviour playerController;
    
    // Reference to the plot outline to destroy when a building is constructed
    public GameObject plotOutline;
    
    // Creates a bool to check if the plot is built on or not
    private bool isBuilt;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        promptUI.SetActive(false);
        buildMenuPanel.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        if (isBuilt)
        {
            return;
        }
        
        // Open Build menu panel when player is in range and presses E
        if (playerInRange && Input.GetKeyDown(KeyCode.E))
        {
            buildMenuPanel.SetActive(true);
            buildMenuUI.Open(availableBuildings, this);
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            playerController.enabled = false; // Disable player movement when build menu is open
        }
        
        // Close build menu panel when player presses Escape
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            buildMenuPanel.SetActive(false);
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
            playerController.enabled = true; // Enable player movement when build menu is closed
        }
    }

    // Trigger when the player enters the buildable plot's collider
    void OnTriggerEnter(Collider other)
    {
        if (isBuilt)
        {
            return;
        }
        
        if (other.CompareTag("Player"))
        {
            playerInRange = true;
            promptUI.SetActive(true);
        }
    }

    // Trigger when the player exits the buildable plot's collider
    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = false;
            promptUI.SetActive(false);
            buildMenuPanel.SetActive(false);
        }
    }
    
    public void ConstructBuilding(BuildingData data)
    {
        // Instantiate the building prefab at the plot's position and rotation
        Instantiate(data.prefab, transform.position, (transform.rotation * Quaternion.Euler(0, 180, 0)));
        
        // Destroy the plot outline
        Destroy(plotOutline);
        
        // Set the plot as built
        isBuilt = true;
        
        // Close the build menu
        buildMenuPanel.SetActive(false);
        
        // Lock the cursor and hide it
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        
        // Enable player movement when build menu is closed
        playerController.enabled = true; // Enable player movement when build menu is closed
        
        promptUI.SetActive(false);
    }
}
