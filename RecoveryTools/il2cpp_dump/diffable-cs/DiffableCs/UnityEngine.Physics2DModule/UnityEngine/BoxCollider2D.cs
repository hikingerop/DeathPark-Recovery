namespace UnityEngine;

[NativeHeader("Modules/Physics2D/Public/BoxCollider2D.h")]
[Token(Token = "0x200000B")]
public sealed class BoxCollider2D : Collider2D
{

	[Token(Token = "0x1700000D")]
	public Vector2 size
	{
		[Address(RVA = "0x1AA7B20", Offset = "0x1AA7B20", Length = "0x84")]
		[Token(Token = "0x600003D")]
		 set { } //Length: 132
	}

	[Address(RVA = "0x1AA7BE8", Offset = "0x1AA7BE8", Length = "0x2A4")]
	[Token(Token = "0x600003E")]
	public BoxCollider2D() { }

	[Address(RVA = "0x1AA7B20", Offset = "0x1AA7B20", Length = "0x84")]
	[Token(Token = "0x600003D")]
	public void set_size(Vector2 value) { }

	[Address(RVA = "0x1AA7BA4", Offset = "0x1AA7BA4", Length = "0x44")]
	[Token(Token = "0x600003F")]
	private static void set_size_Injected(IntPtr _unity_self, in Vector2 value) { }

}

