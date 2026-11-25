#if UNITY_EDITOR
using System;
using UnityEditor;
using UnityEngine;
public static class ParkStage320Assets {
    public static T Store<T>(T value, string path) where T : UnityEngine.Object {
        var current = AssetDatabase.LoadAssetAtPath<T>(path);
        if (current == null) { AssetDatabase.CreateAsset(value, path); return value; }
        if (current == value) return current;
        EditorUtility.CopySerialized(value, current);
        EditorUtility.SetDirty(current);
        UnityEngine.Object.DestroyImmediate(value);
        return current;
    }
}
#endif
