namespace System.Data;

[Token(Token = "0x20000A2")]
internal sealed class DataTextWriter : XmlWriter
{
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000346")]
	private XmlWriter _xmltextWriter; //Field offset: 0x18

	[Token(Token = "0x17000120")]
	internal Stream BaseStream
	{
		[Address(RVA = "0x14D358C", Offset = "0x14D358C", Length = "0x88")]
		[Token(Token = "0x6000826")]
		internal get { } //Length: 136
	}

	[Token(Token = "0x17000121")]
	public virtual WriteState WriteState
	{
		[Address(RVA = "0x14D38B8", Offset = "0x14D38B8", Length = "0x20")]
		[Token(Token = "0x600083D")]
		 get { } //Length: 32
	}

	[Address(RVA = "0x14D3564", Offset = "0x14D3564", Length = "0x28")]
	[Token(Token = "0x6000825")]
	private DataTextWriter(XmlWriter w) { }

	[Address(RVA = "0x14D38D8", Offset = "0x14D38D8", Length = "0x20")]
	[Token(Token = "0x600083E")]
	public virtual void Close() { }

	[Address(RVA = "0x14D1140", Offset = "0x14D1140", Length = "0x5C")]
	[Token(Token = "0x6000824")]
	internal static XmlWriter CreateWriter(XmlWriter xw) { }

	[Address(RVA = "0x14D38F8", Offset = "0x14D38F8", Length = "0x20")]
	[Token(Token = "0x600083F")]
	public virtual void Flush() { }

	[Address(RVA = "0x14D358C", Offset = "0x14D358C", Length = "0x88")]
	[Token(Token = "0x6000826")]
	internal Stream get_BaseStream() { }

	[Address(RVA = "0x14D38B8", Offset = "0x14D38B8", Length = "0x20")]
	[Token(Token = "0x600083D")]
	public virtual WriteState get_WriteState() { }

	[Address(RVA = "0x14D3918", Offset = "0x14D3918", Length = "0x20")]
	[Token(Token = "0x6000840")]
	public virtual string LookupPrefix(string ns) { }

	[Address(RVA = "0x14D3878", Offset = "0x14D3878", Length = "0x20")]
	[Token(Token = "0x600083B")]
	public virtual void WriteBase64(Byte[] buffer, int index, int count) { }

	[Address(RVA = "0x14D3898", Offset = "0x14D3898", Length = "0x20")]
	[Token(Token = "0x600083C")]
	public virtual void WriteBinHex(Byte[] buffer, int index, int count) { }

	[Address(RVA = "0x14D3718", Offset = "0x14D3718", Length = "0x20")]
	[Token(Token = "0x6000830")]
	public virtual void WriteCData(string text) { }

	[Address(RVA = "0x14D3798", Offset = "0x14D3798", Length = "0x20")]
	[Token(Token = "0x6000834")]
	public virtual void WriteCharEntity(char ch) { }

	[Address(RVA = "0x14D3818", Offset = "0x14D3818", Length = "0x20")]
	[Token(Token = "0x6000838")]
	public virtual void WriteChars(Char[] buffer, int index, int count) { }

	[Address(RVA = "0x14D3738", Offset = "0x14D3738", Length = "0x20")]
	[Token(Token = "0x6000831")]
	public virtual void WriteComment(string text) { }

	[Address(RVA = "0x14D366C", Offset = "0x14D366C", Length = "0x1C")]
	[Token(Token = "0x600082A")]
	public virtual void WriteDocType(string name, string pubid, string sysid, string subset) { }

	[Address(RVA = "0x14D36F8", Offset = "0x14D36F8", Length = "0x20")]
	[Token(Token = "0x600082F")]
	public virtual void WriteEndAttribute() { }

	[Address(RVA = "0x14D3650", Offset = "0x14D3650", Length = "0x1C")]
	[Token(Token = "0x6000829")]
	public virtual void WriteEndDocument() { }

	[Address(RVA = "0x14D36A4", Offset = "0x14D36A4", Length = "0x1C")]
	[Token(Token = "0x600082C")]
	public virtual void WriteEndElement() { }

	[Address(RVA = "0x14D3778", Offset = "0x14D3778", Length = "0x20")]
	[Token(Token = "0x6000833")]
	public virtual void WriteEntityRef(string name) { }

	[Address(RVA = "0x14D36C0", Offset = "0x14D36C0", Length = "0x1C")]
	[Token(Token = "0x600082D")]
	public virtual void WriteFullEndElement() { }

	[Address(RVA = "0x14D3758", Offset = "0x14D3758", Length = "0x20")]
	[Token(Token = "0x6000832")]
	public virtual void WriteProcessingInstruction(string name, string text) { }

	[Address(RVA = "0x14D3838", Offset = "0x14D3838", Length = "0x20")]
	[Token(Token = "0x6000839")]
	public virtual void WriteRaw(Char[] buffer, int index, int count) { }

	[Address(RVA = "0x14D3858", Offset = "0x14D3858", Length = "0x20")]
	[Token(Token = "0x600083A")]
	public virtual void WriteRaw(string data) { }

	[Address(RVA = "0x14D36DC", Offset = "0x14D36DC", Length = "0x1C")]
	[Token(Token = "0x600082E")]
	public virtual void WriteStartAttribute(string prefix, string localName, string ns) { }

	[Address(RVA = "0x14D3614", Offset = "0x14D3614", Length = "0x1C")]
	[Token(Token = "0x6000827")]
	public virtual void WriteStartDocument() { }

	[Address(RVA = "0x14D3630", Offset = "0x14D3630", Length = "0x20")]
	[Token(Token = "0x6000828")]
	public virtual void WriteStartDocument(bool standalone) { }

	[Address(RVA = "0x14D3688", Offset = "0x14D3688", Length = "0x1C")]
	[Token(Token = "0x600082B")]
	public virtual void WriteStartElement(string prefix, string localName, string ns) { }

	[Address(RVA = "0x14D37D8", Offset = "0x14D37D8", Length = "0x20")]
	[Token(Token = "0x6000836")]
	public virtual void WriteString(string text) { }

	[Address(RVA = "0x14D37F8", Offset = "0x14D37F8", Length = "0x20")]
	[Token(Token = "0x6000837")]
	public virtual void WriteSurrogateCharEntity(char lowChar, char highChar) { }

	[Address(RVA = "0x14D37B8", Offset = "0x14D37B8", Length = "0x20")]
	[Token(Token = "0x6000835")]
	public virtual void WriteWhitespace(string ws) { }

}

