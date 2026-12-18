using System;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public struct ComboSetting
{
    public int targetCount;
    public float scoreMultiplier; 
    public float comboDurationMultiplier; 
}


public class ComboHandler : MonoBehaviour
{

    [Header("Settings")]
    [SerializeField] private List<ComboSetting> comboSettings;
    [SerializeField] private float baseComboDuration;

    public static Action<int> onNewHighestCombo;

    private int currentCombo = 0;
    private int highestCombo = 0; 

    private float comboTimer = 0; 

    private void OnEnable()
    {
        EnemyManager.onEnemyKilled += OnEnemyKilled;
    }

    private void OnDisable()
    {
        EnemyManager.onEnemyKilled -= OnEnemyKilled;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
        if (comboTimer >= 0)
        {
            comboTimer -= Time.deltaTime;
        }
        else
        {
            currentCombo = 0;
        }

    }


    private void OnEnemyKilled(bool isHeadshot)
    {
        comboTimer = baseComboDuration;
        currentCombo++;

        Debug.Log($"CURR:{currentCombo} PEAK:{highestCombo}");
        if (currentCombo > highestCombo)
        {
            highestCombo = currentCombo;
            onNewHighestCombo?.Invoke(highestCombo);
        }
    }
}
