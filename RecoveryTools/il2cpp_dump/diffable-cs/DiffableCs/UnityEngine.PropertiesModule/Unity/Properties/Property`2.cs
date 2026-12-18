namespace Unity.Properties;

[Token(Token = "0x2000018")]
public abstract class Property : IProperty<TContainer>, IProperty, IPropertyAccept<TContainer>, IAttributes
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000023")]
	private List<Attribute> m_Attributes; //Field offset: 0x0

	[Token(Token = "0x1700000B")]
	public abstract bool IsReadOnly
	{
		[Token(Token = "0x6000034")]
		 get { } //Length: 0
	}

	[Token(Token = "0x1700000A")]
	public abstract string Name
	{
		[Token(Token = "0x6000033")]
		 get { } //Length: 0
	}

	[Token(Token = "0x17000009")]
	private override List<Attribute> Unity.Properties.Internal.IAttributes.Attributes
	{
		[Address(RVA = "0x1035620", Offset = "0x1035620", Length = "0x8")]
		[Token(Token = "0x6000031")]
		private get { } //Length: 8
		[Address(RVA = "0x1035628", Offset = "0x1035628", Length = "0x8")]
		[Token(Token = "0x6000032")]
		private set { } //Length: 8
	}

	[Address(RVA = "0x1035D70", Offset = "0x1035D70", Length = "0x8")]
	[Token(Token = "0x6000040")]
	protected Property`2() { }

	[Address(RVA = "0x1035668", Offset = "0x1035668", Length = "0xAC")]
	[Token(Token = "0x6000036")]
	public override void Accept(IPropertyVisitor visitor, ref TContainer container) { }

	[Address(RVA = "0x1035714", Offset = "0x1035714", Length = "0xA8")]
	[Token(Token = "0x6000039")]
	protected void AddAttribute(Attribute attribute) { }

	[Address(RVA = "0x10357BC", Offset = "0x10357BC", Length = "0xA8")]
	[Token(Token = "0x600003A")]
	protected void AddAttributes(IEnumerable<Attribute> attributes) { }

	[Address(RVA = "0x1035630", Offset = "0x1035630", Length = "0x38")]
	[Token(Token = "0x6000035")]
	public override Type DeclaredValueType() { }

	[Token(Token = "0x6000034")]
	public abstract bool get_IsReadOnly() { }

	[Token(Token = "0x6000033")]
	public abstract string get_Name() { }

	[Address(RVA = "0xEED92C", Offset = "0xEED92C", Length = "0x1F8")]
	[Token(Token = "0x600003E")]
	public override TAttribute GetAttribute() { }

	[Token(Token = "0x6000037")]
	public abstract TValue GetValue(ref TContainer container) { }

	[Address(RVA = "0xEEDB24", Offset = "0xEEDB24", Length = "0x1F8")]
	[Token(Token = "0x600003D")]
	public override bool HasAttribute() { }

	[Token(Token = "0x6000038")]
	public abstract void SetValue(ref TContainer container, TValue value) { }

	[Address(RVA = "0x1035864", Offset = "0x1035864", Length = "0x120")]
	[Token(Token = "0x600003B")]
	private override void Unity.Properties.Internal.IAttributes.AddAttribute(Attribute attribute) { }

	[Address(RVA = "0x1035984", Offset = "0x1035984", Length = "0x314")]
	[Token(Token = "0x600003C")]
	private override void Unity.Properties.Internal.IAttributes.AddAttributes(IEnumerable<Attribute> attributes) { }

	[Address(RVA = "0x1035C98", Offset = "0x1035C98", Length = "0xD8")]
	[Token(Token = "0x600003F")]
	private override AttributesScope Unity.Properties.Internal.IAttributes.CreateAttributesScope(IAttributes attributes) { }

	[Address(RVA = "0x1035620", Offset = "0x1035620", Length = "0x8")]
	[Token(Token = "0x6000031")]
	private override List<Attribute> Unity.Properties.Internal.IAttributes.get_Attributes() { }

	[Address(RVA = "0x1035628", Offset = "0x1035628", Length = "0x8")]
	[Token(Token = "0x6000032")]
	private override void Unity.Properties.Internal.IAttributes.set_Attributes(List<Attribute> value) { }

}

