// Stage37.2 game code recovery (RECOVERED from libil2cpp.so arm64 + global-metadata.dat v31, Assembly-CSharp).
// Translated from il2cpp_dump/readable/ItemMoving.txt.
using System.Collections;
using System.Linq;
using UnityEngine;

public class ItemMoving : Screamer
{
    public GameObject itemToMove;

    public float thrustX;

    public float thrustY;

    public float thrustZ;

    public float timeToWait;

    // VA 0xE86050 (lambda <>c.<Start>b__5_0 VA 0xE863D8: x => x)
    public override void Start()
    {
        base.Start();
        if (usedList.All(x => x))
        {
            itemToMove.GetComponent<Rigidbody>().AddForce(thrustX, thrustY, thrustZ, ForceMode.Impulse);
        }
    }

    // VA 0xE861A4
    private void OnTriggerEnter(Collider collider)
    {
        if (collider.tag != "Player")
        {
            return;
        }
        if (usedList[0])
        {
            return;
        }
        itemToMove.GetComponent<Rigidbody>().AddForce(thrustX, thrustY, thrustZ, ForceMode.Impulse);
        GetComponent<AudioSource>().enabled = true;
        StartCoroutine(MakeFallSound());
        usedList[0] = true;
        SaveChanges();
    }

    // VA 0xE862E4 (iterator <MakeFallSound>d__7, MoveNext VA 0xE863E4)
    private IEnumerator MakeFallSound()
    {
        yield return new WaitForSeconds(timeToWait);
        itemToMove.GetComponent<AudioSource>().enabled = true;
    }
}
