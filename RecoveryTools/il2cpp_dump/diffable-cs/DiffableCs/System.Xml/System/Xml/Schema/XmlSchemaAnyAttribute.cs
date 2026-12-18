namespace System.Xml.Schema;

[Token(Token = "0x20001FC")]
public class XmlSchemaAnyAttribute : XmlSchemaAnnotated
{
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4000AF1")]
	private string ns; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x4000AF2")]
	private XmlSchemaContentProcessing processContents; //Field offset: 0x58
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x4000AF3")]
	private NamespaceList namespaceList; //Field offset: 0x60

	[Token(Token = "0x1700056E")]
	[XmlAttribute("namespace")]
	public string Namespace
	{
		[Address(RVA = "0x15B59C0", Offset = "0x15B59C0", Length = "0x8")]
		[Token(Token = "0x6001457")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000570")]
	[XmlIgnore]
	internal NamespaceList NamespaceList
	{
		[Address(RVA = "0x15B59D8", Offset = "0x15B59D8", Length = "0x8")]
		[Token(Token = "0x600145A")]
		internal get { } //Length: 8
	}

	[DefaultValue(XmlSchemaContentProcessing::None (0))]
	[Token(Token = "0x1700056F")]
	[XmlAttribute("processContents")]
	public XmlSchemaContentProcessing ProcessContents
	{
		[Address(RVA = "0x15B59C8", Offset = "0x15B59C8", Length = "0x8")]
		[Token(Token = "0x6001458")]
		 get { } //Length: 8
		[Address(RVA = "0x15B59D0", Offset = "0x15B59D0", Length = "0x8")]
		[Token(Token = "0x6001459")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000571")]
	[XmlIgnore]
	internal XmlSchemaContentProcessing ProcessContentsCorrect
	{
		[Address(RVA = "0x15B59E0", Offset = "0x15B59E0", Length = "0x14")]
		[Token(Token = "0x600145B")]
		internal get { } //Length: 20
	}

	[Address(RVA = "0x15B5C10", Offset = "0x15B5C10", Length = "0x8")]
	[Token(Token = "0x6001462")]
	public XmlSchemaAnyAttribute() { }

	[Address(RVA = "0x15B5B14", Offset = "0x15B5B14", Length = "0x28")]
	[Token(Token = "0x600145E")]
	internal bool Allows(XmlQualifiedName qname) { }

	[Address(RVA = "0x15B59F4", Offset = "0x15B59F4", Length = "0x80")]
	[Token(Token = "0x600145C")]
	internal void BuildNamespaceList(string targetNamespace) { }

	[Address(RVA = "0x15B5A74", Offset = "0x15B5A74", Length = "0xA0")]
	[Token(Token = "0x600145D")]
	internal void BuildNamespaceListV1Compat(string targetNamespace) { }

	[Address(RVA = "0x15B59D8", Offset = "0x15B59D8", Length = "0x8")]
	[Token(Token = "0x600145A")]
	internal NamespaceList get_NamespaceList() { }

	[Address(RVA = "0x15B59C8", Offset = "0x15B59C8", Length = "0x8")]
	[Token(Token = "0x6001458")]
	public XmlSchemaContentProcessing get_ProcessContents() { }

	[Address(RVA = "0x15B59E0", Offset = "0x15B59E0", Length = "0x14")]
	[Token(Token = "0x600145B")]
	internal XmlSchemaContentProcessing get_ProcessContentsCorrect() { }

	[Address(RVA = "0x15B5B60", Offset = "0x15B5B60", Length = "0xB0")]
	[Token(Token = "0x6001460")]
	internal static XmlSchemaAnyAttribute Intersection(XmlSchemaAnyAttribute o1, XmlSchemaAnyAttribute o2, bool v1Compat) { }

	[Address(RVA = "0x15B5B3C", Offset = "0x15B5B3C", Length = "0x24")]
	[Token(Token = "0x600145F")]
	internal static bool IsSubset(XmlSchemaAnyAttribute sub, XmlSchemaAnyAttribute super) { }

	[Address(RVA = "0x15B59C0", Offset = "0x15B59C0", Length = "0x8")]
	[Token(Token = "0x6001457")]
	public void set_Namespace(string value) { }

	[Address(RVA = "0x15B59D0", Offset = "0x15B59D0", Length = "0x8")]
	[Token(Token = "0x6001459")]
	public void set_ProcessContents(XmlSchemaContentProcessing value) { }

	[Address(RVA = "0x15B5C18", Offset = "0x15B5C18", Length = "0xB0")]
	[Token(Token = "0x6001461")]
	internal static XmlSchemaAnyAttribute Union(XmlSchemaAnyAttribute o1, XmlSchemaAnyAttribute o2, bool v1Compat) { }

}

