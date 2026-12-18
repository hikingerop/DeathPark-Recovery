namespace System.Linq.Expressions;

[DebuggerTypeProxy(typeof(SwitchCaseProxy))]
[Token(Token = "0x20000BD")]
public sealed class SwitchCase
{
	[CompilerGenerated]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40001C3")]
	private readonly ReadOnlyCollection<Expression> <TestValues>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40001C4")]
	private readonly Expression <Body>k__BackingField; //Field offset: 0x18

	[Token(Token = "0x1700011C")]
	public Expression Body
	{
		[Address(RVA = "0x13D91E0", Offset = "0x13D91E0", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000533")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700011B")]
	public ReadOnlyCollection<Expression> TestValues
	{
		[Address(RVA = "0x13D91D8", Offset = "0x13D91D8", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000532")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x13D91E0", Offset = "0x13D91E0", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000533")]
	public Expression get_Body() { }

	[Address(RVA = "0x13D91D8", Offset = "0x13D91D8", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000532")]
	public ReadOnlyCollection<Expression> get_TestValues() { }

}

