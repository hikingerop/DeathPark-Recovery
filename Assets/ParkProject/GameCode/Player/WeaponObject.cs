// Stage37.2 game code recovery (RECOVERED from libil2cpp.so arm64 + global-metadata.dat v31, Assembly-CSharp).
// Abstract base; .ctor VA 0xE44C88 only calls MonoBehaviour..ctor.
using UnityEngine;

public abstract class WeaponObject : MonoBehaviour, IWeapon
{
    public abstract WeaponType WeaponType { get; }

    public abstract void Fire();
}
