// Stage37.2 game code recovery (RECOVERED from libil2cpp.so arm64 + global-metadata.dat v31, Assembly-CSharp).
// Translated from il2cpp_dump/readable/CoridorFake.txt.
using UnityEngine;

public class CoridorFake : MonoBehaviour
{
    public GameObject doorCoridorThis;

    public GameObject enterPlace;

    public GameObject thisCoridor;

    public GameObject coridorToSecondRoom;

    public TriggerOnEnterFive triggerOnEnterFive;

    public float rotateY;

    public float invertZ;

    public float invertX;

    // VA 0xE3FFBC (PlayerManager.GetPlayer() inlined: _player)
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
        Teleport.Move(GameManager.Instance.Player.GetPlayer().gameObject, thisCoridor, coridorToSecondRoom, new Vector3(invertX, 1f, invertZ));
        Transform playerTransform = GameManager.Instance.Player.GetPlayer().transform;
        // Quaternion components (not Euler angles) are passed to Transform.Rotate, as in the binary.
        playerTransform.Rotate(playerTransform.rotation.x, playerTransform.rotation.y + rotateY, playerTransform.rotation.z);
        triggerOnEnterFive.StartCoroutine("ResetRoomFive");
    }

    // VA 0xE4013C
    private bool СheckVisible(GameObject target)
    {
        return GameManager.Instance.Player.СheckVisible(target);
    }
}
