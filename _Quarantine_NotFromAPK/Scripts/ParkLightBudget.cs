using UnityEngine;

// Preserves serialized source Light settings, limits active spots for mobile experiments.
public sealed class ParkLightBudget : MonoBehaviour
{
    public Light[] sourceLights;
    public Transform viewer;
    [Range(1, 16)] public int maxActive = 8;
    public bool recoveryLighting = false;
    float nextRefresh;

    void Start() { Refresh(); }
    void Update()
    {
        if (Time.time >= nextRefresh)
        {
            nextRefresh = Time.time + 0.3f;
            Refresh();
        }
    }
    public void SetRecoveryLighting(bool enabled)
    {
        recoveryLighting = enabled;
        Refresh();
    }
    public void Refresh()
    {
        if (sourceLights == null) return;
        foreach (var l in sourceLights) if (l != null) l.enabled = false;
        if (!recoveryLighting || viewer == null) return;
        var ordered = new System.Collections.Generic.List<Light>(sourceLights);
        Vector3 p = viewer.position;
        ordered.RemoveAll(l => l == null);
        ordered.Sort((a,b) => (a.transform.position - p).sqrMagnitude.CompareTo((b.transform.position - p).sqrMagnitude));
        int count = Mathf.Min(maxActive, ordered.Count);
        for (int i = 0; i < count; i++) ordered[i].enabled = true;
    }
}
