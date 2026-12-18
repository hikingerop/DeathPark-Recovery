namespace UnityEngine;

[NativeHeader("Modules/Physics/Rigidbody.h")]
[RequireComponent(typeof(Transform))]
[Token(Token = "0x2000018")]
public class Rigidbody : Component
{

	[Token(Token = "0x17000028")]
	public bool isKinematic
	{
		[Address(RVA = "0x1AAC8E8", Offset = "0x1AAC8E8", Length = "0x78")]
		[Token(Token = "0x600008C")]
		 get { } //Length: 120
	}

	[Token(Token = "0x17000026")]
	public Vector3 linearVelocity
	{
		[Address(RVA = "0x1AAC750", Offset = "0x1AAC750", Length = "0x90")]
		[Token(Token = "0x600008A")]
		 set { } //Length: 144
	}

	[Token(Token = "0x17000027")]
	public bool useGravity
	{
		[Address(RVA = "0x1AAC824", Offset = "0x1AAC824", Length = "0x80")]
		[Token(Token = "0x600008B")]
		 set { } //Length: 128
	}

	[Address(RVA = "0x1AAC99C", Offset = "0x1AAC99C", Length = "0x98")]
	[Token(Token = "0x600008D")]
	public void AddForce(Vector3 force, ForceMode mode) { }

	[Address(RVA = "0x1AACA88", Offset = "0x1AACA88", Length = "0x4")]
	[Token(Token = "0x600008E")]
	public void AddForce(float x, float y, float z, ForceMode mode) { }

	[Address(RVA = "0x1AACA34", Offset = "0x1AACA34", Length = "0x54")]
	[Token(Token = "0x6000092")]
	private static void AddForce_Injected(IntPtr _unity_self, in Vector3 force, ForceMode mode) { }

	[Address(RVA = "0x1AAC8E8", Offset = "0x1AAC8E8", Length = "0x78")]
	[Token(Token = "0x600008C")]
	public bool get_isKinematic() { }

	[Address(RVA = "0x1AAC960", Offset = "0x1AAC960", Length = "0x3C")]
	[Token(Token = "0x6000091")]
	private static bool get_isKinematic_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x1AAC750", Offset = "0x1AAC750", Length = "0x90")]
	[Token(Token = "0x600008A")]
	public void set_linearVelocity(Vector3 value) { }

	[Address(RVA = "0x1AAC7E0", Offset = "0x1AAC7E0", Length = "0x44")]
	[Token(Token = "0x600008F")]
	private static void set_linearVelocity_Injected(IntPtr _unity_self, in Vector3 value) { }

	[Address(RVA = "0x1AAC824", Offset = "0x1AAC824", Length = "0x80")]
	[Token(Token = "0x600008B")]
	public void set_useGravity(bool value) { }

	[Address(RVA = "0x1AAC8A4", Offset = "0x1AAC8A4", Length = "0x44")]
	[Token(Token = "0x6000090")]
	private static void set_useGravity_Injected(IntPtr _unity_self, bool value) { }

}

