// Stage37.2 game code recovery (RECOVERED from libil2cpp.so arm64 + global-metadata.dat v31, Assembly-CSharp).
// Translated from il2cpp_dump/readable/MarkerThirdRoom.txt. Coroutine loops rebuilt from the iterator state machines.
using System.Collections;
using UnityEngine;

public class MarkerThirdRoom : MonoBehaviour
{
    public GameObject graffityWall;

    public GameObject graffityWallPlace;

    public GameObject graffityCeiling;

    public GameObject graffityCeilingPlace;

    public GameObject wallOnExit;

    public GameObject doorOnExit;

    public TriggerOnEnter nextRoomTrigger;

    public TriggerOnEnter thisRoomTrigger;

    public GameObject wallOnEnter;

    public GameObject doorOnEnter;

    public GameObject room3;

    public Material blackMaterial;

    public Material defaultMaterial;

    public GameObject hit;

    public GameObject object1;

    public GameObject object2;

    public GameObject object3;

    public GameObject object4;

    public GameObject skull1;

    public GameObject skull2;

    public GameObject skull3;

    public GameObject skull4;

    // .ctor VA 0xE3E014: true
    private bool scriptIsWorking = true;

    public bool playerInMarker;

    public bool wallOnExitOff;

    // VA 0xE3DC20
    private void OnTriggerEnter(Collider collider)
    {
        if (collider.CompareTag("Player"))
        {
            Debug.Log("Зашел в метку");
            playerInMarker = true;
            StartCoroutine(ShowGraffity());
        }
    }

    // VA 0xE3DCEC (iterator <ShowGraffity>d__27, MoveNext VA 0xE3E8F0)
    private IEnumerator ShowGraffity()
    {
        while (!wallOnExitOff)
        {
            if (!playerInMarker)
            {
                wallOnExit.SetActive(true);
                wallOnExitOff = false;
                if (graffityWall.activeSelf && !СheckVisible(graffityWall))
                {
                    graffityWall.gameObject.SetActive(false);
                }
            }
            else if (СheckVisible(graffityWallPlace))
            {
                if (СheckVisible(graffityWall) && graffityWall.activeSelf)
                {
                    Debug.Log("Вижу надпись на стене");
                    StartCoroutine(CheckCeilingVisible());
                }
            }
            else
            {
                graffityWall.gameObject.SetActive(true);
            }
            yield return null;
        }
        Debug.Log("Завершил куратину показа графити");
    }

    // VA 0xE3DD4C
    private void OnTriggerExit(Collider collider)
    {
        if (collider.CompareTag("Player"))
        {
            Debug.Log("Вышел с метки");
            playerInMarker = false;
        }
    }

    // VA 0xE3DE1C (iterator <CheckCeilingVisible>d__28, MoveNext VA 0xE3E028)
    private IEnumerator CheckCeilingVisible()
    {
        while (scriptIsWorking)
        {
            if (СheckVisible(graffityCeilingPlace))
            {
                StartCoroutine(Screamer3Room());
                StartCoroutine(RoomReset());
                scriptIsWorking = false;
                Debug.Log("Завершил куратину проверки видимости верхней надписи");
                GameManager.Instance.Hint.Done("ThirdRoom");
                yield break;
            }
            yield return null;
        }
    }

    // VA 0xE3DEA4 (iterator <Screamer3Room>d__29, MoveNext VA 0xE3E428)
    private IEnumerator Screamer3Room()
    {
        object1.GetComponent<Levitate>().enabled = false;
        object2.GetComponent<Levitate>().enabled = false;
        object3.GetComponent<Levitate>().enabled = false;
        object4.GetComponent<Levitate>().enabled = false;
        object1.GetComponent<Rigidbody>().useGravity = true;
        object2.GetComponent<Rigidbody>().useGravity = true;
        object3.GetComponent<Rigidbody>().useGravity = true;
        object4.GetComponent<Rigidbody>().useGravity = true;
        object1.GetComponent<Rigidbody>().AddForce(0f, -20f, 0f, ForceMode.Impulse);
        object2.GetComponent<Rigidbody>().AddForce(0f, -20f, 0f, ForceMode.Impulse);
        object3.GetComponent<Rigidbody>().AddForce(0f, -20f, 0f, ForceMode.Impulse);
        object4.GetComponent<Rigidbody>().AddForce(0f, -20f, 0f, ForceMode.Impulse);
        defaultMaterial = room3.GetComponent<Renderer>().material;
        room3.GetComponent<Renderer>().material = blackMaterial;
        wallOnEnter.GetComponent<Renderer>().material = blackMaterial;
        hit.SetActive(true);
        skull1.SetActive(false);
        skull2.SetActive(false);
        skull3.SetActive(false);
        skull4.SetActive(false);
        yield return new WaitForSeconds(0.3f);
        graffityWall.SetActive(false);
        graffityCeiling.SetActive(true);
        GameManager.Instance.HitSound.Play("Laugh");
        wallOnExit.SetActive(false);
        wallOnExitOff = true;
        yield return null;
    }

    // VA 0xE3DF2C (iterator <RoomReset>d__30, MoveNext VA 0xE3E1A8)
    private IEnumerator RoomReset()
    {
        while (!nextRoomTrigger.roomIsActive)
        {
            yield return null;
        }
        doorOnEnter.SetActive(true);
        doorOnEnter.GetComponent<Door>().ResetState();
        wallOnEnter.gameObject.SetActive(false);
        graffityWall.gameObject.SetActive(false);
        graffityCeiling.gameObject.SetActive(false);
        wallOnExit.gameObject.SetActive(false);
        doorOnExit.SetActive(true);
        wallOnExitOff = true;
        scriptIsWorking = false;
        playerInMarker = false;
        Debug.Log("Комната 3 завершила резет");
        gameObject.SetActive(true);
        thisRoomTrigger.roomIsActive = true;
        thisRoomTrigger.roomThreeAgain = true;
        room3.GetComponent<Renderer>().material = defaultMaterial;
        wallOnEnter.GetComponent<Renderer>().material = defaultMaterial;
    }

    // VA 0xE3DFB4
    private bool СheckVisible(GameObject target)
    {
        return GameManager.Instance.Player.СheckVisible(target);
    }
}
