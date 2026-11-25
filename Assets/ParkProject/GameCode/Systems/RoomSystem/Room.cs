// Stage37.1 game code recovery (RECOVERED from libil2cpp.so arm64 + global-metadata.dat v31, Assembly-CSharp).
// Translated from Reports/Stage371_GameCode/Systems.RoomSystem.Room.txt. "VA" = virtual address in libil2cpp.so.
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Systems.RoomSystem
{
    public class Room : MonoBehaviour
    {
        private RoomTrigger[] triggers;

        // VA 0xE9E850
        private void Start()
        {
            triggers = GetComponentsInChildren<RoomTrigger>();
            foreach (RoomTrigger trigger in triggers)
            {
                trigger.onStateChanged += UpdateRoomState;
            }
            this.Invoke(UpdateRoomState, 5f);
        }

        // VA 0xE9EA14 (lambda <>c.<UpdateRoomState>b__2_0 VA 0xE9EFC0: x => x.IsGeneral)
        private void UpdateRoomState()
        {
            RoomTrigger general = triggers.Single(x => x.IsGeneral);
            IEnumerable<GameObject> hide;
            if (general.HasPlayer)
            {
                List<GameObject> withPlayer = new List<GameObject>();
                List<GameObject> withoutPlayer = new List<GameObject>();
                foreach (RoomTrigger trigger in triggers)
                {
                    // UNCERTAIN: if/else or ?: on the target list compile identically.
                    (trigger.HasPlayer ? withPlayer : withoutPlayer).AddRange(trigger.GetObjects());
                }
                List<GameObject> show = withPlayer.Distinct().ToList();
                hide = withoutPlayer.Distinct().Except(show).ToList();
                SetActiveList(show, true);
            }
            else
            {
                hide = general.GetObjects();
            }
            // UNCERTAIN: the binary has a single tail call SetActiveList(..., false); it may come from two source calls merged by the compiler.
            SetActiveList(hide, false);
        }

        // VA 0xE9ECA8 (interface dispatch IEnumerable<GameObject>.GetEnumerator / IEnumerator.MoveNext / IEnumerator<GameObject>.Current / IDisposable.Dispose)
        private void SetActiveList(IEnumerable<GameObject> list, bool isActive)
        {
            foreach (GameObject item in list)
            {
                item.SetActive(isActive);
            }
        }
    }
}
