using UnityEngine;
using TMPro;
using Unity.VisualScripting;
public class InventoryHandler : MonoBehaviour
{
    [SerializeField] Transform ContentGrid;
    [SerializeField] GameObject InventoryItemFrame;
    private int curInventortySize = 0;
    [SerializeField] public int increaseInventoryBy = 5;
    [SerializeField] GameObject CanvasItemGrid;
    struct InventoryItem
    {
        public string itemName;
        public string itemDescription;
        public int itemQuantity;
        public InventoryItem(string name, string description, int quantity)
        {
            itemName = name;
            itemDescription = description;
            itemQuantity = quantity;
        }
    }

    private InventoryItem[] inventory = new InventoryItem[]
    {
        new InventoryItem("Health Potion", "Restores 50 HP", 1),
        new InventoryItem("Mana Potion", "Restores 30 MP", 2),
        new InventoryItem("Sword", "A sharp blade", 1),
        new InventoryItem("Shield", "Provides protection", 1),
        new InventoryItem("Bow", "A ranged weapon", 1),
        new InventoryItem("Arrow", "Ammunition for bow", 20),
    };

    void Start()
    {


        if(null== ContentGrid)
        {
            Debug.LogError("ContentGrid is not assigned in the inspector.");
            return;
        }
       
/*        PopulateInventory();
*/    } 
    void PopulateInventory()
    {
     foreach(var item in inventory)
        {
            AddFrameToinventory();
        }
    }

    public void onAddInventory()
    {
        AddFrameToinventory();
    }

    public void onToggleInventory()
    {
        CanvasItemGrid.SetActive(!CanvasItemGrid.activeSelf);
    }
    void AddFrameToinventory()
    {
        Instantiate(InventoryItemFrame, ContentGrid);
    }
}
