namespace System.Linq.Expressions;

[DebuggerTypeProxy(typeof(ParameterExpressionProxy))]
[Token(Token = "0x20000B5")]
public class ParameterExpression : Expression
{
	[CompilerGenerated]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40001BD")]
	private readonly string <Name>k__BackingField; //Field offset: 0x10

	[Token(Token = "0x170000DD")]
	public bool IsByRef
	{
		[Address(RVA = "0x13D2728", Offset = "0x13D2728", Length = "0xC")]
		[Token(Token = "0x60004A9")]
		 get { } //Length: 12
	}

	[Token(Token = "0x170000DC")]
	public string Name
	{
		[Address(RVA = "0x13D9120", Offset = "0x13D9120", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60004A8")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170000DB")]
	public virtual ExpressionType NodeType
	{
		[Address(RVA = "0x13D9118", Offset = "0x13D9118", Length = "0x8")]
		[Token(Token = "0x60004A7")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170000DA")]
	public virtual Type Type
	{
		[Address(RVA = "0x13D90E8", Offset = "0x13D90E8", Length = "0x30")]
		[Token(Token = "0x60004A6")]
		 get { } //Length: 48
	}

	[Address(RVA = "0x13D8AB4", Offset = "0x13D8AB4", Length = "0x6C")]
	[Token(Token = "0x60004A4")]
	internal ParameterExpression(string name) { }

	[Address(RVA = "0x13D9130", Offset = "0x13D9130", Length = "0x28")]
	[Token(Token = "0x60004AB")]
	protected private virtual Expression Accept(ExpressionVisitor visitor) { }

	[Address(RVA = "0x13D2728", Offset = "0x13D2728", Length = "0xC")]
	[Token(Token = "0x60004A9")]
	public bool get_IsByRef() { }

	[Address(RVA = "0x13D9120", Offset = "0x13D9120", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60004A8")]
	public string get_Name() { }

	[Address(RVA = "0x13D9118", Offset = "0x13D9118", Length = "0x8")]
	[Token(Token = "0x60004A7")]
	public virtual ExpressionType get_NodeType() { }

	[Address(RVA = "0x13D90E8", Offset = "0x13D90E8", Length = "0x30")]
	[Token(Token = "0x60004A6")]
	public virtual Type get_Type() { }

	[Address(RVA = "0x13D9128", Offset = "0x13D9128", Length = "0x8")]
	[Token(Token = "0x60004AA")]
	internal override bool GetIsByRef() { }

	[Address(RVA = "0x13D8B20", Offset = "0x13D8B20", Length = "0x578")]
	[Token(Token = "0x60004A5")]
	internal static ParameterExpression Make(Type type, string name, bool isByRef) { }

}

