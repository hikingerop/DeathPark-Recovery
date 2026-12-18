namespace UnityEngine;

[Token(Token = "0x20000AC")]
[UsedByNativeCode]
public struct BoundsInt : IEquatable<BoundsInt>, IFormattable
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000208")]
	private Vector3Int m_Position; //Field offset: 0x0
	[FieldOffset(Offset = "0xC")]
	[Token(Token = "0x4000209")]
	private Vector3Int m_Size; //Field offset: 0xC

	[Token(Token = "0x17000081")]
	public Vector3Int position
	{
		[Address(RVA = "0x19FDCB4", Offset = "0x19FDCB4", Length = "0x10")]
		[Token(Token = "0x60002D0")]
		 get { } //Length: 16
		[Address(RVA = "0x19FDCC4", Offset = "0x19FDCC4", Length = "0xC")]
		[Token(Token = "0x60002D1")]
		 set { } //Length: 12
	}

	[Token(Token = "0x17000082")]
	public Vector3Int size
	{
		[Address(RVA = "0x19FDCD0", Offset = "0x19FDCD0", Length = "0x10")]
		[Token(Token = "0x60002D2")]
		 get { } //Length: 16
		[Address(RVA = "0x19FDCE0", Offset = "0x19FDCE0", Length = "0xC")]
		[Token(Token = "0x60002D3")]
		 set { } //Length: 12
	}

	[Address(RVA = "0x19FDCEC", Offset = "0x19FDCEC", Length = "0x14")]
	[Token(Token = "0x60002D4")]
	public BoundsInt(Vector3Int position, Vector3Int size) { }

	[Address(RVA = "0x19FDE6C", Offset = "0x19FDE6C", Length = "0xC8")]
	[Token(Token = "0x60002D7")]
	public virtual bool Equals(object other) { }

	[Address(RVA = "0x19FDF34", Offset = "0x19FDF34", Length = "0x6C")]
	[Token(Token = "0x60002D8")]
	public override bool Equals(BoundsInt other) { }

	[Address(RVA = "0x19FDCB4", Offset = "0x19FDCB4", Length = "0x10")]
	[Token(Token = "0x60002D0")]
	public Vector3Int get_position() { }

	[Address(RVA = "0x19FDCD0", Offset = "0x19FDCD0", Length = "0x10")]
	[Token(Token = "0x60002D2")]
	public Vector3Int get_size() { }

	[Address(RVA = "0x19FDFA0", Offset = "0x19FDFA0", Length = "0xD4")]
	[Token(Token = "0x60002D9")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x19FDCC4", Offset = "0x19FDCC4", Length = "0xC")]
	[Token(Token = "0x60002D1")]
	public void set_position(Vector3Int value) { }

	[Address(RVA = "0x19FDCE0", Offset = "0x19FDCE0", Length = "0xC")]
	[Token(Token = "0x60002D3")]
	public void set_size(Vector3Int value) { }

	[Address(RVA = "0x19FDD00", Offset = "0x19FDD00", Length = "0x10")]
	[Token(Token = "0x60002D5")]
	public virtual string ToString() { }

	[Address(RVA = "0x19FDD10", Offset = "0x19FDD10", Length = "0x15C")]
	[Token(Token = "0x60002D6")]
	public override string ToString(string format, IFormatProvider formatProvider) { }

}

