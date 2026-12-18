namespace UnityEngine.UIElements.UIR;

[Token(Token = "0x2000562")]
internal struct BMPAlloc
{
	[Token(Token = "0x40012E2")]
	public static readonly BMPAlloc Invalid; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40012E3")]
	public int page; //Field offset: 0x0
	[FieldOffset(Offset = "0x4")]
	[Token(Token = "0x40012E4")]
	public ushort pageLine; //Field offset: 0x4
	[FieldOffset(Offset = "0x6")]
	[Token(Token = "0x40012E5")]
	public byte bitIndex; //Field offset: 0x6
	[FieldOffset(Offset = "0x7")]
	[Token(Token = "0x40012E6")]
	public OwnedState ownedState; //Field offset: 0x7

	[Address(RVA = "0x1BE3DD4", Offset = "0x1BE3DD4", Length = "0x4C")]
	[Token(Token = "0x6002645")]
	private static BMPAlloc() { }

	[Address(RVA = "0x1BDC3EC", Offset = "0x1BDC3EC", Length = "0x38")]
	[Token(Token = "0x6002642")]
	public bool Equals(BMPAlloc other) { }

	[Address(RVA = "0x1BDD4F0", Offset = "0x1BDD4F0", Length = "0x10")]
	[Token(Token = "0x6002643")]
	public bool IsValid() { }

	[Address(RVA = "0x1BE3D1C", Offset = "0x1BE3D1C", Length = "0xB8")]
	[Token(Token = "0x6002644")]
	public virtual string ToString() { }

}

