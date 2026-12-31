using System.Collections.Generic;
using UnityEngine;


/// <summary>
/// 
/// 31/12/26 SHOULD USED ACTIVE LIST AS TRUTH OF UPGRADES, NOT REALLY RELIABLE TO DEPEND ON OWN LIST 
/// 
/// </summary>
public class UpgradeInputHandler : MonoBehaviour, ISlotContainer<UpgradeData>
{

    [Header("References")]
    [SerializeField] private UpgradesVisualContainer visualContainer;
    [SerializeField] private UpgradeDefinitionContainer upgradeDefContainer;


    [Header("UI")]
    [SerializeField] private List<UISlot<UpgradeData>> upgradeSlots;
    

    private List<UpgradeData?> upgradeDataList = new List<UpgradeData?>();

    private void OnEnable()
    {
        UISlotBase.OnSwapped += OnSwapped; 
    }

    private void OnDisable()
    {
        UISlotBase.OnSwapped -= OnSwapped;

    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        for (int i = 0; i < upgradeSlots.Count; i++) {
            upgradeSlots[i].SetSlotId(i); 
            upgradeSlots[i].SetSlotOwner(this); 

        }

        upgradeDataList = new List<UpgradeData?>();
        for (int i = 0; i < upgradeSlots.Count; i++)
        {
            upgradeDataList.Add(null);
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    
    }

    //Ugly way but it works for now 
    private void OnSwapped(UISlotBase from, UISlotBase to)
    {
        if (from is not UISlot<UpgradeData> fromUp || to is not UISlot<UpgradeData> toUp)
            return;

        //if (upgradeDataList[toUp.GetSlotId()] == null)
        //    return; 
        
        ISlotContainer<UpgradeData> fromOwner = fromUp.GetSlotOwner();
        ISlotContainer<UpgradeData> toOwner = toUp.GetSlotOwner();
        UpgradeData? inputNullable = null;
        UpgradeData? outputNullable = null; 

        if ((Object)toOwner == this)
        {
            Debug.Log("TO OWNER");   
            inputNullable = upgradeDataList[toUp.GetSlotId()];
            outputNullable = fromOwner.GetPart(fromUp.GetSlotId());
        }
        else if ((Object)fromOwner == this)
        {
            Debug.Log("FROM OWNER");
            inputNullable =  upgradeDataList[fromUp.GetSlotId()];
            outputNullable = toOwner.GetPart(toUp.GetSlotId());
        }

        //if ((Object)fromOwner == this)
        //{
        //    Debug.Log("FROM OWNER");
        //    inputNullable = toOwner.GetPart(toUp.GetSlotId());
        //    outputNullable = upgradeDataList[fromUp.GetSlotId()];
        //}


        //UpgradeData? inputNullable = upgradeDataList[toUp.GetSlotId()];
        //UpgradeData? outputNullable = otherOwner.GetPart(fromUp.GetSlotId());
        UpgradeData inputData = new UpgradeData();
        UpgradeData outputData = new UpgradeData();

        if (inputNullable != null)
            inputData = (UpgradeData)inputNullable;
        if (outputNullable != null)
            outputData = (UpgradeData)outputNullable; 

        UpgradeDefinition inputDef = null;
        UpgradeDefinition outputDef = null;

        foreach(UpgradeDefinition def in upgradeDefContainer.list)
        {
            if (inputNullable != null)
            {
                if (def.type == inputData.type)
                    inputDef = def; 
            }

            if (outputNullable != null)
            {
                if (def.type == outputData.type)
                    outputDef = def;
            }
        }

        if (inputNullable != null && inputDef != null) {
            Debug.Log("ADDED UPGRADE");
            UpgradeManager.AddUpgrade(inputDef, inputData.tier);
        }

        if (outputNullable != null && outputDef != null)
        {
            Debug.Log("REMOVED UPGRADE");
            UpgradeManager.RemoveUpgrade(outputDef);
        }

    }

    public UpgradeData? GetPart(int slotId)
    {
        return upgradeDataList[slotId];
    }

    public void SetPart(int slotId, UpgradeData? part)
    {
        upgradeDataList[slotId] = part;
        Sprite slotSprite = GetVisual(part);
        upgradeSlots[slotId].SetVisual(slotSprite);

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
