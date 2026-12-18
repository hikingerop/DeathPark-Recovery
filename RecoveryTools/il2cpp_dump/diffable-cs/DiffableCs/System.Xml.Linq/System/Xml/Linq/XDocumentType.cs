namespace System.Xml.Linq;

[Token(Token = "0x200000E")]
public class XDocumentType : XNode
{
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000017")]
	private string _name; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000018")]
	private string _publicId; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000019")]
	private string _systemId; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x400001A")]
	private string _internalSubset; //Field offset: 0x40

	[Token(Token = "0x17000011")]
	public string InternalSubset
	{
		[Address(RVA = "0x1548224", Offset = "0x1548224", Length = "0x8")]
		[Token(Token = "0x6000054")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000012")]
	public string Name
	{
		[Address(RVA = "0x154822C", Offset = "0x154822C", Length = "0x8")]
		[Token(Token = "0x6000055")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000013")]
	public virtual XmlNodeType NodeType
	{
		[Address(RVA = "0x1548234", Offset = "0x1548234", Length = "0x8")]
		[Token(Token = "0x6000056")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000014")]
	public string PublicId
	{
		[Address(RVA = "0x154823C", Offset = "0x154823C", Length = "0x8")]
		[Token(Token = "0x6000057")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000015")]
	public string SystemId
	{
		[Address(RVA = "0x1548244", Offset = "0x1548244", Length = "0x8")]
		[Token(Token = "0x6000058")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x1547384", Offset = "0x1547384", Length = "0x90")]
	[Token(Token = "0x6000052")]
	public XDocumentType(string name, string publicId, string systemId, string internalSubset) { }

	[Address(RVA = "0x15481A4", Offset = "0x15481A4", Length = "0x80")]
	[Token(Token = "0x6000053")]
	public XDocumentType(XDocumentType other) { }

	[Address(RVA = "0x15482B8", Offset = "0x15482B8", Length = "0x58")]
	[Token(Token = "0x600005A")]
	internal virtual XNode CloneNode() { }

	[Address(RVA = "0x1548224", Offset = "0x1548224", Length = "0x8")]
	[Token(Token = "0x6000054")]
	public string get_InternalSubset() { }

	[Address(RVA = "0x154822C", Offset = "0x154822C", Length = "0x8")]
	[Token(Token = "0x6000055")]
	public string get_Name() { }

	[Address(RVA = "0x1548234", Offset = "0x1548234", Length = "0x8")]
	[Token(Token = "0x6000056")]
	public virtual XmlNodeType get_NodeType() { }

	[Address(RVA = "0x154823C", Offset = "0x154823C", Length = "0x8")]
	[Token(Token = "0x6000057")]
	public string get_PublicId() { }

	[Address(RVA = "0x1548244", Offset = "0x1548244", Length = "0x8")]
	[Token(Token = "0x6000058")]
	public string get_SystemId() { }

	[Address(RVA = "0x154824C", Offset = "0x154824C", Length = "0x6C")]
	[Token(Token = "0x6000059")]
	public virtual void WriteTo(XmlWriter writer) { }

}

