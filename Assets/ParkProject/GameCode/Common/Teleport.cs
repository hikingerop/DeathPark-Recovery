// Stage37.2 game code recovery (RECOVERED from libil2cpp.so arm64 + global-metadata.dat v31, Assembly-CSharp).
// Translated from il2cpp_dump/readable/Teleport.txt.
using UnityEngine;

public static class Teleport
{
    // VA 0xE3F244
    public static void LocalMove(GameObject gameObject, GameObject from, GameObject to)
    {
        CharacterController controller = gameObject.GetComponent<CharacterController>();
        Transform parent = gameObject.transform.parent;
        gameObject.transform.SetParent(from.transform);
        Vector3 localPosition = gameObject.transform.localPosition;
        gameObject.transform.SetParent(to.transform);
        if (controller != null)
        {
            controller.enabled = false;
        }
        gameObject.transform.localPosition = localPosition;
        if (controller != null)
        {
            controller.enabled = true;
        }
        gameObject.transform.SetParent(parent);
    }

    // VA 0xE3FC34
    public static void Move(GameObject gameObject, GameObject from, GameObject to)
    {
        CharacterController controller = gameObject.GetComponent<CharacterController>();
        Vector3 offset = from.transform.position - gameObject.transform.position;
        if (controller != null)
        {
            controller.enabled = false;
        }
        gameObject.transform.position = to.transform.position - offset;
        if (controller != null)
        {
            controller.enabled = true;
        }
    }

    // VA 0xE3FDDC (Vector3.Scale inlined)
    public static void Move(GameObject gameObject, GameObject from, GameObject to, Vector3 invert)
    {
        CharacterController controller = gameObject.GetComponent<CharacterController>();
        Vector3 offset = from.transform.position - gameObject.transform.position;
        if (controller != null)
        {
            controller.enabled = false;
        }
        gameObject.transform.position = to.transform.position - Vector3.Scale(invert, offset);
        if (controller != null)
        {
            controller.enabled = true;
        }
    }

    // VA 0xE48C60
    public static void Move(GameObject gameObject, Vector3 destination)
    {
        CharacterController controller = gameObject.GetComponent<CharacterController>();
        if (controller != null)
        {
            controller.enabled = false;
        }
        gameObject.transform.position = destination;
        if (controller != null)
        {
            controller.enabled = true;
        }
    }
}
