using System.Collections.Generic;
using UnityEngine;

public class UpgradeStorageUIHandler : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] private RectTransform viewport;
    [SerializeField] private RectTransform mainPanel;      // ScrollRect Content
    [SerializeField] private RectTransform slotPrefab;

    [Header("Data")]
    [SerializeField] private List<UpgradeDefinition> upgrades;

    [Header("Settings")]
    [SerializeField] private int rows = 1;
    [SerializeField] private float cellHeight = 0.8f;      // fraction of viewport height
    [SerializeField] private float cellAspect = 0.75f;     // width / height

    [Header("Debug")]
    [SerializeField] private bool debugEnable = false;
    [SerializeField] private int debugSpawnCount; 

    private List<GameObject> spawned = new();
    //private readonly List<UpgradeSlotUI> slots = new();

    int columns;
    float lastViewH = -1f;

    // Everything below is in "viewport height" units
    float Gap => (1f - rows * cellHeight) / (rows + 1);
    float CellW => cellHeight * cellAspect;
    float TotalW => columns * CellW + (columns + 1) * Gap;

    void Start()
    {
        Spawn(upgrades);
    }

    public void Spawn(IList<UpgradeDefinition> data)
    {
        Clear();

        int count = data.Count;

        if (debugEnable)
            count = debugSpawnCount; 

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

            var item = Instantiate(slotPrefab, mainPanel);
            item.anchorMin = new Vector2(xMin, yBot);
            item.anchorMax = new Vector2(xMax, yTop);
            item.offsetMin = Vector2.zero;
            item.offsetMax = Vector2.zero;
            item.localScale = Vector3.one;

            spawned.Add(item.gameObject);

            //if (item.TryGetComponent(out UpgradeSlotUI slot))
            //{
            //    slot.Setup(data[i]);
            //    slots.Add(slot);
            //}
        }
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
        foreach (var go in spawned) if (go) Destroy(go);
        spawned.Clear();
        //slots.Clear();
        columns = 0;
    }
}