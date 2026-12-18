namespace UnityEngine.AI;

[HelpURL("https://docs.unity3d.com/Packages/com.unity.ai.navigation@2.0/manual/NavMeshAgent.html")]
[MovedFrom("UnityEngine")]
[NativeHeader("Modules/AI/NavMesh/NavMesh.bindings.h")]
[NativeHeader("Modules/AI/Components/NavMeshAgent.bindings.h")]
[Token(Token = "0x2000003")]
public sealed class NavMeshAgent : Behaviour
{

	[Token(Token = "0x17000001")]
	public Vector3 destination
	{
		[Address(RVA = "0x19CBE38", Offset = "0x19CBE38", Length = "0x98")]
		[Token(Token = "0x600000C")]
		 get { } //Length: 152
	}

	[Token(Token = "0x17000003")]
	public bool isStopped
	{
		[Address(RVA = "0x19CC0C8", Offset = "0x19CC0C8", Length = "0x78")]
		[FreeFunction("NavMeshAgentScriptBindings::GetIsStopped", HasExplicitThis = True)]
		[Token(Token = "0x600000F")]
		 get { } //Length: 120
		[Address(RVA = "0x19CC17C", Offset = "0x19CC17C", Length = "0x80")]
		[FreeFunction("NavMeshAgentScriptBindings::SetIsStopped", HasExplicitThis = True)]
		[Token(Token = "0x6000010")]
		 set { } //Length: 128
	}

	[Token(Token = "0x17000004")]
	public float speed
	{
		[Address(RVA = "0x19CC240", Offset = "0x19CC240", Length = "0x78")]
		[Token(Token = "0x6000011")]
		 get { } //Length: 120
		[Address(RVA = "0x19CC2F4", Offset = "0x19CC2F4", Length = "0x88")]
		[Token(Token = "0x6000012")]
		 set { } //Length: 136
	}

	[Token(Token = "0x17000002")]
	public Vector3 velocity
	{
		[Address(RVA = "0x19CBF14", Offset = "0x19CBF14", Length = "0x98")]
		[Token(Token = "0x600000D")]
		 get { } //Length: 152
	}

	[Address(RVA = "0x19CC3C8", Offset = "0x19CC3C8", Length = "0x8")]
	[Token(Token = "0x6000013")]
	public NavMeshAgent() { }

	[Address(RVA = "0x19CBE38", Offset = "0x19CBE38", Length = "0x98")]
	[Token(Token = "0x600000C")]
	public Vector3 get_destination() { }

	[Address(RVA = "0x19CBED0", Offset = "0x19CBED0", Length = "0x44")]
	[Token(Token = "0x6000015")]
	private static void get_destination_Injected(IntPtr _unity_self, out Vector3 ret) { }

	[Address(RVA = "0x19CC0C8", Offset = "0x19CC0C8", Length = "0x78")]
	[FreeFunction("NavMeshAgentScriptBindings::GetIsStopped", HasExplicitThis = True)]
	[Token(Token = "0x600000F")]
	public bool get_isStopped() { }

	[Address(RVA = "0x19CC140", Offset = "0x19CC140", Length = "0x3C")]
	[Token(Token = "0x6000018")]
	private static bool get_isStopped_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x19CC240", Offset = "0x19CC240", Length = "0x78")]
	[Token(Token = "0x6000011")]
	public float get_speed() { }

	[Address(RVA = "0x19CC2B8", Offset = "0x19CC2B8", Length = "0x3C")]
	[Token(Token = "0x600001A")]
	private static float get_speed_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x19CBF14", Offset = "0x19CBF14", Length = "0x98")]
	[Token(Token = "0x600000D")]
	public Vector3 get_velocity() { }

	[Address(RVA = "0x19CBFAC", Offset = "0x19CBFAC", Length = "0x44")]
	[Token(Token = "0x6000016")]
	private static void get_velocity_Injected(IntPtr _unity_self, out Vector3 ret) { }

	[Address(RVA = "0x19CC17C", Offset = "0x19CC17C", Length = "0x80")]
	[FreeFunction("NavMeshAgentScriptBindings::SetIsStopped", HasExplicitThis = True)]
	[Token(Token = "0x6000010")]
	public void set_isStopped(bool value) { }

	[Address(RVA = "0x19CC1FC", Offset = "0x19CC1FC", Length = "0x44")]
	[Token(Token = "0x6000019")]
	private static void set_isStopped_Injected(IntPtr _unity_self, bool value) { }

	[Address(RVA = "0x19CC2F4", Offset = "0x19CC2F4", Length = "0x88")]
	[Token(Token = "0x6000012")]
	public void set_speed(float value) { }

	[Address(RVA = "0x19CC37C", Offset = "0x19CC37C", Length = "0x4C")]
	[Token(Token = "0x600001B")]
	private static void set_speed_Injected(IntPtr _unity_self, float value) { }

	[Address(RVA = "0x19CBD60", Offset = "0x19CBD60", Length = "0x94")]
	[Token(Token = "0x600000B")]
	public bool SetDestination(Vector3 target) { }

	[Address(RVA = "0x19CBDF4", Offset = "0x19CBDF4", Length = "0x44")]
	[Token(Token = "0x6000014")]
	private static bool SetDestination_Injected(IntPtr _unity_self, in Vector3 target) { }

	[Address(RVA = "0x19CBFF0", Offset = "0x19CBFF0", Length = "0x94")]
	[Token(Token = "0x600000E")]
	public bool Warp(Vector3 newPosition) { }

	[Address(RVA = "0x19CC084", Offset = "0x19CC084", Length = "0x44")]
	[Token(Token = "0x6000017")]
	private static bool Warp_Injected(IntPtr _unity_self, in Vector3 newPosition) { }

}

