namespace UnityEngine.UIElements.Layout;

[Token(Token = "0x20005B9")]
internal struct LayoutState
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40014B3")]
	public IntPtr measureFunctionCallback; //Field offset: 0x0
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x40014B4")]
	public IntPtr baselineFunctionCallback; //Field offset: 0x8
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40014B5")]
	public IntPtr unusedExceptionPointer; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40014B6")]
	public uint depth; //Field offset: 0x18
	[FieldOffset(Offset = "0x1C")]
	[Token(Token = "0x40014B7")]
	public uint currentGenerationCount; //Field offset: 0x1C
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40014B8")]
	public bool error; //Field offset: 0x20

	[Token(Token = "0x17000A28")]
	public static LayoutState Default
	{
		[Address(RVA = "0x1BF38F0", Offset = "0x1BF38F0", Length = "0x68")]
		[Token(Token = "0x60027C9")]
		 get { } //Length: 104
	}

	[Address(RVA = "0x1BF38F0", Offset = "0x1BF38F0", Length = "0x68")]
	[Token(Token = "0x60027C9")]
	public static LayoutState get_Default() { }

}

