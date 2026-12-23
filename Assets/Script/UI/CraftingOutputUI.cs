using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class CraftingOutputUI : MonoBehaviour, IPointerClickHandler
{

    [SerializeField] private UpgradesVisualContainer visualContainer;
    [SerializeField] private GameObject imageObject;

    private Image image = null; 
    //abit messy, but gonna callback to UI Manager
    public static Action onCraftingOutputClicked; 

    public void OnPointerClick(PointerEventData eventData)
    {
        onCraftingOutputClicked?.Invoke();
    }

    private void OnEnable()
    {
        //UIEventBus.onValidCraftLayout += OnUpdateCraftUI;
        UIEventBus.onSetCraftOutput += OnUpdateCraftUI;
    }

    private void OnDisable()
    {
        //UIEventBus.onValidCraftLayout -= OnUpdateCraftUI;
        UIEventBus.onSetCraftOutput += OnUpdateCraftUI;

    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        image = imageObject.GetComponent<Image>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnUpdateCraftUI(UpgradeType? type)
    {
        if (type == null)
        {
            image.sprite = null; 
            return; 
        }

        foreach(UpgradeVisual visual in visualContainer.list)
        {
            if (visual.type == type)
            {
                image.sprite = visual.sprite;
                break; 
            }
        }
    }
}
