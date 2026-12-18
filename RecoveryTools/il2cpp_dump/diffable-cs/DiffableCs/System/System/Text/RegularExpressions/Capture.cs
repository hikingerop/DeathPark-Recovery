namespace System.Text.RegularExpressions;

[Token(Token = "0x2000099")]
public class Capture
{
	[CompilerGenerated]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000266")]
	private int <Index>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x4000267")]
	private int <Length>k__BackingField; //Field offset: 0x14
	[CompilerGenerated]
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000268")]
	private string <Text>k__BackingField; //Field offset: 0x18

	[Token(Token = "0x17000086")]
	public int Index
	{
		[Address(RVA = "0x16E46FC", Offset = "0x16E46FC", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60002A6")]
		 get { } //Length: 8
		[Address(RVA = "0x16E4704", Offset = "0x16E4704", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60002A7")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000087")]
	public int Length
	{
		[Address(RVA = "0x16E470C", Offset = "0x16E470C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60002A8")]
		 get { } //Length: 8
		[Address(RVA = "0x16E4714", Offset = "0x16E4714", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60002A9")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000088")]
	internal string Text
	{
		[Address(RVA = "0x16E471C", Offset = "0x16E471C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60002AA")]
		internal get { } //Length: 8
		[Address(RVA = "0x16E4724", Offset = "0x16E4724", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60002AB")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000089")]
	public string Value
	{
		[Address(RVA = "0x16E472C", Offset = "0x16E472C", Length = "0x20")]
		[Token(Token = "0x60002AC")]
		 get { } //Length: 32
	}

	[Address(RVA = "0x16E46C0", Offset = "0x16E46C0", Length = "0x3C")]
	[Token(Token = "0x60002A5")]
	internal Capture(string text, int index, int length) { }

	[Address(RVA = "0x16E4870", Offset = "0x16E4870", Length = "0x38")]
	[Token(Token = "0x60002B0")]
	internal Capture() { }

	[Address(RVA = "0x16E46FC", Offset = "0x16E46FC", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60002A6")]
	public int get_Index() { }

	[Address(RVA = "0x16E470C", Offset = "0x16E470C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60002A8")]
	public int get_Length() { }

	[Address(RVA = "0x16E471C", Offset = "0x16E471C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60002AA")]
	internal string get_Text() { }

	[Address(RVA = "0x16E472C", Offset = "0x16E472C", Length = "0x20")]
	[Token(Token = "0x60002AC")]
	public string get_Value() { }

	[Address(RVA = "0x16E4750", Offset = "0x16E4750", Length = "0x88")]
	[Token(Token = "0x60002AE")]
	internal ReadOnlySpan<Char> GetLeftSubstring() { }

	[Address(RVA = "0x16E47D8", Offset = "0x16E47D8", Length = "0x98")]
	[Token(Token = "0x60002AF")]
	internal ReadOnlySpan<Char> GetRightSubstring() { }

	[Address(RVA = "0x16E4704", Offset = "0x16E4704", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60002A7")]
	 void set_Index(int value) { }

	[Address(RVA = "0x16E4714", Offset = "0x16E4714", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60002A9")]
	 void set_Length(int value) { }

	[Address(RVA = "0x16E4724", Offset = "0x16E4724", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60002AB")]
	 void set_Text(string value) { }

	[Address(RVA = "0x16E474C", Offset = "0x16E474C", Length = "0x4")]
	[Token(Token = "0x60002AD")]
	public virtual string ToString() { }

}

