namespace System.Xml;

[EditorBrowsable(EditorBrowsableState::Never (1))]
[Token(Token = "0x2000066")]
public class XmlTextWriter : XmlWriter
{
	[Token(Token = "0x2000069")]
	private struct Namespace
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40002CA")]
		internal string prefix; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40002CB")]
		internal string ns; //Field offset: 0x8
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40002CC")]
		internal bool declared; //Field offset: 0x10
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x40002CD")]
		internal int prevNsIndex; //Field offset: 0x14

		[Address(RVA = "0x1618DC0", Offset = "0x1618DC0", Length = "0x14")]
		[Token(Token = "0x600057F")]
		internal void Set(string prefix, string ns, bool declared) { }

	}

	[Token(Token = "0x2000067")]
	private enum NamespaceState
	{
		Uninitialized = 0,
		NotDeclaredButInScope = 1,
		DeclaredButNotWrittenOut = 2,
		DeclaredAndWrittenOut = 3,
	}

	[Token(Token = "0x200006A")]
	private enum SpecialAttr
	{
		None = 0,
		XmlSpace = 1,
		XmlLang = 2,
		XmlNs = 3,
	}

	[Token(Token = "0x200006B")]
	private enum State
	{
		Start = 0,
		Prolog = 1,
		PostDTD = 2,
		Element = 3,
		Attribute = 4,
		Content = 5,
		AttrOnly = 6,
		Epilog = 7,
		Error = 8,
		Closed = 9,
	}

	[Token(Token = "0x2000068")]
	private struct TagInfo
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40002C1")]
		internal string name; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40002C2")]
		internal string prefix; //Field offset: 0x8
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40002C3")]
		internal string defaultNs; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40002C4")]
		internal NamespaceState defaultNsState; //Field offset: 0x18
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x40002C5")]
		internal XmlSpace xmlSpace; //Field offset: 0x1C
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x40002C6")]
		internal string xmlLang; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x40002C7")]
		internal int prevNsTop; //Field offset: 0x28
		[FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x40002C8")]
		internal int prefixCount; //Field offset: 0x2C
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x40002C9")]
		internal bool mixed; //Field offset: 0x30

		[Address(RVA = "0x16147C8", Offset = "0x16147C8", Length = "0x2C")]
		[Token(Token = "0x600057E")]
		internal void Init(int nsTop) { }

	}

	[Token(Token = "0x200006C")]
	private enum Token
	{
		PI = 0,
		Doctype = 1,
		Comment = 2,
		CData = 3,
		StartElement = 4,
		EndElement = 5,
		LongEndElement = 6,
		StartAttribute = 7,
		EndAttribute = 8,
		Content = 9,
		Base64 = 10,
		RawData = 11,
		Whitespace = 12,
		Empty = 13,
	}

	[Token(Token = "0x40002B8")]
	private static String[] stateName; //Field offset: 0x0
	[Token(Token = "0x40002B9")]
	private static String[] tokenName; //Field offset: 0x8
	[Token(Token = "0x40002BA")]
	private static readonly State[] stateTableDefault; //Field offset: 0x10
	[Token(Token = "0x40002BB")]
	private static readonly State[] stateTableDocument; //Field offset: 0x18
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40002A0")]
	private TextWriter textWriter; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40002A1")]
	private XmlTextEncoder xmlEncoder; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40002A2")]
	private Encoding encoding; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x40002A3")]
	private Formatting formatting; //Field offset: 0x30
	[FieldOffset(Offset = "0x34")]
	[Token(Token = "0x40002A4")]
	private bool indented; //Field offset: 0x34
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x40002A5")]
	private int indentation; //Field offset: 0x38
	[FieldOffset(Offset = "0x3C")]
	[Token(Token = "0x40002A6")]
	private char indentChar; //Field offset: 0x3C
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x40002A7")]
	private TagInfo[] stack; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x40002A8")]
	private int top; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x40002A9")]
	private State[] stateTable; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x40002AA")]
	private State currentState; //Field offset: 0x58
	[FieldOffset(Offset = "0x5C")]
	[Token(Token = "0x40002AB")]
	private Token lastToken; //Field offset: 0x5C
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x40002AC")]
	private XmlTextWriterBase64Encoder base64Encoder; //Field offset: 0x60
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x40002AD")]
	private char quoteChar; //Field offset: 0x68
	[FieldOffset(Offset = "0x6A")]
	[Token(Token = "0x40002AE")]
	private char curQuoteChar; //Field offset: 0x6A
	[FieldOffset(Offset = "0x6C")]
	[Token(Token = "0x40002AF")]
	private bool namespaces; //Field offset: 0x6C
	[FieldOffset(Offset = "0x70")]
	[Token(Token = "0x40002B0")]
	private SpecialAttr specialAttr; //Field offset: 0x70
	[FieldOffset(Offset = "0x78")]
	[Token(Token = "0x40002B1")]
	private string prefixForXmlNs; //Field offset: 0x78
	[FieldOffset(Offset = "0x80")]
	[Token(Token = "0x40002B2")]
	private bool flush; //Field offset: 0x80
	[FieldOffset(Offset = "0x88")]
	[Token(Token = "0x40002B3")]
	private Namespace[] nsStack; //Field offset: 0x88
	[FieldOffset(Offset = "0x90")]
	[Token(Token = "0x40002B4")]
	private int nsTop; //Field offset: 0x90
	[FieldOffset(Offset = "0x98")]
	[Token(Token = "0x40002B5")]
	private Dictionary<String, Int32> nsHashtable; //Field offset: 0x98
	[FieldOffset(Offset = "0xA0")]
	[Token(Token = "0x40002B6")]
	private bool useNsHashtable; //Field offset: 0xA0
	[FieldOffset(Offset = "0xA8")]
	[Token(Token = "0x40002B7")]
	private XmlCharType xmlCharType; //Field offset: 0xA8

	[Token(Token = "0x17000131")]
	public Stream BaseStream
	{
		[Address(RVA = "0x16149D8", Offset = "0x16149D8", Length = "0x8C")]
		[Token(Token = "0x600054A")]
		 get { } //Length: 140
	}

	[Token(Token = "0x17000133")]
	public Formatting Formatting
	{
		[Address(RVA = "0x1614AD0", Offset = "0x1614AD0", Length = "0x14")]
		[Token(Token = "0x600054C")]
		 set { } //Length: 20
	}

	[Token(Token = "0x17000132")]
	public bool Namespaces
	{
		[Address(RVA = "0x1614A64", Offset = "0x1614A64", Length = "0x6C")]
		[Token(Token = "0x600054B")]
		 set { } //Length: 108
	}

	[Token(Token = "0x17000134")]
	public char QuoteChar
	{
		[Address(RVA = "0x1614AE4", Offset = "0x1614AE4", Length = "0x8C")]
		[Token(Token = "0x600054D")]
		 set { } //Length: 140
	}

	[Token(Token = "0x17000135")]
	public virtual WriteState WriteState
	{
		[Address(RVA = "0x1618268", Offset = "0x1618268", Length = "0x24")]
		[Token(Token = "0x6000564")]
		 get { } //Length: 36
	}

	[Address(RVA = "0x1618EC0", Offset = "0x1618EC0", Length = "0x474")]
	[Token(Token = "0x600057D")]
	private static XmlTextWriter() { }

	[Address(RVA = "0x1614940", Offset = "0x1614940", Length = "0x98")]
	[Token(Token = "0x6000549")]
	public XmlTextWriter(TextWriter w) { }

	[Address(RVA = "0x161467C", Offset = "0x161467C", Length = "0x14C")]
	[Token(Token = "0x6000546")]
	internal XmlTextWriter() { }

	[Address(RVA = "0x16147F4", Offset = "0x16147F4", Length = "0xCC")]
	[Token(Token = "0x6000547")]
	public XmlTextWriter(Stream w, Encoding encoding) { }

	[Address(RVA = "0x16148C0", Offset = "0x16148C0", Length = "0x80")]
	[Token(Token = "0x6000548")]
	public XmlTextWriter(string filename, Encoding encoding) { }

	[Address(RVA = "0x1618C24", Offset = "0x1618C24", Length = "0x19C")]
	[Token(Token = "0x6000570")]
	private void AddNamespace(string prefix, string ns, bool declared) { }

	[Address(RVA = "0x1618DD4", Offset = "0x1618DD4", Length = "0xEC")]
	[Token(Token = "0x6000571")]
	private void AddToNamespaceHashtable(int namespaceIndex) { }

	[Address(RVA = "0x16156FC", Offset = "0x16156FC", Length = "0x520")]
	[Token(Token = "0x6000569")]
	private void AutoComplete(Token token) { }

	[Address(RVA = "0x16150BC", Offset = "0x16150BC", Length = "0x54")]
	[Token(Token = "0x600056A")]
	private void AutoCompleteAll() { }

	[Address(RVA = "0x161828C", Offset = "0x161828C", Length = "0x12C")]
	[Token(Token = "0x6000565")]
	public virtual void Close() { }

	[Address(RVA = "0x16161B4", Offset = "0x16161B4", Length = "0xC8")]
	[Token(Token = "0x6000577")]
	private string FindPrefix(string ns) { }

	[Address(RVA = "0x16183B8", Offset = "0x16183B8", Length = "0x1C")]
	[Token(Token = "0x6000566")]
	public virtual void Flush() { }

	[Address(RVA = "0x1618910", Offset = "0x1618910", Length = "0x24")]
	[Token(Token = "0x600057C")]
	private void FlushEncoders() { }

	[Address(RVA = "0x16170D0", Offset = "0x16170D0", Length = "0x114")]
	[Token(Token = "0x6000573")]
	private string GeneratePrefix() { }

	[Address(RVA = "0x16149D8", Offset = "0x16149D8", Length = "0x8C")]
	[Token(Token = "0x600054A")]
	public Stream get_BaseStream() { }

	[Address(RVA = "0x1618268", Offset = "0x1618268", Length = "0x24")]
	[Token(Token = "0x6000564")]
	public virtual WriteState get_WriteState() { }

	[Address(RVA = "0x1618A14", Offset = "0x1618A14", Length = "0x210")]
	[Token(Token = "0x6000579")]
	private void HandleSpecialAttribute() { }

	[Address(RVA = "0x16184B0", Offset = "0x16184B0", Length = "0xD0")]
	[Token(Token = "0x600056E")]
	private void Indent(bool beforeEndElement) { }

	[Address(RVA = "0x1616614", Offset = "0x1616614", Length = "0x2DC")]
	[Token(Token = "0x600056B")]
	private void InternalWriteEndElement(bool longFormat) { }

	[Address(RVA = "0x1617878", Offset = "0x1617878", Length = "0xFC")]
	[Token(Token = "0x6000574")]
	private void InternalWriteProcessingInstruction(string name, string text) { }

	[Address(RVA = "0x16160D8", Offset = "0x16160D8", Length = "0xDC")]
	[Token(Token = "0x6000575")]
	private int LookupNamespace(string prefix) { }

	[Address(RVA = "0x1616F9C", Offset = "0x1616F9C", Length = "0x134")]
	[Token(Token = "0x6000576")]
	private int LookupNamespaceInCurrentScope(string prefix) { }

	[Address(RVA = "0x16183D4", Offset = "0x16183D4", Length = "0xDC")]
	[Token(Token = "0x6000567")]
	public virtual string LookupPrefix(string ns) { }

	[Address(RVA = "0x1618934", Offset = "0x1618934", Length = "0xE0")]
	[Token(Token = "0x6000572")]
	private void PopNamespaces(int indexFrom, int indexTo) { }

	[Address(RVA = "0x161627C", Offset = "0x161627C", Length = "0x230")]
	[Token(Token = "0x600056F")]
	private void PushNamespace(string prefix, string ns, bool declared) { }

	[Address(RVA = "0x1615FE4", Offset = "0x1615FE4", Length = "0xF4")]
	[Token(Token = "0x600057B")]
	private void PushStack() { }

	[Address(RVA = "0x1614AD0", Offset = "0x1614AD0", Length = "0x14")]
	[Token(Token = "0x600054C")]
	public void set_Formatting(Formatting value) { }

	[Address(RVA = "0x1614A64", Offset = "0x1614A64", Length = "0x6C")]
	[Token(Token = "0x600054B")]
	public void set_Namespaces(bool value) { }

	[Address(RVA = "0x1614AE4", Offset = "0x1614AE4", Length = "0x8C")]
	[Token(Token = "0x600054D")]
	public void set_QuoteChar(char value) { }

	[Address(RVA = "0x1614B78", Offset = "0x1614B78", Length = "0x378")]
	[Token(Token = "0x6000568")]
	private void StartDocument(int standalone) { }

	[Address(RVA = "0x1615534", Offset = "0x1615534", Length = "0x1C8")]
	[Token(Token = "0x6000578")]
	private void ValidateName(string name, bool isNCName) { }

	[Address(RVA = "0x16164AC", Offset = "0x16164AC", Length = "0x160")]
	[Token(Token = "0x600057A")]
	private void VerifyPrefixXml(string prefix, string ns) { }

	[Address(RVA = "0x1618050", Offset = "0x1618050", Length = "0x148")]
	[Token(Token = "0x6000562")]
	public virtual void WriteBase64(Byte[] buffer, int index, int count) { }

	[Address(RVA = "0x1618198", Offset = "0x1618198", Length = "0xD0")]
	[Token(Token = "0x6000563")]
	public virtual void WriteBinHex(Byte[] buffer, int index, int count) { }

	[Address(RVA = "0x1617284", Offset = "0x1617284", Length = "0x1C4")]
	[Token(Token = "0x6000557")]
	public virtual void WriteCData(string text) { }

	[Address(RVA = "0x1617A40", Offset = "0x1617A40", Length = "0xC0")]
	[Token(Token = "0x600055B")]
	public virtual void WriteCharEntity(char ch) { }

	[Address(RVA = "0x1617DE0", Offset = "0x1617DE0", Length = "0xD8")]
	[Token(Token = "0x600055F")]
	public virtual void WriteChars(Char[] buffer, int index, int count) { }

	[Address(RVA = "0x1617448", Offset = "0x1617448", Length = "0x200")]
	[Token(Token = "0x6000558")]
	public virtual void WriteComment(string text) { }

	[Address(RVA = "0x1615110", Offset = "0x1615110", Length = "0x424")]
	[Token(Token = "0x6000551")]
	public virtual void WriteDocType(string name, string pubid, string sysid, string subset) { }

	[Address(RVA = "0x16171E4", Offset = "0x16171E4", Length = "0xA0")]
	[Token(Token = "0x6000556")]
	public virtual void WriteEndAttribute() { }

	[Address(RVA = "0x1618580", Offset = "0x1618580", Length = "0x4C")]
	[Token(Token = "0x600056D")]
	private void WriteEndAttributeQuote() { }

	[Address(RVA = "0x1614F04", Offset = "0x1614F04", Length = "0x1B8")]
	[Token(Token = "0x6000550")]
	public virtual void WriteEndDocument() { }

	[Address(RVA = "0x161660C", Offset = "0x161660C", Length = "0x8")]
	[Token(Token = "0x6000553")]
	public virtual void WriteEndElement() { }

	[Address(RVA = "0x16185CC", Offset = "0x16185CC", Length = "0x344")]
	[Token(Token = "0x600056C")]
	private void WriteEndStartTag(bool empty) { }

	[Address(RVA = "0x1617974", Offset = "0x1617974", Length = "0xCC")]
	[Token(Token = "0x600055A")]
	public virtual void WriteEntityRef(string name) { }

	[Address(RVA = "0x16168F0", Offset = "0x16168F0", Length = "0x8")]
	[Token(Token = "0x6000554")]
	public virtual void WriteFullEndElement() { }

	[Address(RVA = "0x1617648", Offset = "0x1617648", Length = "0x230")]
	[Token(Token = "0x6000559")]
	public virtual void WriteProcessingInstruction(string name, string text) { }

	[Address(RVA = "0x1617F90", Offset = "0x1617F90", Length = "0xC0")]
	[Token(Token = "0x6000561")]
	public virtual void WriteRaw(string data) { }

	[Address(RVA = "0x1617EB8", Offset = "0x1617EB8", Length = "0xD8")]
	[Token(Token = "0x6000560")]
	public virtual void WriteRaw(Char[] buffer, int index, int count) { }

	[Address(RVA = "0x16168F8", Offset = "0x16168F8", Length = "0x6A4")]
	[Token(Token = "0x6000555")]
	public virtual void WriteStartAttribute(string prefix, string localName, string ns) { }

	[Address(RVA = "0x1614EF0", Offset = "0x1614EF0", Length = "0x14")]
	[Token(Token = "0x600054F")]
	public virtual void WriteStartDocument(bool standalone) { }

	[Address(RVA = "0x1614B70", Offset = "0x1614B70", Length = "0x8")]
	[Token(Token = "0x600054E")]
	public virtual void WriteStartDocument() { }

	[Address(RVA = "0x1615C1C", Offset = "0x1615C1C", Length = "0x3C8")]
	[Token(Token = "0x6000552")]
	public virtual void WriteStartElement(string prefix, string localName, string ns) { }

	[Address(RVA = "0x1617C4C", Offset = "0x1617C4C", Length = "0xCC")]
	[Token(Token = "0x600055D")]
	public virtual void WriteString(string text) { }

	[Address(RVA = "0x1617D18", Offset = "0x1617D18", Length = "0xC8")]
	[Token(Token = "0x600055E")]
	public virtual void WriteSurrogateCharEntity(char lowChar, char highChar) { }

	[Address(RVA = "0x1617B00", Offset = "0x1617B00", Length = "0x14C")]
	[Token(Token = "0x600055C")]
	public virtual void WriteWhitespace(string ws) { }

}

