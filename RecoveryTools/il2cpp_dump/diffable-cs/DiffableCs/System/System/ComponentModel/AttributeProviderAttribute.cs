namespace System.ComponentModel;

[AttributeUsage(AttributeTargets::Property (128))]
[Token(Token = "0x200010C")]
public class AttributeProviderAttribute : Attribute
{
	[CompilerGenerated]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40004C1")]
	private readonly string <TypeName>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40004C2")]
	private readonly string <PropertyName>k__BackingField; //Field offset: 0x18

	[Token(Token = "0x17000147")]
	public string PropertyName
	{
		[Address(RVA = "0x1714E14", Offset = "0x1714E14", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600065C")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000146")]
	public string TypeName
	{
		[Address(RVA = "0x1714E0C", Offset = "0x1714E0C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600065B")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x1714E14", Offset = "0x1714E14", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600065C")]
	public string get_PropertyName() { }

	[Address(RVA = "0x1714E0C", Offset = "0x1714E0C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600065B")]
	public string get_TypeName() { }

}

