using System.Collections.Generic;
using UnityEngine;


/// <summary>
///  31/12/26, do converyer belt system for this guy, to place upgrades and remove them 
///  SHOULD USED OWNEDTIER AS TRUTH OF UPGRADES, NOT REALLY RELIABLE TO DEPEND ON OWN LIST 
///  
/// UI to handle swap
/// I will put the interface here since the upgrade manager is static, maybe not the best but shld work for now
/// </summary>
/// 

public class UpgradeStorageUIHandler : MonoBehaviour, ISlotContainer<UpgradeData> 
{
    [Header("References")]
    [SerializeField] private UpgradesVisualContainer visualContainer;

    [Header("UI")]
    [SerializeField] private RectTransform viewport;
    [SerializeField] private RectTransform mainPanel;      // ScrollRect Content
    [SerializeField] private RectTransform slotPrefab;

    [Header("Data")]
    //[SerializeField] private List<UpgradeDefinition> upgrades;

    [Header("Settings")]
    [SerializeField] private int rows = 1;
    [SerializeField] private float cellHeight = 0.8f;      // fraction of viewport height
    [SerializeField] private float cellAspect = 0.75f;     // width / height

    [Header("Debug")]
    [SerializeField] private bool debugEnable = false;
    [SerializeField] private int debugSpawnCount;

    //DATA REFERENCE
    private List<UpgradeData?> upgradeDataList = new List<UpgradeData?>();
    //the visual list 
    private List<UpgradeSlot> slotsList = new List<UpgradeSlot>();

    //private List<GameObject> spawned = new();

    int columns;
    float lastViewH = -1f;

    // Everything below is in "viewport height" units
    float Gap => (1f - rows * cellHeight) / (rows + 1);
    float CellW => cellHeight * cellAspect;
    float TotalW => columns * CellW + (columns + 1) * Gap;

    void Start()
    {
        //Spawn(upgrades);

        UpgradeManager.DebugMockData();

        RefreshStorage();
    }

    public void Spawn(IList<UpgradeData> data)
    {
        Clear();

        upgradeDataList.Clear();

        int count = data.Count;

        columns = Mathf.CeilToInt(count / (float)rows);

        // Pinned left, stretched vertically, grows to the right
        mainPanel.anchorMin = new Vector2(0f, 0f);
        mainPanel.anchorMax = new Vector2(0f, 1f);
        mainPanel.pivot = new Vector2(0f, 0.5f);
        mainPanel.anchoredPosition = Vector2.zero;
        ApplyContentWidth();

        for (int i = 0; i < count; i++)
        {
            // Fill column by column, so with 1 row it's just left to right
            int c = i / rows;
            int r = i % rows;

            float xMin = (Gap + c * (CellW + Gap)) / TotalW;
            float xMax = xMin + CellW / TotalW;

            float yTop = 1f - (Gap + r * (cellHeight + Gap));
            float yBot = yTop - cellHeight;

            var prefab = Instantiate(slotPrefab, mainPanel);
            prefab.anchorMin = new Vector2(xMin, yBot);
            prefab.anchorMax = new Vector2(xMax, yTop);
            prefab.offsetMin = Vector2.zero;
            prefab.offsetMax = Vector2.zero;
            prefab.localScale = Vector3.one;

            //spawned.Add(prefab.gameObject);

            //if debug skip this 
            //InventorySlot slot 
            if (prefab.gameObject.TryGetComponent(out UISlot<UpgradeData> slot))
            {
                UpgradeData d = data[i];

                Sprite sprite = GetVisual(d.type, d.tier);
                slot.SetVisual(sprite);
                slot.SetSlotId(i);
                slot.SetSlotOwner(this);

                upgradeDataList.Add(d);
                slotsList.Add(slot.GetComponent<UpgradeSlot>()); 
                //slot.SetSlotOwner(this);
                //upgradeDataList.Add()

                //PartType? slotType = inventoryMainList[i];
                //Sprite slotSprite = GetVisual(slotType);
                //slot.SetVisual(slotSprite);
                //slot.SetSlotId(i);
                //slot.SetSlotOwner(this);
                ////slot.SetSlotType(SLOTTYPE.INVENTORY);
                //inventorySlots.Add(slot);
            }
        }

        //uhh becuase the way this is built, i needa refresh this everytime hmm,
        //upgradeDataList
    }


    private void RefreshStorage()
    {
        List<UpgradeData> dataList = UpgradeManager.GetUpgradeList();

        Spawn(dataList);

    }

    //private void RefreshStorage()
    //{
    //    List<UpgradeData> dataList = UpgradeManager.GetUpgradeList();

    //    //int diff = Mathf.Abs(dataList.Count - spawned.Count); 

    //    //for (int i = 0; i < diff; i++)
    //    //{

    //    //}



    //    Spawn();




    //    //visualContainer.list
    //    //foreach (PartType partType in Enum.GetValues(typeof(PartType)))
    //    //{
    //    //    int target = PartsInventory.TryGetQuantity(partType);

    //    //    int current = 0;
    //    //    for (int i = 0; i < inventoryMainList.Count; i++)
    //    //        if (inventoryMainList[i] == partType) current++;

    //    //    int diff = target - current;

    //    //    // Added: fill the first empty slots
    //    //    for (int i = 0; i < inventoryMainList.Count && diff > 0; i++)
    //    //    {
    //    //        if (inventoryMainList[i] != null) continue;
    //    //        inventoryMainList[i] = partType;
    //    //        diff--;
    //    //    }

    //    //    // Removed: clear from the end so earlier slots keep their arrangement
    //    //    for (int i = inventoryMainList.Count - 1; i >= 0 && diff < 0; i--)
    //    //    {
    //    //        if (inventoryMainList[i] != partType) continue;
    //    //        inventoryMainList[i] = null;
    //    //        diff++;
    //    //    }
    //    //}

    //    //// Redraw every slot from the list
    //    //for (int i = 0; i < inventorySlots.Count; i++)
    //    //{
    //    //    PartType? p = inventoryMainList[i];
    //    //    inventorySlots[i].SetVisual(p.HasValue ? GetVisual(p.Value) : null);
    //    //}
    //}


    private Sprite GetVisual(UpgradeType upgradeType, UpgradeTier tierType)
    {
        foreach (UpgradeVisual upgradeVis in visualContainer.list)
        {
            if (upgradeVis.type == upgradeType)
            {
                if (tierType == UpgradeTier.LOW)
                {
                    return upgradeVis.lowTierSprite; 
                }
                else 
                {
                    return upgradeVis.highTierSprite;
                }
            }
        }
        return null; 
    }

    // Content width in pixels = TotalW * viewport height.
    // Only this needs refreshing when the screen changes; item anchors stay valid.
    void ApplyContentWidth()
    {
        lastViewH = viewport.rect.height;
        mainPanel.sizeDelta = new Vector2(TotalW * lastViewH, 0f);
    }

    void LateUpdate()
    {
        if (columns > 0 && !Mathf.Approximately(viewport.rect.height, lastViewH))
            ApplyContentWidth();
    }

    public void Clear()
    {
        //foreach (var go in spawned) if (go) Destroy(go);
        //spawned.Clear();
        ////slots.Clear();
        //columns = 0;

        foreach (var go in slotsList) if (go) Destroy(go);
        slotsList.Clear();
        //slots.Clear();
        columns = 0;
    }

    public UpgradeData? GetPart(int slotId)
    {
        return upgradeDataList[slotId]; 

        //return new UpgradeData();
        ////throw new System.NotImplementedException();
    }

    public void SetPart(int slotId, UpgradeData? part)
    {

        upgradeDataList[slotId] = part;
        Sprite slotSprite = GetVisual(part);
        slotsList[slotId].SetVisual(slotSprite);


        //inventoryMainList[slotId] = part;
        //Sprite slotSprite = GetVisual(part);
        //inventorySlots[slotId].SetVisual(slotSprite);
    }


    private Sprite GetVisual(UpgradeData? input)
    {
        if (input == null) 
            return null;
        UpgradeData data = (UpgradeData)input;
        
        foreach (UpgradeVisual upVis in visualContainer.list)
        {
            if (upVis.type != data.type)
                continue;

            if (data.tier == UpgradeTier.LOW)
                return upVis.lowTierSprite;
            else 
                return upVis.highTierSprite;
        }

        return null;
    }

}