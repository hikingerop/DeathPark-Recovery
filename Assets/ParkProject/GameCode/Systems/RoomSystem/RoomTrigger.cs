// Stage37.1 game code recovery (RECOVERED from libil2cpp.so arm64 + global-metadata.dat v31, Assembly-CSharp).
// Translated from Reports/Stage371_GameCode/Systems.RoomSystem.RoomTrigger.txt. "VA" = virtual address in libil2cpp.so.
using System;
using UnityEngine;

namespace Systems.RoomSystem
{
    [RequireComponent(typeof(Collider))]
    public class RoomTrigger : MonoBehaviour
    {
        [SerializeField]
        private bool isGeneral;

        [SerializeField]
        private GameObject[] hiddenObjects;

        private int triggers;

        private int playerEnterCount;

        // add VA 0xE9E978 / remove VA 0xE9EFDC; initialiser lambda <>c.<.ctor>b__15_0 (VA 0xE9F344) is empty
        public event Action onStateChanged = () => { };

        public bool HasPlayer
        {
            // VA 0xE9EC98
            get { return playerEnterCount > 0; }
        }

        public bool IsGeneral
        {
            // VA 0xE9EFD4
            get { return isGeneral; }
        }

        // VA 0xE9F078
        private void Start()
        {
            triggers = GetComponents<Collider>().Length;
        }

        // VA 0xE9F0D4
        private void OnTriggerEnter(Collider other)
        {
            if (other.CompareTag("Player"))
            {
                if (playerEnterCount < triggers)
                {
                    playerEnterCount++;
                }
                onStateChanged();
            }
        }

        // VA 0xE9F168
        private void OnTriggerExit(Collider other)
        {
            if (other.CompareTag("Player"))
            {
                playerEnterCount--;
                onStateChanged();
            }
        }

        // VA 0xE9F1F4
        public GameObject[] GetObjects()
        {
            return hiddenObjects;
        }
    }
}
