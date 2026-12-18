namespace System.Xml.Schema;

[Token(Token = "0x2000227")]
public class XmlSchemaIdentityConstraint : XmlSchemaAnnotated
{
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4000B88")]
	private string name; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x4000B89")]
	private XmlSchemaXPath selector; //Field offset: 0x58
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x4000B8A")]
	private XmlSchemaObjectCollection fields; //Field offset: 0x60
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x4000B8B")]
	private XmlQualifiedName qualifiedName; //Field offset: 0x68
	[FieldOffset(Offset = "0x70")]
	[Token(Token = "0x4000B8C")]
	private CompiledIdentityConstraint compiledConstraint; //Field offset: 0x70

	[Token(Token = "0x170005FF")]
	[XmlIgnore]
	internal CompiledIdentityConstraint CompiledConstraint
	{
		[Address(RVA = "0x15BABC4", Offset = "0x15BABC4", Length = "0x8")]
		[Token(Token = "0x60015B0")]
		internal get { } //Length: 8
		[Address(RVA = "0x15BABCC", Offset = "0x15BABCC", Length = "0x8")]
		[Token(Token = "0x60015B1")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x170005FD")]
	[XmlElement("field", typeof(XmlSchemaXPath))]
	public XmlSchemaObjectCollection Fields
	{
		[Address(RVA = "0x15BABAC", Offset = "0x15BABAC", Length = "0x8")]
		[Token(Token = "0x60015AD")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170005FB")]
	[XmlAttribute("name")]
	public string Name
	{
		[Address(RVA = "0x15BAB8C", Offset = "0x15BAB8C", Length = "0x8")]
		[Token(Token = "0x60015A9")]
		 get { } //Length: 8
		[Address(RVA = "0x15BAB94", Offset = "0x15BAB94", Length = "0x8")]
		[Token(Token = "0x60015AA")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000600")]
	[XmlIgnore]
	internal virtual string NameAttribute
	{
		[Address(RVA = "0x15BABD4", Offset = "0x15BABD4", Length = "0x8")]
		[Token(Token = "0x60015B2")]
		internal get { } //Length: 8
		[Address(RVA = "0x15BABDC", Offset = "0x15BABDC", Length = "0x8")]
		[Token(Token = "0x60015B3")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x170005FE")]
	[XmlIgnore]
	public XmlQualifiedName QualifiedName
	{
		[Address(RVA = "0x15BABB4", Offset = "0x15BABB4", Length = "0x8")]
		[Token(Token = "0x60015AE")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170005FC")]
	[XmlElement("selector", typeof(XmlSchemaXPath))]
	public XmlSchemaXPath Selector
	{
		[Address(RVA = "0x15BAB9C", Offset = "0x15BAB9C", Length = "0x8")]
		[Token(Token = "0x60015AB")]
		 get { } //Length: 8
		[Address(RVA = "0x15BABA4", Offset = "0x15BABA4", Length = "0x8")]
		[Token(Token = "0x60015AC")]
		 set { } //Length: 8
	}

	[Address(RVA = "0x15BABE4", Offset = "0x15BABE4", Length = "0x9C")]
	[Token(Token = "0x60015B4")]
	public XmlSchemaIdentityConstraint() { }

	[Address(RVA = "0x15BABC4", Offset = "0x15BABC4", Length = "0x8")]
	[Token(Token = "0x60015B0")]
	internal CompiledIdentityConstraint get_CompiledConstraint() { }

	[Address(RVA = "0x15BABAC", Offset = "0x15BABAC", Length = "0x8")]
	[Token(Token = "0x60015AD")]
	public XmlSchemaObjectCollection get_Fields() { }

	[Address(RVA = "0x15BAB8C", Offset = "0x15BAB8C", Length = "0x8")]
	[Token(Token = "0x60015A9")]
	public string get_Name() { }

	[Address(RVA = "0x15BABD4", Offset = "0x15BABD4", Length = "0x8")]
	[Token(Token = "0x60015B2")]
	internal virtual string get_NameAttribute() { }

	[Address(RVA = "0x15BABB4", Offset = "0x15BABB4", Length = "0x8")]
	[Token(Token = "0x60015AE")]
	public XmlQualifiedName get_QualifiedName() { }

	[Address(RVA = "0x15BAB9C", Offset = "0x15BAB9C", Length = "0x8")]
	[Token(Token = "0x60015AB")]
	public XmlSchemaXPath get_Selector() { }

	[Address(RVA = "0x15BABCC", Offset = "0x15BABCC", Length = "0x8")]
	[Token(Token = "0x60015B1")]
	internal void set_CompiledConstraint(CompiledIdentityConstraint value) { }

	[Address(RVA = "0x15BAB94", Offset = "0x15BAB94", Length = "0x8")]
	[Token(Token = "0x60015AA")]
	public void set_Name(string value) { }

	[Address(RVA = "0x15BABDC", Offset = "0x15BABDC", Length = "0x8")]
	[Token(Token = "0x60015B3")]
	internal virtual void set_NameAttribute(string value) { }

	[Address(RVA = "0x15BABA4", Offset = "0x15BABA4", Length = "0x8")]
	[Token(Token = "0x60015AC")]
	public void set_Selector(XmlSchemaXPath value) { }

	[Address(RVA = "0x15BABBC", Offset = "0x15BABBC", Length = "0x8")]
	[Token(Token = "0x60015AF")]
	internal void SetQualifiedName(XmlQualifiedName value) { }

}

