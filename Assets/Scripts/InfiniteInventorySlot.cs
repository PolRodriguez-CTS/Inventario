using UnityEngine;
using UnityEngine.UI;

public class InfiniteInventorySlot : MonoBehaviour
{
    public ScriptableItem slotItem;
    public int slotNumber;
    private Text itemNameText;
    private Image itemImage;


    //Ventana de inspección objetos
    public GameObject inspectWindow;
    public Image inspectionImage;
    public Text inspectionName;
    public Text inspectionPrice;
    public Text inspectionDescription;

    public Button thisSlotButton;
    public Button deleteButton;
    public Button closeButton;

    void Awake()
    {
        itemNameText = GetComponentInChildren<Text>();
        itemImage = GetComponentInChildren<Image>();

        //Canvas y ventana de inspección
        GameObject canvas = GameObject.Find("InventoryContainer");
        inspectWindow = canvas.transform.Find("InspectWindow").gameObject;

        //Elementos de canvas
        inspectionImage = inspectWindow.transform.Find("Item Image").GetComponent<Image>();
        inspectionName = inspectWindow.transform.Find("Item Name").GetComponent<Text>();
        inspectionDescription = inspectWindow.transform.Find("Item Description").GetComponent<Text>();
        inspectionPrice = inspectWindow.transform.Find("Item Price").GetComponent<Text>();

        //Botones
        deleteButton = inspectWindow.transform.Find("Delete Button").GetComponent<Button>();
        closeButton = inspectWindow.transform.Find("Close Button").GetComponent<Button>();

        thisSlotButton = GetComponentInChildren<Button>();
        thisSlotButton.onClick.AddListener(InspectItem);
    }
    void Start()
    {
        itemNameText.text = slotItem.itemName;
        itemImage.sprite = slotItem.itemSprite;
        //Forma de asignar funciones al onclick por código en lugar de inspector
        
    }

    void InspectItem()
    {
        
        
        if(slotItem != null)
        {
            deleteButton.onClick.RemoveAllListeners();
            
            closeButton.onClick.AddListener(CloseWindow);
            deleteButton.onClick.AddListener(DeleteItem);

            inspectionImage.sprite = slotItem.itemSprite;
            inspectionName.text = slotItem.itemName;
            inspectionPrice.text = slotItem.itemSellPrice.ToString();
            inspectionDescription.text = slotItem.itemDescription;

            inspectWindow.SetActive(true);
        }
    }

    void CloseWindow()
    {
        inspectWindow.SetActive(false);

        closeButton.onClick.RemoveListener(CloseWindow);
        deleteButton.onClick.RemoveListener(DeleteItem);
    }

    void DeleteItem()
    {
        InfiniteInventoryManager.Instance.items.Remove(slotItem);
        CloseWindow();

        Destroy(gameObject);
    }
}
