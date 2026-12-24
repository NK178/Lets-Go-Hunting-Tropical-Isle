using System;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class CraftingOutputUI : MonoBehaviour, IPointerClickHandler
{
    [Header("Data")]
    [SerializeField] private UpgradesVisualContainer visualContainer;
    [SerializeField] private UpgradeDefinitionContainer upgradeContainer;

    [Header("UI")]
    [SerializeField] private GameObject imageObject;
    [SerializeField] private TMP_Text statsText;
    [SerializeField] private GameObject blockingUI;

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
        UIEventBus.onSetCraftOutput -= OnUpdateCraftUI;

    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        image = imageObject.GetComponent<Image>();
        blockingUI.gameObject.SetActive(false);

    }

    // Update is called once per frame
    void Update()
    {

    }

    private void OnUpdateCraftUI(UpgradeType? type, UpgradeTier tier)
    {
        blockingUI.gameObject.SetActive(false);
        if (type == null)
        {
            image.sprite = null;
            statsText.text = string.Empty;
            return;
        }

        // 24/12 Maybe in the future combine visual and stats together 
        foreach (UpgradeVisual visual in visualContainer.list)
        {
            if (visual.type == type)
            {
                if (tier == UpgradeTier.LOW)
                    image.sprite = visual.lowTierSprite;
                else
                    image.sprite = visual.highTierSprite;
                break;
            }
        }

        foreach(UpgradeDefinition def in upgradeContainer.list)
        {
            if (def.type == type)
            {
                float value = def.GetUpgradeValue(tier);
                statsText.text = GetUpgradeText(type, value); 
                break; 
            }
        }

        //If upgrade alreay exist, add a label to show it and block the upgrade 
        if (!UpgradeManager.CanUpgrade((UpgradeType)type, tier))
        {
            blockingUI.gameObject.SetActive(true);
        }

    }


    private string GetUpgradeText(UpgradeType? type, float value)
    {
        string nameText = string.Empty;
        float percentage = value * 100f;

        string valuePercentage = $"{percentage}%";
        if (type == UpgradeType.FIRERATE)
        {
            nameText = "Fire Rate"; 
        }
        else if (type == UpgradeType.CRIT)
        {
            nameText = "Critial Damage";
        }
        else if (type == UpgradeType.AMMO)
        {
            nameText = "More Ammo";
        }
        else if (type == UpgradeType.LENIENCY)
        {
            nameText = "Headshot Hitbox";
        }
        else if (type == UpgradeType.RELOAD)
        {
            nameText = "Reload Speed";
        }

        string outputText = $"+{percentage} {nameText}";
        return outputText; 
    }
}
