namespace System.Data.SqlTypes;

[DefaultMember("Item")]
[Token(Token = "0x20000AB")]
[XmlSchemaProvider("GetXsdType")]
public sealed class SqlChars : INullable, IXmlSerializable, ISerializable
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000360")]
	internal Char[] _rgchBuf; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000361")]
	private long _lCurLen; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000362")]
	internal SqlStreamChars _stream; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000363")]
	private SqlBytesCharsState _state; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000364")]
	private Char[] _rgchWorkBuf; //Field offset: 0x30

	[Token(Token = "0x17000152")]
	public Char[] Buffer
	{
		[Address(RVA = "0x14D7D34", Offset = "0x14D7D34", Length = "0x28")]
		[Token(Token = "0x60008D4")]
		 get { } //Length: 40
	}

	[Token(Token = "0x17000151")]
	public override bool IsNull
	{
		[Address(RVA = "0x14D7D24", Offset = "0x14D7D24", Length = "0x10")]
		[Token(Token = "0x60008D3")]
		 get { } //Length: 16
	}

	[Token(Token = "0x17000153")]
	public long Length
	{
		[Address(RVA = "0x14D7EAC", Offset = "0x14D7EAC", Length = "0x70")]
		[Token(Token = "0x60008D5")]
		 get { } //Length: 112
	}

	[Token(Token = "0x17000155")]
	public static SqlChars Null
	{
		[Address(RVA = "0x14D8410", Offset = "0x14D8410", Length = "0x68")]
		[Token(Token = "0x60008E0")]
		 get { } //Length: 104
	}

	[Token(Token = "0x17000154")]
	public Char[] Value
	{
		[Address(RVA = "0x14D7F1C", Offset = "0x14D7F1C", Length = "0x1DC")]
		[Token(Token = "0x60008D6")]
		 get { } //Length: 476
	}

	[Address(RVA = "0x14D7BC8", Offset = "0x14D7BC8", Length = "0x24")]
	[Token(Token = "0x60008D0")]
	public SqlChars() { }

	[Address(RVA = "0x14D7BFC", Offset = "0x14D7BFC", Length = "0x50")]
	[Token(Token = "0x60008D1")]
	public SqlChars(Char[] buffer) { }

	[Address(RVA = "0x14D7C4C", Offset = "0x14D7C4C", Length = "0xD8")]
	[Token(Token = "0x60008D2")]
	public SqlChars(SqlString value) { }

	[Address(RVA = "0x14D7D6C", Offset = "0x14D7D6C", Length = "0x140")]
	[Token(Token = "0x60008D9")]
	private void CopyStreamToBuffer() { }

	[Address(RVA = "0x14D7D5C", Offset = "0x14D7D5C", Length = "0x10")]
	[Token(Token = "0x60008D8")]
	internal bool FStream() { }

	[Address(RVA = "0x14D7D34", Offset = "0x14D7D34", Length = "0x28")]
	[Token(Token = "0x60008D4")]
	public Char[] get_Buffer() { }

	[Address(RVA = "0x14D7D24", Offset = "0x14D7D24", Length = "0x10")]
	[Token(Token = "0x60008D3")]
	public override bool get_IsNull() { }

	[Address(RVA = "0x14D7EAC", Offset = "0x14D7EAC", Length = "0x70")]
	[Token(Token = "0x60008D5")]
	public long get_Length() { }

	[Address(RVA = "0x14D8410", Offset = "0x14D8410", Length = "0x68")]
	[Token(Token = "0x60008E0")]
	public static SqlChars get_Null() { }

	[Address(RVA = "0x14D7F1C", Offset = "0x14D7F1C", Length = "0x1DC")]
	[Token(Token = "0x60008D6")]
	public Char[] get_Value() { }

	[Address(RVA = "0x14D834C", Offset = "0x14D834C", Length = "0x8C")]
	[Token(Token = "0x60008DE")]
	public static XmlQualifiedName GetXsdType(XmlSchemaSet schemaSet) { }

	[Address(RVA = "0x14D80F8", Offset = "0x14D80F8", Length = "0x28")]
	[Token(Token = "0x60008DA")]
	private void SetBuffer(Char[] buffer) { }

	[Address(RVA = "0x14D7BEC", Offset = "0x14D7BEC", Length = "0x10")]
	[Token(Token = "0x60008D7")]
	public void SetNull() { }

	[Address(RVA = "0x14D83D8", Offset = "0x14D83D8", Length = "0x38")]
	[Token(Token = "0x60008DF")]
	private override void System.Runtime.Serialization.ISerializable.GetObjectData(SerializationInfo info, StreamingContext context) { }

	[Address(RVA = "0x14D8120", Offset = "0x14D8120", Length = "0x8")]
	[Token(Token = "0x60008DB")]
	private override XmlSchema System.Xml.Serialization.IXmlSerializable.GetSchema() { }

	[Address(RVA = "0x14D8128", Offset = "0x14D8128", Length = "0x124")]
	[Token(Token = "0x60008DC")]
	private override void System.Xml.Serialization.IXmlSerializable.ReadXml(XmlReader r) { }

	[Address(RVA = "0x14D824C", Offset = "0x14D824C", Length = "0x100")]
	[Token(Token = "0x60008DD")]
	private override void System.Xml.Serialization.IXmlSerializable.WriteXml(XmlWriter writer) { }

}

