using System.Collections.Generic;
using UnityEngine;

public class UpgradeInputHandler : MonoBehaviour
{

    [Header("References")]
    [SerializeField] private List<UISlot<UpgradeData>> upgradeSlots;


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
        
    }

    // Update is called once per frame
    void Update()
    {
        
    
    }

    private void OnSwapped(UISlotBase from, UISlotBase to)
    {
        if (from is not UISlot<UpgradeData> fromUp || to is not UISlot<UpgradeData> toUp)
            return; 

        //Let the upgrade manager know of the changes 
        
    }



}
