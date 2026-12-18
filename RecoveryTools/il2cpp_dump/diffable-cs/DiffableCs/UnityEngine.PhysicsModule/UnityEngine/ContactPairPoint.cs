namespace UnityEngine;

[IsReadOnly]
[Token(Token = "0x2000012")]
[UsedByNativeCode]
public struct ContactPairPoint
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400003F")]
	internal readonly Vector3 m_Position; //Field offset: 0x0
	[FieldOffset(Offset = "0xC")]
	[Token(Token = "0x4000040")]
	internal readonly float m_Separation; //Field offset: 0xC
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000041")]
	internal readonly Vector3 m_Normal; //Field offset: 0x10
	[FieldOffset(Offset = "0x1C")]
	[Token(Token = "0x4000042")]
	internal readonly uint m_InternalFaceIndex0; //Field offset: 0x1C
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000043")]
	internal readonly Vector3 m_Impulse; //Field offset: 0x20
	[FieldOffset(Offset = "0x2C")]
	[Token(Token = "0x4000044")]
	internal readonly uint m_InternalFaceIndex1; //Field offset: 0x2C

	[Token(Token = "0x1700001F")]
	public Vector3 impulse
	{
		[Address(RVA = "0x1AABFF4", Offset = "0x1AABFF4", Length = "0xC")]
		[Token(Token = "0x6000074")]
		 get { } //Length: 12
	}

	[Token(Token = "0x1700001E")]
	public Vector3 normal
	{
		[Address(RVA = "0x1AABFE8", Offset = "0x1AABFE8", Length = "0xC")]
		[Token(Token = "0x6000073")]
		 get { } //Length: 12
	}

	[Token(Token = "0x1700001C")]
	public Vector3 position
	{
		[Address(RVA = "0x1AABFD4", Offset = "0x1AABFD4", Length = "0xC")]
		[Token(Token = "0x6000071")]
		 get { } //Length: 12
	}

	[Token(Token = "0x1700001D")]
	public float separation
	{
		[Address(RVA = "0x1AABFE0", Offset = "0x1AABFE0", Length = "0x8")]
		[Token(Token = "0x6000072")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x1AABFF4", Offset = "0x1AABFF4", Length = "0xC")]
	[Token(Token = "0x6000074")]
	public Vector3 get_impulse() { }

	[Address(RVA = "0x1AABFE8", Offset = "0x1AABFE8", Length = "0xC")]
	[Token(Token = "0x6000073")]
	public Vector3 get_normal() { }

	[Address(RVA = "0x1AABFD4", Offset = "0x1AABFD4", Length = "0xC")]
	[Token(Token = "0x6000071")]
	public Vector3 get_position() { }

	[Address(RVA = "0x1AABFE0", Offset = "0x1AABFE0", Length = "0x8")]
	[Token(Token = "0x6000072")]
	public float get_separation() { }

}

