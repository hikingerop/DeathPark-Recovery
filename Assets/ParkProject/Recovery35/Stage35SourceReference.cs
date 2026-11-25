using UnityEngine;

namespace ParkProject.Recovery35
{
    // Metadata only. This does NOT reconstruct the original gameplay component.
    [DisallowMultipleComponent]
    public sealed class Stage35SourceReference : MonoBehaviour
    {
        public int sceneIndex;
        public string sceneName;
        public string originalGameObjectPathId;
        public string originalTransformPathId;
        public int originalComponentCount;
        [TextArea(1, 4)] public string originalComponentReferences;
        public bool originalActiveSelf;
        public bool originalRectTransform;
    }
}
