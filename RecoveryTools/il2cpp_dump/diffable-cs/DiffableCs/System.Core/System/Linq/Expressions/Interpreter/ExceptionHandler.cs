namespace System.Linq.Expressions.Interpreter;

[Token(Token = "0x200018A")]
internal sealed class ExceptionHandler
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000334")]
	private readonly Type _exceptionType; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000335")]
	public readonly int LabelIndex; //Field offset: 0x18
	[FieldOffset(Offset = "0x1C")]
	[Token(Token = "0x4000336")]
	public readonly int HandlerStartIndex; //Field offset: 0x1C
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000337")]
	public readonly int HandlerEndIndex; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000338")]
	public readonly ExceptionFilter Filter; //Field offset: 0x28

	[Address(RVA = "0x13F2FA8", Offset = "0x13F2FA8", Length = "0x54")]
	[Token(Token = "0x600083B")]
	internal ExceptionHandler(int labelIndex, int handlerStartIndex, int handlerEndIndex, Type exceptionType, ExceptionFilter filter) { }

	[Address(RVA = "0x13F2FFC", Offset = "0x13F2FFC", Length = "0x20")]
	[Token(Token = "0x600083C")]
	public bool Matches(Type exceptionType) { }

	[Address(RVA = "0x13F301C", Offset = "0x13F301C", Length = "0xF0")]
	[Token(Token = "0x600083D")]
	public virtual string ToString() { }

}

