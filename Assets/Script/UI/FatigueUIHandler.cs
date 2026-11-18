using UnityEngine;
using UnityEngine.UI;

public class FatigueUIHandler : MonoBehaviour
{
    [Header("Reference")]
    [SerializeField] private GameObject mainPanel;
    [SerializeField] private Image fatigueBar;


    private void OnEnable()
    {
        UIEventBus.onFatigueBarChanged += onFatigueChanged;    
    }

    private void OnDisable()
    {
        UIEventBus.onFatigueBarChanged -= onFatigueChanged;

    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
    }

        

    private void onFatigueChanged(float fatigue, bool isPanelEnabled)
    {
        mainPanel.gameObject.SetActive(isPanelEnabled);

        if (isPanelEnabled)
        {
            float value = fatigue / 100f;
            fatigueBar.fillAmount = value; 
        }
    }
}
