namespace UnityEngine.UIElements.Layout;

[IsReadOnly]
[Token(Token = "0x2000581")]
internal struct LayoutConfig
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40013C0")]
	private readonly LayoutDataAccess m_Access; //Field offset: 0x0
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40013C1")]
	private readonly LayoutHandle m_Handle; //Field offset: 0x28

	[Token(Token = "0x170009D0")]
	public LayoutHandle Handle
	{
		[Address(RVA = "0x1BED7E4", Offset = "0x1BED7E4", Length = "0x8")]
		[Token(Token = "0x60026EC")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170009D1")]
	public float PointScaleFactor
	{
		[Address(RVA = "0x1BED7EC", Offset = "0x1BED7EC", Length = "0x50")]
		[Token(Token = "0x60026ED")]
		 get { } //Length: 80
	}

	[Token(Token = "0x170009CF")]
	public static LayoutConfig Undefined
	{
		[Address(RVA = "0x1BED7B8", Offset = "0x1BED7B8", Length = "0x10")]
		[Token(Token = "0x60026EA")]
		 get { } //Length: 16
	}

	[Address(RVA = "0x1BED7D0", Offset = "0x1BED7D0", Length = "0x14")]
	[Token(Token = "0x60026EB")]
	internal LayoutConfig(LayoutDataAccess access, LayoutHandle handle) { }

	[Address(RVA = "0x1BED7E4", Offset = "0x1BED7E4", Length = "0x8")]
	[Token(Token = "0x60026EC")]
	public LayoutHandle get_Handle() { }

	[Address(RVA = "0x1BED7EC", Offset = "0x1BED7EC", Length = "0x50")]
	[Token(Token = "0x60026ED")]
	public float get_PointScaleFactor() { }

	[Address(RVA = "0x1BED7B8", Offset = "0x1BED7B8", Length = "0x10")]
	[Token(Token = "0x60026EA")]
	public static LayoutConfig get_Undefined() { }

}

