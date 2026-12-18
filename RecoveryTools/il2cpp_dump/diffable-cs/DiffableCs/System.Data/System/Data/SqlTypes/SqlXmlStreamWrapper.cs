namespace System.Data.SqlTypes;

[Token(Token = "0x20000BD")]
internal sealed class SqlXmlStreamWrapper : Stream
{
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000419")]
	private Stream _stream; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x400041A")]
	private long _lPosition; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x400041B")]
	private bool _isClosed; //Field offset: 0x38

	[Token(Token = "0x17000173")]
	public virtual bool CanRead
	{
		[Address(RVA = "0x14EC348", Offset = "0x14EC348", Length = "0x38")]
		[Token(Token = "0x6000A5B")]
		 get { } //Length: 56
	}

	[Token(Token = "0x17000174")]
	public virtual bool CanSeek
	{
		[Address(RVA = "0x14EC3F0", Offset = "0x14EC3F0", Length = "0x38")]
		[Token(Token = "0x6000A5C")]
		 get { } //Length: 56
	}

	[Token(Token = "0x17000175")]
	public virtual bool CanWrite
	{
		[Address(RVA = "0x14EC428", Offset = "0x14EC428", Length = "0x38")]
		[Token(Token = "0x6000A5D")]
		 get { } //Length: 56
	}

	[Token(Token = "0x17000176")]
	public virtual long Length
	{
		[Address(RVA = "0x14EC460", Offset = "0x14EC460", Length = "0x6C")]
		[Token(Token = "0x6000A5E")]
		 get { } //Length: 108
	}

	[Token(Token = "0x17000177")]
	public virtual long Position
	{
		[Address(RVA = "0x14EC5B0", Offset = "0x14EC5B0", Length = "0x5C")]
		[Token(Token = "0x6000A5F")]
		 get { } //Length: 92
		[Address(RVA = "0x14EC60C", Offset = "0x14EC60C", Length = "0xD4")]
		[Token(Token = "0x6000A60")]
		 set { } //Length: 212
	}

	[Address(RVA = "0x14EB86C", Offset = "0x14EB86C", Length = "0x70")]
	[Token(Token = "0x6000A5A")]
	internal SqlXmlStreamWrapper(Stream stream) { }

	[Address(RVA = "0x14ECF2C", Offset = "0x14ECF2C", Length = "0x10")]
	[Token(Token = "0x6000A67")]
	protected virtual void Dispose(bool disposing) { }

	[Address(RVA = "0x14ECF10", Offset = "0x14ECF10", Length = "0x1C")]
	[Token(Token = "0x6000A66")]
	public virtual void Flush() { }

	[Address(RVA = "0x14EC348", Offset = "0x14EC348", Length = "0x38")]
	[Token(Token = "0x6000A5B")]
	public virtual bool get_CanRead() { }

	[Address(RVA = "0x14EC3F0", Offset = "0x14EC3F0", Length = "0x38")]
	[Token(Token = "0x6000A5C")]
	public virtual bool get_CanSeek() { }

	[Address(RVA = "0x14EC428", Offset = "0x14EC428", Length = "0x38")]
	[Token(Token = "0x6000A5D")]
	public virtual bool get_CanWrite() { }

	[Address(RVA = "0x14EC460", Offset = "0x14EC460", Length = "0x6C")]
	[Token(Token = "0x6000A5E")]
	public virtual long get_Length() { }

	[Address(RVA = "0x14EC5B0", Offset = "0x14EC5B0", Length = "0x5C")]
	[Token(Token = "0x6000A5F")]
	public virtual long get_Position() { }

	[Address(RVA = "0x14EC380", Offset = "0x14EC380", Length = "0x70")]
	[Token(Token = "0x6000A6C")]
	private bool IsStreamClosed() { }

	[Address(RVA = "0x14EC8B0", Offset = "0x14EC8B0", Length = "0x1B8")]
	[Token(Token = "0x6000A62")]
	public virtual int Read(Byte[] buffer, int offset, int count) { }

	[Address(RVA = "0x14ECD18", Offset = "0x14ECD18", Length = "0x114")]
	[Token(Token = "0x6000A64")]
	public virtual int ReadByte() { }

	[Address(RVA = "0x14EC6E0", Offset = "0x14EC6E0", Length = "0x164")]
	[Token(Token = "0x6000A61")]
	public virtual long Seek(long offset, SeekOrigin origin) { }

	[Address(RVA = "0x14EC60C", Offset = "0x14EC60C", Length = "0xD4")]
	[Token(Token = "0x6000A60")]
	public virtual void set_Position(long value) { }

	[Address(RVA = "0x14ECA68", Offset = "0x14ECA68", Length = "0x7C")]
	[Token(Token = "0x6000A69")]
	private void ThrowIfStreamCannotRead(string method) { }

	[Address(RVA = "0x14EC534", Offset = "0x14EC534", Length = "0x7C")]
	[Token(Token = "0x6000A68")]
	private void ThrowIfStreamCannotSeek(string method) { }

	[Address(RVA = "0x14ECC9C", Offset = "0x14ECC9C", Length = "0x7C")]
	[Token(Token = "0x6000A6A")]
	private void ThrowIfStreamCannotWrite(string method) { }

	[Address(RVA = "0x14EC4CC", Offset = "0x14EC4CC", Length = "0x68")]
	[Token(Token = "0x6000A6B")]
	private void ThrowIfStreamClosed(string method) { }

	[Address(RVA = "0x14ECAE4", Offset = "0x14ECAE4", Length = "0x1B8")]
	[Token(Token = "0x6000A63")]
	public virtual void Write(Byte[] buffer, int offset, int count) { }

	[Address(RVA = "0x14ECE2C", Offset = "0x14ECE2C", Length = "0xE4")]
	[Token(Token = "0x6000A65")]
	public virtual void WriteByte(byte value) { }

}

