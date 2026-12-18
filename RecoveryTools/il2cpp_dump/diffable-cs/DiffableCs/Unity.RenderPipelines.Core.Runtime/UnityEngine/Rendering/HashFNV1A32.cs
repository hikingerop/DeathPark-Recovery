namespace UnityEngine.Rendering;

[IsByRefLike]
[Obsolete("Types with embedded references are not supported in this version of your compiler.", True)]
[Token(Token = "0x20001D0")]
internal struct HashFNV1A32
{
	[Token(Token = "0x40008F9")]
	private const uint k_Prime = 16777619; //Field offset: 0x0
	[Token(Token = "0x40008FA")]
	private const uint k_OffsetBasis = 2166136261; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40008FB")]
	private uint m_Hash; //Field offset: 0x0

	[Token(Token = "0x170001BD")]
	public int value
	{
		[Address(RVA = "0x1951FF4", Offset = "0x1951FF4", Length = "0x8")]
		[Token(Token = "0x6000D79")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x1951CD8", Offset = "0x1951CD8", Length = "0x20")]
	[Token(Token = "0x6000D6E")]
	public void Append(in int input) { }

	[Address(RVA = "0x1951CF8", Offset = "0x1951CF8", Length = "0x20")]
	[Token(Token = "0x6000D6F")]
	public void Append(in uint input) { }

	[Address(RVA = "0x1951D18", Offset = "0x1951D18", Length = "0x28")]
	[Token(Token = "0x6000D70")]
	public void Append(in bool input) { }

	[Address(RVA = "0x1951D40", Offset = "0x1951D40", Length = "0x3C")]
	[Token(Token = "0x6000D71")]
	public void Append(in float input) { }

	[Address(RVA = "0x1951D7C", Offset = "0x1951D7C", Length = "0x38")]
	[Token(Token = "0x6000D72")]
	public void Append(in double input) { }

	[Address(RVA = "0x1951DB4", Offset = "0x1951DB4", Length = "0x64")]
	[Token(Token = "0x6000D73")]
	public void Append(in Vector2 input) { }

	[Address(RVA = "0x1951E18", Offset = "0x1951E18", Length = "0x88")]
	[Token(Token = "0x6000D74")]
	public void Append(in Vector3 input) { }

	[Address(RVA = "0x1951EA0", Offset = "0x1951EA0", Length = "0x9C")]
	[Token(Token = "0x6000D75")]
	public void Append(in Vector4 input) { }

	[Address(RVA = "0xF29870", Offset = "0xF29870", Length = "0x108")]
	[Token(Token = "0x6000D76")]
	public void Append(T input) { }

	[Address(RVA = "0x1951F3C", Offset = "0x1951F3C", Length = "0x70")]
	[Token(Token = "0x6000D77")]
	public void Append(Delegate del) { }

	[Address(RVA = "0x1951CCC", Offset = "0x1951CCC", Length = "0xC")]
	[Token(Token = "0x6000D6D")]
	public static HashFNV1A32 Create() { }

	[Address(RVA = "0x1951FF4", Offset = "0x1951FF4", Length = "0x8")]
	[Token(Token = "0x6000D79")]
	public int get_value() { }

	[Address(RVA = "0x1951FAC", Offset = "0x1951FAC", Length = "0x48")]
	[Token(Token = "0x6000D78")]
	internal static int GetFuncHashCode(Delegate del) { }

	[Address(RVA = "0x1951FFC", Offset = "0x1951FFC", Length = "0x8")]
	[Token(Token = "0x6000D7A")]
	public virtual int GetHashCode() { }

}

