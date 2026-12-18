namespace UnityEngine.SceneManagement;

[NativeHeader("Runtime/Export/SceneManager/Scene.bindings.h")]
[Token(Token = "0x20001F2")]
public struct Scene
{
	[FieldOffset(Offset = "0x0")]
	[HideInInspector]
	[SerializeField]
	[Token(Token = "0x40006BF")]
	private int m_Handle; //Field offset: 0x0

	[Token(Token = "0x17000242")]
	internal string guid
	{
		[Address(RVA = "0x1A450D8", Offset = "0x1A450D8", Length = "0x8")]
		[Token(Token = "0x6000D44")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x17000241")]
	public int handle
	{
		[Address(RVA = "0x1A450D0", Offset = "0x1A450D0", Length = "0x8")]
		[Token(Token = "0x6000D43")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000244")]
	public bool isLoaded
	{
		[Address(RVA = "0x1A45124", Offset = "0x1A45124", Length = "0x3C")]
		[Token(Token = "0x6000D47")]
		 get { } //Length: 60
	}

	[Token(Token = "0x17000243")]
	public string name
	{
		[Address(RVA = "0x1A4511C", Offset = "0x1A4511C", Length = "0x8")]
		[Token(Token = "0x6000D46")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000245")]
	public int rootCount
	{
		[Address(RVA = "0x1A45160", Offset = "0x1A45160", Length = "0x3C")]
		[Token(Token = "0x6000D48")]
		 get { } //Length: 60
	}

	[Address(RVA = "0x1A4552C", Offset = "0x1A4552C", Length = "0x78")]
	[Token(Token = "0x6000D4C")]
	public virtual bool Equals(object other) { }

	[Address(RVA = "0x1A450D8", Offset = "0x1A450D8", Length = "0x8")]
	[Token(Token = "0x6000D44")]
	internal string get_guid() { }

	[Address(RVA = "0x1A450D0", Offset = "0x1A450D0", Length = "0x8")]
	[Token(Token = "0x6000D43")]
	public int get_handle() { }

	[Address(RVA = "0x1A45124", Offset = "0x1A45124", Length = "0x3C")]
	[Token(Token = "0x6000D47")]
	public bool get_isLoaded() { }

	[Address(RVA = "0x1A4511C", Offset = "0x1A4511C", Length = "0x8")]
	[Token(Token = "0x6000D46")]
	public string get_name() { }

	[Address(RVA = "0x1A45160", Offset = "0x1A45160", Length = "0x3C")]
	[Token(Token = "0x6000D48")]
	public int get_rootCount() { }

	[Address(RVA = "0x1A44F08", Offset = "0x1A44F08", Length = "0xC8")]
	[StaticAccessor("SceneBindings", StaticAccessorType::DoubleColon (2))]
	[Token(Token = "0x6000D3F")]
	private static string GetGUIDInternal(int sceneHandle) { }

	[Address(RVA = "0x1A44FD0", Offset = "0x1A44FD0", Length = "0x44")]
	[Token(Token = "0x6000D4E")]
	private static void GetGUIDInternal_Injected(int sceneHandle, out ManagedSpanWrapper ret) { }

	[Address(RVA = "0x1A45524", Offset = "0x1A45524", Length = "0x8")]
	[Token(Token = "0x6000D4B")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x1A45014", Offset = "0x1A45014", Length = "0x3C")]
	[StaticAccessor("SceneBindings", StaticAccessorType::DoubleColon (2))]
	[Token(Token = "0x6000D40")]
	private static bool GetIsLoadedInternal(int sceneHandle) { }

	[Address(RVA = "0x1A44DFC", Offset = "0x1A44DFC", Length = "0xC8")]
	[StaticAccessor("SceneBindings", StaticAccessorType::DoubleColon (2))]
	[Token(Token = "0x6000D3E")]
	private static string GetNameInternal(int sceneHandle) { }

	[Address(RVA = "0x1A44EC4", Offset = "0x1A44EC4", Length = "0x44")]
	[Token(Token = "0x6000D4D")]
	private static void GetNameInternal_Injected(int sceneHandle, out ManagedSpanWrapper ret) { }

	[Address(RVA = "0x1A45050", Offset = "0x1A45050", Length = "0x3C")]
	[StaticAccessor("SceneBindings", StaticAccessorType::DoubleColon (2))]
	[Token(Token = "0x6000D41")]
	private static int GetRootCountInternal(int sceneHandle) { }

	[Address(RVA = "0x1A4519C", Offset = "0x1A4519C", Length = "0xD8")]
	[Token(Token = "0x6000D49")]
	public GameObject[] GetRootGameObjects() { }

	[Address(RVA = "0x1A45274", Offset = "0x1A45274", Length = "0x2B0")]
	[Token(Token = "0x6000D4A")]
	public void GetRootGameObjects(List<GameObject> rootGameObjects) { }

	[Address(RVA = "0x1A4508C", Offset = "0x1A4508C", Length = "0x44")]
	[StaticAccessor("SceneBindings", StaticAccessorType::DoubleColon (2))]
	[Token(Token = "0x6000D42")]
	private static void GetRootGameObjectsInternal(int sceneHandle, object resultRootList) { }

	[Address(RVA = "0x1A450E0", Offset = "0x1A450E0", Length = "0x3C")]
	[Token(Token = "0x6000D45")]
	public bool IsValid() { }

	[Address(RVA = "0x1A44DC0", Offset = "0x1A44DC0", Length = "0x3C")]
	[StaticAccessor("SceneBindings", StaticAccessorType::DoubleColon (2))]
	[Token(Token = "0x6000D3D")]
	private static bool IsValidInternal(int sceneHandle) { }

}

