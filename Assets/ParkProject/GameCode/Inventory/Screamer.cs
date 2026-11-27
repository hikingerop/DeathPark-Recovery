// Stage37.2 game code recovery (RECOVERED from libil2cpp.so arm64 + global-metadata.dat v31, Assembly-CSharp).
// Translated from il2cpp_dump/readable/Screamer.txt (ProgressManager.Get/AddScreamerObject inlined).
using UnityEngine;

public abstract class Screamer : MonoBehaviour
{
    public bool[] usedList;

    // VA 0xE8577C
    public virtual void Start()
    {
        ProgressInfo info = ProgressManager.Instance.GetScreamerObject(gameObject.name);
        if (info != null && info.UsedList != null)
        {
            usedList = info.UsedList;
        }
        if (usedList == null || usedList.Length == 0)
        {
            usedList = new bool[1];
        }
    }

    // VA 0xE85B7C
    protected void SaveChanges()
    {
        ProgressManager.Instance.AddScreamerObject(gameObject.name, new ProgressInfo { UsedList = usedList });
    }
}
