namespace System.Reflection;

[ComVisible(True)]
[Token(Token = "0x20004E6")]
public class ExceptionHandlingClause
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40013AC")]
	internal Type catch_type; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40013AD")]
	internal int filter_offset; //Field offset: 0x18
	[FieldOffset(Offset = "0x1C")]
	[Token(Token = "0x40013AE")]
	internal ExceptionHandlingClauseOptions flags; //Field offset: 0x1C
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40013AF")]
	internal int try_offset; //Field offset: 0x20
	[FieldOffset(Offset = "0x24")]
	[Token(Token = "0x40013B0")]
	internal int try_length; //Field offset: 0x24
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40013B1")]
	internal int handler_offset; //Field offset: 0x28
	[FieldOffset(Offset = "0x2C")]
	[Token(Token = "0x40013B2")]
	internal int handler_length; //Field offset: 0x2C

	[Address(RVA = "0x11EF608", Offset = "0x11EF608", Length = "0x8")]
	[Token(Token = "0x600234E")]
	protected ExceptionHandlingClause() { }

	[Address(RVA = "0x11EF610", Offset = "0x11EF610", Length = "0x2A4")]
	[Token(Token = "0x600234F")]
	public virtual string ToString() { }

}

