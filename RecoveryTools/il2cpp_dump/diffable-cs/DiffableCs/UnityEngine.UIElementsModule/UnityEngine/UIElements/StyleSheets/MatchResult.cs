namespace UnityEngine.UIElements.StyleSheets;

[Token(Token = "0x20005D5")]
internal struct MatchResult
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4001582")]
	public MatchResultErrorCode errorCode; //Field offset: 0x0
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x4001583")]
	public string errorValue; //Field offset: 0x8

	[Token(Token = "0x17000A81")]
	public bool success
	{
		[Address(RVA = "0x1C08220", Offset = "0x1C08220", Length = "0x10")]
		[Token(Token = "0x600289C")]
		 get { } //Length: 16
	}

	[Address(RVA = "0x1C08220", Offset = "0x1C08220", Length = "0x10")]
	[Token(Token = "0x600289C")]
	public bool get_success() { }

}

