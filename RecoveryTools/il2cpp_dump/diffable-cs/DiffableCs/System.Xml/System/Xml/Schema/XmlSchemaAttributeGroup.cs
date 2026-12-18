namespace System.Xml.Schema;

[Token(Token = "0x20001FF")]
public class XmlSchemaAttributeGroup : XmlSchemaAnnotated
{
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4000B01")]
	private string name; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x4000B02")]
	private XmlSchemaObjectCollection attributes; //Field offset: 0x58
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x4000B03")]
	private XmlSchemaAnyAttribute anyAttribute; //Field offset: 0x60
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x4000B04")]
	private XmlQualifiedName qname; //Field offset: 0x68
	[FieldOffset(Offset = "0x70")]
	[Token(Token = "0x4000B05")]
	private XmlSchemaAttributeGroup redefined; //Field offset: 0x70
	[FieldOffset(Offset = "0x78")]
	[Token(Token = "0x4000B06")]
	private XmlSchemaObjectTable attributeUses; //Field offset: 0x78
	[FieldOffset(Offset = "0x80")]
	[Token(Token = "0x4000B07")]
	private XmlSchemaAnyAttribute attributeWildcard; //Field offset: 0x80
	[FieldOffset(Offset = "0x88")]
	[Token(Token = "0x4000B08")]
	private int selfReferenceCount; //Field offset: 0x88

	[Token(Token = "0x17000583")]
	[XmlElement("anyAttribute")]
	public XmlSchemaAnyAttribute AnyAttribute
	{
		[Address(RVA = "0x15B6050", Offset = "0x15B6050", Length = "0x8")]
		[Token(Token = "0x6001485")]
		 get { } //Length: 8
		[Address(RVA = "0x15B6058", Offset = "0x15B6058", Length = "0x8")]
		[Token(Token = "0x6001486")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000582")]
	[XmlElement("attributeGroup", typeof(XmlSchemaAttributeGroupRef))]
	[XmlElement("attribute", typeof(XmlSchemaAttribute))]
	public XmlSchemaObjectCollection Attributes
	{
		[Address(RVA = "0x15B6048", Offset = "0x15B6048", Length = "0x8")]
		[Token(Token = "0x6001484")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000585")]
	[XmlIgnore]
	internal XmlSchemaObjectTable AttributeUses
	{
		[Address(RVA = "0x15B6068", Offset = "0x15B6068", Length = "0x64")]
		[Token(Token = "0x6001488")]
		internal get { } //Length: 100
	}

	[Token(Token = "0x17000586")]
	[XmlIgnore]
	internal XmlSchemaAnyAttribute AttributeWildcard
	{
		[Address(RVA = "0x15B60CC", Offset = "0x15B60CC", Length = "0x8")]
		[Token(Token = "0x6001489")]
		internal get { } //Length: 8
		[Address(RVA = "0x15B60D4", Offset = "0x15B60D4", Length = "0x8")]
		[Token(Token = "0x600148A")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x17000581")]
	[XmlAttribute("name")]
	public string Name
	{
		[Address(RVA = "0x15B6038", Offset = "0x15B6038", Length = "0x8")]
		[Token(Token = "0x6001482")]
		 get { } //Length: 8
		[Address(RVA = "0x15B6040", Offset = "0x15B6040", Length = "0x8")]
		[Token(Token = "0x6001483")]
		 set { } //Length: 8
	}

	[Token(Token = "0x1700058A")]
	[XmlIgnore]
	internal virtual string NameAttribute
	{
		[Address(RVA = "0x15B6104", Offset = "0x15B6104", Length = "0x8")]
		[Token(Token = "0x6001490")]
		internal get { } //Length: 8
		[Address(RVA = "0x15B610C", Offset = "0x15B610C", Length = "0x8")]
		[Token(Token = "0x6001491")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x17000584")]
	[XmlIgnore]
	public XmlQualifiedName QualifiedName
	{
		[Address(RVA = "0x15B6060", Offset = "0x15B6060", Length = "0x8")]
		[Token(Token = "0x6001487")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000588")]
	[XmlIgnore]
	internal XmlSchemaAttributeGroup Redefined
	{
		[Address(RVA = "0x15B60E4", Offset = "0x15B60E4", Length = "0x8")]
		[Token(Token = "0x600148C")]
		internal get { } //Length: 8
		[Address(RVA = "0x15B60EC", Offset = "0x15B60EC", Length = "0x8")]
		[Token(Token = "0x600148D")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x17000587")]
	[XmlIgnore]
	public XmlSchemaAttributeGroup RedefinedAttributeGroup
	{
		[Address(RVA = "0x15B60DC", Offset = "0x15B60DC", Length = "0x8")]
		[Token(Token = "0x600148B")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000589")]
	[XmlIgnore]
	internal int SelfReferenceCount
	{
		[Address(RVA = "0x15B60F4", Offset = "0x15B60F4", Length = "0x8")]
		[Token(Token = "0x600148E")]
		internal get { } //Length: 8
		[Address(RVA = "0x15B60FC", Offset = "0x15B60FC", Length = "0x8")]
		[Token(Token = "0x600148F")]
		internal set { } //Length: 8
	}

	[Address(RVA = "0x15B65B8", Offset = "0x15B65B8", Length = "0x9C")]
	[Token(Token = "0x6001494")]
	public XmlSchemaAttributeGroup() { }

	[Address(RVA = "0x15B611C", Offset = "0x15B611C", Length = "0xF4")]
	[Token(Token = "0x6001493")]
	internal virtual XmlSchemaObject Clone() { }

	[Address(RVA = "0x15B6050", Offset = "0x15B6050", Length = "0x8")]
	[Token(Token = "0x6001485")]
	public XmlSchemaAnyAttribute get_AnyAttribute() { }

	[Address(RVA = "0x15B6048", Offset = "0x15B6048", Length = "0x8")]
	[Token(Token = "0x6001484")]
	public XmlSchemaObjectCollection get_Attributes() { }

	[Address(RVA = "0x15B6068", Offset = "0x15B6068", Length = "0x64")]
	[Token(Token = "0x6001488")]
	internal XmlSchemaObjectTable get_AttributeUses() { }

	[Address(RVA = "0x15B60CC", Offset = "0x15B60CC", Length = "0x8")]
	[Token(Token = "0x6001489")]
	internal XmlSchemaAnyAttribute get_AttributeWildcard() { }

	[Address(RVA = "0x15B6038", Offset = "0x15B6038", Length = "0x8")]
	[Token(Token = "0x6001482")]
	public string get_Name() { }

	[Address(RVA = "0x15B6104", Offset = "0x15B6104", Length = "0x8")]
	[Token(Token = "0x6001490")]
	internal virtual string get_NameAttribute() { }

	[Address(RVA = "0x15B6060", Offset = "0x15B6060", Length = "0x8")]
	[Token(Token = "0x6001487")]
	public XmlQualifiedName get_QualifiedName() { }

	[Address(RVA = "0x15B60E4", Offset = "0x15B60E4", Length = "0x8")]
	[Token(Token = "0x600148C")]
	internal XmlSchemaAttributeGroup get_Redefined() { }

	[Address(RVA = "0x15B60DC", Offset = "0x15B60DC", Length = "0x8")]
	[Token(Token = "0x600148B")]
	public XmlSchemaAttributeGroup get_RedefinedAttributeGroup() { }

	[Address(RVA = "0x15B60F4", Offset = "0x15B60F4", Length = "0x8")]
	[Token(Token = "0x600148E")]
	internal int get_SelfReferenceCount() { }

	[Address(RVA = "0x15B6058", Offset = "0x15B6058", Length = "0x8")]
	[Token(Token = "0x6001486")]
	public void set_AnyAttribute(XmlSchemaAnyAttribute value) { }

	[Address(RVA = "0x15B60D4", Offset = "0x15B60D4", Length = "0x8")]
	[Token(Token = "0x600148A")]
	internal void set_AttributeWildcard(XmlSchemaAnyAttribute value) { }

	[Address(RVA = "0x15B6040", Offset = "0x15B6040", Length = "0x8")]
	[Token(Token = "0x6001483")]
	public void set_Name(string value) { }

	[Address(RVA = "0x15B610C", Offset = "0x15B610C", Length = "0x8")]
	[Token(Token = "0x6001491")]
	internal virtual void set_NameAttribute(string value) { }

	[Address(RVA = "0x15B60EC", Offset = "0x15B60EC", Length = "0x8")]
	[Token(Token = "0x600148D")]
	internal void set_Redefined(XmlSchemaAttributeGroup value) { }

	[Address(RVA = "0x15B60FC", Offset = "0x15B60FC", Length = "0x8")]
	[Token(Token = "0x600148F")]
	internal void set_SelfReferenceCount(int value) { }

	[Address(RVA = "0x15B6114", Offset = "0x15B6114", Length = "0x8")]
	[Token(Token = "0x6001492")]
	internal void SetQualifiedName(XmlQualifiedName value) { }

}

