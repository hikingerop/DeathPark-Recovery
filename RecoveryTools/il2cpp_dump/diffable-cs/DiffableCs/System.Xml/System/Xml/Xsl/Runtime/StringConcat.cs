namespace System.Xml.Xsl.Runtime;

[EditorBrowsable(EditorBrowsableState::Never (1))]
[Token(Token = "0x2000148")]
public struct StringConcat
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40006F3")]
	private string s1; //Field offset: 0x0
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x40006F4")]
	private string s2; //Field offset: 0x8
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40006F5")]
	private string s3; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40006F6")]
	private string s4; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40006F7")]
	private string delimiter; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40006F8")]
	private List<String> strList; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x40006F9")]
	private int idxStr; //Field offset: 0x30

	[Token(Token = "0x170003B0")]
	internal int Count
	{
		[Address(RVA = "0x168B0A8", Offset = "0x168B0A8", Length = "0x8")]
		[Token(Token = "0x6000E42")]
		internal get { } //Length: 8
	}

	[Address(RVA = "0x168B09C", Offset = "0x168B09C", Length = "0xC")]
	[Token(Token = "0x6000E41")]
	public void Clear() { }

	[Address(RVA = "0x168B1A4", Offset = "0x168B1A4", Length = "0x180")]
	[Token(Token = "0x6000E44")]
	internal void ConcatNoDelimiter(string s) { }

	[Address(RVA = "0x168B0A8", Offset = "0x168B0A8", Length = "0x8")]
	[Token(Token = "0x6000E42")]
	internal int get_Count() { }

	[Address(RVA = "0x168B0B0", Offset = "0x168B0B0", Length = "0xF4")]
	[Token(Token = "0x6000E43")]
	public string GetResult() { }

}

