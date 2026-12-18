namespace System.Xml.Serialization;

[Token(Token = "0x20000F0")]
public class XmlSerializerNamespaces
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40005D0")]
	private Hashtable namespaces; //Field offset: 0x10

	[Token(Token = "0x170002FE")]
	public int Count
	{
		[Address(RVA = "0x16606AC", Offset = "0x16606AC", Length = "0x24")]
		[Token(Token = "0x6000BDD")]
		 get { } //Length: 36
	}

	[Token(Token = "0x170002FF")]
	internal ArrayList NamespaceList
	{
		[Address(RVA = "0x16602B8", Offset = "0x16602B8", Length = "0x3F4")]
		[Token(Token = "0x6000BDE")]
		internal get { } //Length: 1012
	}

	[Token(Token = "0x17000300")]
	internal Hashtable Namespaces
	{
		[Address(RVA = "0x1660164", Offset = "0x1660164", Length = "0x64")]
		[Token(Token = "0x6000BDF")]
		internal get { } //Length: 100
		[Address(RVA = "0x16606D0", Offset = "0x16606D0", Length = "0x8")]
		[Token(Token = "0x6000BE0")]
		internal set { } //Length: 8
	}

	[Address(RVA = "0x166006C", Offset = "0x166006C", Length = "0x8")]
	[Token(Token = "0x6000BD9")]
	public XmlSerializerNamespaces() { }

	[Address(RVA = "0x1660074", Offset = "0x1660074", Length = "0xB4")]
	[Token(Token = "0x6000BDA")]
	public void Add(string prefix, string ns) { }

	[Address(RVA = "0x1660128", Offset = "0x1660128", Length = "0x3C")]
	[Token(Token = "0x6000BDB")]
	internal void AddInternal(string prefix, string ns) { }

	[Address(RVA = "0x16606AC", Offset = "0x16606AC", Length = "0x24")]
	[Token(Token = "0x6000BDD")]
	public int get_Count() { }

	[Address(RVA = "0x16602B8", Offset = "0x16602B8", Length = "0x3F4")]
	[Token(Token = "0x6000BDE")]
	internal ArrayList get_NamespaceList() { }

	[Address(RVA = "0x1660164", Offset = "0x1660164", Length = "0x64")]
	[Token(Token = "0x6000BDF")]
	internal Hashtable get_Namespaces() { }

	[Address(RVA = "0x16606D0", Offset = "0x16606D0", Length = "0x8")]
	[Token(Token = "0x6000BE0")]
	internal void set_Namespaces(Hashtable value) { }

	[Address(RVA = "0x16601C8", Offset = "0x16601C8", Length = "0xF0")]
	[Token(Token = "0x6000BDC")]
	public XmlQualifiedName[] ToArray() { }

}

