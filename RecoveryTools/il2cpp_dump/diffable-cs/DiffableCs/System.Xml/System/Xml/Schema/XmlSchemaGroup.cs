namespace System.Xml.Schema;

[Token(Token = "0x2000224")]
public class XmlSchemaGroup : XmlSchemaAnnotated
{
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4000B7F")]
	private string name; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x4000B80")]
	private XmlSchemaGroupBase particle; //Field offset: 0x58
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x4000B81")]
	private XmlSchemaParticle canonicalParticle; //Field offset: 0x60
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x4000B82")]
	private XmlQualifiedName qname; //Field offset: 0x68
	[FieldOffset(Offset = "0x70")]
	[Token(Token = "0x4000B83")]
	private XmlSchemaGroup redefined; //Field offset: 0x70
	[FieldOffset(Offset = "0x78")]
	[Token(Token = "0x4000B84")]
	private int selfReferenceCount; //Field offset: 0x78

	[Token(Token = "0x170005F3")]
	[XmlIgnore]
	internal XmlSchemaParticle CanonicalParticle
	{
		[Address(RVA = "0x15BAA20", Offset = "0x15BAA20", Length = "0x8")]
		[Token(Token = "0x6001593")]
		internal get { } //Length: 8
		[Address(RVA = "0x15BAA28", Offset = "0x15BAA28", Length = "0x8")]
		[Token(Token = "0x6001594")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x170005F0")]
	[XmlAttribute("name")]
	public string Name
	{
		[Address(RVA = "0x15BA9F8", Offset = "0x15BA9F8", Length = "0x8")]
		[Token(Token = "0x600158E")]
		 get { } //Length: 8
		[Address(RVA = "0x15BAA00", Offset = "0x15BAA00", Length = "0x8")]
		[Token(Token = "0x600158F")]
		 set { } //Length: 8
	}

	[Token(Token = "0x170005F6")]
	[XmlIgnore]
	internal virtual string NameAttribute
	{
		[Address(RVA = "0x15BAA50", Offset = "0x15BAA50", Length = "0x8")]
		[Token(Token = "0x6001599")]
		internal get { } //Length: 8
		[Address(RVA = "0x15BAA58", Offset = "0x15BAA58", Length = "0x8")]
		[Token(Token = "0x600159A")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x170005F1")]
	[XmlElement("choice", typeof(XmlSchemaChoice))]
	[XmlElement("all", typeof(XmlSchemaAll))]
	[XmlElement("sequence", typeof(XmlSchemaSequence))]
	public XmlSchemaGroupBase Particle
	{
		[Address(RVA = "0x15BAA08", Offset = "0x15BAA08", Length = "0x8")]
		[Token(Token = "0x6001590")]
		 get { } //Length: 8
		[Address(RVA = "0x15BAA10", Offset = "0x15BAA10", Length = "0x8")]
		[Token(Token = "0x6001591")]
		 set { } //Length: 8
	}

	[Token(Token = "0x170005F2")]
	[XmlIgnore]
	public XmlQualifiedName QualifiedName
	{
		[Address(RVA = "0x15BAA18", Offset = "0x15BAA18", Length = "0x8")]
		[Token(Token = "0x6001592")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170005F4")]
	[XmlIgnore]
	internal XmlSchemaGroup Redefined
	{
		[Address(RVA = "0x15BAA30", Offset = "0x15BAA30", Length = "0x8")]
		[Token(Token = "0x6001595")]
		internal get { } //Length: 8
		[Address(RVA = "0x15BAA38", Offset = "0x15BAA38", Length = "0x8")]
		[Token(Token = "0x6001596")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x170005F5")]
	[XmlIgnore]
	internal int SelfReferenceCount
	{
		[Address(RVA = "0x15BAA40", Offset = "0x15BAA40", Length = "0x8")]
		[Token(Token = "0x6001597")]
		internal get { } //Length: 8
		[Address(RVA = "0x15BAA48", Offset = "0x15BAA48", Length = "0x8")]
		[Token(Token = "0x6001598")]
		internal set { } //Length: 8
	}

	[Address(RVA = "0x15BAA70", Offset = "0x15BAA70", Length = "0x68")]
	[Token(Token = "0x600159E")]
	public XmlSchemaGroup() { }

	[Address(RVA = "0x15BAA68", Offset = "0x15BAA68", Length = "0x8")]
	[Token(Token = "0x600159C")]
	internal virtual XmlSchemaObject Clone() { }

	[Address(RVA = "0x15B4BB0", Offset = "0x15B4BB0", Length = "0x180")]
	[Token(Token = "0x600159D")]
	internal XmlSchemaObject Clone(XmlSchema parentSchema) { }

	[Address(RVA = "0x15BAA20", Offset = "0x15BAA20", Length = "0x8")]
	[Token(Token = "0x6001593")]
	internal XmlSchemaParticle get_CanonicalParticle() { }

	[Address(RVA = "0x15BA9F8", Offset = "0x15BA9F8", Length = "0x8")]
	[Token(Token = "0x600158E")]
	public string get_Name() { }

	[Address(RVA = "0x15BAA50", Offset = "0x15BAA50", Length = "0x8")]
	[Token(Token = "0x6001599")]
	internal virtual string get_NameAttribute() { }

	[Address(RVA = "0x15BAA08", Offset = "0x15BAA08", Length = "0x8")]
	[Token(Token = "0x6001590")]
	public XmlSchemaGroupBase get_Particle() { }

	[Address(RVA = "0x15BAA18", Offset = "0x15BAA18", Length = "0x8")]
	[Token(Token = "0x6001592")]
	public XmlQualifiedName get_QualifiedName() { }

	[Address(RVA = "0x15BAA30", Offset = "0x15BAA30", Length = "0x8")]
	[Token(Token = "0x6001595")]
	internal XmlSchemaGroup get_Redefined() { }

	[Address(RVA = "0x15BAA40", Offset = "0x15BAA40", Length = "0x8")]
	[Token(Token = "0x6001597")]
	internal int get_SelfReferenceCount() { }

	[Address(RVA = "0x15BAA28", Offset = "0x15BAA28", Length = "0x8")]
	[Token(Token = "0x6001594")]
	internal void set_CanonicalParticle(XmlSchemaParticle value) { }

	[Address(RVA = "0x15BAA00", Offset = "0x15BAA00", Length = "0x8")]
	[Token(Token = "0x600158F")]
	public void set_Name(string value) { }

	[Address(RVA = "0x15BAA58", Offset = "0x15BAA58", Length = "0x8")]
	[Token(Token = "0x600159A")]
	internal virtual void set_NameAttribute(string value) { }

	[Address(RVA = "0x15BAA10", Offset = "0x15BAA10", Length = "0x8")]
	[Token(Token = "0x6001591")]
	public void set_Particle(XmlSchemaGroupBase value) { }

	[Address(RVA = "0x15BAA38", Offset = "0x15BAA38", Length = "0x8")]
	[Token(Token = "0x6001596")]
	internal void set_Redefined(XmlSchemaGroup value) { }

	[Address(RVA = "0x15BAA48", Offset = "0x15BAA48", Length = "0x8")]
	[Token(Token = "0x6001598")]
	internal void set_SelfReferenceCount(int value) { }

	[Address(RVA = "0x15BAA60", Offset = "0x15BAA60", Length = "0x8")]
	[Token(Token = "0x600159B")]
	internal void SetQualifiedName(XmlQualifiedName value) { }

}

