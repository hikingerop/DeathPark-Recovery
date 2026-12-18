namespace System.Data.SqlTypes;

[DefaultMember("Item")]
[Token(Token = "0x20000AA")]
[XmlSchemaProvider("GetXsdType")]
public sealed class SqlBytes : INullable, IXmlSerializable, ISerializable
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400035B")]
	internal Byte[] _rgbBuf; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400035C")]
	private long _lCurLen; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400035D")]
	internal Stream _stream; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x400035E")]
	private SqlBytesCharsState _state; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x400035F")]
	private Byte[] _rgbWorkBuf; //Field offset: 0x30

	[Token(Token = "0x1700014D")]
	public Byte[] Buffer
	{
		[Address(RVA = "0x14D738C", Offset = "0x14D738C", Length = "0x28")]
		[Token(Token = "0x60008C3")]
		 get { } //Length: 40
	}

	[Token(Token = "0x1700014C")]
	public override bool IsNull
	{
		[Address(RVA = "0x14D737C", Offset = "0x14D737C", Length = "0x10")]
		[Token(Token = "0x60008C2")]
		 get { } //Length: 16
	}

	[Token(Token = "0x1700014E")]
	public long Length
	{
		[Address(RVA = "0x14D750C", Offset = "0x14D750C", Length = "0x70")]
		[Token(Token = "0x60008C4")]
		 get { } //Length: 112
	}

	[Token(Token = "0x17000150")]
	public static SqlBytes Null
	{
		[Address(RVA = "0x14D7B60", Offset = "0x14D7B60", Length = "0x68")]
		[Token(Token = "0x60008CF")]
		 get { } //Length: 104
	}

	[Token(Token = "0x1700014F")]
	public Byte[] Value
	{
		[Address(RVA = "0x14D757C", Offset = "0x14D757C", Length = "0x1E4")]
		[Token(Token = "0x60008C5")]
		 get { } //Length: 484
	}

	[Address(RVA = "0x14D7240", Offset = "0x14D7240", Length = "0x24")]
	[Token(Token = "0x60008BF")]
	public SqlBytes() { }

	[Address(RVA = "0x14D7274", Offset = "0x14D7274", Length = "0x50")]
	[Token(Token = "0x60008C0")]
	public SqlBytes(Byte[] buffer) { }

	[Address(RVA = "0x14D72C4", Offset = "0x14D72C4", Length = "0xB8")]
	[Token(Token = "0x60008C1")]
	public SqlBytes(SqlBinary value) { }

	[Address(RVA = "0x14D73C4", Offset = "0x14D73C4", Length = "0x148")]
	[Token(Token = "0x60008C7")]
	private void CopyStreamToBuffer() { }

	[Address(RVA = "0x14D73B4", Offset = "0x14D73B4", Length = "0x10")]
	[Token(Token = "0x60008C8")]
	internal bool FStream() { }

	[Address(RVA = "0x14D738C", Offset = "0x14D738C", Length = "0x28")]
	[Token(Token = "0x60008C3")]
	public Byte[] get_Buffer() { }

	[Address(RVA = "0x14D737C", Offset = "0x14D737C", Length = "0x10")]
	[Token(Token = "0x60008C2")]
	public override bool get_IsNull() { }

	[Address(RVA = "0x14D750C", Offset = "0x14D750C", Length = "0x70")]
	[Token(Token = "0x60008C4")]
	public long get_Length() { }

	[Address(RVA = "0x14D7B60", Offset = "0x14D7B60", Length = "0x68")]
	[Token(Token = "0x60008CF")]
	public static SqlBytes get_Null() { }

	[Address(RVA = "0x14D757C", Offset = "0x14D757C", Length = "0x1E4")]
	[Token(Token = "0x60008C5")]
	public Byte[] get_Value() { }

	[Address(RVA = "0x14D7A9C", Offset = "0x14D7A9C", Length = "0x8C")]
	[Token(Token = "0x60008CD")]
	public static XmlQualifiedName GetXsdType(XmlSchemaSet schemaSet) { }

	[Address(RVA = "0x14D7760", Offset = "0x14D7760", Length = "0x28")]
	[Token(Token = "0x60008C9")]
	private void SetBuffer(Byte[] buffer) { }

	[Address(RVA = "0x14D7264", Offset = "0x14D7264", Length = "0x10")]
	[Token(Token = "0x60008C6")]
	public void SetNull() { }

	[Address(RVA = "0x14D7B28", Offset = "0x14D7B28", Length = "0x38")]
	[Token(Token = "0x60008CE")]
	private override void System.Runtime.Serialization.ISerializable.GetObjectData(SerializationInfo info, StreamingContext context) { }

	[Address(RVA = "0x14D7788", Offset = "0x14D7788", Length = "0x8")]
	[Token(Token = "0x60008CA")]
	private override XmlSchema System.Xml.Serialization.IXmlSerializable.GetSchema() { }

	[Address(RVA = "0x14D7790", Offset = "0x14D7790", Length = "0x1D8")]
	[Token(Token = "0x60008CB")]
	private override void System.Xml.Serialization.IXmlSerializable.ReadXml(XmlReader r) { }

	[Address(RVA = "0x14D7968", Offset = "0x14D7968", Length = "0x134")]
	[Token(Token = "0x60008CC")]
	private override void System.Xml.Serialization.IXmlSerializable.WriteXml(XmlWriter writer) { }

}

