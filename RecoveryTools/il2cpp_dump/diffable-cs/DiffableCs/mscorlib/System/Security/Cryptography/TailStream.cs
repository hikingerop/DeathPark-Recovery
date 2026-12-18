namespace System.Security.Cryptography;

[Token(Token = "0x20002DE")]
internal sealed class TailStream : Stream
{
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000C4C")]
	private Byte[] _Buffer; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000C4D")]
	private int _BufferSize; //Field offset: 0x30
	[FieldOffset(Offset = "0x34")]
	[Token(Token = "0x4000C4E")]
	private int _BufferIndex; //Field offset: 0x34
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000C4F")]
	private bool _BufferFull; //Field offset: 0x38

	[Token(Token = "0x17000276")]
	public Byte[] Buffer
	{
		[Address(RVA = "0x1171BF8", Offset = "0x1171BF8", Length = "0x78")]
		[Token(Token = "0x600180E")]
		 get { } //Length: 120
	}

	[Token(Token = "0x17000277")]
	public virtual bool CanRead
	{
		[Address(RVA = "0x1171E1C", Offset = "0x1171E1C", Length = "0x8")]
		[Token(Token = "0x600180F")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000278")]
	public virtual bool CanSeek
	{
		[Address(RVA = "0x1171E24", Offset = "0x1171E24", Length = "0x8")]
		[Token(Token = "0x6001810")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000279")]
	public virtual bool CanWrite
	{
		[Address(RVA = "0x1171E2C", Offset = "0x1171E2C", Length = "0x10")]
		[Token(Token = "0x6001811")]
		 get { } //Length: 16
	}

	[Token(Token = "0x1700027A")]
	public virtual long Length
	{
		[Address(RVA = "0x1171E3C", Offset = "0x1171E3C", Length = "0x58")]
		[Token(Token = "0x6001812")]
		 get { } //Length: 88
	}

	[Token(Token = "0x1700027B")]
	public virtual long Position
	{
		[Address(RVA = "0x1171E94", Offset = "0x1171E94", Length = "0x58")]
		[Token(Token = "0x6001813")]
		 get { } //Length: 88
		[Address(RVA = "0x1171EEC", Offset = "0x1171EEC", Length = "0x58")]
		[Token(Token = "0x6001814")]
		 set { } //Length: 88
	}

	[Address(RVA = "0x1171A24", Offset = "0x1171A24", Length = "0x90")]
	[Token(Token = "0x600180B")]
	public TailStream(int bufferSize) { }

	[Address(RVA = "0x1171D58", Offset = "0x1171D58", Length = "0x10")]
	[Token(Token = "0x600180C")]
	public void Clear() { }

	[Address(RVA = "0x1171D68", Offset = "0x1171D68", Length = "0xB4")]
	[Token(Token = "0x600180D")]
	protected virtual void Dispose(bool disposing) { }

	[Address(RVA = "0x1171F44", Offset = "0x1171F44", Length = "0x4")]
	[Token(Token = "0x6001815")]
	public virtual void Flush() { }

	[Address(RVA = "0x1171BF8", Offset = "0x1171BF8", Length = "0x78")]
	[Token(Token = "0x600180E")]
	public Byte[] get_Buffer() { }

	[Address(RVA = "0x1171E1C", Offset = "0x1171E1C", Length = "0x8")]
	[Token(Token = "0x600180F")]
	public virtual bool get_CanRead() { }

	[Address(RVA = "0x1171E24", Offset = "0x1171E24", Length = "0x8")]
	[Token(Token = "0x6001810")]
	public virtual bool get_CanSeek() { }

	[Address(RVA = "0x1171E2C", Offset = "0x1171E2C", Length = "0x10")]
	[Token(Token = "0x6001811")]
	public virtual bool get_CanWrite() { }

	[Address(RVA = "0x1171E3C", Offset = "0x1171E3C", Length = "0x58")]
	[Token(Token = "0x6001812")]
	public virtual long get_Length() { }

	[Address(RVA = "0x1171E94", Offset = "0x1171E94", Length = "0x58")]
	[Token(Token = "0x6001813")]
	public virtual long get_Position() { }

	[Address(RVA = "0x1171FA0", Offset = "0x1171FA0", Length = "0x58")]
	[Token(Token = "0x6001817")]
	public virtual int Read(Byte[] buffer, int offset, int count) { }

	[Address(RVA = "0x1171F48", Offset = "0x1171F48", Length = "0x58")]
	[Token(Token = "0x6001816")]
	public virtual long Seek(long offset, SeekOrigin origin) { }

	[Address(RVA = "0x1171EEC", Offset = "0x1171EEC", Length = "0x58")]
	[Token(Token = "0x6001814")]
	public virtual void set_Position(long value) { }

	[Address(RVA = "0x1171FF8", Offset = "0x1171FF8", Length = "0x170")]
	[Token(Token = "0x6001818")]
	public virtual void Write(Byte[] buffer, int offset, int count) { }

}

