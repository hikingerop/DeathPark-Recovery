namespace System.Xml;

[Token(Token = "0x200006D")]
internal class XmlUtf8RawTextWriter : XmlRawWriter
{
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40002ED")]
	private readonly bool useAsync; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x40002EE")]
	protected Byte[] bufBytes; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x40002EF")]
	protected Stream stream; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x40002F0")]
	protected Encoding encoding; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x40002F1")]
	protected XmlCharType xmlCharType; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x40002F2")]
	protected int bufPos; //Field offset: 0x50
	[FieldOffset(Offset = "0x54")]
	[Token(Token = "0x40002F3")]
	protected int textPos; //Field offset: 0x54
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x40002F4")]
	protected int contentPos; //Field offset: 0x58
	[FieldOffset(Offset = "0x5C")]
	[Token(Token = "0x40002F5")]
	protected int cdataPos; //Field offset: 0x5C
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x40002F6")]
	protected int attrEndPos; //Field offset: 0x60
	[FieldOffset(Offset = "0x64")]
	[Token(Token = "0x40002F7")]
	protected int bufLen; //Field offset: 0x64
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x40002F8")]
	protected bool writeToNull; //Field offset: 0x68
	[FieldOffset(Offset = "0x69")]
	[Token(Token = "0x40002F9")]
	protected bool hadDoubleBracket; //Field offset: 0x69
	[FieldOffset(Offset = "0x6A")]
	[Token(Token = "0x40002FA")]
	protected bool inAttributeValue; //Field offset: 0x6A
	[FieldOffset(Offset = "0x6C")]
	[Token(Token = "0x40002FB")]
	protected NewLineHandling newLineHandling; //Field offset: 0x6C
	[FieldOffset(Offset = "0x70")]
	[Token(Token = "0x40002FC")]
	protected bool closeOutput; //Field offset: 0x70
	[FieldOffset(Offset = "0x71")]
	[Token(Token = "0x40002FD")]
	protected bool omitXmlDeclaration; //Field offset: 0x71
	[FieldOffset(Offset = "0x78")]
	[Token(Token = "0x40002FE")]
	protected string newLineChars; //Field offset: 0x78
	[FieldOffset(Offset = "0x80")]
	[Token(Token = "0x40002FF")]
	protected bool checkCharacters; //Field offset: 0x80
	[FieldOffset(Offset = "0x84")]
	[Token(Token = "0x4000300")]
	protected XmlStandalone standalone; //Field offset: 0x84
	[FieldOffset(Offset = "0x88")]
	[Token(Token = "0x4000301")]
	protected XmlOutputMethod outputMethod; //Field offset: 0x88
	[FieldOffset(Offset = "0x8C")]
	[Token(Token = "0x4000302")]
	protected bool autoXmlDeclaration; //Field offset: 0x8C
	[FieldOffset(Offset = "0x8D")]
	[Token(Token = "0x4000303")]
	protected bool mergeCDataSections; //Field offset: 0x8D

	[Token(Token = "0x17000136")]
	internal virtual bool SupportsNamespaceDeclarationInChunks
	{
		[Address(RVA = "0x161A168", Offset = "0x161A168", Length = "0x8")]
		[Token(Token = "0x600058C")]
		internal get { } //Length: 8
	}

	[Address(RVA = "0x1619334", Offset = "0x1619334", Length = "0xD8")]
	[Token(Token = "0x6000580")]
	protected XmlUtf8RawTextWriter(XmlWriterSettings settings) { }

	[Address(RVA = "0x1619748", Offset = "0x1619748", Length = "0x144")]
	[Token(Token = "0x6000581")]
	public XmlUtf8RawTextWriter(Stream stream, XmlWriterSettings settings) { }

	[Address(RVA = "0x161BDB4", Offset = "0x161BDB4", Length = "0x1C")]
	[Token(Token = "0x60005AE")]
	protected static Byte* AmpEntity(Byte* pDst) { }

	[Address(RVA = "0x161BE28", Offset = "0x161BE28", Length = "0x1C")]
	[Token(Token = "0x60005B2")]
	protected static Byte* CarriageReturnEntity(Byte* pDst) { }

	[Address(RVA = "0x161C304", Offset = "0x161C304", Length = "0xBC")]
	[Token(Token = "0x60005B3")]
	private static Byte* CharEntity(Byte* pDst, char ch) { }

	[Address(RVA = "0x161C498", Offset = "0x161C498", Length = "0xCC")]
	[Token(Token = "0x60005AA")]
	internal static void CharToUTF8(ref Char* pSrc, Char* pSrcEnd, ref Byte* pDst) { }

	[Address(RVA = "0x161BAF0", Offset = "0x161BAF0", Length = "0xF0")]
	[Token(Token = "0x600059A")]
	public virtual void Close() { }

	[Address(RVA = "0x161C3C0", Offset = "0x161C3C0", Length = "0xD8")]
	[Token(Token = "0x60005A8")]
	internal void EncodeChar(ref Char* pSrc, Char* pSrcEnd, ref Byte* pDst) { }

	[Address(RVA = "0x161C09C", Offset = "0x161C09C", Length = "0x44")]
	[Token(Token = "0x60005A9")]
	internal static Byte* EncodeMultibyteUTF8(int ch, Byte* pDst) { }

	[Address(RVA = "0x161BE60", Offset = "0x161BE60", Length = "0x18C")]
	[Token(Token = "0x60005A6")]
	private static Byte* EncodeSurrogate(Char* pSrc, Char* pSrcEnd, Byte* pDst) { }

	[Address(RVA = "0x161BBE4", Offset = "0x161BBE4", Length = "0x3C")]
	[Token(Token = "0x600059B")]
	public virtual void Flush() { }

	[Address(RVA = "0x161BC20", Offset = "0x161BC20", Length = "0x194")]
	[Token(Token = "0x600059C")]
	protected override void FlushBuffer() { }

	[Address(RVA = "0x161BBE0", Offset = "0x161BBE0", Length = "0x4")]
	[Token(Token = "0x600059D")]
	private void FlushEncoder() { }

	[Address(RVA = "0x161A168", Offset = "0x161A168", Length = "0x8")]
	[Token(Token = "0x600058C")]
	internal virtual bool get_SupportsNamespaceDeclarationInChunks() { }

	[Address(RVA = "0x161BDE0", Offset = "0x161BDE0", Length = "0x10")]
	[Token(Token = "0x60005AD")]
	protected static Byte* GtEntity(Byte* pDst) { }

	[Address(RVA = "0x161BFEC", Offset = "0x161BFEC", Length = "0xB0")]
	[Token(Token = "0x60005A7")]
	private Byte* InvalidXmlChar(int ch, Byte* pDst, bool entitize) { }

	[Address(RVA = "0x161C2F4", Offset = "0x161C2F4", Length = "0x10")]
	[Token(Token = "0x60005A5")]
	private static bool IsSurrogateByte(byte b) { }

	[Address(RVA = "0x161BE44", Offset = "0x161BE44", Length = "0x1C")]
	[Token(Token = "0x60005B1")]
	protected static Byte* LineFeedEntity(Byte* pDst) { }

	[Address(RVA = "0x161BDD0", Offset = "0x161BDD0", Length = "0x10")]
	[Token(Token = "0x60005AC")]
	protected static Byte* LtEntity(Byte* pDst) { }

	[Address(RVA = "0x161BDF0", Offset = "0x161BDF0", Length = "0x1C")]
	[Token(Token = "0x60005AF")]
	protected static Byte* QuoteEntity(Byte* pDst) { }

	[Address(RVA = "0x161C2B8", Offset = "0x161C2B8", Length = "0x18")]
	[Token(Token = "0x60005B5")]
	protected static Byte* RawEndCData(Byte* pDst) { }

	[Address(RVA = "0x161C2D0", Offset = "0x161C2D0", Length = "0x24")]
	[Token(Token = "0x60005B4")]
	protected static Byte* RawStartCData(Byte* pDst) { }

	[Address(RVA = "0x16199E0", Offset = "0x16199E0", Length = "0x3C")]
	[Token(Token = "0x60005A0")]
	protected void RawText(string s) { }

	[Address(RVA = "0x161C134", Offset = "0x161C134", Length = "0x184")]
	[Token(Token = "0x60005A1")]
	protected void RawText(Char* pSrcBegin, Char* pSrcEnd) { }

	[Address(RVA = "0x1619D28", Offset = "0x1619D28", Length = "0x48")]
	[Token(Token = "0x6000586")]
	internal virtual void StartElementContent() { }

	[Address(RVA = "0x161BE0C", Offset = "0x161BE0C", Length = "0x1C")]
	[Token(Token = "0x60005B0")]
	protected static Byte* TabEntity(Byte* pDst) { }

	[Address(RVA = "0x161940C", Offset = "0x161940C", Length = "0x33C")]
	[Token(Token = "0x60005B6")]
	protected void ValidateContentChars(string chars, string propertyName, bool allowOnlyWhitespace) { }

	[Address(RVA = "0x161B09C", Offset = "0x161B09C", Length = "0x308")]
	[Token(Token = "0x600059E")]
	protected void WriteAttributeTextBlock(Char* pSrc, Char* pSrcEnd) { }

	[Address(RVA = "0x161A2B0", Offset = "0x161A2B0", Length = "0x25C")]
	[Token(Token = "0x600058F")]
	public virtual void WriteCData(string text) { }

	[Address(RVA = "0x161A50C", Offset = "0x161A50C", Length = "0x338")]
	[Token(Token = "0x60005A4")]
	protected void WriteCDataSection(string text) { }

	[Address(RVA = "0x161AE80", Offset = "0x161AE80", Length = "0x1CC")]
	[Token(Token = "0x6000593")]
	public virtual void WriteCharEntity(char ch) { }

	[Address(RVA = "0x161B7F0", Offset = "0x161B7F0", Length = "0x40")]
	[Token(Token = "0x6000597")]
	public virtual void WriteChars(Char[] buffer, int index, int count) { }

	[Address(RVA = "0x161A844", Offset = "0x161A844", Length = "0x158")]
	[Token(Token = "0x6000590")]
	public virtual void WriteComment(string text) { }

	[Address(RVA = "0x161A99C", Offset = "0x161A99C", Length = "0x31C")]
	[Token(Token = "0x60005A3")]
	protected void WriteCommentOrPi(string text, int stopChar) { }

	[Address(RVA = "0x1619A94", Offset = "0x1619A94", Length = "0x1F0")]
	[Token(Token = "0x6000584")]
	public virtual void WriteDocType(string name, string pubid, string sysid, string subset) { }

	[Address(RVA = "0x161B3A4", Offset = "0x161B3A4", Length = "0x2AC")]
	[Token(Token = "0x600059F")]
	protected void WriteElementTextBlock(Char* pSrc, Char* pSrcEnd) { }

	[Address(RVA = "0x161A0C8", Offset = "0x161A0C8", Length = "0x4C")]
	[Token(Token = "0x600058A")]
	public virtual void WriteEndAttribute() { }

	[Address(RVA = "0x1619D70", Offset = "0x1619D70", Length = "0x158")]
	[Token(Token = "0x6000587")]
	internal virtual void WriteEndElement(string prefix, string localName, string ns) { }

	[Address(RVA = "0x161A264", Offset = "0x161A264", Length = "0x4C")]
	[Token(Token = "0x600058E")]
	internal virtual void WriteEndNamespaceDeclaration() { }

	[Address(RVA = "0x161ADE0", Offset = "0x161ADE0", Length = "0xA0")]
	[Token(Token = "0x6000592")]
	public virtual void WriteEntityRef(string name) { }

	[Address(RVA = "0x1619EC8", Offset = "0x1619EC8", Length = "0xF4")]
	[Token(Token = "0x6000588")]
	internal virtual void WriteFullEndElement(string prefix, string localName, string ns) { }

	[Address(RVA = "0x161A114", Offset = "0x161A114", Length = "0x54")]
	[Token(Token = "0x600058B")]
	internal virtual void WriteNamespaceDeclaration(string prefix, string namespaceName) { }

	[Address(RVA = "0x161C0E0", Offset = "0x161C0E0", Length = "0x54")]
	[Token(Token = "0x60005AB")]
	protected Byte* WriteNewLine(Byte* pDst) { }

	[Address(RVA = "0x161ACB8", Offset = "0x161ACB8", Length = "0x128")]
	[Token(Token = "0x6000591")]
	public virtual void WriteProcessingInstruction(string name, string text) { }

	[Address(RVA = "0x161B830", Offset = "0x161B830", Length = "0x40")]
	[Token(Token = "0x6000598")]
	public virtual void WriteRaw(Char[] buffer, int index, int count) { }

	[Address(RVA = "0x161BAA8", Offset = "0x161BAA8", Length = "0x48")]
	[Token(Token = "0x6000599")]
	public virtual void WriteRaw(string data) { }

	[Address(RVA = "0x161B870", Offset = "0x161B870", Length = "0x238")]
	[Token(Token = "0x60005A2")]
	protected void WriteRawWithCharChecking(Char* pSrcBegin, Char* pSrcEnd) { }

	[Address(RVA = "0x1619FBC", Offset = "0x1619FBC", Length = "0x10C")]
	[Token(Token = "0x6000589")]
	public virtual void WriteStartAttribute(string prefix, string localName, string ns) { }

	[Address(RVA = "0x1619C84", Offset = "0x1619C84", Length = "0xA4")]
	[Token(Token = "0x6000585")]
	public virtual void WriteStartElement(string prefix, string localName, string ns) { }

	[Address(RVA = "0x161A170", Offset = "0x161A170", Length = "0xF4")]
	[Token(Token = "0x600058D")]
	internal virtual void WriteStartNamespaceDeclaration(string prefix) { }

	[Address(RVA = "0x161B650", Offset = "0x161B650", Length = "0x50")]
	[Token(Token = "0x6000595")]
	public virtual void WriteString(string text) { }

	[Address(RVA = "0x161B6A0", Offset = "0x161B6A0", Length = "0x150")]
	[Token(Token = "0x6000596")]
	public virtual void WriteSurrogateCharEntity(char lowChar, char highChar) { }

	[Address(RVA = "0x161B04C", Offset = "0x161B04C", Length = "0x50")]
	[Token(Token = "0x6000594")]
	public virtual void WriteWhitespace(string ws) { }

	[Address(RVA = "0x1619A1C", Offset = "0x1619A1C", Length = "0x78")]
	[Token(Token = "0x6000583")]
	internal virtual void WriteXmlDeclaration(string xmldecl) { }

	[Address(RVA = "0x161988C", Offset = "0x161988C", Length = "0x154")]
	[Token(Token = "0x6000582")]
	internal virtual void WriteXmlDeclaration(XmlStandalone standalone) { }

}

