namespace System.Linq.Expressions;

[Token(Token = "0x200007B")]
public sealed class ElementInit : IArgumentProvider
{
	[CompilerGenerated]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000107")]
	private readonly MethodInfo <AddMethod>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000108")]
	private readonly ReadOnlyCollection<Expression> <Arguments>k__BackingField; //Field offset: 0x18

	[Token(Token = "0x1700007C")]
	public MethodInfo AddMethod
	{
		[Address(RVA = "0x13CB7EC", Offset = "0x13CB7EC", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60002FE")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700007E")]
	public override int ArgumentCount
	{
		[Address(RVA = "0x13CB868", Offset = "0x13CB868", Length = "0x50")]
		[Token(Token = "0x6000301")]
		 get { } //Length: 80
	}

	[Token(Token = "0x1700007D")]
	public ReadOnlyCollection<Expression> Arguments
	{
		[Address(RVA = "0x13CB7F4", Offset = "0x13CB7F4", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60002FF")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x13CB7EC", Offset = "0x13CB7EC", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60002FE")]
	public MethodInfo get_AddMethod() { }

	[Address(RVA = "0x13CB868", Offset = "0x13CB868", Length = "0x50")]
	[Token(Token = "0x6000301")]
	public override int get_ArgumentCount() { }

	[Address(RVA = "0x13CB7F4", Offset = "0x13CB7F4", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60002FF")]
	public ReadOnlyCollection<Expression> get_Arguments() { }

	[Address(RVA = "0x13CB7FC", Offset = "0x13CB7FC", Length = "0x6C")]
	[Token(Token = "0x6000300")]
	public override Expression GetArgument(int index) { }

}

