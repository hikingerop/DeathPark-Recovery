namespace System.Xml;

[Token(Token = "0x200009A")]
public class XmlEntityReference : XmlLinkedNode
{
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400046C")]
	private string name; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x400046D")]
	private XmlLinkedNode lastChild; //Field offset: 0x28

	[Token(Token = "0x17000236")]
	public virtual string BaseURI
	{
		[Address(RVA = "0x1636954", Offset = "0x1636954", Length = "0x30")]
		[Token(Token = "0x6000886")]
		 get { } //Length: 48
	}

	[Token(Token = "0x17000237")]
	internal string ChildBaseURI
	{
		[Address(RVA = "0x1636A5C", Offset = "0x1636A5C", Length = "0x9C")]
		[Token(Token = "0x6000888")]
		internal get { } //Length: 156
	}

	[Token(Token = "0x17000234")]
	internal virtual bool IsContainer
	{
		[Address(RVA = "0x1635FDC", Offset = "0x1635FDC", Length = "0x8")]
		[Token(Token = "0x600087E")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x17000233")]
	public virtual bool IsReadOnly
	{
		[Address(RVA = "0x1635FD4", Offset = "0x1635FD4", Length = "0x8")]
		[Token(Token = "0x600087D")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000235")]
	internal virtual XmlLinkedNode LastNode
	{
		[Address(RVA = "0x163666C", Offset = "0x163666C", Length = "0x8")]
		[Token(Token = "0x6000881")]
		internal get { } //Length: 8
		[Address(RVA = "0x1636674", Offset = "0x1636674", Length = "0x8")]
		[Token(Token = "0x6000882")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x17000230")]
	public virtual string LocalName
	{
		[Address(RVA = "0x1635F2C", Offset = "0x1635F2C", Length = "0x8")]
		[Token(Token = "0x6000878")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700022F")]
	public virtual string Name
	{
		[Address(RVA = "0x1635F24", Offset = "0x1635F24", Length = "0x8")]
		[Token(Token = "0x6000877")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000232")]
	public virtual XmlNodeType NodeType
	{
		[Address(RVA = "0x1635F94", Offset = "0x1635F94", Length = "0x8")]
		[Token(Token = "0x600087B")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000231")]
	public virtual string Value
	{
		[Address(RVA = "0x1635F34", Offset = "0x1635F34", Length = "0x8")]
		[Token(Token = "0x6000879")]
		 get { } //Length: 8
		[Address(RVA = "0x1635F3C", Offset = "0x1635F3C", Length = "0x58")]
		[Token(Token = "0x600087A")]
		 set { } //Length: 88
	}

	[Address(RVA = "0x1631C8C", Offset = "0x1631C8C", Length = "0xE8")]
	[Token(Token = "0x6000876")]
	protected private XmlEntityReference(string name, XmlDocument doc) { }

	[Address(RVA = "0x1635F9C", Offset = "0x1635F9C", Length = "0x38")]
	[Token(Token = "0x600087C")]
	public virtual XmlNode CloneNode(bool deep) { }

	[Address(RVA = "0x1636984", Offset = "0x1636984", Length = "0xD8")]
	[Token(Token = "0x6000887")]
	private string ConstructBaseURI(string baseURI, string systemId) { }

	[Address(RVA = "0x1636954", Offset = "0x1636954", Length = "0x30")]
	[Token(Token = "0x6000886")]
	public virtual string get_BaseURI() { }

	[Address(RVA = "0x1636A5C", Offset = "0x1636A5C", Length = "0x9C")]
	[Token(Token = "0x6000888")]
	internal string get_ChildBaseURI() { }

	[Address(RVA = "0x1635FDC", Offset = "0x1635FDC", Length = "0x8")]
	[Token(Token = "0x600087E")]
	internal virtual bool get_IsContainer() { }

	[Address(RVA = "0x1635FD4", Offset = "0x1635FD4", Length = "0x8")]
	[Token(Token = "0x600087D")]
	public virtual bool get_IsReadOnly() { }

	[Address(RVA = "0x163666C", Offset = "0x163666C", Length = "0x8")]
	[Token(Token = "0x6000881")]
	internal virtual XmlLinkedNode get_LastNode() { }

	[Address(RVA = "0x1635F2C", Offset = "0x1635F2C", Length = "0x8")]
	[Token(Token = "0x6000878")]
	public virtual string get_LocalName() { }

	[Address(RVA = "0x1635F24", Offset = "0x1635F24", Length = "0x8")]
	[Token(Token = "0x6000877")]
	public virtual string get_Name() { }

	[Address(RVA = "0x1635F94", Offset = "0x1635F94", Length = "0x8")]
	[Token(Token = "0x600087B")]
	public virtual XmlNodeType get_NodeType() { }

	[Address(RVA = "0x1635F34", Offset = "0x1635F34", Length = "0x8")]
	[Token(Token = "0x6000879")]
	public virtual string get_Value() { }

	[Address(RVA = "0x163667C", Offset = "0x163667C", Length = "0x18")]
	[Token(Token = "0x6000883")]
	internal virtual bool IsValidChildType(XmlNodeType type) { }

	[Address(RVA = "0x1636674", Offset = "0x1636674", Length = "0x8")]
	[Token(Token = "0x6000882")]
	internal virtual void set_LastNode(XmlLinkedNode value) { }

	[Address(RVA = "0x1635F3C", Offset = "0x1635F3C", Length = "0x58")]
	[Token(Token = "0x600087A")]
	public virtual void set_Value(string value) { }

	[Address(RVA = "0x1635FE4", Offset = "0x1635FE4", Length = "0xBC")]
	[Token(Token = "0x600087F")]
	internal virtual void SetParent(XmlNode node) { }

	[Address(RVA = "0x163665C", Offset = "0x163665C", Length = "0x10")]
	[Token(Token = "0x6000880")]
	internal virtual void SetParentForLoad(XmlNode node) { }

	[Address(RVA = "0x16366BC", Offset = "0x16366BC", Length = "0x298")]
	[Token(Token = "0x6000885")]
	public virtual void WriteContentTo(XmlWriter w) { }

	[Address(RVA = "0x1636694", Offset = "0x1636694", Length = "0x28")]
	[Token(Token = "0x6000884")]
	public virtual void WriteTo(XmlWriter w) { }

}

