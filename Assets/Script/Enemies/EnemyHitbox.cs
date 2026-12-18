using UnityEngine;


public enum EnemyHitzone 
{ 
    Head, 
    Body
    //Can add boss stuff here as well???
}


public class EnemyHitbox : MonoBehaviour
{
    public EnemyHitzone hitzone; 
}
