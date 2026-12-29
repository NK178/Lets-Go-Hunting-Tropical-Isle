using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
///
/// Idk if im going to have the handling for the drag drop here, 
/// but at least the input of the inventory will go into here 
/// 
/// 22/12 CURRENLTY UI IS LINKED TO THIS GUY, TECHNICALLY SHOUDL SEPERATE THEM 
/// 
/// </summary>
/// 

public class InventoryPartData
{
    public PartType type;
    public int count;

    public InventoryPartData(PartType type, int count)
    {
        this.type = type;
        this.count = count; 
    }
}


public class InventoryUIHandler : MonoBehaviour, ISlotContainer<PartType>   
{

    [Header("UI")]
    [SerializeField] private RectTransform viewport;     
    [SerializeField] private RectTransform mainPanel;

    [SerializeField] private RectTransform inventoryPanelPrefab;

    [Header("Settings")]
    [SerializeField] private int maxInventorySize = 30; 
    [SerializeField] int columns = 3;
    [SerializeField] float cellWidth = 0.3f;   
    [SerializeField] float cellAspect = 1f;    
    [SerializeField] bool centerLastRow = false;


    [Header("Others")]
    [SerializeField] private PartVisualContainer visualContainer; 

    [SerializeField] private int debugTestSpawnQty;

    //the visual list 
    private List<InventorySlot> inventorySlots;

    //TRUTH OF THEPARTS LOCATION 
    private List<PartType?> inventoryMainList = new List<PartType?>();


    //private List<InventoryPartData> inventoryPartData; 


    private List<GameObject> spawned = new();
    int rows;
    float lastViewW = -1f;

    float GapX => (1f - columns * cellWidth) / (columns + 1);
    float CellH => cellWidth * cellAspect;
    float TotalH => rows * CellH + (rows + 1) * GapX;   // same gap on both axes


    private void OnEnable()
    {
        //InventorySlot.OnSwapRequested += OnSwapRequested; 
    }

    private void OnDisable()
    {
        //InventorySlot.OnSwapRequested -= OnSwapRequested;
    }


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //initalize this guy 
        PartsInventory.maxItemCount = maxInventorySize; 
        PartsInventory.Init(); 
        inventorySlots = new List<InventorySlot>();

        inventoryMainList = new List<PartType?>(maxInventorySize);

        PartsInventory.DebugFill(15);


        List<int> data = new List<int>();
        for (int i = 0; i < maxInventorySize; i++)
        {
            inventoryMainList.Add(null); 
            data.Add(0);
        }

        Spawn(data);
        RefreshInventory();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    //private void RefreshInventory()
    //{
    //    int totalItemCountInInventory = PartsInventory.maxItemCount; 
    //    foreach(PartType partType in Enum.GetValues(typeof(PartType)))
    //    {
    //        int partTypeCount = PartsInventory.TryGetQuantity(partType)
    //        if (partTypeCount != 0)
    //            inventoryPartData.Add(new InventoryPartData(partType, partTypeCount));
    //    }

    //    Spawn(inventoryPartData, totalItemCountInInventory); 

    //}


    //private void OnSwapRequested(int fromSlot, int toSlot)
    //{
    //    PartType? partTypeOfPrev = inventoryMainList[fromSlot];
    //    PartType? partTypeOfCurr = inventoryMainList[toSlot];

    //    //if (partTypeOfPrev == null || partTypeOfCurr != null)
    //    //    return;

    //    inventoryMainList[fromSlot] = partTypeOfCurr;
    //    inventorySlots[fromSlot].SetVisual(GetVisual(partTypeOfCurr));

    //    inventorySlots[toSlot].SetVisual(GetVisual(partTypeOfPrev));
    //    inventoryMainList[toSlot] = partTypeOfPrev;

    //}



    private void OnSwapRequested(InventorySlot fromSlot, InventorySlot toSlot)
    {
        
        //if (fromSlot.GetSlotType() == SLOTTYPE.INVENTORY)
        //    inventoryMainList[fromSlot.GetSlotId()] = null;

        //PartType? partTypeOfPrev = inventoryMainList[fromSlot];
        //PartType? partTypeOfCurr = inventoryMainList[toSlot];

        ////if (partTypeOfPrev == null || partTypeOfCurr != null)
        ////    return;

        //inventoryMainList[fromSlot] = partTypeOfCurr;
        //inventorySlots[fromSlot].SetVisual(GetVisual(partTypeOfCurr));

        //inventorySlots[toSlot].SetVisual(GetVisual(partTypeOfPrev));
        //inventoryMainList[toSlot] = partTypeOfPrev;

    }


    //checks stuff removed or added stuff yknow 
    private void RefreshInventory()
    {
        foreach (PartType partType in Enum.GetValues(typeof(PartType)))
        {
            int target = PartsInventory.TryGetQuantity(partType);

            int current = 0;
            for (int i = 0; i < inventoryMainList.Count; i++)
                if (inventoryMainList[i] == partType) current++;

            int diff = target - current;

            // Added: fill the first empty slots
            for (int i = 0; i < inventoryMainList.Count && diff > 0; i++)
            {
                if (inventoryMainList[i] != null) continue;
                inventoryMainList[i] = partType;
                diff--;
            }

            // Removed: clear from the end so earlier slots keep their arrangement
            for (int i = inventoryMainList.Count - 1; i >= 0 && diff < 0; i--)
            {
                if (inventoryMainList[i] != partType) continue;
                inventoryMainList[i] = null;
                diff++;
            }
        }

        // Redraw every slot from the list
        for (int i = 0; i < inventorySlots.Count; i++)
        {
            PartType? p = inventoryMainList[i];
            inventorySlots[i].SetVisual(p.HasValue ? GetVisual(p.Value) : null);
        }
    }


    public void Spawn<T>(IList<T> data)
    {
        Clear();
        inventorySlots.Clear();
        int count = data.Count;
        rows = Mathf.CeilToInt(count / (float)columns);

        mainPanel.anchorMin = new Vector2(0f, 1f);
        mainPanel.anchorMax = new Vector2(1f, 1f);
        mainPanel.pivot = new Vector2(0.5f, 1f);
        mainPanel.anchoredPosition = Vector2.zero;
        ApplyContentHeight();

        for (int i = 0; i < count; i++)
        {
            int r = i / columns;
            int c = i % columns;

            // Optionally center a partially filled last row
            int inRow = (r == rows - 1) ? count - r * columns : columns;
            float rowOffset = centerLastRow ? (columns - inRow) * (cellWidth + GapX) * 0.5f : 0f;

            float xMin = GapX + c * (cellWidth + GapX) + rowOffset;
            float yTop = 1f - (GapX + r * (CellH + GapX)) / TotalH;
            float yBot = yTop - CellH / TotalH;

            var item = Instantiate(inventoryPanelPrefab, mainPanel);
            item.anchorMin = new Vector2(xMin, yBot);
            item.anchorMax = new Vector2(xMin + cellWidth, yTop);
            item.offsetMin = Vector2.zero;
            item.offsetMax = Vector2.zero;
            item.localScale = Vector3.one;

            //InventorySlot slot 
            if (item.gameObject.TryGetComponent<InventorySlot>(out InventorySlot slot))
            {
                PartType? slotType = inventoryMainList[i];
                Sprite slotSprite = GetVisual(slotType);
                slot.SetVisual(slotSprite);
                slot.SetSlotId(i);
                slot.SetSlotOwner(this);
                //slot.SetSlotType(SLOTTYPE.INVENTORY);
                inventorySlots.Add(slot); 
                
            }
        }
    }

    public PartType? GetPart(int slotId)
    {
        return inventoryMainList[slotId];

        //22/12 , for now I will do it like this, seperating this guy unless I combine slotid and partType 
    }

    public void SetPart(int slotId, PartType? part)
    {
        inventoryMainList[slotId] = part;
        Sprite slotSprite = GetVisual(part);
        inventorySlots[slotId].SetVisual(slotSprite);
    }

    //public bool CanAccept(int slotId, PartType part)
    //{

    //}


    private Sprite GetVisual(PartType? partType)
    {
        if (partType == null) 
            return null;
        
        foreach(PartVisual partVis in visualContainer.list)
        {
            if (partVis.type == partType)
            {
                return partVis.sprite; 
            }
        }

        return null; 
    }

    // Content height in pixels = TotalH * viewport width. Only this needs
    // refreshing when the screen changes; the item anchors stay valid.
    void ApplyContentHeight()
    {
        lastViewW = viewport.rect.width;
        mainPanel.sizeDelta = new Vector2(0f, TotalH * lastViewW);
    }

    void LateUpdate()
    {
        if (rows > 0 && !Mathf.Approximately(viewport.rect.width, lastViewW))
            ApplyContentHeight();
    }

    public void Clear()
    {
        foreach (var go in spawned) if (go) Destroy(go);
        spawned.Clear();
        rows = 0;
    }


}
