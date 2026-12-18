namespace System.Net;

[Token(Token = "0x20001D7")]
internal class ResponseDescription
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40006E4")]
	internal bool Multiline; //Field offset: 0x10
	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x40006E5")]
	internal int Status; //Field offset: 0x14
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40006E6")]
	internal string StatusDescription; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40006E7")]
	internal StringBuilder StatusBuffer; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40006E8")]
	internal string StatusCodeString; //Field offset: 0x28

	[Token(Token = "0x17000279")]
	internal bool InvalidStatusCode
	{
		[Address(RVA = "0x17527D4", Offset = "0x17527D4", Length = "0x14")]
		[Token(Token = "0x6000C41")]
		internal get { } //Length: 20
	}

	[Token(Token = "0x17000278")]
	internal bool PermanentFailure
	{
		[Address(RVA = "0x17527C0", Offset = "0x17527C0", Length = "0x14")]
		[Token(Token = "0x6000C40")]
		internal get { } //Length: 20
	}

	[Token(Token = "0x17000276")]
	internal bool PositiveCompletion
	{
		[Address(RVA = "0x1752798", Offset = "0x1752798", Length = "0x14")]
		[Token(Token = "0x6000C3E")]
		internal get { } //Length: 20
	}

	[Token(Token = "0x17000275")]
	internal bool PositiveIntermediate
	{
		[Address(RVA = "0x1752784", Offset = "0x1752784", Length = "0x14")]
		[Token(Token = "0x6000C3D")]
		internal get { } //Length: 20
	}

	[Token(Token = "0x17000277")]
	internal bool TransientFailure
	{
		[Address(RVA = "0x17527AC", Offset = "0x17527AC", Length = "0x14")]
		[Token(Token = "0x6000C3F")]
		internal get { } //Length: 20
	}

	[Address(RVA = "0x17527E8", Offset = "0x17527E8", Length = "0x68")]
	[Token(Token = "0x6000C42")]
	public ResponseDescription() { }

	[Address(RVA = "0x17527D4", Offset = "0x17527D4", Length = "0x14")]
	[Token(Token = "0x6000C41")]
	internal bool get_InvalidStatusCode() { }

	[Address(RVA = "0x17527C0", Offset = "0x17527C0", Length = "0x14")]
	[Token(Token = "0x6000C40")]
	internal bool get_PermanentFailure() { }

	[Address(RVA = "0x1752798", Offset = "0x1752798", Length = "0x14")]
	[Token(Token = "0x6000C3E")]
	internal bool get_PositiveCompletion() { }

	[Address(RVA = "0x1752784", Offset = "0x1752784", Length = "0x14")]
	[Token(Token = "0x6000C3D")]
	internal bool get_PositiveIntermediate() { }

	[Address(RVA = "0x17527AC", Offset = "0x17527AC", Length = "0x14")]
	[Token(Token = "0x6000C3F")]
	internal bool get_TransientFailure() { }

}

