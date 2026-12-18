namespace System.Xml.Linq;

[Token(Token = "0x2000006")]
public class XAttribute : XObject
{
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000004")]
	internal XAttribute next; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000005")]
	internal XName name; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000006")]
	internal string value; //Field offset: 0x30

	[Token(Token = "0x17000001")]
	public bool IsNamespaceDeclaration
	{
		[Address(RVA = "0x1543994", Offset = "0x1543994", Length = "0x9C")]
		[Token(Token = "0x6000008")]
		 get { } //Length: 156
	}

	[Token(Token = "0x17000002")]
	public XName Name
	{
		[Address(RVA = "0x1543A48", Offset = "0x1543A48", Length = "0x8")]
		[Token(Token = "0x6000009")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000003")]
	public virtual XmlNodeType NodeType
	{
		[Address(RVA = "0x1543A50", Offset = "0x1543A50", Length = "0x8")]
		[Token(Token = "0x600000A")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000004")]
	public string Value
	{
		[Address(RVA = "0x1543A58", Offset = "0x1543A58", Length = "0x8")]
		[Token(Token = "0x600000B")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x15432A0", Offset = "0x15432A0", Length = "0xB4")]
	[Token(Token = "0x6000006")]
	public XAttribute(XName name, object value) { }

	[Address(RVA = "0x154391C", Offset = "0x154391C", Length = "0x78")]
	[Token(Token = "0x6000007")]
	public XAttribute(XAttribute other) { }

	[Address(RVA = "0x1543994", Offset = "0x1543994", Length = "0x9C")]
	[Token(Token = "0x6000008")]
	public bool get_IsNamespaceDeclaration() { }

	[Address(RVA = "0x1543A48", Offset = "0x1543A48", Length = "0x8")]
	[Token(Token = "0x6000009")]
	public XName get_Name() { }

	[Address(RVA = "0x1543A50", Offset = "0x1543A50", Length = "0x8")]
	[Token(Token = "0x600000A")]
	public virtual XmlNodeType get_NodeType() { }

	[Address(RVA = "0x1543A58", Offset = "0x1543A58", Length = "0x8")]
	[Token(Token = "0x600000B")]
	public string get_Value() { }

	[Address(RVA = "0x1543D94", Offset = "0x1543D94", Length = "0x12C")]
	[Token(Token = "0x600000D")]
	internal string GetPrefixOfNamespace(XNamespace ns) { }

	[Address(RVA = "0x1543A60", Offset = "0x1543A60", Length = "0x334")]
	[Token(Token = "0x600000C")]
	public virtual string ToString() { }

	[Address(RVA = "0x15436EC", Offset = "0x15436EC", Length = "0x230")]
	[Token(Token = "0x600000E")]
	private static void ValidateAttribute(XName name, string value) { }

}

