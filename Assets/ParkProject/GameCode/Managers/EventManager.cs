// Stage37.2 game code recovery (RECOVERED from libil2cpp.so arm64 + global-metadata.dat v31, Assembly-CSharp).
// Translated from il2cpp_dump/readable/EventManager.txt. "VA" = virtual address in libil2cpp.so.
using System;
using System.Collections.Generic;
using UnityEngine;

public class EventManager
{
    public static EventManager Instance
    {
        // VA 0xE5FDAC
        get;
    } = new EventManager(); // .cctor VA 0xE5FF20: new EventManager() (its .ctor calls Init)

    private Dictionary<string, Action> eventDictionary;

    private Dictionary<string, List<Delegate>> eventDictionaryWithParam;

    // VA 0xE5FE04
    private EventManager()
    {
        Init();
    }

    // VA 0xE5FE20
    private void Init()
    {
        Debug.Log("Инициализация EventManager");
        if (eventDictionary == null)
        {
            eventDictionary = new Dictionary<string, Action>();
        }
        if (eventDictionaryWithParam == null)
        {
            eventDictionaryWithParam = new Dictionary<string, List<Delegate>>();
        }
    }

    // VA 0xE54544
    public void StartListening(string eventName, Action listener)
    {
        Action thisEvent;
        if (eventDictionary.TryGetValue(eventName, out thisEvent))
        {
            thisEvent += listener;
            eventDictionary[eventName] = thisEvent;
        }
        else
        {
            thisEvent += listener;
            eventDictionary.Add(eventName, thisEvent);
        }
    }

    // VA 0xE56074
    public void StopListening(string eventName, Action listener)
    {
        Action thisEvent;
        if (eventDictionary.TryGetValue(eventName, out thisEvent))
        {
            thisEvent -= listener;
            eventDictionary[eventName] = thisEvent;
        }
    }

    // VA 0xE53D18
    public void SendEvent(string eventName)
    {
        Action thisEvent;
        if (eventDictionary.TryGetValue(eventName, out thisEvent) && thisEvent != null)
        {
            thisEvent();
        }
    }

    // VA 0xF25ED4 (shared generic instance)
    public void StartListening<T>(string eventName, Action<T> listener)
    {
        List<Delegate> thisEvent;
        if (!eventDictionaryWithParam.TryGetValue(eventName, out thisEvent))
        {
            thisEvent = new List<Delegate>();
            eventDictionaryWithParam.Add(eventName, thisEvent);
        }
        thisEvent.Add(listener);
    }

    // VA 0xF25FDC (shared generic instance)
    public void StopListening<T>(string eventName, Action<T> listener)
    {
        List<Delegate> thisEvent;
        if (eventDictionaryWithParam.TryGetValue(eventName, out thisEvent) && thisEvent.Contains(listener))
        {
            thisEvent.Remove(listener);
        }
    }

    // VA 0xF25B98 (shared generic instance): each delegate is cast with "as" (IsInst; a null result raises
    // NullReferenceException on the call)
    public void SendEvent<T>(string eventName, T eventParam)
    {
        List<Delegate> thisEvent;
        if (eventDictionaryWithParam.TryGetValue(eventName, out thisEvent))
        {
            foreach (Delegate item in thisEvent)
            {
                (item as Action<T>)(eventParam);
            }
        }
    }
}
