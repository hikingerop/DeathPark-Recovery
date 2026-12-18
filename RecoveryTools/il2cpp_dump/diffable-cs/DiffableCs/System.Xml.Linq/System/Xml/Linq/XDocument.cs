namespace System.Xml.Linq;

[Token(Token = "0x200000D")]
public class XDocument : XContainer
{
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000016")]
	private XDeclaration _declaration; //Field offset: 0x30

	[Token(Token = "0x1700000E")]
	public XDeclaration Declaration
	{
		[Address(RVA = "0x1547B6C", Offset = "0x1547B6C", Length = "0x8")]
		[Token(Token = "0x6000045")]
		 get { } //Length: 8
		[Address(RVA = "0x1547B74", Offset = "0x1547B74", Length = "0x8")]
		[Token(Token = "0x6000046")]
		 set { } //Length: 8
	}

	[Token(Token = "0x1700000F")]
	public virtual XmlNodeType NodeType
	{
		[Address(RVA = "0x1547B7C", Offset = "0x1547B7C", Length = "0x8")]
		[Token(Token = "0x6000047")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000010")]
	public XElement Root
	{
		[Address(RVA = "0x1547B84", Offset = "0x1547B84", Length = "0x48")]
		[Token(Token = "0x6000048")]
		 get { } //Length: 72
	}

	[Address(RVA = "0x1547AEC", Offset = "0x1547AEC", Length = "0x8")]
	[Token(Token = "0x6000043")]
	public XDocument() { }

	[Address(RVA = "0x1547AF4", Offset = "0x1547AF4", Length = "0x78")]
	[Token(Token = "0x6000044")]
	public XDocument(XDocument other) { }

	[Address(RVA = "0x1547CF8", Offset = "0x1547CF8", Length = "0x4C")]
	[Token(Token = "0x600004A")]
	internal virtual void AddAttribute(XAttribute a) { }

	[Address(RVA = "0x1547D44", Offset = "0x1547D44", Length = "0x4C")]
	[Token(Token = "0x600004B")]
	internal virtual void AddAttributeSkipNotify(XAttribute a) { }

	[Address(RVA = "0x1547D90", Offset = "0x1547D90", Length = "0x58")]
	[Token(Token = "0x600004C")]
	internal virtual XNode CloneNode() { }

	[Address(RVA = "0x1547B6C", Offset = "0x1547B6C", Length = "0x8")]
	[Token(Token = "0x6000045")]
	public XDeclaration get_Declaration() { }

	[Address(RVA = "0x1547B7C", Offset = "0x1547B7C", Length = "0x8")]
	[Token(Token = "0x6000047")]
	public virtual XmlNodeType get_NodeType() { }

	[Address(RVA = "0x1547B84", Offset = "0x1547B84", Length = "0x48")]
	[Token(Token = "0x6000048")]
	public XElement get_Root() { }

	[Address(RVA = "0xF60638", Offset = "0xF60638", Length = "0xC8")]
	[Token(Token = "0x600004D")]
	private T GetFirstNode() { }

	[Address(RVA = "0x1547DE8", Offset = "0x1547DE8", Length = "0x8C")]
	[Token(Token = "0x600004E")]
	internal static bool IsWhitespace(string s) { }

	[Address(RVA = "0x1547B74", Offset = "0x1547B74", Length = "0x8")]
	[Token(Token = "0x6000046")]
	public void set_Declaration(XDeclaration value) { }

	[Address(RVA = "0x1548024", Offset = "0x1548024", Length = "0x120")]
	[Token(Token = "0x6000050")]
	private void ValidateDocument(XNode previous, XmlNodeType allowBefore, XmlNodeType allowAfter) { }

	[Address(RVA = "0x1547E74", Offset = "0x1547E74", Length = "0x1B0")]
	[Token(Token = "0x600004F")]
	internal virtual void ValidateNode(XNode node, XNode previous) { }

	[Address(RVA = "0x1548144", Offset = "0x1548144", Length = "0x60")]
	[Token(Token = "0x6000051")]
	internal virtual void ValidateString(string s) { }

	[Address(RVA = "0x1547BCC", Offset = "0x1547BCC", Length = "0x12C")]
	[Token(Token = "0x6000049")]
	public virtual void WriteTo(XmlWriter writer) { }

}

