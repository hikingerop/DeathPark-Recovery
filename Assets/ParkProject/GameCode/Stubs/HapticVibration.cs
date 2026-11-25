// STUB (not recovered yet). Minimal declaration with the exact metadata names/signatures of the members
// used by the recovered door/key/trigger code; other members and method bodies are NOT recovered.
using MoreMountains.NiceVibrations;

namespace Events.EventsParams.Game
{
    public class HapticVibration
    {
        public HapticTypes hapticType;

        public float delay;

        public HapticVibration(HapticTypes hapticType, float delay = 0f)
        {
            // STUB: constructor body not recovered yet (assumed to store its arguments).
            this.hapticType = hapticType;
            this.delay = delay;
        }
    }
}
