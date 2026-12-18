namespace System.Xml.Schema;

[Token(Token = "0x2000215")]
public abstract class XmlSchemaFacet : XmlSchemaAnnotated
{
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4000B78")]
	private string value; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x4000B79")]
	private bool isFixed; //Field offset: 0x58
	[FieldOffset(Offset = "0x5C")]
	[Token(Token = "0x4000B7A")]
	private FacetType facetType; //Field offset: 0x5C

	[Token(Token = "0x170005EF")]
	internal FacetType FacetType
	{
		[Address(RVA = "0x15BA858", Offset = "0x15BA858", Length = "0x8")]
		[Token(Token = "0x600157E")]
		internal get { } //Length: 8
		[Address(RVA = "0x15BA860", Offset = "0x15BA860", Length = "0x8")]
		[Token(Token = "0x600157F")]
		internal set { } //Length: 8
	}

	[DefaultValue(False)]
	[Token(Token = "0x170005EE")]
	[XmlAttribute("fixed")]
	public override bool IsFixed
	{
		[Address(RVA = "0x15BA79C", Offset = "0x15BA79C", Length = "0x8")]
		[Token(Token = "0x600157C")]
		 get { } //Length: 8
		[Address(RVA = "0x15BA7A4", Offset = "0x15BA7A4", Length = "0xB4")]
		[Token(Token = "0x600157D")]
		 set { } //Length: 180
	}

	[Token(Token = "0x170005ED")]
	[XmlAttribute("value")]
	public string Value
	{
		[Address(RVA = "0x15BA78C", Offset = "0x15BA78C", Length = "0x8")]
		[Token(Token = "0x600157A")]
		 get { } //Length: 8
		[Address(RVA = "0x15BA794", Offset = "0x15BA794", Length = "0x8")]
		[Token(Token = "0x600157B")]
		 set { } //Length: 8
	}

	[Address(RVA = "0x15BA868", Offset = "0x15BA868", Length = "0x8")]
	[Token(Token = "0x6001580")]
	protected XmlSchemaFacet() { }

	[Address(RVA = "0x15BA858", Offset = "0x15BA858", Length = "0x8")]
	[Token(Token = "0x600157E")]
	internal FacetType get_FacetType() { }

	[Address(RVA = "0x15BA79C", Offset = "0x15BA79C", Length = "0x8")]
	[Token(Token = "0x600157C")]
	public override bool get_IsFixed() { }

	[Address(RVA = "0x15BA78C", Offset = "0x15BA78C", Length = "0x8")]
	[Token(Token = "0x600157A")]
	public string get_Value() { }

	[Address(RVA = "0x15BA860", Offset = "0x15BA860", Length = "0x8")]
	[Token(Token = "0x600157F")]
	internal void set_FacetType(FacetType value) { }

	[Address(RVA = "0x15BA7A4", Offset = "0x15BA7A4", Length = "0xB4")]
	[Token(Token = "0x600157D")]
	public override void set_IsFixed(bool value) { }

	[Address(RVA = "0x15BA794", Offset = "0x15BA794", Length = "0x8")]
	[Token(Token = "0x600157B")]
	public void set_Value(string value) { }

}

