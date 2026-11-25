// Generic transfer of APK type-tree data (parsed JSON) onto a Unity SerializedObject, field by field.
// Field names in the APK type trees are Unity's own serialized names, so they map 1:1 for the same editor version.
// Object references (PPtr) are handed to a resolver callback; anything that cannot be matched is reported, never guessed.
using System;
using System.Collections.Generic;
using System.Globalization;
using UnityEditor;
using UnityEngine;

namespace ParkProject.EditorTools
{
    public sealed class Stage371SerializedApply
    {
        public Func<long, long, UnityEngine.Object> ResolvePPtr; // (fileID, pathID) -> object or null
        public readonly List<string> Unmatched = new List<string>();
        public readonly List<string> UnresolvedRefs = new List<string>();
        public int Applied;

        public void Apply(SerializedObject so, Dictionary<string, object> data, ICollection<string> skip = null)
        {
            foreach (var kv in data)
            {
                if (skip != null && skip.Contains(kv.Key)) continue;
                var p = so.FindProperty(kv.Key);
                if (p == null) { Unmatched.Add(kv.Key); continue; }
                Set(p, kv.Value, kv.Key);
            }
        }

        static bool IsPPtr(Dictionary<string, object> d) => d.Count == 2 && d.ContainsKey("m_FileID") && d.ContainsKey("m_PathID");

        public void Set(SerializedProperty p, object v, string path)
        {
            if (v is Dictionary<string, object> d)
            {
                if (IsPPtr(d))
                {
                    if (p.propertyType != SerializedPropertyType.ObjectReference && p.propertyType != SerializedPropertyType.ExposedReference) { Unmatched.Add(path + " (pptr->" + p.propertyType + ")"); return; }
                    long f = Convert.ToInt64(d["m_FileID"]), id = Convert.ToInt64(d["m_PathID"]);
                    if (id == 0) { p.objectReferenceValue = null; Applied++; return; }
                    var o = ResolvePPtr?.Invoke(f, id);
                    if (o == null) { UnresolvedRefs.Add($"{path} -> {f}:{id}"); return; }
                    p.objectReferenceValue = o; Applied++; return;
                }
                if (p.propertyType == SerializedPropertyType.LayerMask && d.TryGetValue("m_Bits", out var bits)) { p.intValue = unchecked((int)Convert.ToUInt32(bits)); Applied++; return; }
                foreach (var kv in d)
                {
                    var c = p.FindPropertyRelative(kv.Key);
                    if (c == null) { Unmatched.Add(path + "." + kv.Key); continue; }
                    Set(c, kv.Value, path + "." + kv.Key);
                }
                return;
            }
            if (v is List<object> list)
            {
                if (!p.isArray || p.propertyType == SerializedPropertyType.String) { Unmatched.Add(path + " (list->" + p.propertyType + ")"); return; }
                p.arraySize = list.Count;
                for (int i = 0; i < list.Count; i++) Set(p.GetArrayElementAtIndex(i), list[i], path + "[" + i + "]");
                return;
            }
            try
            {
                switch (p.propertyType)
                {
                    case SerializedPropertyType.Boolean: p.boolValue = v is bool b ? b : Convert.ToInt64(v) != 0; break;
                    case SerializedPropertyType.Integer:
                    case SerializedPropertyType.LayerMask:
                    case SerializedPropertyType.ArraySize:
                        if (p.type == "uint" || p.type == "UInt32") p.uintValue = Convert.ToUInt32(v is bool bu ? (bu ? 1 : 0) : v);
                        else if (p.type == "ulong" || p.type == "UInt64") p.ulongValue = Convert.ToUInt64(v);
                        else p.longValue = v is bool bi ? (bi ? 1 : 0) : Convert.ToInt64(v);
                        break;
                    case SerializedPropertyType.Enum: p.intValue = Convert.ToInt32(v); break;
                    case SerializedPropertyType.Float: p.doubleValue = Convert.ToDouble(v, CultureInfo.InvariantCulture); break;
                    case SerializedPropertyType.String: p.stringValue = v as string ?? ""; break;
                    case SerializedPropertyType.Character: p.intValue = Convert.ToInt32(v); break;
                    default: Unmatched.Add(path + " (scalar->" + p.propertyType + ")"); return;
                }
                Applied++;
            }
            catch (Exception e) { Unmatched.Add(path + " (" + e.GetType().Name + ")"); }
        }
    }
}
