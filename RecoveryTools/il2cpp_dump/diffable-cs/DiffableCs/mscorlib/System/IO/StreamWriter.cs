namespace System.IO;

[Token(Token = "0x200061C")]
public class StreamWriter : TextWriter
{
	[Token(Token = "0x4001868")]
	public static readonly StreamWriter Null; //Field offset: 0x0
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4001869")]
	private Stream _stream; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x400186A")]
	private Encoding _encoding; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x400186B")]
	private Encoder _encoder; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x400186C")]
	private Byte[] _byteBuffer; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x400186D")]
	private Char[] _charBuffer; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x400186E")]
	private int _charPos; //Field offset: 0x58
	[FieldOffset(Offset = "0x5C")]
	[Token(Token = "0x400186F")]
	private int _charLen; //Field offset: 0x5C
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x4001870")]
	private bool _autoFlush; //Field offset: 0x60
	[FieldOffset(Offset = "0x61")]
	[Token(Token = "0x4001871")]
	private bool _haveWrittenPreamble; //Field offset: 0x61
	[FieldOffset(Offset = "0x62")]
	[Token(Token = "0x4001872")]
	private bool _closable; //Field offset: 0x62
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x4001873")]
	private Task _asyncWriteTask; //Field offset: 0x68

	[Token(Token = "0x17000747")]
	public override bool AutoFlush
	{
		[Address(RVA = "0x125D290", Offset = "0x125D290", Length = "0x40")]
		[Token(Token = "0x6002DB7")]
		 set { } //Length: 64
	}

	[Token(Token = "0x17000748")]
	public override Stream BaseStream
	{
		[Address(RVA = "0x125D2D0", Offset = "0x125D2D0", Length = "0x8")]
		[Token(Token = "0x6002DB8")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700074A")]
	public virtual Encoding Encoding
	{
		[Address(RVA = "0x125D2E8", Offset = "0x125D2E8", Length = "0x8")]
		[Token(Token = "0x6002DBA")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000749")]
	internal bool LeaveOpen
	{
		[Address(RVA = "0x125D2D8", Offset = "0x125D2D8", Length = "0x10")]
		[Token(Token = "0x6002DB9")]
		internal get { } //Length: 16
	}

	[Token(Token = "0x17000746")]
	private static Encoding UTF8NoBOM
	{
		[Address(RVA = "0x125C6FC", Offset = "0x125C6FC", Length = "0x50")]
		[Token(Token = "0x6002DAA")]
		private get { } //Length: 80
	}

	[Address(RVA = "0x125D97C", Offset = "0x125D97C", Length = "0xAC")]
	[Token(Token = "0x6002DC1")]
	private static StreamWriter() { }

	[Address(RVA = "0x125CCC0", Offset = "0x125CCC0", Length = "0x244")]
	[Token(Token = "0x6002DB1")]
	public StreamWriter(string path, bool append, Encoding encoding, int bufferSize) { }

	[Address(RVA = "0x125CF04", Offset = "0x125CF04", Length = "0x78")]
	[Token(Token = "0x6002DB0")]
	public StreamWriter(string path, bool append) { }

	[Address(RVA = "0x125C74C", Offset = "0x125C74C", Length = "0xBC")]
	[Token(Token = "0x6002DAB")]
	internal StreamWriter() { }

	[Address(RVA = "0x125C890", Offset = "0x125C890", Length = "0x74")]
	[Token(Token = "0x6002DAC")]
	public StreamWriter(Stream stream) { }

	[Address(RVA = "0x125CB04", Offset = "0x125CB04", Length = "0xC")]
	[Token(Token = "0x6002DAD")]
	public StreamWriter(Stream stream, Encoding encoding) { }

	[Address(RVA = "0x125C904", Offset = "0x125C904", Length = "0x200")]
	[Token(Token = "0x6002DAE")]
	public StreamWriter(Stream stream, Encoding encoding, int bufferSize, bool leaveOpen) { }

	[Address(RVA = "0x125CC4C", Offset = "0x125CC4C", Length = "0x74")]
	[Token(Token = "0x6002DAF")]
	public StreamWriter(string path) { }

	[Address(RVA = "0x125C644", Offset = "0x125C644", Length = "0x6C")]
	[Token(Token = "0x6002DA8")]
	private void CheckAsyncTaskInProgress() { }

	[Address(RVA = "0x125CFF8", Offset = "0x125CFF8", Length = "0x6C")]
	[Token(Token = "0x6002DB3")]
	public virtual void Close() { }

	[Address(RVA = "0x125D064", Offset = "0x125D064", Length = "0x90")]
	[Token(Token = "0x6002DB4")]
	protected virtual void Dispose(bool disposing) { }

	[Address(RVA = "0x125D270", Offset = "0x125D270", Length = "0x20")]
	[Token(Token = "0x6002DB5")]
	public virtual void Flush() { }

	[Address(RVA = "0x125D0F4", Offset = "0x125D0F4", Length = "0x17C")]
	[Token(Token = "0x6002DB6")]
	private void Flush(bool flushStream, bool flushEncoder) { }

	[Address(RVA = "0x125D2D0", Offset = "0x125D2D0", Length = "0x8")]
	[Token(Token = "0x6002DB8")]
	public override Stream get_BaseStream() { }

	[Address(RVA = "0x125D2E8", Offset = "0x125D2E8", Length = "0x8")]
	[Token(Token = "0x6002DBA")]
	public virtual Encoding get_Encoding() { }

	[Address(RVA = "0x125D2D8", Offset = "0x125D2D8", Length = "0x10")]
	[Token(Token = "0x6002DB9")]
	internal bool get_LeaveOpen() { }

	[Address(RVA = "0x125C6FC", Offset = "0x125C6FC", Length = "0x50")]
	[Token(Token = "0x6002DAA")]
	private static Encoding get_UTF8NoBOM() { }

	[Address(RVA = "0x125CB10", Offset = "0x125CB10", Length = "0x13C")]
	[Token(Token = "0x6002DB2")]
	private void Init(Stream streamArg, Encoding encodingArg, int bufferSize, bool shouldLeaveOpen) { }

	[Address(RVA = "0x125D290", Offset = "0x125D290", Length = "0x40")]
	[Token(Token = "0x6002DB7")]
	public override void set_AutoFlush(bool value) { }

	[Address(RVA = "0x125C6B0", Offset = "0x125C6B0", Length = "0x4C")]
	[Token(Token = "0x6002DA9")]
	private static void ThrowAsyncIOInProgress() { }

	[Address(RVA = "0x125D2F0", Offset = "0x125D2F0", Length = "0x8C")]
	[Token(Token = "0x6002DBB")]
	public virtual void Write(char value) { }

	[Address(RVA = "0x125D37C", Offset = "0x125D37C", Length = "0x74")]
	[Token(Token = "0x6002DBC")]
	public virtual void Write(Char[] buffer) { }

	[Address(RVA = "0x125D3F0", Offset = "0x125D3F0", Length = "0x1EC")]
	[Token(Token = "0x6002DBD")]
	public virtual void Write(Char[] buffer, int index, int count) { }

	[Address(RVA = "0x125D898", Offset = "0x125D898", Length = "0x70")]
	[Token(Token = "0x6002DBF")]
	public virtual void Write(string value) { }

	[Address(RVA = "0x125D908", Offset = "0x125D908", Length = "0x74")]
	[Token(Token = "0x6002DC0")]
	public virtual void WriteLine(string value) { }

	[Address(RVA = "0x125D5DC", Offset = "0x125D5DC", Length = "0x2BC")]
	[Token(Token = "0x6002DBE")]
	private void WriteSpan(ReadOnlySpan<Char> buffer, bool appendNewLine) { }

}

