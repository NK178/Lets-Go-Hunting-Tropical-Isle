using System.Collections.Generic;
using UnityEngine;

public class CraftingUIHandler : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] private List<InventorySlot> slots;

    [Header("Others")]
    [SerializeField] private PartVisualContainer visualContainer;

    private ISlotContainer<PartType> ownerRef; 

    private void OnEnable()
    {
        UIEventBus.onRefreshTable += OnRefreshTable;
        CraftingManager.OnInitializeCrafting += OnInitialize; 
    }

    private void OnDisable()
    {
        UIEventBus.onRefreshTable -= OnRefreshTable;
        CraftingManager.OnInitializeCrafting -= OnInitialize;

    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

        //StartCoroutine(WaitForOwner());
        ////set id 
        //for(int i = 0; i < slots.Count; i++)
        //{
        //    slots[i].SetSlotId(i);
        //    slots[i].SetSlotOwner(ownerRef); 
        //}
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void InitSlots()
    {
        //set id 
        for (int i = 0; i < slots.Count; i++)
        {
            slots[i].SetSlotId(i);
            slots[i].SetSlotOwner(ownerRef);
        }
    }

    //private IEnumerator WaitForOwner()
    //{
    //    float time = 0f; 
    //    float waitTime = 
    //}

    private void OnInitialize(ISlotContainer<PartType> slotOwner)
    {
        ownerRef = slotOwner;
        for (int i = 0; i < slots.Count; i++)
        {
            slots[i].SetSlotId(i);
            slots[i].SetSlotOwner(ownerRef);
        }
    }

    private void OnRefreshTable(List<PartType?> partList)
    {
        if (partList.Count != slots.Count)
        {
            Debug.Log("COUNT NOT EQUAL");
            return;
        }

        for (int i = 0; i < slots.Count; i++) {

            if (i >= partList.Count)
            {
                Debug.Log("OUT OF PARTLIST RANGE FOR SOME REASON");
                return; 
            }
            slots[i].SetVisual(GetVisual(partList[i]));
        }

    }


    private Sprite GetVisual(PartType? partType)
    {
        if (partType == null)
            return null;

        foreach (PartVisual partVis in visualContainer.list)
        {
            if (partVis.type == partType)
            {
                return partVis.sprite;
            }
        }

        return null;
    }


}
