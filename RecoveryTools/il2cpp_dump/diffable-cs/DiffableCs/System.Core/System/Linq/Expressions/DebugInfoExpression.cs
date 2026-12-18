namespace System.Linq.Expressions;

[DebuggerTypeProxy(typeof(DebugInfoExpressionProxy))]
[Token(Token = "0x2000079")]
public class DebugInfoExpression : Expression
{
	[CompilerGenerated]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000105")]
	private readonly SymbolDocumentInfo <Document>k__BackingField; //Field offset: 0x10

	[Token(Token = "0x17000078")]
	public SymbolDocumentInfo Document
	{
		[Address(RVA = "0x13CB71C", Offset = "0x13CB71C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60002F8")]
		 get { } //Length: 8
	}

	[ExcludeFromCodeCoverage]
	[Token(Token = "0x17000077")]
	public override int EndLine
	{
		[Address(RVA = "0x13CB6F4", Offset = "0x13CB6F4", Length = "0x28")]
		[Token(Token = "0x60002F7")]
		 get { } //Length: 40
	}

	[ExcludeFromCodeCoverage]
	[Token(Token = "0x17000079")]
	public override bool IsClear
	{
		[Address(RVA = "0x13CB724", Offset = "0x13CB724", Length = "0x28")]
		[Token(Token = "0x60002F9")]
		 get { } //Length: 40
	}

	[ExcludeFromCodeCoverage]
	[Token(Token = "0x17000076")]
	public override int StartLine
	{
		[Address(RVA = "0x13CB6CC", Offset = "0x13CB6CC", Length = "0x28")]
		[Token(Token = "0x60002F6")]
		 get { } //Length: 40
	}

	[Address(RVA = "0x13CB71C", Offset = "0x13CB71C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60002F8")]
	public SymbolDocumentInfo get_Document() { }

	[Address(RVA = "0x13CB6F4", Offset = "0x13CB6F4", Length = "0x28")]
	[Token(Token = "0x60002F7")]
	public override int get_EndLine() { }

	[Address(RVA = "0x13CB724", Offset = "0x13CB724", Length = "0x28")]
	[Token(Token = "0x60002F9")]
	public override bool get_IsClear() { }

	[Address(RVA = "0x13CB6CC", Offset = "0x13CB6CC", Length = "0x28")]
	[Token(Token = "0x60002F6")]
	public override int get_StartLine() { }

}

