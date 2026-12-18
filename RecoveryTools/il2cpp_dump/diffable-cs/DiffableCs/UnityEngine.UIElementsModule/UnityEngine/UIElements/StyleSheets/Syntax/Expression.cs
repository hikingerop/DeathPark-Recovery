namespace UnityEngine.UIElements.StyleSheets.Syntax;

[Token(Token = "0x20005D9")]
[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
internal class Expression
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400158A")]
	public ExpressionType type; //Field offset: 0x10
	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x400158B")]
	public ExpressionMultiplier multiplier; //Field offset: 0x14
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400158C")]
	public DataType dataType; //Field offset: 0x20
	[FieldOffset(Offset = "0x24")]
	[Token(Token = "0x400158D")]
	public ExpressionCombinator combinator; //Field offset: 0x24
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x400158E")]
	public Expression[] subExpressions; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x400158F")]
	public string keyword; //Field offset: 0x30

	[Address(RVA = "0x1C099FC", Offset = "0x1C099FC", Length = "0x44")]
	[Token(Token = "0x60028D4")]
	public Expression(ExpressionType type) { }

}

