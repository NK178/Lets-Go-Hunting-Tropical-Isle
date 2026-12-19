using System;
using System.Collections.Generic;
using UnityEngine;


/// <summary>
///
/// Idk if im going to have the handling for the drag drop here, 
/// but at least the input of the inventory will go into here 
/// 
/// </summary>
/// 


public class InventoryUIHandler : MonoBehaviour
{

    [Header("UI")]
    [SerializeField] private RectTransform viewport;     
    [SerializeField] private RectTransform mainPanel;

    [SerializeField] private RectTransform inventoryPanelPrefab;

    [Header("Settings")]
    [SerializeField] int columns = 3;
    [SerializeField] float cellWidth = 0.3f;   
    [SerializeField] float cellAspect = 1f;    
    [SerializeField] bool centerLastRow = false;

    [SerializeField] private int debugTestSpawnQty;

    private List<GameObject> spawned = new();
    int rows;
    float lastViewW = -1f;

    float GapX => (1f - columns * cellWidth) / (columns + 1);
    float CellH => cellWidth * cellAspect;
    float TotalH => rows * CellH + (rows + 1) * GapX;   // same gap on both axes


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

        List<int> data = new List<int>();

        for (int i = 0; i < debugTestSpawnQty; i++) 
        {
            data.Add(0);
        }

        Spawn(data);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void SetUpInventory()
    {

    }


    public void Spawn<T>(IList<T> data, Action<GameObject, T> bind = null)
    {
        Clear();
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

            spawned.Add(item.gameObject);
            bind?.Invoke(item.gameObject, data[i]);
        }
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
