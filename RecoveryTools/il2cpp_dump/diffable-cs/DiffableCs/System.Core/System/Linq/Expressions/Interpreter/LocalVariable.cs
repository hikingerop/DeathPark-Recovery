namespace System.Linq.Expressions.Interpreter;

[Token(Token = "0x20001B4")]
internal sealed class LocalVariable
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000379")]
	public readonly int Index; //Field offset: 0x10
	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x400037A")]
	private int _flags; //Field offset: 0x14

	[Token(Token = "0x170001F3")]
	public bool InClosure
	{
		[Address(RVA = "0x1400C64", Offset = "0x1400C64", Length = "0xC")]
		[Token(Token = "0x6000979")]
		 get { } //Length: 12
	}

	[Token(Token = "0x170001F2")]
	public bool IsBoxed
	{
		[Address(RVA = "0x1400C70", Offset = "0x1400C70", Length = "0xC")]
		[Token(Token = "0x6000977")]
		 get { } //Length: 12
		[Address(RVA = "0x1406304", Offset = "0x1406304", Length = "0x10")]
		[Token(Token = "0x6000978")]
		 set { } //Length: 16
	}

	[Address(RVA = "0x1406314", Offset = "0x1406314", Length = "0x38")]
	[Token(Token = "0x600097A")]
	internal LocalVariable(int index, bool closure) { }

	[Address(RVA = "0x1400C64", Offset = "0x1400C64", Length = "0xC")]
	[Token(Token = "0x6000979")]
	public bool get_InClosure() { }

	[Address(RVA = "0x1400C70", Offset = "0x1400C70", Length = "0xC")]
	[Token(Token = "0x6000977")]
	public bool get_IsBoxed() { }

	[Address(RVA = "0x1406304", Offset = "0x1406304", Length = "0x10")]
	[Token(Token = "0x6000978")]
	public void set_IsBoxed(bool value) { }

	[Address(RVA = "0x140634C", Offset = "0x140634C", Length = "0xF4")]
	[Token(Token = "0x600097B")]
	public virtual string ToString() { }

}

