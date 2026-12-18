namespace UnityEngine;

[NativeHeader("Modules/Physics/BoxCollider.h")]
[RequireComponent(typeof(Transform))]
[Token(Token = "0x2000005")]
public class BoxCollider : Collider
{

	[Token(Token = "0x17000002")]
	public Vector3 center
	{
		[Address(RVA = "0x1AA80F8", Offset = "0x1AA80F8", Length = "0x98")]
		[Token(Token = "0x6000005")]
		 get { } //Length: 152
	}

	[Token(Token = "0x17000003")]
	public Vector3 size
	{
		[Address(RVA = "0x1AA81D4", Offset = "0x1AA81D4", Length = "0x98")]
		[Token(Token = "0x6000006")]
		 get { } //Length: 152
	}

	[Address(RVA = "0x1AA82B0", Offset = "0x1AA82B0", Length = "0x8")]
	[Token(Token = "0x6000007")]
	public BoxCollider() { }

	[Address(RVA = "0x1AA80F8", Offset = "0x1AA80F8", Length = "0x98")]
	[Token(Token = "0x6000005")]
	public Vector3 get_center() { }

	[Address(RVA = "0x1AA8190", Offset = "0x1AA8190", Length = "0x44")]
	[Token(Token = "0x6000008")]
	private static void get_center_Injected(IntPtr _unity_self, out Vector3 ret) { }

	[Address(RVA = "0x1AA81D4", Offset = "0x1AA81D4", Length = "0x98")]
	[Token(Token = "0x6000006")]
	public Vector3 get_size() { }

	[Address(RVA = "0x1AA826C", Offset = "0x1AA826C", Length = "0x44")]
	[Token(Token = "0x6000009")]
	private static void get_size_Injected(IntPtr _unity_self, out Vector3 ret) { }

}

