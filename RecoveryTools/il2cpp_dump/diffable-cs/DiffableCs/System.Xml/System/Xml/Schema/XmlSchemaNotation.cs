namespace System.Xml.Schema;

[Token(Token = "0x200022F")]
public class XmlSchemaNotation : XmlSchemaAnnotated
{
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4000B9A")]
	private string name; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x4000B9B")]
	private string publicId; //Field offset: 0x58
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x4000B9C")]
	private string systemId; //Field offset: 0x60
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x4000B9D")]
	private XmlQualifiedName qname; //Field offset: 0x68

	[Token(Token = "0x1700060F")]
	[XmlAttribute("name")]
	public string Name
	{
		[Address(RVA = "0x15BAFB0", Offset = "0x15BAFB0", Length = "0x8")]
		[Token(Token = "0x60015D8")]
		 get { } //Length: 8
		[Address(RVA = "0x15BAFB8", Offset = "0x15BAFB8", Length = "0x8")]
		[Token(Token = "0x60015D9")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000613")]
	[XmlIgnore]
	internal virtual string NameAttribute
	{
		[Address(RVA = "0x15BAFF0", Offset = "0x15BAFF0", Length = "0x8")]
		[Token(Token = "0x60015E0")]
		internal get { } //Length: 8
		[Address(RVA = "0x15BAFF8", Offset = "0x15BAFF8", Length = "0x8")]
		[Token(Token = "0x60015E1")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x17000610")]
	[XmlAttribute("public")]
	public string Public
	{
		[Address(RVA = "0x15BAFC0", Offset = "0x15BAFC0", Length = "0x8")]
		[Token(Token = "0x60015DA")]
		 get { } //Length: 8
		[Address(RVA = "0x15BAFC8", Offset = "0x15BAFC8", Length = "0x8")]
		[Token(Token = "0x60015DB")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000612")]
	[XmlIgnore]
	internal XmlQualifiedName QualifiedName
	{
		[Address(RVA = "0x15BAFE0", Offset = "0x15BAFE0", Length = "0x8")]
		[Token(Token = "0x60015DE")]
		internal get { } //Length: 8
		[Address(RVA = "0x15BAFE8", Offset = "0x15BAFE8", Length = "0x8")]
		[Token(Token = "0x60015DF")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x17000611")]
	[XmlAttribute("system")]
	public string System
	{
		[Address(RVA = "0x15BAFD0", Offset = "0x15BAFD0", Length = "0x8")]
		[Token(Token = "0x60015DC")]
		 get { } //Length: 8
		[Address(RVA = "0x15BAFD8", Offset = "0x15BAFD8", Length = "0x8")]
		[Token(Token = "0x60015DD")]
		 set { } //Length: 8
	}

	[Address(RVA = "0x15BB000", Offset = "0x15BB000", Length = "0x68")]
	[Token(Token = "0x60015E2")]
	public XmlSchemaNotation() { }

	[Address(RVA = "0x15BAFB0", Offset = "0x15BAFB0", Length = "0x8")]
	[Token(Token = "0x60015D8")]
	public string get_Name() { }

	[Address(RVA = "0x15BAFF0", Offset = "0x15BAFF0", Length = "0x8")]
	[Token(Token = "0x60015E0")]
	internal virtual string get_NameAttribute() { }

	[Address(RVA = "0x15BAFC0", Offset = "0x15BAFC0", Length = "0x8")]
	[Token(Token = "0x60015DA")]
	public string get_Public() { }

	[Address(RVA = "0x15BAFE0", Offset = "0x15BAFE0", Length = "0x8")]
	[Token(Token = "0x60015DE")]
	internal XmlQualifiedName get_QualifiedName() { }

	[Address(RVA = "0x15BAFD0", Offset = "0x15BAFD0", Length = "0x8")]
	[Token(Token = "0x60015DC")]
	public string get_System() { }

	[Address(RVA = "0x15BAFB8", Offset = "0x15BAFB8", Length = "0x8")]
	[Token(Token = "0x60015D9")]
	public void set_Name(string value) { }

	[Address(RVA = "0x15BAFF8", Offset = "0x15BAFF8", Length = "0x8")]
	[Token(Token = "0x60015E1")]
	internal virtual void set_NameAttribute(string value) { }

	[Address(RVA = "0x15BAFC8", Offset = "0x15BAFC8", Length = "0x8")]
	[Token(Token = "0x60015DB")]
	public void set_Public(string value) { }

	[Address(RVA = "0x15BAFE8", Offset = "0x15BAFE8", Length = "0x8")]
	[Token(Token = "0x60015DF")]
	internal void set_QualifiedName(XmlQualifiedName value) { }

	[Address(RVA = "0x15BAFD8", Offset = "0x15BAFD8", Length = "0x8")]
	[Token(Token = "0x60015DD")]
	public void set_System(string value) { }

}

