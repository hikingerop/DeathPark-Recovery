namespace System.IO;

[ComVisible(True)]
[Token(Token = "0x200063A")]
public class BinaryReader : IDisposable
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40018DF")]
	private Stream m_stream; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40018E0")]
	private Byte[] m_buffer; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40018E1")]
	private Decoder m_decoder; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40018E2")]
	private Byte[] m_charBytes; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x40018E3")]
	private Char[] m_singleChar; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x40018E4")]
	private Char[] m_charBuffer; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x40018E5")]
	private int m_maxCharsSize; //Field offset: 0x40
	[FieldOffset(Offset = "0x44")]
	[Token(Token = "0x40018E6")]
	private bool m_2BytesPerChar; //Field offset: 0x44
	[FieldOffset(Offset = "0x45")]
	[Token(Token = "0x40018E7")]
	private bool m_isMemoryStream; //Field offset: 0x45
	[FieldOffset(Offset = "0x46")]
	[Token(Token = "0x40018E8")]
	private bool m_leaveOpen; //Field offset: 0x46

	[Token(Token = "0x17000778")]
	public override Stream BaseStream
	{
		[Address(RVA = "0x1266CD4", Offset = "0x1266CD4", Length = "0x8")]
		[Token(Token = "0x6002ECC")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x1266A68", Offset = "0x1266A68", Length = "0x8")]
	[Token(Token = "0x6002ECA")]
	public BinaryReader(Stream input, Encoding encoding) { }

	[Address(RVA = "0x1266A70", Offset = "0x1266A70", Length = "0x264")]
	[Token(Token = "0x6002ECB")]
	public BinaryReader(Stream input, Encoding encoding, bool leaveOpen) { }

	[Address(RVA = "0x1266CDC", Offset = "0x1266CDC", Length = "0x10")]
	[Token(Token = "0x6002ECD")]
	public override void Close() { }

	[Address(RVA = "0x1266CEC", Offset = "0x1266CEC", Length = "0x44")]
	[Token(Token = "0x6002ECE")]
	protected override void Dispose(bool disposing) { }

	[Address(RVA = "0x1266D30", Offset = "0x1266D30", Length = "0x10")]
	[Token(Token = "0x6002ECF")]
	public override void Dispose() { }

	[Address(RVA = "0x12680C4", Offset = "0x12680C4", Length = "0x11C")]
	[Token(Token = "0x6002EE4")]
	protected override void FillBuffer(int numBytes) { }

	[Address(RVA = "0x1266CD4", Offset = "0x1266CD4", Length = "0x8")]
	[Token(Token = "0x6002ECC")]
	public override Stream get_BaseStream() { }

	[Address(RVA = "0x1267950", Offset = "0x1267950", Length = "0x31C")]
	[Token(Token = "0x6002EDF")]
	private int InternalReadChars(Char[] buffer, int index, int count) { }

	[Address(RVA = "0x1266D54", Offset = "0x1266D54", Length = "0x268")]
	[Token(Token = "0x6002EE0")]
	private int InternalReadOneChar() { }

	[Address(RVA = "0x1266D40", Offset = "0x1266D40", Length = "0x14")]
	[Token(Token = "0x6002ED0")]
	public override int Read() { }

	[Address(RVA = "0x1267DC8", Offset = "0x1267DC8", Length = "0x170")]
	[Token(Token = "0x6002EE2")]
	public override int Read(Byte[] buffer, int index, int count) { }

	[Address(RVA = "0x12678B0", Offset = "0x12678B0", Length = "0xA0")]
	[Token(Token = "0x6002EE5")]
	protected private int Read7BitEncodedInt() { }

	[Address(RVA = "0x1266FBC", Offset = "0x1266FBC", Length = "0x48")]
	[Token(Token = "0x6002ED1")]
	public override bool ReadBoolean() { }

	[Address(RVA = "0x1267004", Offset = "0x1267004", Length = "0x34")]
	[Token(Token = "0x6002ED2")]
	public override byte ReadByte() { }

	[Address(RVA = "0x1267F38", Offset = "0x1267F38", Length = "0x18C")]
	[Token(Token = "0x6002EE3")]
	public override Byte[] ReadBytes(int count) { }

	[Address(RVA = "0x1267078", Offset = "0x1267078", Length = "0x24")]
	[Token(Token = "0x6002ED4")]
	public override char ReadChar() { }

	[Address(RVA = "0x1267C6C", Offset = "0x1267C6C", Length = "0x15C")]
	[Token(Token = "0x6002EE1")]
	public override Char[] ReadChars(int count) { }

	[Address(RVA = "0x126744C", Offset = "0x126744C", Length = "0x1E4")]
	[Token(Token = "0x6002EDD")]
	public override decimal ReadDecimal() { }

	[Address(RVA = "0x126741C", Offset = "0x126741C", Length = "0x30")]
	[Token(Token = "0x6002EDC")]
	public override double ReadDouble() { }

	[Address(RVA = "0x126709C", Offset = "0x126709C", Length = "0x48")]
	[Token(Token = "0x6002ED5")]
	public override short ReadInt16() { }

	[Address(RVA = "0x126712C", Offset = "0x126712C", Length = "0xF0")]
	[Token(Token = "0x6002ED7")]
	public override int ReadInt32() { }

	[Address(RVA = "0x126728C", Offset = "0x126728C", Length = "0xB0")]
	[Token(Token = "0x6002ED9")]
	public override long ReadInt64() { }

	[Address(RVA = "0x1267038", Offset = "0x1267038", Length = "0x40")]
	[CLSCompliant(False)]
	[Token(Token = "0x6002ED3")]
	public override sbyte ReadSByte() { }

	[Address(RVA = "0x12673EC", Offset = "0x12673EC", Length = "0x30")]
	[Token(Token = "0x6002EDB")]
	public override float ReadSingle() { }

	[Address(RVA = "0x1267630", Offset = "0x1267630", Length = "0x280")]
	[Token(Token = "0x6002EDE")]
	public override string ReadString() { }

	[Address(RVA = "0x12670E4", Offset = "0x12670E4", Length = "0x48")]
	[CLSCompliant(False)]
	[Token(Token = "0x6002ED6")]
	public override ushort ReadUInt16() { }

	[Address(RVA = "0x126721C", Offset = "0x126721C", Length = "0x70")]
	[CLSCompliant(False)]
	[Token(Token = "0x6002ED8")]
	public override uint ReadUInt32() { }

	[Address(RVA = "0x126733C", Offset = "0x126733C", Length = "0xB0")]
	[CLSCompliant(False)]
	[Token(Token = "0x6002EDA")]
	public override ulong ReadUInt64() { }

}

