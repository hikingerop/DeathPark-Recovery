namespace System.IO;

[Token(Token = "0x2000623")]
public class UnmanagedMemoryStream : Stream
{
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x400187C")]
	private SafeBuffer _buffer; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x400187D")]
	private Byte* _mem; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x400187E")]
	private long _length; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x400187F")]
	private long _capacity; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x4001880")]
	private long _position; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4001881")]
	private long _offset; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x4001882")]
	private FileAccess _access; //Field offset: 0x58
	[FieldOffset(Offset = "0x5C")]
	[Token(Token = "0x4001883")]
	internal bool _isOpen; //Field offset: 0x5C
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x4001884")]
	private Task<Int32> _lastReadTask; //Field offset: 0x60

	[Token(Token = "0x17000752")]
	public virtual bool CanRead
	{
		[Address(RVA = "0x125EA90", Offset = "0x125EA90", Length = "0x1C")]
		[Token(Token = "0x6002E00")]
		 get { } //Length: 28
	}

	[Token(Token = "0x17000753")]
	public virtual bool CanSeek
	{
		[Address(RVA = "0x125EAAC", Offset = "0x125EAAC", Length = "0x8")]
		[Token(Token = "0x6002E01")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000754")]
	public virtual bool CanWrite
	{
		[Address(RVA = "0x125EAB4", Offset = "0x125EAB4", Length = "0x1C")]
		[Token(Token = "0x6002E02")]
		 get { } //Length: 28
	}

	[Token(Token = "0x17000755")]
	public virtual long Length
	{
		[Address(RVA = "0x125EB80", Offset = "0x125EB80", Length = "0x1C")]
		[Token(Token = "0x6002E08")]
		 get { } //Length: 28
	}

	[Token(Token = "0x17000756")]
	public virtual long Position
	{
		[Address(RVA = "0x125EB9C", Offset = "0x125EB9C", Length = "0x48")]
		[Token(Token = "0x6002E09")]
		 get { } //Length: 72
		[Address(RVA = "0x125EBE4", Offset = "0x125EBE4", Length = "0xA4")]
		[Token(Token = "0x6002E0A")]
		 set { } //Length: 164
	}

	[CLSCompliant(False)]
	[Token(Token = "0x17000757")]
	public Byte* PositionPointer
	{
		[Address(RVA = "0x125EC88", Offset = "0x125EC88", Length = "0xB8")]
		[Token(Token = "0x6002E0B")]
		 get { } //Length: 184
	}

	[Address(RVA = "0x125A114", Offset = "0x125A114", Length = "0x64")]
	[Token(Token = "0x6002DFD")]
	protected UnmanagedMemoryStream() { }

	[Address(RVA = "0x125EA00", Offset = "0x125EA00", Length = "0x90")]
	[CLSCompliant(False)]
	[Token(Token = "0x6002DFE")]
	public UnmanagedMemoryStream(Byte* pointer, long length, long capacity, FileAccess access) { }

	[Address(RVA = "0x125A928", Offset = "0x125A928", Length = "0xC")]
	[Token(Token = "0x6002E03")]
	protected virtual void Dispose(bool disposing) { }

	[Address(RVA = "0x125EAD4", Offset = "0x125EAD4", Length = "0x30")]
	[Token(Token = "0x6002E04")]
	private void EnsureNotClosed() { }

	[Address(RVA = "0x125EB04", Offset = "0x125EB04", Length = "0x3C")]
	[Token(Token = "0x6002E05")]
	private void EnsureReadable() { }

	[Address(RVA = "0x125EB40", Offset = "0x125EB40", Length = "0x3C")]
	[Token(Token = "0x6002E06")]
	private void EnsureWriteable() { }

	[Address(RVA = "0x125EB7C", Offset = "0x125EB7C", Length = "0x4")]
	[Token(Token = "0x6002E07")]
	public virtual void Flush() { }

	[Address(RVA = "0x125EA90", Offset = "0x125EA90", Length = "0x1C")]
	[Token(Token = "0x6002E00")]
	public virtual bool get_CanRead() { }

	[Address(RVA = "0x125EAAC", Offset = "0x125EAAC", Length = "0x8")]
	[Token(Token = "0x6002E01")]
	public virtual bool get_CanSeek() { }

	[Address(RVA = "0x125EAB4", Offset = "0x125EAB4", Length = "0x1C")]
	[Token(Token = "0x6002E02")]
	public virtual bool get_CanWrite() { }

	[Address(RVA = "0x125EB80", Offset = "0x125EB80", Length = "0x1C")]
	[Token(Token = "0x6002E08")]
	public virtual long get_Length() { }

	[Address(RVA = "0x125EB9C", Offset = "0x125EB9C", Length = "0x48")]
	[Token(Token = "0x6002E09")]
	public virtual long get_Position() { }

	[Address(RVA = "0x125EC88", Offset = "0x125EC88", Length = "0xB8")]
	[Token(Token = "0x6002E0B")]
	public Byte* get_PositionPointer() { }

	[Address(RVA = "0x125A178", Offset = "0x125A178", Length = "0x1EC")]
	[CLSCompliant(False)]
	[Token(Token = "0x6002DFF")]
	protected void Initialize(Byte* pointer, long length, long capacity, FileAccess access) { }

	[Address(RVA = "0x125ED40", Offset = "0x125ED40", Length = "0x198")]
	[Token(Token = "0x6002E0C")]
	public virtual int Read(Byte[] buffer, int offset, int count) { }

	[Address(RVA = "0x125EED8", Offset = "0x125EED8", Length = "0xC8")]
	[Token(Token = "0x6002E0D")]
	public virtual int Read(Span<Byte> buffer) { }

	[Address(RVA = "0x125F2F8", Offset = "0x125F2F8", Length = "0x330")]
	[Token(Token = "0x6002E10")]
	public virtual ValueTask<Int32> ReadAsync(Memory<Byte> buffer, CancellationToken cancellationToken = null) { }

	[Address(RVA = "0x125EFA0", Offset = "0x125EFA0", Length = "0x358")]
	[Token(Token = "0x6002E0F")]
	public virtual Task<Int32> ReadAsync(Byte[] buffer, int offset, int count, CancellationToken cancellationToken) { }

	[Address(RVA = "0x125F628", Offset = "0x125F628", Length = "0x15C")]
	[Token(Token = "0x6002E11")]
	public virtual int ReadByte() { }

	[Address(RVA = "0x125A368", Offset = "0x125A368", Length = "0x220")]
	[Token(Token = "0x6002E0E")]
	internal int ReadCore(Span<Byte> buffer) { }

	[Address(RVA = "0x125F784", Offset = "0x125F784", Length = "0xF0")]
	[Token(Token = "0x6002E12")]
	public virtual long Seek(long offset, SeekOrigin loc) { }

	[Address(RVA = "0x125EBE4", Offset = "0x125EBE4", Length = "0xA4")]
	[Token(Token = "0x6002E0A")]
	public virtual void set_Position(long value) { }

	[Address(RVA = "0x125F874", Offset = "0x125F874", Length = "0x1C4")]
	[Token(Token = "0x6002E13")]
	public virtual void Write(Byte[] buffer, int offset, int count) { }

	[Address(RVA = "0x125FA38", Offset = "0x125FA38", Length = "0xC8")]
	[Token(Token = "0x6002E14")]
	public virtual void Write(ReadOnlySpan<Byte> buffer) { }

	[Address(RVA = "0x125FB00", Offset = "0x125FB00", Length = "0x2F8")]
	[Token(Token = "0x6002E16")]
	public virtual Task WriteAsync(Byte[] buffer, int offset, int count, CancellationToken cancellationToken) { }

	[Address(RVA = "0x125FDF8", Offset = "0x125FDF8", Length = "0x290")]
	[Token(Token = "0x6002E17")]
	public virtual ValueTask WriteAsync(ReadOnlyMemory<Byte> buffer, CancellationToken cancellationToken = null) { }

	[Address(RVA = "0x1260088", Offset = "0x1260088", Length = "0x214")]
	[Token(Token = "0x6002E18")]
	public virtual void WriteByte(byte value) { }

	[Address(RVA = "0x125A58C", Offset = "0x125A58C", Length = "0x2E0")]
	[Token(Token = "0x6002E15")]
	internal void WriteCore(ReadOnlySpan<Byte> buffer) { }

}

