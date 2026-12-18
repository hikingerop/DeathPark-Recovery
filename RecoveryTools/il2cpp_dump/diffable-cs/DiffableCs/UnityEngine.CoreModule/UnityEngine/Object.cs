namespace UnityEngine;

[NativeHeader("Runtime/GameCode/CloneObject.h")]
[NativeHeader("Runtime/Export/Scripting/UnityEngineObject.bindings.h")]
[NativeHeader("Runtime/SceneManager/SceneManager.h")]
[RequiredByNativeCode(GenerateProxy = True)]
[Token(Token = "0x2000197")]
public class object
{
	[Token(Token = "0x2000198")]
	[VisibleToOtherModules]
	public static class MarshalledUnityObject
	{

		[Address(RVA = "0xF62514", Offset = "0xF62514", Length = "0x34")]
		[Token(Token = "0x6000B30")]
		public static IntPtr Marshal(T obj) { }

		[Address(RVA = "0xF62548", Offset = "0xF62548", Length = "0x14")]
		[Token(Token = "0x6000B31")]
		public static IntPtr MarshalNotNull(T obj) { }

		[Address(RVA = "0x1A38A24", Offset = "0x1A38A24", Length = "0x4")]
		[Token(Token = "0x6000B32")]
		public static void TryThrowEditorNullExceptionObject(object unityObj, string paramterName) { }

	}

	[Token(Token = "0x400060A")]
	private const int kInstanceID_None = 0; //Field offset: 0x0
	[Token(Token = "0x400060C")]
	internal static readonly int OffsetOfInstanceIDInCPlusPlusObject; //Field offset: 0x0
	[Token(Token = "0x400060D")]
	private const string objectIsNullMessage = "The Object you want to instantiate is null."; //Field offset: 0x0
	[Token(Token = "0x400060E")]
	private const string cloneDestroyedMessage = "Instantiate failed because the clone was destroyed during creation. This can happen if DestroyImmediate is called in MonoBehaviour.Awake."; //Field offset: 0x0
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400060B")]
	private IntPtr m_CachedPtr; //Field offset: 0x10

	[Token(Token = "0x170001C8")]
	public HideFlags hideFlags
	{
		[Address(RVA = "0x1A37F5C", Offset = "0x1A37F5C", Length = "0x9C")]
		[Token(Token = "0x6000B06")]
		 get { } //Length: 156
		[Address(RVA = "0x1A38034", Offset = "0x1A38034", Length = "0xAC")]
		[Token(Token = "0x6000B07")]
		 set { } //Length: 172
	}

	[Token(Token = "0x170001C7")]
	public string name
	{
		[Address(RVA = "0x1A37038", Offset = "0x1A37038", Length = "0x4")]
		[Token(Token = "0x6000AF5")]
		 get { } //Length: 4
		[Address(RVA = "0x1A3718C", Offset = "0x1A3718C", Length = "0x4")]
		[Token(Token = "0x6000AF6")]
		 set { } //Length: 4
	}

	[Address(RVA = "0x1A389BC", Offset = "0x1A389BC", Length = "0x68")]
	[Token(Token = "0x6000B21")]
	private static Object() { }

	[Address(RVA = "0x1A2F78C", Offset = "0x1A2F78C", Length = "0x8")]
	[Token(Token = "0x6000B20")]
	public Object() { }

	[Address(RVA = "0x1A37500", Offset = "0x1A37500", Length = "0x4C")]
	[Token(Token = "0x6000B0E")]
	private static void CheckNullArgument(object arg, string message) { }

	[Address(RVA = "0x1A36F08", Offset = "0x1A36F08", Length = "0xA8")]
	[Token(Token = "0x6000AF2")]
	private static bool CompareBaseObjects(object lhs, object rhs) { }

	[Address(RVA = "0x1A37AA4", Offset = "0x1A37AA4", Length = "0xB0")]
	[NativeMethod(Name = "Scripting::DestroyObjectFromScripting", IsFreeFunction = True, ThrowsException = True)]
	[Token(Token = "0x6000AFE")]
	public static void Destroy(object obj, float t) { }

	[Address(RVA = "0x1A37BA0", Offset = "0x1A37BA0", Length = "0x58")]
	[ExcludeFromDocs]
	[Token(Token = "0x6000AFF")]
	public static void Destroy(object obj) { }

	[Address(RVA = "0x1A37B54", Offset = "0x1A37B54", Length = "0x4C")]
	[Token(Token = "0x6000B22")]
	private static void Destroy_Injected(IntPtr obj, float t) { }

	[Address(RVA = "0x1A37CEC", Offset = "0x1A37CEC", Length = "0x58")]
	[ExcludeFromDocs]
	[Token(Token = "0x6000B01")]
	public static void DestroyImmediate(object obj) { }

	[Address(RVA = "0x1A37BF8", Offset = "0x1A37BF8", Length = "0xB0")]
	[NativeMethod(Name = "Scripting::DestroyObjectFromScriptingImmediate", IsFreeFunction = True, ThrowsException = True)]
	[Token(Token = "0x6000B00")]
	public static void DestroyImmediate(object obj, bool allowDestroyingAssets) { }

	[Address(RVA = "0x1A37CA8", Offset = "0x1A37CA8", Length = "0x44")]
	[Token(Token = "0x6000B23")]
	private static void DestroyImmediate_Injected(IntPtr obj, bool allowDestroyingAssets) { }

	[Address(RVA = "0x1A37E54", Offset = "0x1A37E54", Length = "0xCC")]
	[FreeFunction("GetSceneManager().DontDestroyOnLoad", ThrowsException = True)]
	[Token(Token = "0x6000B05")]
	public static void DontDestroyOnLoad(object target) { }

	[Address(RVA = "0x1A37F20", Offset = "0x1A37F20", Length = "0x3C")]
	[Token(Token = "0x6000B24")]
	private static void DontDestroyOnLoad_Injected(IntPtr target) { }

	[Address(RVA = "0x1A36E0C", Offset = "0x1A36E0C", Length = "0xFC")]
	[Token(Token = "0x6000AF0")]
	public virtual bool Equals(object other) { }

	[Address(RVA = "0x1A38310", Offset = "0x1A38310", Length = "0xB0")]
	[Token(Token = "0x6000B12")]
	public static object FindAnyObjectByType(Type type, FindObjectsInactive findObjectsInactive) { }

	[Address(RVA = "0xF419D8", Offset = "0xF419D8", Length = "0xE0")]
	[Token(Token = "0x6000B0D")]
	public static T FindAnyObjectByType() { }

	[Address(RVA = "0x1A38260", Offset = "0x1A38260", Length = "0xB0")]
	[Token(Token = "0x6000B11")]
	public static object FindFirstObjectByType(Type type, FindObjectsInactive findObjectsInactive) { }

	[Address(RVA = "0xF41AB8", Offset = "0xF41AB8", Length = "0xE0")]
	[Token(Token = "0x6000B0C")]
	public static T FindFirstObjectByType() { }

	[Address(RVA = "0x1A38824", Offset = "0x1A38824", Length = "0x90")]
	[FreeFunction("UnityEngineObjectBindings::FindObjectFromInstanceID")]
	[Token(Token = "0x6000B1E")]
	[VisibleToOtherModules]
	internal static object FindObjectFromInstanceID(int instanceID) { }

	[Address(RVA = "0x1A388B4", Offset = "0x1A388B4", Length = "0x3C")]
	[Token(Token = "0x6000B2E")]
	private static IntPtr FindObjectFromInstanceID_Injected(int instanceID) { }

	[Address(RVA = "0x1A38124", Offset = "0x1A38124", Length = "0x98")]
	[Obsolete("Object.FindObjectOfType has been deprecated. Use Object.FindFirstObjectByType instead or if finding any instance is acceptable the faster Object.FindAnyObjectByType", False)]
	[Token(Token = "0x6000B0F")]
	[TypeInferenceRule(TypeInferenceRules::TypeReferencedByFirstArgument (0))]
	public static object FindObjectOfType(Type type) { }

	[Address(RVA = "0x1A381BC", Offset = "0x1A381BC", Length = "0xA4")]
	[Obsolete("Object.FindObjectOfType has been deprecated. Use Object.FindFirstObjectByType instead or if finding any instance is acceptable the faster Object.FindAnyObjectByType", False)]
	[Token(Token = "0x6000B10")]
	[TypeInferenceRule(TypeInferenceRules::TypeReferencedByFirstArgument (0))]
	public static object FindObjectOfType(Type type, bool includeInactive) { }

	[Address(RVA = "0xF41B98", Offset = "0xF41B98", Length = "0xE0")]
	[Obsolete("Object.FindObjectOfType has been deprecated. Use Object.FindFirstObjectByType instead or if finding any instance is acceptable the faster Object.FindAnyObjectByType", False)]
	[Token(Token = "0x6000B0B")]
	public static T FindObjectOfType() { }

	[Address(RVA = "0x1A37E00", Offset = "0x1A37E00", Length = "0x54")]
	[FreeFunction("UnityEngineObjectBindings::FindObjectsByType")]
	[Token(Token = "0x6000B04")]
	[TypeInferenceRule(TypeInferenceRules::ArrayOfTypeReferencedByFirstArgument (2))]
	public static Object[] FindObjectsByType(Type type, FindObjectsInactive findObjectsInactive, FindObjectsSortMode sortMode) { }

	[Address(RVA = "0xF41C78", Offset = "0xF41C78", Length = "0xA8")]
	[Token(Token = "0x6000B09")]
	public static T[] FindObjectsByType(FindObjectsSortMode sortMode) { }

	[Address(RVA = "0xF41D20", Offset = "0xF41D20", Length = "0xB4")]
	[Token(Token = "0x6000B0A")]
	public static T[] FindObjectsByType(FindObjectsInactive findObjectsInactive, FindObjectsSortMode sortMode) { }

	[Address(RVA = "0x1A37D44", Offset = "0x1A37D44", Length = "0x78")]
	[Obsolete("Object.FindObjectsOfType has been deprecated. Use Object.FindObjectsByType instead which lets you decide whether you need the results sorted or not.  FindObjectsOfType sorts the results by InstanceID, but if you do not need this using FindObjectSortMode.None is considerably faster.", False)]
	[Token(Token = "0x6000B02")]
	public static Object[] FindObjectsOfType(Type type) { }

	[Address(RVA = "0x1A37DBC", Offset = "0x1A37DBC", Length = "0x44")]
	[FreeFunction("UnityEngineObjectBindings::FindObjectsOfType")]
	[Obsolete("Object.FindObjectsOfType has been deprecated. Use Object.FindObjectsByType instead which lets you decide whether you need the results sorted or not.  FindObjectsOfType sorts the results by InstanceID but if you do not need this using FindObjectSortMode.None is considerably faster.", False)]
	[Token(Token = "0x6000B03")]
	[TypeInferenceRule(TypeInferenceRules::ArrayOfTypeReferencedByFirstArgument (2))]
	public static Object[] FindObjectsOfType(Type type, bool includeInactive) { }

	[Address(RVA = "0xF41DD4", Offset = "0xF41DD4", Length = "0xA0")]
	[Obsolete("Object.FindObjectsOfType has been deprecated. Use Object.FindObjectsByType instead which lets you decide whether you need the results sorted or not.  FindObjectsOfType sorts the results by InstanceID but if you do not need this using FindObjectSortMode.None is considerably faster.", False)]
	[Token(Token = "0x6000B08")]
	public static T[] FindObjectsOfType() { }

	[Address(RVA = "0x1A388F0", Offset = "0x1A388F0", Length = "0x90")]
	[FreeFunction("UnityEngineObjectBindings::ForceLoadFromInstanceID")]
	[Token(Token = "0x6000B1F")]
	[VisibleToOtherModules]
	internal static object ForceLoadFromInstanceID(int instanceID) { }

	[Address(RVA = "0x1A38980", Offset = "0x1A38980", Length = "0x3C")]
	[Token(Token = "0x6000B2F")]
	private static IntPtr ForceLoadFromInstanceID_Injected(int instanceID) { }

	[Address(RVA = "0x1A37F5C", Offset = "0x1A37F5C", Length = "0x9C")]
	[Token(Token = "0x6000B06")]
	public HideFlags get_hideFlags() { }

	[Address(RVA = "0x1A37FF8", Offset = "0x1A37FF8", Length = "0x3C")]
	[Token(Token = "0x6000B25")]
	private static HideFlags get_hideFlags_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x1A37038", Offset = "0x1A37038", Length = "0x4")]
	[Token(Token = "0x6000AF5")]
	public string get_name() { }

	[Address(RVA = "0x1A37030", Offset = "0x1A37030", Length = "0x8")]
	[Token(Token = "0x6000AF4")]
	private IntPtr GetCachedPtr() { }

	[Address(RVA = "0x1A36E04", Offset = "0x1A36E04", Length = "0x8")]
	[Token(Token = "0x6000AEF")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x1A36D8C", Offset = "0x1A36D8C", Length = "0x78")]
	[Token(Token = "0x6000AEE")]
	public int GetInstanceID() { }

	[Address(RVA = "0x1A3703C", Offset = "0x1A3703C", Length = "0x150")]
	[FreeFunction("UnityEngineObjectBindings::GetName", HasExplicitThis = True)]
	[Token(Token = "0x6000B1B")]
	private string GetName() { }

	[Address(RVA = "0x1A38694", Offset = "0x1A38694", Length = "0x44")]
	[Token(Token = "0x6000B2B")]
	private static void GetName_Injected(IntPtr _unity_self, out ManagedSpanWrapper ret) { }

	[Address(RVA = "0x1A38544", Offset = "0x1A38544", Length = "0x28")]
	[NativeMethod(Name = "Object::GetOffsetOfInstanceIdMember", IsFreeFunction = True, IsThreadSafe = True)]
	[Token(Token = "0x6000B16")]
	private static int GetOffsetOfInstanceIDInCPlusPlusObject() { }

	[Address(RVA = "0x1A37658", Offset = "0x1A37658", Length = "0xD0")]
	[Token(Token = "0x6000AF8")]
	[TypeInferenceRule(TypeInferenceRules::TypeOfFirstArgument (3))]
	public static object Instantiate(object original) { }

	[Address(RVA = "0xF42014", Offset = "0xF42014", Length = "0xC4")]
	[Token(Token = "0x6000AFD")]
	public static T Instantiate(T original, Transform parent, bool worldPositionStays) { }

	[Address(RVA = "0xF41FA4", Offset = "0xF41FA4", Length = "0x70")]
	[Token(Token = "0x6000AFC")]
	public static T Instantiate(T original, Transform parent) { }

	[Address(RVA = "0xF420D8", Offset = "0xF420D8", Length = "0x104")]
	[Token(Token = "0x6000AFB")]
	public static T Instantiate(T original, Vector3 position, Quaternion rotation) { }

	[Address(RVA = "0x1A37810", Offset = "0x1A37810", Length = "0x128")]
	[Token(Token = "0x6000AF9")]
	[TypeInferenceRule(TypeInferenceRules::TypeOfFirstArgument (3))]
	public static object Instantiate(object original, Transform parent, bool instantiateInWorldSpace) { }

	[Address(RVA = "0x1A37350", Offset = "0x1A37350", Length = "0x1B0")]
	[Token(Token = "0x6000AF7")]
	[TypeInferenceRule(TypeInferenceRules::TypeOfFirstArgument (3))]
	public static object Instantiate(object original, Vector3 position, Quaternion rotation) { }

	[Address(RVA = "0xF41E74", Offset = "0xF41E74", Length = "0x130")]
	[Token(Token = "0x6000AFA")]
	public static T Instantiate(T original) { }

	[Address(RVA = "0x1A37728", Offset = "0x1A37728", Length = "0xE8")]
	[NativeMethod(Name = "CloneObject", IsFreeFunction = True, ThrowsException = True)]
	[Token(Token = "0x6000B17")]
	private static object Internal_CloneSingle(object data) { }

	[Address(RVA = "0x1A3856C", Offset = "0x1A3856C", Length = "0x3C")]
	[Token(Token = "0x6000B27")]
	private static IntPtr Internal_CloneSingle_Injected(IntPtr data) { }

	[Address(RVA = "0x1A37938", Offset = "0x1A37938", Length = "0x16C")]
	[FreeFunction("CloneObject")]
	[Token(Token = "0x6000B18")]
	private static object Internal_CloneSingleWithParent(object data, Transform parent, bool worldPositionStays) { }

	[Address(RVA = "0x1A385A8", Offset = "0x1A385A8", Length = "0x54")]
	[Token(Token = "0x6000B28")]
	private static IntPtr Internal_CloneSingleWithParent_Injected(IntPtr data, IntPtr parent, bool worldPositionStays) { }

	[Address(RVA = "0x1A3754C", Offset = "0x1A3754C", Length = "0x10C")]
	[FreeFunction("InstantiateObject")]
	[Token(Token = "0x6000B19")]
	private static object Internal_InstantiateSingle(object data, Vector3 pos, Quaternion rot) { }

	[Address(RVA = "0x1A385FC", Offset = "0x1A385FC", Length = "0x54")]
	[Token(Token = "0x6000B29")]
	private static IntPtr Internal_InstantiateSingle_Injected(IntPtr data, in Vector3 pos, in Quaternion rot) { }

	[Address(RVA = "0x1A37014", Offset = "0x1A37014", Length = "0x1C")]
	[Token(Token = "0x6000AF3")]
	private static bool IsNativeObjectAlive(object o) { }

	[Address(RVA = "0x1A386D8", Offset = "0x1A386D8", Length = "0xCC")]
	[FreeFunction("UnityEngineObjectBindings::IsPersistent")]
	[Token(Token = "0x6000B1C")]
	internal static bool IsPersistent(object obj) { }

	[Address(RVA = "0x1A387A4", Offset = "0x1A387A4", Length = "0x3C")]
	[Token(Token = "0x6000B2C")]
	private static bool IsPersistent_Injected(IntPtr obj) { }

	[Address(RVA = "0x1A33320", Offset = "0x1A33320", Length = "0x64")]
	[Token(Token = "0x6000B14")]
	public static bool op_Equality(object x, object y) { }

	[Address(RVA = "0x1A36FB0", Offset = "0x1A36FB0", Length = "0x64")]
	[Token(Token = "0x6000AF1")]
	public static bool op_Implicit(object exists) { }

	[Address(RVA = "0x1A31904", Offset = "0x1A31904", Length = "0x70")]
	[Token(Token = "0x6000B15")]
	public static bool op_Inequality(object x, object y) { }

	[Address(RVA = "0x1A38034", Offset = "0x1A38034", Length = "0xAC")]
	[Token(Token = "0x6000B07")]
	public void set_hideFlags(HideFlags value) { }

	[Address(RVA = "0x1A380E0", Offset = "0x1A380E0", Length = "0x44")]
	[Token(Token = "0x6000B26")]
	private static void set_hideFlags_Injected(IntPtr _unity_self, HideFlags value) { }

	[Address(RVA = "0x1A3718C", Offset = "0x1A3718C", Length = "0x4")]
	[Token(Token = "0x6000AF6")]
	public void set_name(string value) { }

	[Address(RVA = "0x1A37190", Offset = "0x1A37190", Length = "0x1C0")]
	[FreeFunction("UnityEngineObjectBindings::SetName", HasExplicitThis = True)]
	[Token(Token = "0x6000B1D")]
	private void SetName(string name) { }

	[Address(RVA = "0x1A387E0", Offset = "0x1A387E0", Length = "0x44")]
	[Token(Token = "0x6000B2D")]
	private static void SetName_Injected(IntPtr _unity_self, ref ManagedSpanWrapper name) { }

	[Address(RVA = "0x1A383C0", Offset = "0x1A383C0", Length = "0x54")]
	[Token(Token = "0x6000B13")]
	public virtual string ToString() { }

	[Address(RVA = "0x1A38414", Offset = "0x1A38414", Length = "0x130")]
	[FreeFunction("UnityEngineObjectBindings::ToString")]
	[Token(Token = "0x6000B1A")]
	private static string ToString(object obj) { }

	[Address(RVA = "0x1A38650", Offset = "0x1A38650", Length = "0x44")]
	[Token(Token = "0x6000B2A")]
	private static void ToString_Injected(IntPtr obj, out ManagedSpanWrapper ret) { }

}

