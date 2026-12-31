using TMPro;
using UnityEngine;



public class SectionTracking : MonoBehaviour
{


    [Header("Debug UI")]
    [SerializeField] private bool shouldEnableDebug; 
    [SerializeField] private GameObject debugPanel;
    [SerializeField] private TMP_Text debugText; 
    [SerializeField] private TMP_Text debugInventoryText;
    [SerializeField] private TMP_Text debugGunStats;

    //public enum PartType
    //{
    //    OverclockedCore,
    //    CarbonFiberBarrel,
    //    GripTape,
    //    Scrap,
    //    LeadJacket
    //}


    public SectionStats Current = new SectionStats();

    private int combo = 0;

    //Either make a games  event or just do this for now
    private void OnEnable()
    {
        NetworkPlayerShootingHandler.onWeaponFired += OnWeaponFired; 
        NetworkPlayerShootingHandler.onEnemyHit += OnEnemyHit;
        EnemyManager.onEnemyKilled += OnEnemyKilled;
        ComboHandler.onNewHighestCombo += OnNewComboReached; 
    }

    private void OnDisable()
    {
        NetworkPlayerShootingHandler.onWeaponFired -= OnWeaponFired;
        NetworkPlayerShootingHandler.onEnemyHit -= OnEnemyHit;
        EnemyManager.onEnemyKilled -= OnEnemyKilled;
        ComboHandler.onNewHighestCombo -= OnNewComboReached;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        debugPanel.gameObject.SetActive(shouldEnableDebug);

        //NEEDA MOVETHIS INIT SOMEWHERE BRUH
        //PartsInventory.Init();
    }

    // Update is called once per frame
    void Update()
    {

        if (shouldEnableDebug)
        {
            debugText.text = $"Fired: {Current.shotsFired} Hit:{Current.shotsHit} Kills:{Current.kills} HeadKills:{Current.headshotKills} MaxCombo:{Current.peakCombo}";

            int core = PartsInventory.TryGetQuantity(PartType.OverclockedCore);
            int barrel = PartsInventory.TryGetQuantity(PartType.CarbonFiberBarrel);
            int tape = PartsInventory.TryGetQuantity(PartType.GripTape);
            int scrap = PartsInventory.TryGetQuantity(PartType.Scrap);
            int jacket = PartsInventory.TryGetQuantity(PartType.LeadJacket);
            debugInventoryText.text = $"Core: {core}, Barrel: {barrel}, Tape:{tape}, Scrap{scrap}, Jacket{jacket}";


            //        public enum UpgradeType
            //{
            //    FIRERATE,
            //    LENIENCY,
            //    RELOAD,
            //    AMMO,
            //    CRIT
            //}

            float firerate = UpgradeManager.Stats.FireRate; 
            float leniency = UpgradeManager.Stats.HeadshotLeniency; 
            float reload = UpgradeManager.Stats.ReloadTime; 
            float ammo = UpgradeManager.Stats.MagazineSize; 
            float crit = UpgradeManager.Stats.CritMultiplier;
            debugGunStats.text = $"Firerate {firerate} leniency {leniency} reload {reload} ammo {ammo} crit {crit}";
        }
    }

    public void BeginSection() 
    { 
        Current = new SectionStats(); 
        combo = 0; 
    }


    private void OnWeaponFired()
    {
        Current.shotsFired++; 
    }

    private void OnEnemyHit()
    {
        Current.shotsHit++;
    }

    private void OnEnemyKilled(bool isHeadshot)
    {
        Current.kills++;

        if (isHeadshot)
            Current.headshotKills++;
    }

    private void OnNewComboReached(int newCombo)
    {
        Current.peakCombo = newCombo; 
    }



}
