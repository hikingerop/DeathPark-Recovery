// Stage37.1 game code recovery (RECOVERED helper from libil2cpp.so + metadata, Assembly-CSharp).
// Translated from Reports/Stage371_GameCode/Singleton_object_.txt (shared generic instance Singleton<object>).
// Generic constraint "where T : Component" read from the metadata (GenericParamConstraint).
using UnityEngine;

public class Singleton<T> : MonoBehaviour where T : Component
{
    private static T _instance;

    public static T Instance
    {
        // VA 0x1053344
        get
        {
            if (_instance == null)
            {
                _instance = FindObjectOfType<T>();
                if (_instance == null)
                {
                    GameObject obj = new GameObject();
                    // UNCERTAIN: the binary calls a virtual System.Type member (vtable slot 8) to get the name;
                    // Type.Name is assumed.
                    obj.name = typeof(T).Name;
                    _instance = obj.AddComponent<T>();
                }
            }
            return _instance;
        }
    }

    // VA 0x1053618
    public virtual void Awake()
    {
        if (_instance == null)
        {
            _instance = this as T;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }
}
