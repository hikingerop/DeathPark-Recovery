namespace System.Linq.Expressions;

[DebuggerTypeProxy(typeof(CatchBlockProxy))]
[Token(Token = "0x2000070")]
public sealed class CatchBlock
{
	[CompilerGenerated]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40000F6")]
	private readonly ParameterExpression <Variable>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40000F7")]
	private readonly Type <Test>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40000F8")]
	private readonly Expression <Body>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40000F9")]
	private readonly Expression <Filter>k__BackingField; //Field offset: 0x28

	[Token(Token = "0x1700006A")]
	public Expression Body
	{
		[Address(RVA = "0x13CAE78", Offset = "0x13CAE78", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60002DA")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700006B")]
	public Expression Filter
	{
		[Address(RVA = "0x13CAE80", Offset = "0x13CAE80", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60002DB")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000069")]
	public Type Test
	{
		[Address(RVA = "0x13CAE70", Offset = "0x13CAE70", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60002D9")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000068")]
	public ParameterExpression Variable
	{
		[Address(RVA = "0x13CAE68", Offset = "0x13CAE68", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60002D8")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x13CAE28", Offset = "0x13CAE28", Length = "0x40")]
	[Token(Token = "0x60002D7")]
	internal CatchBlock(Type test, ParameterExpression variable, Expression body, Expression filter) { }

	[Address(RVA = "0x13CAE78", Offset = "0x13CAE78", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60002DA")]
	public Expression get_Body() { }

	[Address(RVA = "0x13CAE80", Offset = "0x13CAE80", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60002DB")]
	public Expression get_Filter() { }

	[Address(RVA = "0x13CAE70", Offset = "0x13CAE70", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60002D9")]
	public Type get_Test() { }

	[Address(RVA = "0x13CAE68", Offset = "0x13CAE68", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60002D8")]
	public ParameterExpression get_Variable() { }

	[Address(RVA = "0x13CAE88", Offset = "0x13CAE88", Length = "0x4")]
	[Token(Token = "0x60002DC")]
	public virtual string ToString() { }

	[Address(RVA = "0x13CAF08", Offset = "0x13CAF08", Length = "0xB4")]
	[Token(Token = "0x60002DD")]
	public CatchBlock Update(ParameterExpression variable, Expression filter, Expression body) { }

}

