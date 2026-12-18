namespace UnityEngine;

[ExcludeFromPreset]
[NativeHeader("Runtime/Export/Scripting/GameObject.bindings.h")]
[Token(Token = "0x2000179")]
[UsedByNativeCode]
public sealed class GameObject : object
{

	[Token(Token = "0x170001B6")]
	public bool activeInHierarchy
	{
		[Address(RVA = "0x1A32148", Offset = "0x1A32148", Length = "0x78")]
		[NativeMethod(Name = "IsActive")]
		[Token(Token = "0x6000A50")]
		 get { } //Length: 120
	}

	[Token(Token = "0x170001B5")]
	public bool activeSelf
	{
		[Address(RVA = "0x1A32094", Offset = "0x1A32094", Length = "0x78")]
		[NativeMethod(Name = "IsSelfActive")]
		[Token(Token = "0x6000A4F")]
		 get { } //Length: 120
	}

	[Token(Token = "0x170001B9")]
	public GameObject gameObject
	{
		[Address(RVA = "0x1A32EBC", Offset = "0x1A32EBC", Length = "0x4")]
		[Token(Token = "0x6000A5E")]
		 get { } //Length: 4
	}

	[Token(Token = "0x170001B4")]
	public int layer
	{
		[Address(RVA = "0x1A31E58", Offset = "0x1A31E58", Length = "0x78")]
		[Token(Token = "0x6000A4C")]
		 get { } //Length: 120
		[Address(RVA = "0x1A31F0C", Offset = "0x1A31F0C", Length = "0x80")]
		[Token(Token = "0x6000A4D")]
		 set { } //Length: 128
	}

	[Token(Token = "0x170001B8")]
	public Scene scene
	{
		[Address(RVA = "0x1A32DF0", Offset = "0x1A32DF0", Length = "0x88")]
		[FreeFunction("GameObjectBindings::GetScene", HasExplicitThis = True)]
		[Token(Token = "0x6000A5D")]
		 get { } //Length: 136
	}

	[Token(Token = "0x170001B7")]
	public string tag
	{
		[Address(RVA = "0x1A2F480", Offset = "0x1A2F480", Length = "0x12C")]
		[FreeFunction("GameObjectBindings::GetTag", HasExplicitThis = True)]
		[Token(Token = "0x6000A51")]
		 get { } //Length: 300
		[Address(RVA = "0x1A2F5CC", Offset = "0x1A2F5CC", Length = "0x19C")]
		[FreeFunction("GameObjectBindings::SetTag", HasExplicitThis = True)]
		[Token(Token = "0x6000A52")]
		 set { } //Length: 412
	}

	[Token(Token = "0x170001B3")]
	public Transform transform
	{
		[Address(RVA = "0x1A31D88", Offset = "0x1A31D88", Length = "0x94")]
		[FreeFunction("GameObjectBindings::GetTransform", HasExplicitThis = True)]
		[Token(Token = "0x6000A4B")]
		 get { } //Length: 148
	}

	[Address(RVA = "0x1A32AB4", Offset = "0x1A32AB4", Length = "0xC0")]
	[Token(Token = "0x6000A5A")]
	public GameObject(string name, Type[] components) { }

	[Address(RVA = "0x1A32A50", Offset = "0x1A32A50", Length = "0x64")]
	[Token(Token = "0x6000A59")]
	public GameObject() { }

	[Address(RVA = "0x1A32870", Offset = "0x1A32870", Length = "0x70")]
	[Token(Token = "0x6000A58")]
	public GameObject(string name) { }

	[Address(RVA = "0xF26054", Offset = "0xF26054", Length = "0x90")]
	[Token(Token = "0x6000A4A")]
	public T AddComponent() { }

	[Address(RVA = "0x1A31D84", Offset = "0x1A31D84", Length = "0x4")]
	[Token(Token = "0x6000A49")]
	[TypeInferenceRule(TypeInferenceRules::TypeReferencedByFirstArgument (0))]
	public Component AddComponent(Type componentType) { }

	[Address(RVA = "0x1A2F788", Offset = "0x1A2F788", Length = "0x4")]
	[Token(Token = "0x6000A53")]
	public bool CompareTag(string tag) { }

	[Address(RVA = "0x1A32284", Offset = "0x1A32284", Length = "0x1AC")]
	[FreeFunction(Name = "GameObjectBindings::CompareTag", HasExplicitThis = True)]
	[Token(Token = "0x6000A54")]
	private bool CompareTag_Internal(string tag) { }

	[Address(RVA = "0x1A32430", Offset = "0x1A32430", Length = "0x44")]
	[Token(Token = "0x6000A70")]
	private static bool CompareTag_Internal_Injected(IntPtr _unity_self, ref ManagedSpanWrapper tag) { }

	[Address(RVA = "0x1A314A4", Offset = "0x1A314A4", Length = "0x6C")]
	[FreeFunction("GameObjectBindings::CreatePrimitive")]
	[Token(Token = "0x6000A31")]
	public static GameObject CreatePrimitive(PrimitiveType type) { }

	[Address(RVA = "0x1A31510", Offset = "0x1A31510", Length = "0x3C")]
	[Token(Token = "0x6000A5F")]
	private static IntPtr CreatePrimitive_Injected(PrimitiveType type) { }

	[Address(RVA = "0x1A32BB8", Offset = "0x1A32BB8", Length = "0x1FC")]
	[FreeFunction(Name = "GameObjectBindings::Find")]
	[Token(Token = "0x6000A5C")]
	public static GameObject Find(string name) { }

	[Address(RVA = "0x1A32DB4", Offset = "0x1A32DB4", Length = "0x3C")]
	[Token(Token = "0x6000A75")]
	private static IntPtr Find_Injected(ref ManagedSpanWrapper name) { }

	[Address(RVA = "0x1A324B0", Offset = "0x1A324B0", Length = "0x170")]
	[FreeFunction(Name = "GameObjectBindings::FindGameObjectsWithTag", ThrowsException = True)]
	[Token(Token = "0x6000A56")]
	public static GameObject[] FindGameObjectsWithTag(string tag) { }

	[Address(RVA = "0x1A32620", Offset = "0x1A32620", Length = "0x3C")]
	[Token(Token = "0x6000A72")]
	private static GameObject[] FindGameObjectsWithTag_Injected(ref ManagedSpanWrapper tag) { }

	[Address(RVA = "0x1A31AA0", Offset = "0x1A31AA0", Length = "0x1FC")]
	[FreeFunction(Name = "GameObjectBindings::FindGameObjectWithTag", ThrowsException = True)]
	[Token(Token = "0x6000A55")]
	public static GameObject FindGameObjectWithTag(string tag) { }

	[Address(RVA = "0x1A32474", Offset = "0x1A32474", Length = "0x3C")]
	[Token(Token = "0x6000A71")]
	private static IntPtr FindGameObjectWithTag_Injected(ref ManagedSpanWrapper tag) { }

	[Address(RVA = "0x1A31A9C", Offset = "0x1A31A9C", Length = "0x4")]
	[Token(Token = "0x6000A47")]
	public static GameObject FindWithTag(string tag) { }

	[Address(RVA = "0x1A32148", Offset = "0x1A32148", Length = "0x78")]
	[NativeMethod(Name = "IsActive")]
	[Token(Token = "0x6000A50")]
	public bool get_activeInHierarchy() { }

	[Address(RVA = "0x1A321C0", Offset = "0x1A321C0", Length = "0x3C")]
	[Token(Token = "0x6000A6D")]
	private static bool get_activeInHierarchy_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x1A32094", Offset = "0x1A32094", Length = "0x78")]
	[NativeMethod(Name = "IsSelfActive")]
	[Token(Token = "0x6000A4F")]
	public bool get_activeSelf() { }

	[Address(RVA = "0x1A3210C", Offset = "0x1A3210C", Length = "0x3C")]
	[Token(Token = "0x6000A6C")]
	private static bool get_activeSelf_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x1A32EBC", Offset = "0x1A32EBC", Length = "0x4")]
	[Token(Token = "0x6000A5E")]
	public GameObject get_gameObject() { }

	[Address(RVA = "0x1A31E58", Offset = "0x1A31E58", Length = "0x78")]
	[Token(Token = "0x6000A4C")]
	public int get_layer() { }

	[Address(RVA = "0x1A31ED0", Offset = "0x1A31ED0", Length = "0x3C")]
	[Token(Token = "0x6000A69")]
	private static int get_layer_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x1A32DF0", Offset = "0x1A32DF0", Length = "0x88")]
	[FreeFunction("GameObjectBindings::GetScene", HasExplicitThis = True)]
	[Token(Token = "0x6000A5D")]
	public Scene get_scene() { }

	[Address(RVA = "0x1A32E78", Offset = "0x1A32E78", Length = "0x44")]
	[Token(Token = "0x6000A76")]
	private static void get_scene_Injected(IntPtr _unity_self, out Scene ret) { }

	[Address(RVA = "0x1A2F480", Offset = "0x1A2F480", Length = "0x12C")]
	[FreeFunction("GameObjectBindings::GetTag", HasExplicitThis = True)]
	[Token(Token = "0x6000A51")]
	public string get_tag() { }

	[Address(RVA = "0x1A321FC", Offset = "0x1A321FC", Length = "0x44")]
	[Token(Token = "0x6000A6E")]
	private static void get_tag_Injected(IntPtr _unity_self, out ManagedSpanWrapper ret) { }

	[Address(RVA = "0x1A31D88", Offset = "0x1A31D88", Length = "0x94")]
	[FreeFunction("GameObjectBindings::GetTransform", HasExplicitThis = True)]
	[Token(Token = "0x6000A4B")]
	public Transform get_transform() { }

	[Address(RVA = "0x1A31E1C", Offset = "0x1A31E1C", Length = "0x3C")]
	[Token(Token = "0x6000A68")]
	private static IntPtr get_transform_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x1A2EF94", Offset = "0x1A2EF94", Length = "0xA4")]
	[FreeFunction(Name = "GameObjectBindings::GetComponentFromType", HasExplicitThis = True, ThrowsException = True)]
	[Token(Token = "0x6000A33")]
	[TypeInferenceRule(TypeInferenceRules::TypeReferencedByFirstArgument (0))]
	public Component GetComponent(Type type) { }

	[Address(RVA = "0xF260E4", Offset = "0xF260E4", Length = "0x15C")]
	[Token(Token = "0x6000A32")]
	public T GetComponent() { }

	[Address(RVA = "0x1A3154C", Offset = "0x1A3154C", Length = "0x44")]
	[Token(Token = "0x6000A60")]
	private static IntPtr GetComponent_Injected(IntPtr _unity_self, Type type) { }

	[Address(RVA = "0x1A31590", Offset = "0x1A31590", Length = "0x90")]
	[FreeFunction(Name = "GameObjectBindings::GetComponentFastPath", HasExplicitThis = True, ThrowsException = True)]
	[Token(Token = "0x6000A34")]
	internal void GetComponentFastPath(Type type, IntPtr oneFurtherThanResultValue) { }

	[Address(RVA = "0x1A31620", Offset = "0x1A31620", Length = "0x54")]
	[Token(Token = "0x6000A61")]
	private static void GetComponentFastPath_Injected(IntPtr _unity_self, Type type, IntPtr oneFurtherThanResultValue) { }

	[Address(RVA = "0x1A2F1F8", Offset = "0x1A2F1F8", Length = "0xAC")]
	[FreeFunction(Name = "GameObjectBindings::GetComponentInChildren", HasExplicitThis = True, ThrowsException = True)]
	[Token(Token = "0x6000A35")]
	[TypeInferenceRule(TypeInferenceRules::TypeReferencedByFirstArgument (0))]
	public Component GetComponentInChildren(Type type, bool includeInactive) { }

	[Address(RVA = "0xF26240", Offset = "0xF26240", Length = "0xAC")]
	[ExcludeFromDocs]
	[Token(Token = "0x6000A36")]
	public T GetComponentInChildren() { }

	[Address(RVA = "0xF262EC", Offset = "0xF262EC", Length = "0x120")]
	[Token(Token = "0x6000A37")]
	public T GetComponentInChildren(bool includeInactive) { }

	[Address(RVA = "0x1A31674", Offset = "0x1A31674", Length = "0x54")]
	[Token(Token = "0x6000A62")]
	private static IntPtr GetComponentInChildren_Injected(IntPtr _unity_self, Type type, bool includeInactive) { }

	[Address(RVA = "0xF264B8", Offset = "0xF264B8", Length = "0x120")]
	[Token(Token = "0x6000A3A")]
	public T GetComponentInParent(bool includeInactive) { }

	[Address(RVA = "0xF2640C", Offset = "0xF2640C", Length = "0xAC")]
	[ExcludeFromDocs]
	[Token(Token = "0x6000A39")]
	public T GetComponentInParent() { }

	[Address(RVA = "0x1A2F2D4", Offset = "0x1A2F2D4", Length = "0xAC")]
	[FreeFunction(Name = "GameObjectBindings::GetComponentInParent", HasExplicitThis = True, ThrowsException = True)]
	[Token(Token = "0x6000A38")]
	[TypeInferenceRule(TypeInferenceRules::TypeReferencedByFirstArgument (0))]
	public Component GetComponentInParent(Type type, bool includeInactive) { }

	[Address(RVA = "0x1A316C8", Offset = "0x1A316C8", Length = "0x54")]
	[Token(Token = "0x6000A63")]
	private static IntPtr GetComponentInParent_Injected(IntPtr _unity_self, Type type, bool includeInactive) { }

	[Address(RVA = "0xF2669C", Offset = "0xF2669C", Length = "0x7C")]
	[Token(Token = "0x6000A3D")]
	public void GetComponents(List<T> results) { }

	[Address(RVA = "0xF265D8", Offset = "0xF265D8", Length = "0xC4")]
	[Token(Token = "0x6000A3C")]
	public T[] GetComponents() { }

	[Address(RVA = "0xF26824", Offset = "0xF26824", Length = "0x88")]
	[Token(Token = "0x6000A3F")]
	public void GetComponentsInChildren(bool includeInactive, List<T> results) { }

	[Address(RVA = "0xF26754", Offset = "0xF26754", Length = "0xD0")]
	[Token(Token = "0x6000A3E")]
	public T[] GetComponentsInChildren(bool includeInactive) { }

	[Address(RVA = "0xF26718", Offset = "0xF26718", Length = "0x3C")]
	[Token(Token = "0x6000A40")]
	public T[] GetComponentsInChildren() { }

	[Address(RVA = "0xF268AC", Offset = "0xF268AC", Length = "0xD0")]
	[Token(Token = "0x6000A42")]
	public T[] GetComponentsInParent(bool includeInactive) { }

	[Address(RVA = "0xF2697C", Offset = "0xF2697C", Length = "0x88")]
	[Token(Token = "0x6000A41")]
	public void GetComponentsInParent(bool includeInactive, List<T> results) { }

	[Address(RVA = "0x1A3171C", Offset = "0x1A3171C", Length = "0xC0")]
	[FreeFunction(Name = "GameObjectBindings::GetComponentsInternal", HasExplicitThis = True, ThrowsException = True)]
	[Token(Token = "0x6000A3B")]
	private Array GetComponentsInternal(Type type, bool useSearchTypeAsArrayReturnType, bool recursive, bool includeInactive, bool reverse, object resultList) { }

	[Address(RVA = "0x1A317DC", Offset = "0x1A317DC", Length = "0x84")]
	[Token(Token = "0x6000A64")]
	private static Array GetComponentsInternal_Injected(IntPtr _unity_self, Type type, bool useSearchTypeAsArrayReturnType, bool recursive, bool includeInactive, bool reverse, object resultList) { }

	[Address(RVA = "0x1A31C9C", Offset = "0x1A31C9C", Length = "0xA4")]
	[FreeFunction(Name = "MonoAddComponentWithType", HasExplicitThis = True)]
	[Token(Token = "0x6000A48")]
	private Component Internal_AddComponentWithType(Type componentType) { }

	[Address(RVA = "0x1A31D40", Offset = "0x1A31D40", Length = "0x44")]
	[Token(Token = "0x6000A67")]
	private static IntPtr Internal_AddComponentWithType_Injected(IntPtr _unity_self, Type componentType) { }

	[Address(RVA = "0x1A328E0", Offset = "0x1A328E0", Length = "0x170")]
	[FreeFunction(Name = "GameObjectBindings::Internal_CreateGameObject")]
	[Token(Token = "0x6000A5B")]
	private static void Internal_CreateGameObject(GameObject self, string name) { }

	[Address(RVA = "0x1A32B74", Offset = "0x1A32B74", Length = "0x44")]
	[Token(Token = "0x6000A74")]
	private static void Internal_CreateGameObject_Injected(GameObject self, ref ManagedSpanWrapper name) { }

	[Address(RVA = "0x1A3265C", Offset = "0x1A3265C", Length = "0x1B8")]
	[FreeFunction(Name = "Scripting::SendScriptingMessage", HasExplicitThis = True)]
	[Token(Token = "0x6000A57")]
	public void SendMessage(string methodName, object value, SendMessageOptions options) { }

	[Address(RVA = "0x1A32814", Offset = "0x1A32814", Length = "0x5C")]
	[Token(Token = "0x6000A73")]
	private static void SendMessage_Injected(IntPtr _unity_self, ref ManagedSpanWrapper methodName, object value, SendMessageOptions options) { }

	[Address(RVA = "0x1A31F0C", Offset = "0x1A31F0C", Length = "0x80")]
	[Token(Token = "0x6000A4D")]
	public void set_layer(int value) { }

	[Address(RVA = "0x1A31F8C", Offset = "0x1A31F8C", Length = "0x44")]
	[Token(Token = "0x6000A6A")]
	private static void set_layer_Injected(IntPtr _unity_self, int value) { }

	[Address(RVA = "0x1A2F5CC", Offset = "0x1A2F5CC", Length = "0x19C")]
	[FreeFunction("GameObjectBindings::SetTag", HasExplicitThis = True)]
	[Token(Token = "0x6000A52")]
	public void set_tag(string value) { }

	[Address(RVA = "0x1A32240", Offset = "0x1A32240", Length = "0x44")]
	[Token(Token = "0x6000A6F")]
	private static void set_tag_Injected(IntPtr _unity_self, ref ManagedSpanWrapper value) { }

	[Address(RVA = "0x1A31FD0", Offset = "0x1A31FD0", Length = "0x80")]
	[NativeMethod(Name = "SetSelfActive")]
	[Token(Token = "0x6000A4E")]
	public void SetActive(bool value) { }

	[Address(RVA = "0x1A32050", Offset = "0x1A32050", Length = "0x44")]
	[Token(Token = "0x6000A6B")]
	private static void SetActive_Injected(IntPtr _unity_self, bool value) { }

	[Address(RVA = "0xF26A04", Offset = "0xF26A04", Length = "0x1DC")]
	[Token(Token = "0x6000A43")]
	public bool TryGetComponent(out T component) { }

	[Address(RVA = "0x1A2F14C", Offset = "0x1A2F14C", Length = "0x7C")]
	[Token(Token = "0x6000A44")]
	public bool TryGetComponent(Type type, out Component component) { }

	[Address(RVA = "0x1A319B8", Offset = "0x1A319B8", Length = "0x90")]
	[FreeFunction(Name = "GameObjectBindings::TryGetComponentFastPath", HasExplicitThis = True, ThrowsException = True)]
	[Token(Token = "0x6000A46")]
	internal void TryGetComponentFastPath(Type type, IntPtr oneFurtherThanResultValue) { }

	[Address(RVA = "0x1A31A48", Offset = "0x1A31A48", Length = "0x54")]
	[Token(Token = "0x6000A66")]
	private static void TryGetComponentFastPath_Injected(IntPtr _unity_self, Type type, IntPtr oneFurtherThanResultValue) { }

	[Address(RVA = "0x1A31860", Offset = "0x1A31860", Length = "0xA4")]
	[FreeFunction(Name = "GameObjectBindings::TryGetComponentFromType", HasExplicitThis = True, ThrowsException = True)]
	[Token(Token = "0x6000A45")]
	[TypeInferenceRule(TypeInferenceRules::TypeReferencedByFirstArgument (0))]
	internal Component TryGetComponentInternal(Type type) { }

	[Address(RVA = "0x1A31974", Offset = "0x1A31974", Length = "0x44")]
	[Token(Token = "0x6000A65")]
	private static IntPtr TryGetComponentInternal_Injected(IntPtr _unity_self, Type type) { }

}

