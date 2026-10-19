using NUnit.Framework;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;


/// <summary>
/// 
/// 
/// For the flexibility in spawning enemies 
///
/// </summary>

public enum WAVETYPE { 
    SWARM, 
    BOSS
}


abstract public class BaseWaveFunction : ScriptableObject
{

    public WAVETYPE waveType;

    abstract public void Initialize(List<GameObject> spawnPoints);

    abstract public void Process(SectionManager sectionManager);

    abstract public void Exit(SectionManager sectionManager);

    abstract public IEnumerator SpawnRoutine(List<GameObject> spawnPoints, Action<bool> onStateChanged);


}


/// <summary>
/// For ease of reference 
/// </summary>
public interface IEnemy
{

}














//abstract public class BaseWaveFunction : ScriptableObject
//{

//    public WAVETYPE waveType; 

//    abstract public void Excute(SectionManager sectionManager);

//    abstract public void Process(SectionManager sectionManager);

//    abstract public void Exit(SectionManager sectionManager);

//    abstract public IEnumerator SpawnRoutine(List<GameObject> spawnPoints, Action<bool> onStateChanged);


//}