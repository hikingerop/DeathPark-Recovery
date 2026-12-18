namespace System.Xml;

[Token(Token = "0x200004A")]
internal class XmlEncodedRawTextWriter : XmlRawWriter
{
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x400015B")]
	private readonly bool useAsync; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x400015C")]
	protected Byte[] bufBytes; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x400015D")]
	protected Stream stream; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x400015E")]
	protected Encoding encoding; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x400015F")]
	protected XmlCharType xmlCharType; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4000160")]
	protected int bufPos; //Field offset: 0x50
	[FieldOffset(Offset = "0x54")]
	[Token(Token = "0x4000161")]
	protected int textPos; //Field offset: 0x54
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x4000162")]
	protected int contentPos; //Field offset: 0x58
	[FieldOffset(Offset = "0x5C")]
	[Token(Token = "0x4000163")]
	protected int cdataPos; //Field offset: 0x5C
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x4000164")]
	protected int attrEndPos; //Field offset: 0x60
	[FieldOffset(Offset = "0x64")]
	[Token(Token = "0x4000165")]
	protected int bufLen; //Field offset: 0x64
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x4000166")]
	protected bool writeToNull; //Field offset: 0x68
	[FieldOffset(Offset = "0x69")]
	[Token(Token = "0x4000167")]
	protected bool hadDoubleBracket; //Field offset: 0x69
	[FieldOffset(Offset = "0x6A")]
	[Token(Token = "0x4000168")]
	protected bool inAttributeValue; //Field offset: 0x6A
	[FieldOffset(Offset = "0x6C")]
	[Token(Token = "0x4000169")]
	protected int bufBytesUsed; //Field offset: 0x6C
	[FieldOffset(Offset = "0x70")]
	[Token(Token = "0x400016A")]
	protected Char[] bufChars; //Field offset: 0x70
	[FieldOffset(Offset = "0x78")]
	[Token(Token = "0x400016B")]
	protected Encoder encoder; //Field offset: 0x78
	[FieldOffset(Offset = "0x80")]
	[Token(Token = "0x400016C")]
	protected TextWriter writer; //Field offset: 0x80
	[FieldOffset(Offset = "0x88")]
	[Token(Token = "0x400016D")]
	protected bool trackTextContent; //Field offset: 0x88
	[FieldOffset(Offset = "0x89")]
	[Token(Token = "0x400016E")]
	protected bool inTextContent; //Field offset: 0x89
	[FieldOffset(Offset = "0x8C")]
	[Token(Token = "0x400016F")]
	private int lastMarkPos; //Field offset: 0x8C
	[FieldOffset(Offset = "0x90")]
	[Token(Token = "0x4000170")]
	private Int32[] textContentMarks; //Field offset: 0x90
	[FieldOffset(Offset = "0x98")]
	[Token(Token = "0x4000171")]
	private CharEntityEncoderFallback charEntityFallback; //Field offset: 0x98
	[FieldOffset(Offset = "0xA0")]
	[Token(Token = "0x4000172")]
	protected NewLineHandling newLineHandling; //Field offset: 0xA0
	[FieldOffset(Offset = "0xA4")]
	[Token(Token = "0x4000173")]
	protected bool closeOutput; //Field offset: 0xA4
	[FieldOffset(Offset = "0xA5")]
	[Token(Token = "0x4000174")]
	protected bool omitXmlDeclaration; //Field offset: 0xA5
	[FieldOffset(Offset = "0xA8")]
	[Token(Token = "0x4000175")]
	protected string newLineChars; //Field offset: 0xA8
	[FieldOffset(Offset = "0xB0")]
	[Token(Token = "0x4000176")]
	protected bool checkCharacters; //Field offset: 0xB0
	[FieldOffset(Offset = "0xB4")]
	[Token(Token = "0x4000177")]
	protected XmlStandalone standalone; //Field offset: 0xB4
	[FieldOffset(Offset = "0xB8")]
	[Token(Token = "0x4000178")]
	protected XmlOutputMethod outputMethod; //Field offset: 0xB8
	[FieldOffset(Offset = "0xBC")]
	[Token(Token = "0x4000179")]
	protected bool autoXmlDeclaration; //Field offset: 0xBC
	[FieldOffset(Offset = "0xBD")]
	[Token(Token = "0x400017A")]
	protected bool mergeCDataSections; //Field offset: 0xBD

	[Token(Token = "0x17000079")]
	internal virtual bool SupportsNamespaceDeclarationInChunks
	{
		[Address(RVA = "0x160B60C", Offset = "0x160B60C", Length = "0x8")]
		[Token(Token = "0x600028C")]
		internal get { } //Length: 8
	}

	[Address(RVA = "0x160A814", Offset = "0x160A814", Length = "0xD8")]
	[Token(Token = "0x600027F")]
	protected XmlEncodedRawTextWriter(XmlWriterSettings settings) { }

	[Address(RVA = "0x1606B08", Offset = "0x1606B08", Length = "0xD8")]
	[Token(Token = "0x6000280")]
	public XmlEncodedRawTextWriter(TextWriter writer, XmlWriterSettings settings) { }

	[Address(RVA = "0x1606BE4", Offset = "0x1606BE4", Length = "0x288")]
	[Token(Token = "0x6000281")]
	public XmlEncodedRawTextWriter(Stream stream, XmlWriterSettings settings) { }

	[Address(RVA = "0x160D380", Offset = "0x160D380", Length = "0x24")]
	[Token(Token = "0x60002AE")]
	protected static Char* AmpEntity(Char* pDst) { }

	[Address(RVA = "0x160D420", Offset = "0x160D420", Length = "0x24")]
	[Token(Token = "0x60002B2")]
	protected static Char* CarriageReturnEntity(Char* pDst) { }

	[Address(RVA = "0x160AD98", Offset = "0x160AD98", Length = "0x70")]
	[Token(Token = "0x60002A9")]
	protected void ChangeTextContentMark(bool value) { }

	[Address(RVA = "0x160D838", Offset = "0x160D838", Length = "0xC0")]
	[Token(Token = "0x60002B3")]
	private static Char* CharEntity(Char* pDst, char ch) { }

	[Address(RVA = "0x160CEB8", Offset = "0x160CEB8", Length = "0x7C")]
	[Token(Token = "0x600029A")]
	public virtual void Close() { }

	[Address(RVA = "0x160D8F8", Offset = "0x160D8F8", Length = "0xA4")]
	[Token(Token = "0x60002A8")]
	internal void EncodeChar(ref Char* pSrc, Char* pSrcEnd, ref Char* pDst) { }

	[Address(RVA = "0x160D24C", Offset = "0x160D24C", Length = "0x134")]
	[Token(Token = "0x600029D")]
	private void EncodeChars(int startOffset, int endOffset, bool writeAllToStream) { }

	[Address(RVA = "0x160D468", Offset = "0x160D468", Length = "0x154")]
	[Token(Token = "0x60002A6")]
	private static Char* EncodeSurrogate(Char* pSrc, Char* pSrcEnd, Char* pDst) { }

	[Address(RVA = "0x160CFD0", Offset = "0x160CFD0", Length = "0x58")]
	[Token(Token = "0x600029B")]
	public virtual void Flush() { }

	[Address(RVA = "0x160D028", Offset = "0x160D028", Length = "0x224")]
	[Token(Token = "0x600029C")]
	protected override void FlushBuffer() { }

	[Address(RVA = "0x160CF34", Offset = "0x160CF34", Length = "0x9C")]
	[Token(Token = "0x600029E")]
	private void FlushEncoder() { }

	[Address(RVA = "0x160B60C", Offset = "0x160B60C", Length = "0x8")]
	[Token(Token = "0x600028C")]
	internal virtual bool get_SupportsNamespaceDeclarationInChunks() { }

	[Address(RVA = "0x160D99C", Offset = "0x160D99C", Length = "0x80")]
	[Token(Token = "0x60002AA")]
	private void GrowTextContentMarks() { }

	[Address(RVA = "0x160D3BC", Offset = "0x160D3BC", Length = "0x18")]
	[Token(Token = "0x60002AD")]
	protected static Char* GtEntity(Char* pDst) { }

	[Address(RVA = "0x160D5BC", Offset = "0x160D5BC", Length = "0x64")]
	[Token(Token = "0x60002A7")]
	private Char* InvalidXmlChar(int ch, Char* pDst, bool entitize) { }

	[Address(RVA = "0x160D444", Offset = "0x160D444", Length = "0x24")]
	[Token(Token = "0x60002B1")]
	protected static Char* LineFeedEntity(Char* pDst) { }

	[Address(RVA = "0x160D3A4", Offset = "0x160D3A4", Length = "0x18")]
	[Token(Token = "0x60002AC")]
	protected static Char* LtEntity(Char* pDst) { }

	[Address(RVA = "0x160D3D4", Offset = "0x160D3D4", Length = "0x28")]
	[Token(Token = "0x60002AF")]
	protected static Char* QuoteEntity(Char* pDst) { }

	[Address(RVA = "0x160D7E4", Offset = "0x160D7E4", Length = "0x1C")]
	[Token(Token = "0x60002B5")]
	protected static Char* RawEndCData(Char* pDst) { }

	[Address(RVA = "0x160D800", Offset = "0x160D800", Length = "0x38")]
	[Token(Token = "0x60002B4")]
	protected static Char* RawStartCData(Char* pDst) { }

	[Address(RVA = "0x160D67C", Offset = "0x160D67C", Length = "0x168")]
	[Token(Token = "0x60002A2")]
	protected void RawText(Char* pSrcBegin, Char* pSrcEnd) { }

	[Address(RVA = "0x160AE08", Offset = "0x160AE08", Length = "0x3C")]
	[Token(Token = "0x60002A1")]
	protected void RawText(string s) { }

	[Address(RVA = "0x160B174", Offset = "0x160B174", Length = "0x44")]
	[Token(Token = "0x6000286")]
	internal virtual void StartElementContent() { }

	[Address(RVA = "0x160D3FC", Offset = "0x160D3FC", Length = "0x24")]
	[Token(Token = "0x60002B0")]
	protected static Char* TabEntity(Char* pDst) { }

	[Address(RVA = "0x160A8EC", Offset = "0x160A8EC", Length = "0x33C")]
	[Token(Token = "0x60002B6")]
	protected void ValidateContentChars(string chars, string propertyName, bool allowOnlyWhitespace) { }

	[Address(RVA = "0x160C4E8", Offset = "0x160C4E8", Length = "0x2FC")]
	[Token(Token = "0x600029F")]
	protected void WriteAttributeTextBlock(Char* pSrc, Char* pSrcEnd) { }

	[Address(RVA = "0x160B7A0", Offset = "0x160B7A0", Length = "0x1E0")]
	[Token(Token = "0x600028F")]
	public virtual void WriteCData(string text) { }

	[Address(RVA = "0x160B980", Offset = "0x160B980", Length = "0x31C")]
	[Token(Token = "0x60002A5")]
	protected void WriteCDataSection(string text) { }

	[Address(RVA = "0x160C2B8", Offset = "0x160C2B8", Length = "0x1C4")]
	[Token(Token = "0x6000293")]
	public virtual void WriteCharEntity(char ch) { }

	[Address(RVA = "0x160CC28", Offset = "0x160CC28", Length = "0x88")]
	[Token(Token = "0x6000297")]
	public virtual void WriteChars(Char[] buffer, int index, int count) { }

	[Address(RVA = "0x160BC9C", Offset = "0x160BC9C", Length = "0x12C")]
	[Token(Token = "0x6000290")]
	public virtual void WriteComment(string text) { }

	[Address(RVA = "0x160BDC8", Offset = "0x160BDC8", Length = "0x2F8")]
	[Token(Token = "0x60002A4")]
	protected void WriteCommentOrPi(string text, int stopChar) { }

	[Address(RVA = "0x160AEBC", Offset = "0x160AEBC", Length = "0x1F0")]
	[Token(Token = "0x6000284")]
	public virtual void WriteDocType(string name, string pubid, string sysid, string subset) { }

	[Address(RVA = "0x160C7E4", Offset = "0x160C7E4", Length = "0x290")]
	[Token(Token = "0x60002A0")]
	protected void WriteElementTextBlock(Char* pSrc, Char* pSrcEnd) { }

	[Address(RVA = "0x160B550", Offset = "0x160B550", Length = "0x68")]
	[Token(Token = "0x600028A")]
	public virtual void WriteEndAttribute() { }

	[Address(RVA = "0x160B1B8", Offset = "0x160B1B8", Length = "0x170")]
	[Token(Token = "0x6000287")]
	internal virtual void WriteEndElement(string prefix, string localName, string ns) { }

	[Address(RVA = "0x160B738", Offset = "0x160B738", Length = "0x68")]
	[Token(Token = "0x600028E")]
	internal virtual void WriteEndNamespaceDeclaration() { }

	[Address(RVA = "0x160C1EC", Offset = "0x160C1EC", Length = "0xCC")]
	[Token(Token = "0x6000292")]
	public virtual void WriteEntityRef(string name) { }

	[Address(RVA = "0x160B328", Offset = "0x160B328", Length = "0x108")]
	[Token(Token = "0x6000288")]
	internal virtual void WriteFullEndElement(string prefix, string localName, string ns) { }

	[Address(RVA = "0x160B5B8", Offset = "0x160B5B8", Length = "0x54")]
	[Token(Token = "0x600028B")]
	internal virtual void WriteNamespaceDeclaration(string prefix, string namespaceName) { }

	[Address(RVA = "0x160D620", Offset = "0x160D620", Length = "0x5C")]
	[Token(Token = "0x60002AB")]
	protected Char* WriteNewLine(Char* pDst) { }

	[Address(RVA = "0x160C0C0", Offset = "0x160C0C0", Length = "0x12C")]
	[Token(Token = "0x6000291")]
	public virtual void WriteProcessingInstruction(string name, string text) { }

	[Address(RVA = "0x1606F54", Offset = "0x1606F54", Length = "0x7C")]
	[Token(Token = "0x6000298")]
	public virtual void WriteRaw(Char[] buffer, int index, int count) { }

	[Address(RVA = "0x1606EAC", Offset = "0x1606EAC", Length = "0x64")]
	[Token(Token = "0x6000299")]
	public virtual void WriteRaw(string data) { }

	[Address(RVA = "0x160CCB0", Offset = "0x160CCB0", Length = "0x208")]
	[Token(Token = "0x60002A3")]
	protected void WriteRawWithCharChecking(Char* pSrcBegin, Char* pSrcEnd) { }

	[Address(RVA = "0x160B430", Offset = "0x160B430", Length = "0x120")]
	[Token(Token = "0x6000289")]
	public virtual void WriteStartAttribute(string prefix, string localName, string ns) { }

	[Address(RVA = "0x160B0AC", Offset = "0x160B0AC", Length = "0xC8")]
	[Token(Token = "0x6000285")]
	public virtual void WriteStartElement(string prefix, string localName, string ns) { }

	[Address(RVA = "0x160B614", Offset = "0x160B614", Length = "0x124")]
	[Token(Token = "0x600028D")]
	internal virtual void WriteStartNamespaceDeclaration(string prefix) { }

	[Address(RVA = "0x160CA74", Offset = "0x160CA74", Length = "0x6C")]
	[Token(Token = "0x6000295")]
	public virtual void WriteString(string text) { }

	[Address(RVA = "0x160CAE0", Offset = "0x160CAE0", Length = "0x148")]
	[Token(Token = "0x6000296")]
	public virtual void WriteSurrogateCharEntity(char lowChar, char highChar) { }

	[Address(RVA = "0x160C47C", Offset = "0x160C47C", Length = "0x6C")]
	[Token(Token = "0x6000294")]
	public virtual void WriteWhitespace(string ws) { }

	[Address(RVA = "0x160AE44", Offset = "0x160AE44", Length = "0x78")]
	[Token(Token = "0x6000283")]
	internal virtual void WriteXmlDeclaration(string xmldecl) { }

	[Address(RVA = "0x160AC28", Offset = "0x160AC28", Length = "0x170")]
	[Token(Token = "0x6000282")]
	internal virtual void WriteXmlDeclaration(XmlStandalone standalone) { }

}

