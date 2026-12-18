namespace System.Xml;

[Token(Token = "0x200001C")]
internal class CharEntityEncoderFallback : EncoderFallback
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40000D6")]
	private CharEntityEncoderFallbackBuffer fallbackBuffer; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40000D7")]
	private Int32[] textContentMarks; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40000D8")]
	private int endMarkPos; //Field offset: 0x20
	[FieldOffset(Offset = "0x24")]
	[Token(Token = "0x40000D9")]
	private int curMarkPos; //Field offset: 0x24
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40000DA")]
	private int startOffset; //Field offset: 0x28

	[Token(Token = "0x17000013")]
	public virtual int MaxCharCount
	{
		[Address(RVA = "0x153FDD4", Offset = "0x153FDD4", Length = "0x8")]
		[Token(Token = "0x60000E6")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000014")]
	internal int StartOffset
	{
		[Address(RVA = "0x153FDDC", Offset = "0x153FDDC", Length = "0x8")]
		[Token(Token = "0x60000E7")]
		internal set { } //Length: 8
	}

	[Address(RVA = "0x153FCFC", Offset = "0x153FCFC", Length = "0x8")]
	[Token(Token = "0x60000E4")]
	internal CharEntityEncoderFallback() { }

	[Address(RVA = "0x153FDF0", Offset = "0x153FDF0", Length = "0x80")]
	[Token(Token = "0x60000E9")]
	internal bool CanReplaceAt(int index) { }

	[Address(RVA = "0x153FD04", Offset = "0x153FD04", Length = "0x88")]
	[Token(Token = "0x60000E5")]
	public virtual EncoderFallbackBuffer CreateFallbackBuffer() { }

	[Address(RVA = "0x153FDD4", Offset = "0x153FDD4", Length = "0x8")]
	[Token(Token = "0x60000E6")]
	public virtual int get_MaxCharCount() { }

	[Address(RVA = "0x153FDE4", Offset = "0x153FDE4", Length = "0xC")]
	[Token(Token = "0x60000E8")]
	internal void Reset(Int32[] textContentMarks, int endMarkPos) { }

	[Address(RVA = "0x153FDDC", Offset = "0x153FDDC", Length = "0x8")]
	[Token(Token = "0x60000E7")]
	internal void set_StartOffset(int value) { }

}

