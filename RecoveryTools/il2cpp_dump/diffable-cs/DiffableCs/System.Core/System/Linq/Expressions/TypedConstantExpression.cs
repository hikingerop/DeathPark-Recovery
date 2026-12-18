namespace System.Linq.Expressions;

[Token(Token = "0x2000078")]
internal class TypedConstantExpression : ConstantExpression
{
	[CompilerGenerated]
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000104")]
	private readonly Type <Type>k__BackingField; //Field offset: 0x18

	[Token(Token = "0x17000075")]
	public virtual Type Type
	{
		[Address(RVA = "0x13CB6C4", Offset = "0x13CB6C4", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60002F5")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x13CB6A0", Offset = "0x13CB6A0", Length = "0x24")]
	[Token(Token = "0x60002F4")]
	internal TypedConstantExpression(object value, Type type) { }

	[Address(RVA = "0x13CB6C4", Offset = "0x13CB6C4", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60002F5")]
	public virtual Type get_Type() { }

}

