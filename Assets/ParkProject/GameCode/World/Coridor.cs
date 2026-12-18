// Stage37.2 game code recovery (RECOVERED from libil2cpp.so arm64 + global-metadata.dat v31, Assembly-CSharp).
// Translated from il2cpp_dump/readable/Coridor.txt (branch structure checked in the disassembly).
using UnityEngine;

public class Coridor : MonoBehaviour
{
    public GameObject doorCoridorThis;

    public GameObject enterPlace;

    public GameObject thisCoridor;

    public GameObject nextCoridor;

    public GameObject nextCoridorTrigger;

    public GameObject nextGraffity;

    public GameObject coridorToSecondRoom;

    public TriggerOnEnterFive triggerOnEnterFive;

    public float rotateY;

    public float invertZ;

    public float invertX;

    public string currentCoridorName;

    public string nextCoridorName;

    // VA 0xE3F868 (PlayerManager.GetPlayer() inlined: _player)
    private void OnTriggerStay(Collider collider)
    {
        if (!collider.gameObject.CompareTag("Player"))
        {
            return;
        }
        if (СheckVisible(doorCoridorThis) || СheckVisible(enterPlace))
        {
            return;
        }
        Debug.Log("телепортировал игрока");
        triggerOnEnterFive.StartCoroutine("ResetDoors");
        if (currentCoridorName == triggerOnEnterFive.currentCoridor)
        {
            Teleport.Move(GameManager.Instance.Player.GetPlayer().gameObject, thisCoridor, nextCoridor);
            // UNCERTAIN: the player's transform is read here and the value is not used.
            Transform playerTransform = GameManager.Instance.Player.GetPlayer().transform;
            triggerOnEnterFive.currentCoridor = nextCoridorName;
            if (nextCoridorTrigger != null)
            {
                triggerOnEnterFive.doorOnRightExit = nextCoridorTrigger.GetComponent<Coridor>().doorCoridorThis;
                triggerOnEnterFive.doorHoleOnRightExit = nextCoridorTrigger.GetComponent<Coridor>().enterPlace;
                triggerOnEnterFive.StartCoroutine("SnowNextGraffity", nextGraffity);
                triggerOnEnterFive.StartCoroutine("DisableTriggers");
            }
        }
        else
        {
            Teleport.Move(GameManager.Instance.Player.GetPlayer().gameObject, thisCoridor, coridorToSecondRoom, new Vector3(invertX, 1f, invertZ));
            Transform playerTransform = GameManager.Instance.Player.GetPlayer().transform;
            // Quaternion components (not Euler angles) are passed to Transform.Rotate, as in the binary.
            playerTransform.Rotate(playerTransform.rotation.x, playerTransform.rotation.y + rotateY, playerTransform.rotation.z);
            triggerOnEnterFive.StartCoroutine("ResetRoomFive");
        }
    }

    // VA 0xE3FBD4
    private bool СheckVisible(GameObject target)
    {
        return GameManager.Instance.Player.СheckVisible(target);
    }
}
