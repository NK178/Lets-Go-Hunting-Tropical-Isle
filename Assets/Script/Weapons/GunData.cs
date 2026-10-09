using UnityEngine;

[CreateAssetMenu(fileName = "GunData", menuName = "Scriptable Objects/GunData")]
public class GunData : ScriptableObject
{
    public GUNTYPE type;

    [Header("Gameplay Settings")]
    public int magazineAmmo;
    public float fireRate;
    public float damage;


    [Header("Visual Settings")]
    public float trailSpeed = 15;

}
