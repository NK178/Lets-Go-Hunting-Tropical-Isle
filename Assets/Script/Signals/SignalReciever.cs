using System;
using System.Collections.Generic;
using Unity.Android.Gradle.Manifest;
using UnityEngine;
using UnityEngine.Events;




public class SignalReciever : MonoBehaviour
{


    [SerializeField] private GameSignal[] recieveSignals;

    //public UnityEvent<GAMESIGNALTYPE> OnSignalRecieved;

    public UnityEvent<SignalContainer> OnSignalRecieved;

    private void OnEnable()
    {
        foreach (GameSignal signal in recieveSignals)
        {
            signal.RegisterListener(RespondToSignal);
        }
    }

    private void OnDisable()
    {
        foreach (GameSignal signal in recieveSignals)
        {
            signal.UnregisterListener(RespondToSignal);
        }
    }

    public void RegisterSignalOverride(List<GameSignal> newSignals)
    {
        Array.Clear(recieveSignals, 0, recieveSignals.Length);
        recieveSignals = new GameSignal[newSignals.Count];

        for (int i = 0; i < newSignals.Count; i++)
        {
            recieveSignals[i] = newSignals[i];
            recieveSignals[i].RegisterListener(RespondToSignal);
        }
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {


    }

    // Update is called once per frame
    void Update()
    {

    }
    
    private void RespondToSignal(SignalContainer signalContainer)
    {
        Debug.Log("HELLO");
        OnSignalRecieved?.Invoke(signalContainer);
    }

    //useful function 
    public List<GameSignal> GetAllEndSignals()
    {
        List<GameSignal> endSignals = new List<GameSignal>();

        foreach (GameSignal signal in recieveSignals)
        {
            if (signal != null && signal.GetSignalType() == GAMESIGNALTYPE.END_SECTION)
            {
                endSignals.Add(signal);
            }
        }
        return endSignals;
    }



}
