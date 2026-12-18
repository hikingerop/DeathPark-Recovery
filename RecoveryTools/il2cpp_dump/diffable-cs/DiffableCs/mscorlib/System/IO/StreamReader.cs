namespace System.IO;

[Token(Token = "0x200061A")]
public class StreamReader : TextReader
{
	[Token(Token = "0x200061B")]
	private class NullStreamReader : StreamReader
	{

		[Token(Token = "0x17000744")]
		public virtual Stream BaseStream
		{
			[Address(RVA = "0x125C5A0", Offset = "0x125C5A0", Length = "0x58")]
			[Token(Token = "0x6002D9F")]
			 get { } //Length: 88
		}

		[Token(Token = "0x17000745")]
		public virtual Encoding CurrentEncoding
		{
			[Address(RVA = "0x125C5F8", Offset = "0x125C5F8", Length = "0x8")]
			[Token(Token = "0x6002DA0")]
			 get { } //Length: 8
		}

		[Address(RVA = "0x125C50C", Offset = "0x125C50C", Length = "0x94")]
		[Token(Token = "0x6002D9E")]
		internal NullStreamReader() { }

		[Address(RVA = "0x125C600", Offset = "0x125C600", Length = "0x4")]
		[Token(Token = "0x6002DA1")]
		protected virtual void Dispose(bool disposing) { }

		[Address(RVA = "0x125C5A0", Offset = "0x125C5A0", Length = "0x58")]
		[Token(Token = "0x6002D9F")]
		public virtual Stream get_BaseStream() { }

		[Address(RVA = "0x125C5F8", Offset = "0x125C5F8", Length = "0x8")]
		[Token(Token = "0x6002DA0")]
		public virtual Encoding get_CurrentEncoding() { }

		[Address(RVA = "0x125C604", Offset = "0x125C604", Length = "0x8")]
		[Token(Token = "0x6002DA2")]
		public virtual int Peek() { }

		[Address(RVA = "0x125C60C", Offset = "0x125C60C", Length = "0x8")]
		[Token(Token = "0x6002DA3")]
		public virtual int Read() { }

		[Address(RVA = "0x125C614", Offset = "0x125C614", Length = "0x8")]
		[Token(Token = "0x6002DA4")]
		public virtual int Read(Char[] buffer, int index, int count) { }

		[Address(RVA = "0x125C63C", Offset = "0x125C63C", Length = "0x8")]
		[Token(Token = "0x6002DA7")]
		internal virtual int ReadBuffer() { }

		[Address(RVA = "0x125C61C", Offset = "0x125C61C", Length = "0x8")]
		[Token(Token = "0x6002DA5")]
		public virtual string ReadLine() { }

		[Address(RVA = "0x125C624", Offset = "0x125C624", Length = "0x18")]
		[Token(Token = "0x6002DA6")]
		public virtual string ReadToEnd() { }

	}

	[Token(Token = "0x4001858")]
	public static readonly StreamReader Null; //Field offset: 0x0
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4001859")]
	private Stream _stream; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400185A")]
	private Encoding _encoding; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x400185B")]
	private Decoder _decoder; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x400185C")]
	private Byte[] _byteBuffer; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x400185D")]
	private Char[] _charBuffer; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x400185E")]
	private int _charPos; //Field offset: 0x40
	[FieldOffset(Offset = "0x44")]
	[Token(Token = "0x400185F")]
	private int _charLen; //Field offset: 0x44
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x4001860")]
	private int _byteLen; //Field offset: 0x48
	[FieldOffset(Offset = "0x4C")]
	[Token(Token = "0x4001861")]
	private int _bytePos; //Field offset: 0x4C
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4001862")]
	private int _maxCharsPerBuffer; //Field offset: 0x50
	[FieldOffset(Offset = "0x54")]
	[Token(Token = "0x4001863")]
	private bool _detectEncoding; //Field offset: 0x54
	[FieldOffset(Offset = "0x55")]
	[Token(Token = "0x4001864")]
	private bool _checkPreamble; //Field offset: 0x55
	[FieldOffset(Offset = "0x56")]
	[Token(Token = "0x4001865")]
	private bool _isBlocked; //Field offset: 0x56
	[FieldOffset(Offset = "0x57")]
	[Token(Token = "0x4001866")]
	private bool _closable; //Field offset: 0x57
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x4001867")]
	private Task _asyncReadTask; //Field offset: 0x58

	[Token(Token = "0x17000742")]
	public override Stream BaseStream
	{
		[Address(RVA = "0x125B258", Offset = "0x125B258", Length = "0x8")]
		[Token(Token = "0x6002D8F")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000741")]
	public override Encoding CurrentEncoding
	{
		[Address(RVA = "0x125B250", Offset = "0x125B250", Length = "0x8")]
		[Token(Token = "0x6002D8E")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000743")]
	internal bool LeaveOpen
	{
		[Address(RVA = "0x125B240", Offset = "0x125B240", Length = "0x10")]
		[Token(Token = "0x6002D90")]
		internal get { } //Length: 16
	}

	[Address(RVA = "0x125C4A0", Offset = "0x125C4A0", Length = "0x6C")]
	[Token(Token = "0x6002D9D")]
	private static StreamReader() { }

	[Address(RVA = "0x125AEEC", Offset = "0x125AEEC", Length = "0x23C")]
	[Token(Token = "0x6002D89")]
	public StreamReader(string path, Encoding encoding, bool detectEncodingFromByteOrderMarks, int bufferSize) { }

	[Address(RVA = "0x125A9EC", Offset = "0x125A9EC", Length = "0xBC")]
	[Token(Token = "0x6002D81")]
	internal StreamReader() { }

	[Address(RVA = "0x125AAB0", Offset = "0x125AAB0", Length = "0x3C")]
	[Token(Token = "0x6002D82")]
	public StreamReader(Stream stream) { }

	[Address(RVA = "0x125AAEC", Offset = "0x125AAEC", Length = "0x40")]
	[Token(Token = "0x6002D83")]
	public StreamReader(Stream stream, bool detectEncodingFromByteOrderMarks) { }

	[Address(RVA = "0x125AD3C", Offset = "0x125AD3C", Length = "0x10")]
	[Token(Token = "0x6002D84")]
	public StreamReader(Stream stream, Encoding encoding) { }

	[Address(RVA = "0x125AB2C", Offset = "0x125AB2C", Length = "0x210")]
	[Token(Token = "0x6002D85")]
	public StreamReader(Stream stream, Encoding encoding, bool detectEncodingFromByteOrderMarks, int bufferSize, bool leaveOpen) { }

	[Address(RVA = "0x125AE78", Offset = "0x125AE78", Length = "0x38")]
	[Token(Token = "0x6002D86")]
	public StreamReader(string path) { }

	[Address(RVA = "0x125AEB0", Offset = "0x125AEB0", Length = "0x3C")]
	[Token(Token = "0x6002D87")]
	public StreamReader(string path, bool detectEncodingFromByteOrderMarks) { }

	[Address(RVA = "0x125B128", Offset = "0x125B128", Length = "0x8")]
	[Token(Token = "0x6002D88")]
	public StreamReader(string path, Encoding encoding, bool detectEncodingFromByteOrderMarks) { }

	[Address(RVA = "0x125A934", Offset = "0x125A934", Length = "0x6C")]
	[Token(Token = "0x6002D7F")]
	private void CheckAsyncTaskInProgress() { }

	[Address(RVA = "0x125B140", Offset = "0x125B140", Length = "0x10")]
	[Token(Token = "0x6002D8C")]
	public virtual void Close() { }

	[Address(RVA = "0x125BCD0", Offset = "0x125BCD0", Length = "0x44")]
	[Token(Token = "0x6002D96")]
	private void CompressBuffer(int n) { }

	[Address(RVA = "0x125C490", Offset = "0x125C490", Length = "0x10")]
	[Token(Token = "0x6002D9C")]
	internal bool DataAvailable() { }

	[Address(RVA = "0x125BD14", Offset = "0x125BD14", Length = "0x288")]
	[Token(Token = "0x6002D97")]
	private void DetectEncoding() { }

	[Address(RVA = "0x125B150", Offset = "0x125B150", Length = "0xF0")]
	[Token(Token = "0x6002D8D")]
	protected virtual void Dispose(bool disposing) { }

	[Address(RVA = "0x125B258", Offset = "0x125B258", Length = "0x8")]
	[Token(Token = "0x6002D8F")]
	public override Stream get_BaseStream() { }

	[Address(RVA = "0x125B250", Offset = "0x125B250", Length = "0x8")]
	[Token(Token = "0x6002D8E")]
	public override Encoding get_CurrentEncoding() { }

	[Address(RVA = "0x125B240", Offset = "0x125B240", Length = "0x10")]
	[Token(Token = "0x6002D90")]
	internal bool get_LeaveOpen() { }

	[Address(RVA = "0x125AD4C", Offset = "0x125AD4C", Length = "0x12C")]
	[Token(Token = "0x6002D8A")]
	private void Init(Stream stream, Encoding encoding, bool detectEncodingFromByteOrderMarks, int bufferSize, bool leaveOpen) { }

	[Address(RVA = "0x125B130", Offset = "0x125B130", Length = "0x10")]
	[Token(Token = "0x6002D8B")]
	internal void Init(Stream stream) { }

	[Address(RVA = "0x125BF9C", Offset = "0x125BF9C", Length = "0x128")]
	[Token(Token = "0x6002D98")]
	private bool IsPreamble() { }

	[Address(RVA = "0x125B260", Offset = "0x125B260", Length = "0xC4")]
	[Token(Token = "0x6002D91")]
	public virtual int Peek() { }

	[Address(RVA = "0x125B324", Offset = "0x125B324", Length = "0xC4")]
	[Token(Token = "0x6002D92")]
	public virtual int Read() { }

	[Address(RVA = "0x125B3E8", Offset = "0x125B3E8", Length = "0x19C")]
	[Token(Token = "0x6002D93")]
	public virtual int Read(Char[] buffer, int index, int count) { }

	[Address(RVA = "0x125C0C4", Offset = "0x125C0C4", Length = "0x164")]
	[Token(Token = "0x6002D99")]
	internal override int ReadBuffer() { }

	[Address(RVA = "0x125B7E0", Offset = "0x125B7E0", Length = "0x3D8")]
	[Token(Token = "0x6002D9A")]
	private int ReadBuffer(Span<Char> userBuffer, out bool readToUserBuffer) { }

	[Address(RVA = "0x125C228", Offset = "0x125C228", Length = "0x268")]
	[Token(Token = "0x6002D9B")]
	public virtual string ReadLine() { }

	[Address(RVA = "0x125B584", Offset = "0x125B584", Length = "0x25C")]
	[Token(Token = "0x6002D94")]
	private int ReadSpan(Span<Char> buffer) { }

	[Address(RVA = "0x125BBB8", Offset = "0x125BBB8", Length = "0x118")]
	[Token(Token = "0x6002D95")]
	public virtual string ReadToEnd() { }

	[Address(RVA = "0x125A9A0", Offset = "0x125A9A0", Length = "0x4C")]
	[Token(Token = "0x6002D80")]
	private static void ThrowAsyncIOInProgress() { }

}

