namespace UnityEngine;

[RequiredByNativeCode]
[Token(Token = "0x2000006")]
public class Collision2D
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000011")]
	internal int m_Collider; //Field offset: 0x10
	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x4000012")]
	internal int m_OtherCollider; //Field offset: 0x14
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000013")]
	internal int m_Rigidbody; //Field offset: 0x18
	[FieldOffset(Offset = "0x1C")]
	[Token(Token = "0x4000014")]
	internal int m_OtherRigidbody; //Field offset: 0x1C
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000015")]
	internal Vector2 m_RelativeVelocity; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000016")]
	internal int m_Enabled; //Field offset: 0x28
	[FieldOffset(Offset = "0x2C")]
	[Token(Token = "0x4000017")]
	internal int m_ContactCount; //Field offset: 0x2C
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000018")]
	internal ContactPoint2D[] m_ReusedContacts; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000019")]
	internal ContactPoint2D[] m_LegacyContacts; //Field offset: 0x38

	[Token(Token = "0x17000004")]
	public Collider2D collider
	{
		[Address(RVA = "0x1AA7530", Offset = "0x1AA7530", Length = "0xAC")]
		[Token(Token = "0x600002B")]
		 get { } //Length: 172
	}

	[Token(Token = "0x17000006")]
	public GameObject gameObject
	{
		[Address(RVA = "0x1AA7664", Offset = "0x1AA7664", Length = "0x94")]
		[Token(Token = "0x600002D")]
		 get { } //Length: 148
	}

	[Token(Token = "0x17000005")]
	public Rigidbody2D rigidbody
	{
		[Address(RVA = "0x1AA75DC", Offset = "0x1AA75DC", Length = "0x88")]
		[Token(Token = "0x600002C")]
		 get { } //Length: 136
	}

	[Address(RVA = "0x1AA7530", Offset = "0x1AA7530", Length = "0xAC")]
	[Token(Token = "0x600002B")]
	public Collider2D get_collider() { }

	[Address(RVA = "0x1AA7664", Offset = "0x1AA7664", Length = "0x94")]
	[Token(Token = "0x600002D")]
	public GameObject get_gameObject() { }

	[Address(RVA = "0x1AA75DC", Offset = "0x1AA75DC", Length = "0x88")]
	[Token(Token = "0x600002C")]
	public Rigidbody2D get_rigidbody() { }

}

