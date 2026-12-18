namespace UnityEngine.UIElements.Layout;

[Token(Token = "0x2000599")]
internal struct LayoutConfigData
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4001408")]
	public float PointScaleFactor; //Field offset: 0x0
	[FieldOffset(Offset = "0x4")]
	[Token(Token = "0x4001409")]
	public bool ShouldLog; //Field offset: 0x4

	[Token(Token = "0x17000A1C")]
	public static LayoutConfigData Default
	{
		[Address(RVA = "0x1BEE840", Offset = "0x1BEE840", Length = "0x8")]
		[Token(Token = "0x6002786")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x1BEE840", Offset = "0x1BEE840", Length = "0x8")]
	[Token(Token = "0x6002786")]
	public static LayoutConfigData get_Default() { }

}

