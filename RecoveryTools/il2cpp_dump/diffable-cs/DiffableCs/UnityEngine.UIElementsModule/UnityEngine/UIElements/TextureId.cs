namespace UnityEngine.UIElements;

[Token(Token = "0x20002B6")]
internal struct TextureId
{
	[Token(Token = "0x4000AF3")]
	public static readonly TextureId invalid; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000AF2")]
	private readonly int m_Index; //Field offset: 0x0

	[Token(Token = "0x1700039C")]
	public int index
	{
		[Address(RVA = "0x1CC6FD0", Offset = "0x1CC6FD0", Length = "0xC")]
		[Token(Token = "0x60012ED")]
		 get { } //Length: 12
	}

	[Address(RVA = "0x1CC7158", Offset = "0x1CC7158", Length = "0x48")]
	[Token(Token = "0x60012F3")]
	private static TextureId() { }

	[Address(RVA = "0x1CC6FC4", Offset = "0x1CC6FC4", Length = "0xC")]
	[Token(Token = "0x60012EC")]
	public TextureId(int index) { }

	[Address(RVA = "0x1CC6FDC", Offset = "0x1CC6FDC", Length = "0x5C")]
	[Token(Token = "0x60012EE")]
	public float ConvertToGpu() { }

	[Address(RVA = "0x1CC7038", Offset = "0x1CC7038", Length = "0xA8")]
	[Token(Token = "0x60012EF")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0x1CC6FD0", Offset = "0x1CC6FD0", Length = "0xC")]
	[Token(Token = "0x60012ED")]
	public int get_index() { }

	[Address(RVA = "0x1CC70E0", Offset = "0x1CC70E0", Length = "0x8")]
	[Token(Token = "0x60012F0")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x1CC70E8", Offset = "0x1CC70E8", Length = "0xC")]
	[Token(Token = "0x60012F1")]
	public static bool op_Equality(TextureId left, TextureId right) { }

	[Address(RVA = "0x1CC70F4", Offset = "0x1CC70F4", Length = "0x64")]
	[Token(Token = "0x60012F2")]
	public static bool op_Inequality(TextureId left, TextureId right) { }

}

