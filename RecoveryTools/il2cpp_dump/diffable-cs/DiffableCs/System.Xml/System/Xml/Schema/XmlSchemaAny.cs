namespace System.Xml.Schema;

[Token(Token = "0x20001FB")]
public class XmlSchemaAny : XmlSchemaParticle
{
	[FieldOffset(Offset = "0x78")]
	[Token(Token = "0x4000AEE")]
	private string ns; //Field offset: 0x78
	[FieldOffset(Offset = "0x80")]
	[Token(Token = "0x4000AEF")]
	private XmlSchemaContentProcessing processContents; //Field offset: 0x80
	[FieldOffset(Offset = "0x88")]
	[Token(Token = "0x4000AF0")]
	private NamespaceList namespaceList; //Field offset: 0x88

	[Token(Token = "0x17000568")]
	[XmlAttribute("namespace")]
	public string Namespace
	{
		[Address(RVA = "0x15B52DC", Offset = "0x15B52DC", Length = "0x8")]
		[Token(Token = "0x600144C")]
		 get { } //Length: 8
		[Address(RVA = "0x15B52E4", Offset = "0x15B52E4", Length = "0x8")]
		[Token(Token = "0x600144D")]
		 set { } //Length: 8
	}

	[Token(Token = "0x1700056A")]
	[XmlIgnore]
	internal NamespaceList NamespaceList
	{
		[Address(RVA = "0x15B52F4", Offset = "0x15B52F4", Length = "0x8")]
		[Token(Token = "0x600144F")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x1700056D")]
	internal virtual string NameString
	{
		[Address(RVA = "0x15B5368", Offset = "0x15B5368", Length = "0x4B8")]
		[Token(Token = "0x6001452")]
		internal get { } //Length: 1208
	}

	[DefaultValue(XmlSchemaContentProcessing::None (0))]
	[Token(Token = "0x17000569")]
	[XmlAttribute("processContents")]
	public XmlSchemaContentProcessing ProcessContents
	{
		[Address(RVA = "0x15B52EC", Offset = "0x15B52EC", Length = "0x8")]
		[Token(Token = "0x600144E")]
		 set { } //Length: 8
	}

	[Token(Token = "0x1700056C")]
	[XmlIgnore]
	internal XmlSchemaContentProcessing ProcessContentsCorrect
	{
		[Address(RVA = "0x15B5354", Offset = "0x15B5354", Length = "0x14")]
		[Token(Token = "0x6001451")]
		internal get { } //Length: 20
	}

	[Token(Token = "0x1700056B")]
	[XmlIgnore]
	internal string ResolvedNamespace
	{
		[Address(RVA = "0x15B52FC", Offset = "0x15B52FC", Length = "0x58")]
		[Token(Token = "0x6001450")]
		internal get { } //Length: 88
	}

	[Address(RVA = "0x15B5968", Offset = "0x15B5968", Length = "0x58")]
	[Token(Token = "0x6001456")]
	public XmlSchemaAny() { }

	[Address(RVA = "0x15B5940", Offset = "0x15B5940", Length = "0x28")]
	[Token(Token = "0x6001455")]
	internal bool Allows(XmlQualifiedName qname) { }

	[Address(RVA = "0x15B5820", Offset = "0x15B5820", Length = "0x80")]
	[Token(Token = "0x6001453")]
	internal void BuildNamespaceList(string targetNamespace) { }

	[Address(RVA = "0x15B58A0", Offset = "0x15B58A0", Length = "0xA0")]
	[Token(Token = "0x6001454")]
	internal void BuildNamespaceListV1Compat(string targetNamespace) { }

	[Address(RVA = "0x15B52DC", Offset = "0x15B52DC", Length = "0x8")]
	[Token(Token = "0x600144C")]
	public string get_Namespace() { }

	[Address(RVA = "0x15B52F4", Offset = "0x15B52F4", Length = "0x8")]
	[Token(Token = "0x600144F")]
	internal NamespaceList get_NamespaceList() { }

	[Address(RVA = "0x15B5368", Offset = "0x15B5368", Length = "0x4B8")]
	[Token(Token = "0x6001452")]
	internal virtual string get_NameString() { }

	[Address(RVA = "0x15B5354", Offset = "0x15B5354", Length = "0x14")]
	[Token(Token = "0x6001451")]
	internal XmlSchemaContentProcessing get_ProcessContentsCorrect() { }

	[Address(RVA = "0x15B52FC", Offset = "0x15B52FC", Length = "0x58")]
	[Token(Token = "0x6001450")]
	internal string get_ResolvedNamespace() { }

	[Address(RVA = "0x15B52E4", Offset = "0x15B52E4", Length = "0x8")]
	[Token(Token = "0x600144D")]
	public void set_Namespace(string value) { }

	[Address(RVA = "0x15B52EC", Offset = "0x15B52EC", Length = "0x8")]
	[Token(Token = "0x600144E")]
	public void set_ProcessContents(XmlSchemaContentProcessing value) { }

}

