namespace System.Xml;

[Token(Token = "0x2000040")]
internal class ValidatingReaderNodeData
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000138")]
	private string localName; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000139")]
	private string namespaceUri; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400013A")]
	private string prefix; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x400013B")]
	private string nameWPrefix; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x400013C")]
	private string rawValue; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x400013D")]
	private string originalStringValue; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x400013E")]
	private int depth; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x400013F")]
	private AttributePSVIInfo attributePSVIInfo; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4000140")]
	private XmlNodeType nodeType; //Field offset: 0x50
	[FieldOffset(Offset = "0x54")]
	[Token(Token = "0x4000141")]
	private int lineNo; //Field offset: 0x54
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x4000142")]
	private int linePos; //Field offset: 0x58

	[Token(Token = "0x17000050")]
	public AttributePSVIInfo AttInfo
	{
		[Address(RVA = "0x1607248", Offset = "0x1607248", Length = "0x8")]
		[Token(Token = "0x60001E8")]
		 get { } //Length: 8
		[Address(RVA = "0x1607250", Offset = "0x1607250", Length = "0x8")]
		[Token(Token = "0x60001E9")]
		 set { } //Length: 8
	}

	[Token(Token = "0x1700004C")]
	public int Depth
	{
		[Address(RVA = "0x1607210", Offset = "0x1607210", Length = "0x8")]
		[Token(Token = "0x60001E1")]
		 get { } //Length: 8
		[Address(RVA = "0x1607218", Offset = "0x1607218", Length = "0x8")]
		[Token(Token = "0x60001E2")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000051")]
	public int LineNumber
	{
		[Address(RVA = "0x1607258", Offset = "0x1607258", Length = "0x8")]
		[Token(Token = "0x60001EA")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000052")]
	public int LinePosition
	{
		[Address(RVA = "0x1607260", Offset = "0x1607260", Length = "0x8")]
		[Token(Token = "0x60001EB")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000049")]
	public string LocalName
	{
		[Address(RVA = "0x160714C", Offset = "0x160714C", Length = "0x8")]
		[Token(Token = "0x60001DA")]
		 get { } //Length: 8
		[Address(RVA = "0x1607154", Offset = "0x1607154", Length = "0x8")]
		[Token(Token = "0x60001DB")]
		 set { } //Length: 8
	}

	[Token(Token = "0x1700004A")]
	public string Namespace
	{
		[Address(RVA = "0x160715C", Offset = "0x160715C", Length = "0x8")]
		[Token(Token = "0x60001DC")]
		 get { } //Length: 8
		[Address(RVA = "0x1607164", Offset = "0x1607164", Length = "0x8")]
		[Token(Token = "0x60001DD")]
		 set { } //Length: 8
	}

	[Token(Token = "0x1700004F")]
	public XmlNodeType NodeType
	{
		[Address(RVA = "0x1607238", Offset = "0x1607238", Length = "0x8")]
		[Token(Token = "0x60001E6")]
		 get { } //Length: 8
		[Address(RVA = "0x1607240", Offset = "0x1607240", Length = "0x8")]
		[Token(Token = "0x60001E7")]
		 set { } //Length: 8
	}

	[Token(Token = "0x1700004E")]
	public string OriginalStringValue
	{
		[Address(RVA = "0x1607230", Offset = "0x1607230", Length = "0x8")]
		[Token(Token = "0x60001E5")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700004B")]
	public string Prefix
	{
		[Address(RVA = "0x160716C", Offset = "0x160716C", Length = "0x8")]
		[Token(Token = "0x60001DE")]
		 get { } //Length: 8
		[Address(RVA = "0x1607174", Offset = "0x1607174", Length = "0x8")]
		[Token(Token = "0x60001DF")]
		 set { } //Length: 8
	}

	[Token(Token = "0x1700004D")]
	public string RawValue
	{
		[Address(RVA = "0x1607220", Offset = "0x1607220", Length = "0x8")]
		[Token(Token = "0x60001E3")]
		 get { } //Length: 8
		[Address(RVA = "0x1607228", Offset = "0x1607228", Length = "0x8")]
		[Token(Token = "0x60001E4")]
		 set { } //Length: 8
	}

	[Address(RVA = "0x16070B4", Offset = "0x16070B4", Length = "0x20")]
	[Token(Token = "0x60001D8")]
	public ValidatingReaderNodeData() { }

	[Address(RVA = "0x1607120", Offset = "0x1607120", Length = "0x2C")]
	[Token(Token = "0x60001D9")]
	public ValidatingReaderNodeData(XmlNodeType nodeType) { }

	[Address(RVA = "0x16070D4", Offset = "0x16070D4", Length = "0x4C")]
	[Token(Token = "0x60001EC")]
	internal void Clear(XmlNodeType nodeType) { }

	[Address(RVA = "0x1607248", Offset = "0x1607248", Length = "0x8")]
	[Token(Token = "0x60001E8")]
	public AttributePSVIInfo get_AttInfo() { }

	[Address(RVA = "0x1607210", Offset = "0x1607210", Length = "0x8")]
	[Token(Token = "0x60001E1")]
	public int get_Depth() { }

	[Address(RVA = "0x1607258", Offset = "0x1607258", Length = "0x8")]
	[Token(Token = "0x60001EA")]
	public int get_LineNumber() { }

	[Address(RVA = "0x1607260", Offset = "0x1607260", Length = "0x8")]
	[Token(Token = "0x60001EB")]
	public int get_LinePosition() { }

	[Address(RVA = "0x160714C", Offset = "0x160714C", Length = "0x8")]
	[Token(Token = "0x60001DA")]
	public string get_LocalName() { }

	[Address(RVA = "0x160715C", Offset = "0x160715C", Length = "0x8")]
	[Token(Token = "0x60001DC")]
	public string get_Namespace() { }

	[Address(RVA = "0x1607238", Offset = "0x1607238", Length = "0x8")]
	[Token(Token = "0x60001E6")]
	public XmlNodeType get_NodeType() { }

	[Address(RVA = "0x1607230", Offset = "0x1607230", Length = "0x8")]
	[Token(Token = "0x60001E5")]
	public string get_OriginalStringValue() { }

	[Address(RVA = "0x160716C", Offset = "0x160716C", Length = "0x8")]
	[Token(Token = "0x60001DE")]
	public string get_Prefix() { }

	[Address(RVA = "0x1607220", Offset = "0x1607220", Length = "0x8")]
	[Token(Token = "0x60001E3")]
	public string get_RawValue() { }

	[Address(RVA = "0x160717C", Offset = "0x160717C", Length = "0x94")]
	[Token(Token = "0x60001E0")]
	public string GetAtomizedNameWPrefix(XmlNameTable nameTable) { }

	[Address(RVA = "0x1607250", Offset = "0x1607250", Length = "0x8")]
	[Token(Token = "0x60001E9")]
	public void set_AttInfo(AttributePSVIInfo value) { }

	[Address(RVA = "0x1607218", Offset = "0x1607218", Length = "0x8")]
	[Token(Token = "0x60001E2")]
	public void set_Depth(int value) { }

	[Address(RVA = "0x1607154", Offset = "0x1607154", Length = "0x8")]
	[Token(Token = "0x60001DB")]
	public void set_LocalName(string value) { }

	[Address(RVA = "0x1607164", Offset = "0x1607164", Length = "0x8")]
	[Token(Token = "0x60001DD")]
	public void set_Namespace(string value) { }

	[Address(RVA = "0x1607240", Offset = "0x1607240", Length = "0x8")]
	[Token(Token = "0x60001E7")]
	public void set_NodeType(XmlNodeType value) { }

	[Address(RVA = "0x1607174", Offset = "0x1607174", Length = "0x8")]
	[Token(Token = "0x60001DF")]
	public void set_Prefix(string value) { }

	[Address(RVA = "0x1607228", Offset = "0x1607228", Length = "0x8")]
	[Token(Token = "0x60001E4")]
	public void set_RawValue(string value) { }

	[Address(RVA = "0x1607378", Offset = "0x1607378", Length = "0x28")]
	[Token(Token = "0x60001EF")]
	internal void SetItemData(string localName, string prefix, string ns, int depth) { }

	[Address(RVA = "0x16073A0", Offset = "0x16073A0", Length = "0x8")]
	[Token(Token = "0x60001F0")]
	internal void SetItemData(string value) { }

	[Address(RVA = "0x16073A8", Offset = "0x16073A8", Length = "0x8")]
	[Token(Token = "0x60001F1")]
	internal void SetItemData(string value, string originalStringValue) { }

	[Address(RVA = "0x1607268", Offset = "0x1607268", Length = "0x8")]
	[Token(Token = "0x60001ED")]
	internal void SetLineInfo(int lineNo, int linePos) { }

	[Address(RVA = "0x1607270", Offset = "0x1607270", Length = "0x108")]
	[Token(Token = "0x60001EE")]
	internal void SetLineInfo(IXmlLineInfo lineInfo) { }

}

