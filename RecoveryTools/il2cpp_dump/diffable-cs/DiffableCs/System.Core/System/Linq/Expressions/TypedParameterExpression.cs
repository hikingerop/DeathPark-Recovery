namespace System.Linq.Expressions;

[Token(Token = "0x20000B7")]
internal class TypedParameterExpression : ParameterExpression
{
	[CompilerGenerated]
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40001BE")]
	private readonly Type <Type>k__BackingField; //Field offset: 0x18

	[Token(Token = "0x170000DE")]
	public virtual Type Type
	{
		[Address(RVA = "0x13D9160", Offset = "0x13D9160", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60004AF")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x13D90C0", Offset = "0x13D90C0", Length = "0x28")]
	[Token(Token = "0x60004AE")]
	internal TypedParameterExpression(Type type, string name) { }

	[Address(RVA = "0x13D9160", Offset = "0x13D9160", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60004AF")]
	public virtual Type get_Type() { }

}

