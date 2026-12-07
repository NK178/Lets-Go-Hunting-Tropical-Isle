using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

public class AmmoUIHandler : MonoBehaviour
{

    [Header("Reference")]
    [SerializeField] private GameObject mainPanel;
    [SerializeField] private RectTransform hostMagazine;
    [SerializeField] private GameObject ammoPrefab;

    [Header("Settings")]
    [SerializeField] private Vector2 clientAnchorOffset; 
    [SerializeField] private int maxAmmo = 30;

    private readonly List<GameObject> hostAmmo = new List<GameObject>();

    private int hostCurrent;
    private int clientCurrent;

    private void OnEnable()
    {
        UIEventBus.onPlayerAmmoUpdated += OnPlayerAmmoUpdated; 
        UIEventBus.onToggleShootUI += OnToggleUI; 
    }

    private void OnDisable()
    {
        UIEventBus.onPlayerAmmoUpdated -= OnPlayerAmmoUpdated;
        UIEventBus.onToggleShootUI -= OnToggleUI;
    }

    void Start()
    {
        mainPanel.gameObject.SetActive(false);
        Initialize(maxAmmo);

        if (!GameManager.Instance.IsGameSinglePlayer() && !NetworkManager.Singleton.IsServer)
            ApplyClientOffset();
    }

    private void ApplyClientOffset()
    {
        hostMagazine.anchorMin += clientAnchorOffset;
        hostMagazine.anchorMax += clientAnchorOffset;

        hostMagazine.offsetMin = Vector2.zero;
        hostMagazine.offsetMax = Vector2.zero;
    }

    public void Initialize(int count)
    {
        maxAmmo = count;
        BuildMagazine(hostMagazine, hostAmmo, count);
        hostCurrent = count;
    }

    public void SetAmmo(int value)
    {
        value = Mathf.Clamp(value, 0, maxAmmo);

        for (int i = 0; i < hostAmmo.Count; i++)
            hostAmmo[i].SetActive(i < value);
        hostCurrent = value;
    }


    private void BuildMagazine(RectTransform magazine, List<GameObject> list, int count)
    {
        for (int i = magazine.childCount - 1; i >= 0; i--)
            Destroy(magazine.GetChild(i).gameObject);
        list.Clear();

        float slice = 1f / count;

        for (int i = 0; i < count; i++)
        {
            GameObject ammo = Instantiate(ammoPrefab, magazine, false);
            RectTransform rt = ammo.GetComponent<RectTransform>();

            rt.anchorMin = new Vector2(0f, i * slice);
            rt.anchorMax = new Vector2(1f, (i + 1) * slice);
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;

            list.Add(ammo);
        }
    }

    private void OnPlayerAmmoUpdated(int newCount)
    {
        SetAmmo(newCount);
    }

    private void OnToggleUI(bool toggle)
    {
        mainPanel.gameObject.SetActive(toggle);

    }


}
