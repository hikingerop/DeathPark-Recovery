namespace UnityEngine;

[Token(Token = "0x2000003")]
public class Collision
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000007")]
	private ContactPairHeader m_Header; //Field offset: 0x10
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000008")]
	private ContactPair m_Pair; //Field offset: 0x38
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x4000009")]
	private bool m_Flipped; //Field offset: 0x60
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x400000A")]
	private ContactPoint[] m_LegacyContacts; //Field offset: 0x68

	[Token(Token = "0x17000001")]
	internal bool Flipped
	{
		[Address(RVA = "0x1AA7E8C", Offset = "0x1AA7E8C", Length = "0x8")]
		[Token(Token = "0x6000001")]
		internal set { } //Length: 8
	}

	[Address(RVA = "0x1AA7E94", Offset = "0x1AA7E94", Length = "0x34")]
	[Token(Token = "0x6000002")]
	public Collision() { }

	[Address(RVA = "0x1AA7EC8", Offset = "0x1AA7EC8", Length = "0xB8")]
	[Token(Token = "0x6000003")]
	internal Collision(in ContactPairHeader header, in ContactPair pair, bool flipped) { }

	[Address(RVA = "0x1AA80C8", Offset = "0x1AA80C8", Length = "0x30")]
	[Token(Token = "0x6000004")]
	internal void Reuse(in ContactPairHeader header, in ContactPair pair) { }

	[Address(RVA = "0x1AA7E8C", Offset = "0x1AA7E8C", Length = "0x8")]
	[Token(Token = "0x6000001")]
	internal void set_Flipped(bool value) { }

}

