namespace UnityEngine.UIElements;

[Obsolete("BaseUxmlFactory<TCreatedType, TTraits> is deprecated and will be removed. Use UxmlElementAttribute instead.", False)]
[Token(Token = "0x20004B5")]
public abstract class BaseUxmlFactory
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000F61")]
	internal TTraits m_Traits; //Field offset: 0x0

	[Token(Token = "0x17000929")]
	public override string uxmlName
	{
		[Address(RVA = "0xF9F15C", Offset = "0xF9F15C", Length = "0x4C")]
		[Token(Token = "0x60022B2")]
		 get { } //Length: 76
	}

	[Token(Token = "0x1700092A")]
	public override string uxmlNamespace
	{
		[Address(RVA = "0xF9F1A8", Offset = "0xF9F1A8", Length = "0x6C")]
		[Token(Token = "0x60022B3")]
		 get { } //Length: 108
	}

	[Token(Token = "0x1700092B")]
	public override string uxmlQualifiedName
	{
		[Address(RVA = "0xF9F214", Offset = "0xF9F214", Length = "0x50")]
		[Token(Token = "0x60022B4")]
		 get { } //Length: 80
	}

	[Token(Token = "0x1700092C")]
	public override Type uxmlType
	{
		[Address(RVA = "0xF9F264", Offset = "0xF9F264", Length = "0x38")]
		[Token(Token = "0x60022B5")]
		 get { } //Length: 56
	}

	[Address(RVA = "0xF9F11C", Offset = "0xF9F11C", Length = "0x40")]
	[Token(Token = "0x60022B1")]
	protected BaseUxmlFactory`2() { }

	[Address(RVA = "0xF9F29C", Offset = "0xF9F29C", Length = "0x8")]
	[Token(Token = "0x60022B6")]
	public override bool AcceptsAttributeBag(IUxmlAttributes bag, CreationContext cc) { }

	[Address(RVA = "0xF9F15C", Offset = "0xF9F15C", Length = "0x4C")]
	[Token(Token = "0x60022B2")]
	public override string get_uxmlName() { }

	[Address(RVA = "0xF9F1A8", Offset = "0xF9F1A8", Length = "0x6C")]
	[Token(Token = "0x60022B3")]
	public override string get_uxmlNamespace() { }

	[Address(RVA = "0xF9F214", Offset = "0xF9F214", Length = "0x50")]
	[Token(Token = "0x60022B4")]
	public override string get_uxmlQualifiedName() { }

	[Address(RVA = "0xF9F264", Offset = "0xF9F264", Length = "0x38")]
	[Token(Token = "0x60022B5")]
	public override Type get_uxmlType() { }

}

