using System.Collections.Generic;
using UnityEngine;




public enum IKLeg
{
    LEFT1,
    LEFT2,
    LEFT3,
    LEFT4,
    RIGHT1,
    RIGHT2,
    RIGHT3,
    RIGHT4 
}

[System.Serializable]
public class IKContainer
{
    public IKLeg leg;
    public IKSolver solver; 
}

public class IKManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private List<IKContainer> IKList; 

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
