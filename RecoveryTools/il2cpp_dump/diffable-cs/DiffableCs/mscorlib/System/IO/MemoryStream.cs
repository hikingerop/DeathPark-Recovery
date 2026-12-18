namespace System.IO;

[Token(Token = "0x2000615")]
public class MemoryStream : Stream
{
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4001847")]
	private Byte[] _buffer; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4001848")]
	private int _origin; //Field offset: 0x30
	[FieldOffset(Offset = "0x34")]
	[Token(Token = "0x4001849")]
	private int _position; //Field offset: 0x34
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x400184A")]
	private int _length; //Field offset: 0x38
	[FieldOffset(Offset = "0x3C")]
	[Token(Token = "0x400184B")]
	private int _capacity; //Field offset: 0x3C
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x400184C")]
	private bool _expandable; //Field offset: 0x40
	[FieldOffset(Offset = "0x41")]
	[Token(Token = "0x400184D")]
	private bool _writable; //Field offset: 0x41
	[FieldOffset(Offset = "0x42")]
	[Token(Token = "0x400184E")]
	private bool _exposable; //Field offset: 0x42
	[FieldOffset(Offset = "0x43")]
	[Token(Token = "0x400184F")]
	private bool _isOpen; //Field offset: 0x43
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x4001850")]
	private Task<Int32> _lastReadTask; //Field offset: 0x48

	[Token(Token = "0x1700073A")]
	public virtual bool CanRead
	{
		[Address(RVA = "0x125768C", Offset = "0x125768C", Length = "0x8")]
		[Token(Token = "0x6002D4E")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700073B")]
	public virtual bool CanSeek
	{
		[Address(RVA = "0x1257694", Offset = "0x1257694", Length = "0x8")]
		[Token(Token = "0x6002D4F")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700073C")]
	public virtual bool CanWrite
	{
		[Address(RVA = "0x125769C", Offset = "0x125769C", Length = "0x8")]
		[Token(Token = "0x6002D50")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700073D")]
	public override int Capacity
	{
		[Address(RVA = "0x125793C", Offset = "0x125793C", Length = "0x20")]
		[Token(Token = "0x6002D5B")]
		 get { } //Length: 32
		[Address(RVA = "0x125795C", Offset = "0x125795C", Length = "0x178")]
		[Token(Token = "0x6002D5C")]
		 set { } //Length: 376
	}

	[Token(Token = "0x1700073E")]
	public virtual long Length
	{
		[Address(RVA = "0x1257AD4", Offset = "0x1257AD4", Length = "0x24")]
		[Token(Token = "0x6002D5D")]
		 get { } //Length: 36
	}

	[Token(Token = "0x1700073F")]
	public virtual long Position
	{
		[Address(RVA = "0x1257AF8", Offset = "0x1257AF8", Length = "0x20")]
		[Token(Token = "0x6002D5E")]
		 get { } //Length: 32
		[Address(RVA = "0x1257B18", Offset = "0x1257B18", Length = "0xC4")]
		[Token(Token = "0x6002D5F")]
		 set { } //Length: 196
	}

	[Address(RVA = "0x1257240", Offset = "0x1257240", Length = "0x8")]
	[Token(Token = "0x6002D48")]
	public MemoryStream() { }

	[Address(RVA = "0x1257248", Offset = "0x1257248", Length = "0x174")]
	[Token(Token = "0x6002D49")]
	public MemoryStream(int capacity) { }

	[Address(RVA = "0x12573C4", Offset = "0x12573C4", Length = "0x8")]
	[Token(Token = "0x6002D4A")]
	public MemoryStream(Byte[] buffer) { }

	[Address(RVA = "0x12573CC", Offset = "0x12573CC", Length = "0xEC")]
	[Token(Token = "0x6002D4B")]
	public MemoryStream(Byte[] buffer, bool writable) { }

	[Address(RVA = "0x12574B8", Offset = "0x12574B8", Length = "0xC")]
	[Token(Token = "0x6002D4C")]
	public MemoryStream(Byte[] buffer, int index, int count) { }

	[Address(RVA = "0x12574C4", Offset = "0x12574C4", Length = "0x1C8")]
	[Token(Token = "0x6002D4D")]
	public MemoryStream(Byte[] buffer, int index, int count, bool writable, bool publiclyVisible) { }

	[Address(RVA = "0x1257710", Offset = "0x1257710", Length = "0x14")]
	[Token(Token = "0x6002D53")]
	protected virtual void Dispose(bool disposing) { }

	[Address(RVA = "0x1257724", Offset = "0x1257724", Length = "0xB4")]
	[Token(Token = "0x6002D54")]
	private bool EnsureCapacity(int value) { }

	[Address(RVA = "0x12576A4", Offset = "0x12576A4", Length = "0x30")]
	[Token(Token = "0x6002D51")]
	private void EnsureNotClosed() { }

	[Address(RVA = "0x12576D4", Offset = "0x12576D4", Length = "0x3C")]
	[Token(Token = "0x6002D52")]
	private void EnsureWriteable() { }

	[Address(RVA = "0x12577D8", Offset = "0x12577D8", Length = "0x4")]
	[Token(Token = "0x6002D55")]
	public virtual void Flush() { }

	[Address(RVA = "0x125768C", Offset = "0x125768C", Length = "0x8")]
	[Token(Token = "0x6002D4E")]
	public virtual bool get_CanRead() { }

	[Address(RVA = "0x1257694", Offset = "0x1257694", Length = "0x8")]
	[Token(Token = "0x6002D4F")]
	public virtual bool get_CanSeek() { }

	[Address(RVA = "0x125769C", Offset = "0x125769C", Length = "0x8")]
	[Token(Token = "0x6002D50")]
	public virtual bool get_CanWrite() { }

	[Address(RVA = "0x125793C", Offset = "0x125793C", Length = "0x20")]
	[Token(Token = "0x6002D5B")]
	public override int get_Capacity() { }

	[Address(RVA = "0x1257AD4", Offset = "0x1257AD4", Length = "0x24")]
	[Token(Token = "0x6002D5D")]
	public virtual long get_Length() { }

	[Address(RVA = "0x1257AF8", Offset = "0x1257AF8", Length = "0x20")]
	[Token(Token = "0x6002D5E")]
	public virtual long get_Position() { }

	[Address(RVA = "0x12577DC", Offset = "0x12577DC", Length = "0x5C")]
	[Token(Token = "0x6002D56")]
	public override Byte[] GetBuffer() { }

	[Address(RVA = "0x1257900", Offset = "0x1257900", Length = "0x3C")]
	[Token(Token = "0x6002D5A")]
	internal int InternalEmulateRead(int count) { }

	[Address(RVA = "0x1257838", Offset = "0x1257838", Length = "0x8")]
	[Token(Token = "0x6002D57")]
	internal Byte[] InternalGetBuffer() { }

	[Address(RVA = "0x1257840", Offset = "0x1257840", Length = "0x8")]
	[Token(Token = "0x6002D58")]
	internal int InternalGetPosition() { }

	[Address(RVA = "0x1257848", Offset = "0x1257848", Length = "0xB8")]
	[Token(Token = "0x6002D59")]
	internal int InternalReadInt32() { }

	[Address(RVA = "0x1257BDC", Offset = "0x1257BDC", Length = "0x218")]
	[Token(Token = "0x6002D60")]
	public virtual int Read(Byte[] buffer, int offset, int count) { }

	[Address(RVA = "0x1257DF4", Offset = "0x1257DF4", Length = "0x19C")]
	[Token(Token = "0x6002D61")]
	public virtual int Read(Span<Byte> buffer) { }

	[Address(RVA = "0x12581F0", Offset = "0x12581F0", Length = "0x3C4")]
	[Token(Token = "0x6002D62")]
	public virtual Task<Int32> ReadAsync(Byte[] buffer, int offset, int count, CancellationToken cancellationToken) { }

	[Address(RVA = "0x12585B4", Offset = "0x12585B4", Length = "0x39C")]
	[Token(Token = "0x6002D63")]
	public virtual ValueTask<Int32> ReadAsync(Memory<Byte> buffer, CancellationToken cancellationToken = null) { }

	[Address(RVA = "0x1258950", Offset = "0x1258950", Length = "0x58")]
	[Token(Token = "0x6002D64")]
	public virtual int ReadByte() { }

	[Address(RVA = "0x12589A8", Offset = "0x12589A8", Length = "0x14C")]
	[Token(Token = "0x6002D65")]
	public virtual long Seek(long offset, SeekOrigin loc) { }

	[Address(RVA = "0x125795C", Offset = "0x125795C", Length = "0x178")]
	[Token(Token = "0x6002D5C")]
	public override void set_Capacity(int value) { }

	[Address(RVA = "0x1257B18", Offset = "0x1257B18", Length = "0xC4")]
	[Token(Token = "0x6002D5F")]
	public virtual void set_Position(long value) { }

	[Address(RVA = "0x1258AF4", Offset = "0x1258AF4", Length = "0xF4")]
	[Token(Token = "0x6002D66")]
	public override Byte[] ToArray() { }

	[Address(RVA = "0x1258BE8", Offset = "0x1258BE8", Length = "0x298")]
	[Token(Token = "0x6002D67")]
	public virtual void Write(Byte[] buffer, int offset, int count) { }

	[Address(RVA = "0x1258E80", Offset = "0x1258E80", Length = "0x1EC")]
	[Token(Token = "0x6002D68")]
	public virtual void Write(ReadOnlySpan<Byte> buffer) { }

	[Address(RVA = "0x12595A8", Offset = "0x12595A8", Length = "0x2FC")]
	[Token(Token = "0x6002D6A")]
	public virtual ValueTask WriteAsync(ReadOnlyMemory<Byte> buffer, CancellationToken cancellationToken = null) { }

	[Address(RVA = "0x1259244", Offset = "0x1259244", Length = "0x364")]
	[Token(Token = "0x6002D69")]
	public virtual Task WriteAsync(Byte[] buffer, int offset, int count, CancellationToken cancellationToken) { }

	[Address(RVA = "0x12598A4", Offset = "0x12598A4", Length = "0xCC")]
	[Token(Token = "0x6002D6B")]
	public virtual void WriteByte(byte value) { }

}

