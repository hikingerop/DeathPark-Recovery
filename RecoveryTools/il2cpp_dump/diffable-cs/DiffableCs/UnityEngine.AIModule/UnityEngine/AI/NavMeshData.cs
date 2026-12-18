namespace UnityEngine.AI;

[NativeHeader("Modules/AI/NavMesh/NavMesh.bindings.h")]
[Token(Token = "0x2000005")]
public sealed class NavMeshData : object
{

	[Token(Token = "0x17000006")]
	public Vector3 position
	{
		[Address(RVA = "0x19CB8F8", Offset = "0x19CB8F8", Length = "0x90")]
		[Token(Token = "0x6000022")]
		 set { } //Length: 144
	}

	[Token(Token = "0x17000007")]
	public Quaternion rotation
	{
		[Address(RVA = "0x19CB988", Offset = "0x19CB988", Length = "0x90")]
		[Token(Token = "0x6000023")]
		 set { } //Length: 144
	}

	[Address(RVA = "0x19CC49C", Offset = "0x19CC49C", Length = "0x84")]
	[Token(Token = "0x600001F")]
	public NavMeshData() { }

	[Address(RVA = "0x19CB868", Offset = "0x19CB868", Length = "0x90")]
	[Token(Token = "0x6000020")]
	public NavMeshData(int agentTypeID) { }

	[Address(RVA = "0x19CC520", Offset = "0x19CC520", Length = "0x44")]
	[StaticAccessor("NavMeshDataBindings", StaticAccessorType::DoubleColon (2))]
	[Token(Token = "0x6000021")]
	private static void Internal_Create(NavMeshData mono, int agentTypeID) { }

	[Address(RVA = "0x19CB8F8", Offset = "0x19CB8F8", Length = "0x90")]
	[Token(Token = "0x6000022")]
	public void set_position(Vector3 value) { }

	[Address(RVA = "0x19CC564", Offset = "0x19CC564", Length = "0x44")]
	[Token(Token = "0x6000024")]
	private static void set_position_Injected(IntPtr _unity_self, in Vector3 value) { }

	[Address(RVA = "0x19CB988", Offset = "0x19CB988", Length = "0x90")]
	[Token(Token = "0x6000023")]
	public void set_rotation(Quaternion value) { }

	[Address(RVA = "0x19CC5A8", Offset = "0x19CC5A8", Length = "0x44")]
	[Token(Token = "0x6000025")]
	private static void set_rotation_Injected(IntPtr _unity_self, in Quaternion value) { }

}

