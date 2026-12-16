

using System;
using UnityEngine;

public enum GAMESIGNALTYPE
{
    START_SECTION,
    MID_SECTION,
    END_SECTION
}

//will contain the SO's unique ID for comparisions 
[System.Serializable]
public class SignalContainer
{
    public GAMESIGNALTYPE type;
    public int hashId;
    public SignalContainer(GAMESIGNALTYPE type, int hashId)
    {
        this.hashId = hashId;
        this.type = type;
    }
}



[CreateAssetMenu(fileName = "GameSignal", menuName = "Scriptable Objects/GameSignal")]
public class GameSignal : ScriptableObject
{
    // 12/12 REMOVE THIS !!!!
    //public int sectionId; 

    [SerializeField] private GAMESIGNALTYPE gameSignalType;
    private event Action<SignalContainer> OnSignalRaised;

    public void Raise()
    {
        int hashId = FunctionUtils.FNVHash(this.name);

        OnSignalRaised?.Invoke(new SignalContainer(gameSignalType, hashId));

        //OnSignalRaised?.Invoke(new SignalContainer(gameSignalType, GetInstanceID()));
    }

    public void RegisterListener(Action<SignalContainer> listener)
    {
        OnSignalRaised += listener;
    }

    public void UnregisterListener(Action<SignalContainer> listener)
    {
        OnSignalRaised -= listener;
    }

    public GAMESIGNALTYPE GetSignalType()
    {
        return gameSignalType;
    }
}









//using System;
//using UnityEngine;

//public enum GAMESIGNALTYPE
//{
//    START_SECTION,
//    MID_SECTION,
//    END_SECTION
//}

////will contain the SO's unique ID for comparisions 
//[System.Serializable]
//public class SignalContainer
//{
//    public GAMESIGNALTYPE type;
//    public int id;
//    public SignalContainer(GAMESIGNALTYPE type, int id)
//    {
//        this.id = id;
//        this.type = type;
//    }
//}


//[CreateAssetMenu(fileName = "GameSignal", menuName = "Scriptable Objects/GameSignal")]
//public class GameSignal : ScriptableObject
//{

//    [SerializeField] private GAMESIGNALTYPE gameSignalType;
//    private event Action<SignalContainer> OnSignalRaised;

//    public void Raise()
//    {
//        int hashId = FunctionUtils.FNVHash(this.name);

//        OnSignalRaised?.Invoke(new SignalContainer(gameSignalType, hashId));

//        //OnSignalRaised?.Invoke(new SignalContainer(gameSignalType, GetInstanceID()));
//    }

//    public void RegisterListener(Action<SignalContainer> listener)
//    {
//        OnSignalRaised += listener;
//    }

//    public void UnregisterListener(Action<SignalContainer> listener)
//    {
//        OnSignalRaised -= listener;
//    }

//    public GAMESIGNALTYPE GetSignalType()
//    {
//        return gameSignalType;
//    }
//}
