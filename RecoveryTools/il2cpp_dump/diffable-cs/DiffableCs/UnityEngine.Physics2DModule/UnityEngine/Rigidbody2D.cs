namespace UnityEngine;

[NativeHeader("Modules/Physics2D/Public/Rigidbody2D.h")]
[RequireComponent(typeof(Transform))]
[Token(Token = "0x2000009")]
public sealed class Rigidbody2D : Component
{

	[Token(Token = "0x1700000B")]
	public Vector2 linearVelocity
	{
		[Address(RVA = "0x1AA77BC", Offset = "0x1AA77BC", Length = "0x88")]
		[Token(Token = "0x6000032")]
		 get { } //Length: 136
		[Address(RVA = "0x1AA7888", Offset = "0x1AA7888", Length = "0x84")]
		[Token(Token = "0x6000033")]
		 set { } //Length: 132
	}

	[Address(RVA = "0x1AA7A40", Offset = "0x1AA7A40", Length = "0x8")]
	[Token(Token = "0x6000036")]
	public Rigidbody2D() { }

	[Address(RVA = "0x1AA7950", Offset = "0x1AA7950", Length = "0x8")]
	[ExcludeFromDocs]
	[Token(Token = "0x6000034")]
	public void AddForce(Vector2 force) { }

	[Address(RVA = "0x1AA7958", Offset = "0x1AA7958", Length = "0x94")]
	[NativeMethod("AddForce")]
	[Token(Token = "0x6000035")]
	private void AddForce_Internal(Vector2 force, ForceMode2D mode) { }

	[Address(RVA = "0x1AA79EC", Offset = "0x1AA79EC", Length = "0x54")]
	[Token(Token = "0x6000039")]
	private static void AddForce_Internal_Injected(IntPtr _unity_self, in Vector2 force, ForceMode2D mode) { }

	[Address(RVA = "0x1AA77BC", Offset = "0x1AA77BC", Length = "0x88")]
	[Token(Token = "0x6000032")]
	public Vector2 get_linearVelocity() { }

	[Address(RVA = "0x1AA7844", Offset = "0x1AA7844", Length = "0x44")]
	[Token(Token = "0x6000037")]
	private static void get_linearVelocity_Injected(IntPtr _unity_self, out Vector2 ret) { }

	[Address(RVA = "0x1AA7888", Offset = "0x1AA7888", Length = "0x84")]
	[Token(Token = "0x6000033")]
	public void set_linearVelocity(Vector2 value) { }

	[Address(RVA = "0x1AA790C", Offset = "0x1AA790C", Length = "0x44")]
	[Token(Token = "0x6000038")]
	private static void set_linearVelocity_Injected(IntPtr _unity_self, in Vector2 value) { }

}

