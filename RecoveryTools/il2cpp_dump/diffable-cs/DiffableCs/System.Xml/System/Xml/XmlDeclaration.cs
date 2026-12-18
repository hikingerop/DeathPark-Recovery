namespace System.Xml;

[Token(Token = "0x2000094")]
public class XmlDeclaration : XmlLinkedNode
{
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000429")]
	private string version; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x400042A")]
	private string encoding; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x400042B")]
	private string standalone; //Field offset: 0x30

	[Token(Token = "0x170001DE")]
	public string Encoding
	{
		[Address(RVA = "0x162F6F8", Offset = "0x162F6F8", Length = "0x8")]
		[Token(Token = "0x60007AD")]
		 get { } //Length: 8
		[Address(RVA = "0x162F58C", Offset = "0x162F58C", Length = "0x2C")]
		[Token(Token = "0x60007AE")]
		 set { } //Length: 44
	}

	[Token(Token = "0x170001E1")]
	public virtual string InnerText
	{
		[Address(RVA = "0x162F728", Offset = "0x162F728", Length = "0x174")]
		[Token(Token = "0x60007B3")]
		 get { } //Length: 372
		[Address(RVA = "0x162F89C", Offset = "0x162F89C", Length = "0x178")]
		[Token(Token = "0x60007B4")]
		 set { } //Length: 376
	}

	[Token(Token = "0x170001E3")]
	public virtual string LocalName
	{
		[Address(RVA = "0x162FCB4", Offset = "0x162FCB4", Length = "0xC")]
		[Token(Token = "0x60007B6")]
		 get { } //Length: 12
	}

	[Token(Token = "0x170001E2")]
	public virtual string Name
	{
		[Address(RVA = "0x162FC74", Offset = "0x162FC74", Length = "0x40")]
		[Token(Token = "0x60007B5")]
		 get { } //Length: 64
	}

	[Token(Token = "0x170001E4")]
	public virtual XmlNodeType NodeType
	{
		[Address(RVA = "0x162FCC0", Offset = "0x162FCC0", Length = "0x8")]
		[Token(Token = "0x60007B7")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170001DF")]
	public string Standalone
	{
		[Address(RVA = "0x162F700", Offset = "0x162F700", Length = "0x8")]
		[Token(Token = "0x60007AF")]
		 get { } //Length: 8
		[Address(RVA = "0x162F5B8", Offset = "0x162F5B8", Length = "0x130")]
		[Token(Token = "0x60007B0")]
		 set { } //Length: 304
	}

	[Token(Token = "0x170001E0")]
	public virtual string Value
	{
		[Address(RVA = "0x162F708", Offset = "0x162F708", Length = "0x10")]
		[Token(Token = "0x60007B1")]
		 get { } //Length: 16
		[Address(RVA = "0x162F718", Offset = "0x162F718", Length = "0x10")]
		[Token(Token = "0x60007B2")]
		 set { } //Length: 16
	}

	[Token(Token = "0x170001DD")]
	public internal string Version
	{
		[Address(RVA = "0x162F6E8", Offset = "0x162F6E8", Length = "0x8")]
		[Token(Token = "0x60007AB")]
		 get { } //Length: 8
		[Address(RVA = "0x162F6F0", Offset = "0x162F6F0", Length = "0x8")]
		[Token(Token = "0x60007AC")]
		internal set { } //Length: 8
	}

	[Address(RVA = "0x162F374", Offset = "0x162F374", Length = "0x19C")]
	[Token(Token = "0x60007AA")]
	protected private XmlDeclaration(string version, string encoding, string standalone, XmlDocument doc) { }

	[Address(RVA = "0x162FCC8", Offset = "0x162FCC8", Length = "0x3C")]
	[Token(Token = "0x60007B8")]
	public virtual XmlNode CloneNode(bool deep) { }

	[Address(RVA = "0x162F6F8", Offset = "0x162F6F8", Length = "0x8")]
	[Token(Token = "0x60007AD")]
	public string get_Encoding() { }

	[Address(RVA = "0x162F728", Offset = "0x162F728", Length = "0x174")]
	[Token(Token = "0x60007B3")]
	public virtual string get_InnerText() { }

	[Address(RVA = "0x162FCB4", Offset = "0x162FCB4", Length = "0xC")]
	[Token(Token = "0x60007B6")]
	public virtual string get_LocalName() { }

	[Address(RVA = "0x162FC74", Offset = "0x162FC74", Length = "0x40")]
	[Token(Token = "0x60007B5")]
	public virtual string get_Name() { }

	[Address(RVA = "0x162FCC0", Offset = "0x162FCC0", Length = "0x8")]
	[Token(Token = "0x60007B7")]
	public virtual XmlNodeType get_NodeType() { }

	[Address(RVA = "0x162F700", Offset = "0x162F700", Length = "0x8")]
	[Token(Token = "0x60007AF")]
	public string get_Standalone() { }

	[Address(RVA = "0x162F708", Offset = "0x162F708", Length = "0x10")]
	[Token(Token = "0x60007B1")]
	public virtual string get_Value() { }

	[Address(RVA = "0x162F6E8", Offset = "0x162F6E8", Length = "0x8")]
	[Token(Token = "0x60007AB")]
	public string get_Version() { }

	[Address(RVA = "0x162F510", Offset = "0x162F510", Length = "0x7C")]
	[Token(Token = "0x60007BB")]
	private bool IsValidXmlVersion(string ver) { }

	[Address(RVA = "0x162F58C", Offset = "0x162F58C", Length = "0x2C")]
	[Token(Token = "0x60007AE")]
	public void set_Encoding(string value) { }

	[Address(RVA = "0x162F89C", Offset = "0x162F89C", Length = "0x178")]
	[Token(Token = "0x60007B4")]
	public virtual void set_InnerText(string value) { }

	[Address(RVA = "0x162F5B8", Offset = "0x162F5B8", Length = "0x130")]
	[Token(Token = "0x60007B0")]
	public void set_Standalone(string value) { }

	[Address(RVA = "0x162F718", Offset = "0x162F718", Length = "0x10")]
	[Token(Token = "0x60007B2")]
	public virtual void set_Value(string value) { }

	[Address(RVA = "0x162F6F0", Offset = "0x162F6F0", Length = "0x8")]
	[Token(Token = "0x60007AC")]
	internal void set_Version(string value) { }

	[Address(RVA = "0x162FD68", Offset = "0x162FD68", Length = "0x4")]
	[Token(Token = "0x60007BA")]
	public virtual void WriteContentTo(XmlWriter w) { }

	[Address(RVA = "0x162FD04", Offset = "0x162FD04", Length = "0x64")]
	[Token(Token = "0x60007B9")]
	public virtual void WriteTo(XmlWriter w) { }

}

