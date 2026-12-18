// Stage37.2 game code recovery (RECOVERED from libil2cpp.so arm64 + global-metadata.dat v31, Assembly-CSharp).
// Translated from il2cpp_dump/readable/FoodTrack.txt. Ghidra's field layout of this class is shifted by 4 bytes
// (the Color32 of the base class); offsets were mapped back to _speed 0x74, _from 0x78, _to 0x88. The inlined
// quaternion product is "rotation * Quaternion.Euler(...)" (component formulas checked against the operands).
using System.Collections;
using System.Linq;
using UnityEngine;

public class FoodTrack : InteractWithInventoryItem
{
    // .ctor VA 0xE28F34: 0.5f
    private float _speed = 0.5f;

    private Quaternion _from;

    private Quaternion _to;

    // VA 0xE28B58 (lambda <>c.<Start>b__3_0 VA 0xE29000: x => x; Vector3 static at +0x30 = Vector3.left)
    public override void Start()
    {
        base.Start();
        _from = transform.rotation;
        _to = transform.rotation * Quaternion.Euler(Vector3.left * 90f);
        if (usedList.All(x => x))
        {
            transform.rotation = _to;
        }
    }

    // VA 0xE28DE4
    public override bool Operate(InventoryCell item)
    {
        StartCoroutine(Rotate());
        usedList[0] = true;
        GameManager.Instance.Audio.Play("FoodTrack", gameObject, false);
        return true;
    }

    // VA 0xE28EAC (iterator <Rotate>d__5, MoveNext VA 0xE2900C)
    private IEnumerator Rotate()
    {
        float elapsed = 0f;
        while (elapsed < _speed)
        {
            transform.rotation = Quaternion.Slerp(_from, _to, elapsed / _speed);
            elapsed += Time.deltaTime;
            yield return null;
        }
        transform.rotation = _to;
    }
}
