namespace System.Dynamic;

[Token(Token = "0x200025F")]
public abstract class ConvertBinder : DynamicMetaObjectBinder
{
	[CompilerGenerated]
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000440")]
	private readonly Type <Type>k__BackingField; //Field offset: 0x18

	[Token(Token = "0x17000259")]
	public Type Type
	{
		[Address(RVA = "0x1416F14", Offset = "0x1416F14", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000B9C")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x1416F2C", Offset = "0x1416F2C", Length = "0xB0")]
	[Token(Token = "0x6000B9F")]
	public virtual DynamicMetaObject Bind(DynamicMetaObject target, DynamicMetaObject[] args) { }

	[Address(RVA = "0x1416F1C", Offset = "0x1416F1C", Length = "0x10")]
	[Token(Token = "0x6000B9D")]
	public DynamicMetaObject FallbackConvert(DynamicMetaObject target) { }

	[Token(Token = "0x6000B9E")]
	public abstract DynamicMetaObject FallbackConvert(DynamicMetaObject target, DynamicMetaObject errorSuggestion) { }

	[Address(RVA = "0x1416F14", Offset = "0x1416F14", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000B9C")]
	public Type get_Type() { }

}

