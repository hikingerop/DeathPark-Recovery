namespace System.Xml.XPath;

[DebuggerDisplay("{debuggerDisplayProxy}")]
[Token(Token = "0x20000EC")]
public abstract class XPathNavigator : XPathItem, ICloneable, IXmlNamespaceResolver
{
	[Token(Token = "0x40005C0")]
	internal static readonly XPathNavigatorKeyComparer comparer; //Field offset: 0x0
	[Token(Token = "0x40005C1")]
	internal static readonly Char[] NodeTypeLetter; //Field offset: 0x8
	[Token(Token = "0x40005C2")]
	internal static readonly Char[] UniqueIdTbl; //Field offset: 0x10
	[Token(Token = "0x40005C3")]
	internal static readonly Int32[] ContentKindMasks; //Field offset: 0x18

	[Token(Token = "0x170002F9")]
	public abstract string LocalName
	{
		[Token(Token = "0x6000BC4")]
		 get { } //Length: 0
	}

	[Token(Token = "0x170002FA")]
	public abstract string NamespaceURI
	{
		[Token(Token = "0x6000BC5")]
		 get { } //Length: 0
	}

	[Token(Token = "0x170002F7")]
	public abstract XmlNameTable NameTable
	{
		[Token(Token = "0x6000BBE")]
		 get { } //Length: 0
	}

	[Token(Token = "0x170002F8")]
	public abstract XPathNodeType NodeType
	{
		[Token(Token = "0x6000BC3")]
		 get { } //Length: 0
	}

	[Token(Token = "0x170002FB")]
	public abstract string Prefix
	{
		[Token(Token = "0x6000BC6")]
		 get { } //Length: 0
	}

	[Token(Token = "0x170002FD")]
	public override IXmlSchemaInfo SchemaInfo
	{
		[Address(RVA = "0x165F7C8", Offset = "0x165F7C8", Length = "0x48")]
		[Token(Token = "0x6000BCD")]
		 get { } //Length: 72
	}

	[Token(Token = "0x170002F0")]
	public virtual object TypedValue
	{
		[Address(RVA = "0x165DC10", Offset = "0x165DC10", Length = "0x2D4")]
		[Token(Token = "0x6000BB5")]
		 get { } //Length: 724
	}

	[Token(Token = "0x170002FC")]
	public override object UnderlyingObject
	{
		[Address(RVA = "0x165F720", Offset = "0x165F720", Length = "0x8")]
		[Token(Token = "0x6000BC7")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170002F2")]
	public virtual bool ValueAsBoolean
	{
		[Address(RVA = "0x165E0C8", Offset = "0x165E0C8", Length = "0x2BC")]
		[Token(Token = "0x6000BB7")]
		 get { } //Length: 700
	}

	[Token(Token = "0x170002F3")]
	public virtual DateTime ValueAsDateTime
	{
		[Address(RVA = "0x165E384", Offset = "0x165E384", Length = "0x2C4")]
		[Token(Token = "0x6000BB8")]
		 get { } //Length: 708
	}

	[Token(Token = "0x170002F4")]
	public virtual double ValueAsDouble
	{
		[Address(RVA = "0x165E648", Offset = "0x165E648", Length = "0x2C4")]
		[Token(Token = "0x6000BB9")]
		 get { } //Length: 708
	}

	[Token(Token = "0x170002F5")]
	public virtual int ValueAsInt
	{
		[Address(RVA = "0x165E90C", Offset = "0x165E90C", Length = "0x2C4")]
		[Token(Token = "0x6000BBA")]
		 get { } //Length: 708
	}

	[Token(Token = "0x170002F6")]
	public virtual long ValueAsLong
	{
		[Address(RVA = "0x165EBD0", Offset = "0x165EBD0", Length = "0x2C4")]
		[Token(Token = "0x6000BBB")]
		 get { } //Length: 708
	}

	[Token(Token = "0x170002F1")]
	public virtual Type ValueType
	{
		[Address(RVA = "0x165DEE4", Offset = "0x165DEE4", Length = "0x1E4")]
		[Token(Token = "0x6000BB6")]
		 get { } //Length: 484
	}

	[Token(Token = "0x170002EF")]
	public virtual XmlSchemaType XmlType
	{
		[Address(RVA = "0x165DA88", Offset = "0x165DA88", Length = "0x188")]
		[Token(Token = "0x6000BB4")]
		 get { } //Length: 392
	}

	[Address(RVA = "0x165F828", Offset = "0x165F828", Length = "0x164")]
	[Token(Token = "0x6000BD0")]
	private static XPathNavigator() { }

	[Address(RVA = "0x165F820", Offset = "0x165F820", Length = "0x8")]
	[Token(Token = "0x6000BCF")]
	protected XPathNavigator() { }

	[Token(Token = "0x6000BC2")]
	public abstract XPathNavigator Clone() { }

	[Token(Token = "0x6000BC4")]
	public abstract string get_LocalName() { }

	[Token(Token = "0x6000BC5")]
	public abstract string get_NamespaceURI() { }

	[Token(Token = "0x6000BBE")]
	public abstract XmlNameTable get_NameTable() { }

	[Token(Token = "0x6000BC3")]
	public abstract XPathNodeType get_NodeType() { }

	[Token(Token = "0x6000BC6")]
	public abstract string get_Prefix() { }

	[Address(RVA = "0x165F7C8", Offset = "0x165F7C8", Length = "0x48")]
	[Token(Token = "0x6000BCD")]
	public override IXmlSchemaInfo get_SchemaInfo() { }

	[Address(RVA = "0x165DC10", Offset = "0x165DC10", Length = "0x2D4")]
	[Token(Token = "0x6000BB5")]
	public virtual object get_TypedValue() { }

	[Address(RVA = "0x165F720", Offset = "0x165F720", Length = "0x8")]
	[Token(Token = "0x6000BC7")]
	public override object get_UnderlyingObject() { }

	[Address(RVA = "0x165E0C8", Offset = "0x165E0C8", Length = "0x2BC")]
	[Token(Token = "0x6000BB7")]
	public virtual bool get_ValueAsBoolean() { }

	[Address(RVA = "0x165E384", Offset = "0x165E384", Length = "0x2C4")]
	[Token(Token = "0x6000BB8")]
	public virtual DateTime get_ValueAsDateTime() { }

	[Address(RVA = "0x165E648", Offset = "0x165E648", Length = "0x2C4")]
	[Token(Token = "0x6000BB9")]
	public virtual double get_ValueAsDouble() { }

	[Address(RVA = "0x165E90C", Offset = "0x165E90C", Length = "0x2C4")]
	[Token(Token = "0x6000BBA")]
	public virtual int get_ValueAsInt() { }

	[Address(RVA = "0x165EBD0", Offset = "0x165EBD0", Length = "0x2C4")]
	[Token(Token = "0x6000BBB")]
	public virtual long get_ValueAsLong() { }

	[Address(RVA = "0x165DEE4", Offset = "0x165DEE4", Length = "0x1E4")]
	[Token(Token = "0x6000BB6")]
	public virtual Type get_ValueType() { }

	[Address(RVA = "0x165DA88", Offset = "0x165DA88", Length = "0x188")]
	[Token(Token = "0x6000BB4")]
	public virtual XmlSchemaType get_XmlType() { }

	[Address(RVA = "0x165F50C", Offset = "0x165F50C", Length = "0x214")]
	[Token(Token = "0x6000BC1")]
	public override IDictionary<String, String> GetNamespacesInScope(XmlNamespaceScope scope) { }

	[Token(Token = "0x6000BCC")]
	public abstract bool IsSamePosition(XPathNavigator other) { }

	[Address(RVA = "0x165F810", Offset = "0x165F810", Length = "0x10")]
	[Token(Token = "0x6000BCE")]
	internal static bool IsText(XPathNodeType type) { }

	[Address(RVA = "0x165F188", Offset = "0x165F188", Length = "0x198")]
	[Token(Token = "0x6000BBF")]
	public override string LookupNamespace(string prefix) { }

	[Address(RVA = "0x165F320", Offset = "0x165F320", Length = "0x1EC")]
	[Token(Token = "0x6000BC0")]
	public override string LookupPrefix(string namespaceURI) { }

	[Token(Token = "0x6000BC9")]
	public abstract bool MoveToFirstNamespace(XPathNamespaceScope namespaceScope) { }

	[Address(RVA = "0x165F728", Offset = "0x165F728", Length = "0xA0")]
	[Token(Token = "0x6000BC8")]
	public override bool MoveToNamespace(string name) { }

	[Token(Token = "0x6000BCA")]
	public abstract bool MoveToNextNamespace(XPathNamespaceScope namespaceScope) { }

	[Token(Token = "0x6000BCB")]
	public abstract bool MoveToParent() { }

	[Address(RVA = "0x165F178", Offset = "0x165F178", Length = "0x10")]
	[Token(Token = "0x6000BBD")]
	private override object System.ICloneable.Clone() { }

	[Address(RVA = "0x165DA7C", Offset = "0x165DA7C", Length = "0xC")]
	[Token(Token = "0x6000BB3")]
	public virtual string ToString() { }

	[Address(RVA = "0x165EE94", Offset = "0x165EE94", Length = "0x2E4")]
	[Token(Token = "0x6000BBC")]
	public virtual object ValueAs(Type returnType, IXmlNamespaceResolver nsResolver) { }

}

