namespace System.IO;

[ComVisible(True)]
[Token(Token = "0x200063E")]
public class FileStream : Stream
{
	[Token(Token = "0x200063F")]
	private sealed class ReadDelegate : MulticastDelegate
	{

		[Address(RVA = "0x126CBC4", Offset = "0x126CBC4", Length = "0xA0")]
		[Token(Token = "0x6002F3B")]
		public ReadDelegate(object object, IntPtr method) { }

		[Address(RVA = "0x126CC78", Offset = "0x126CC78", Length = "0x84")]
		[Token(Token = "0x6002F3D")]
		public override IAsyncResult BeginInvoke(Byte[] buffer, int offset, int count, AsyncCallback callback, object object) { }

		[Address(RVA = "0x126CCFC", Offset = "0x126CCFC", Length = "0x28")]
		[Token(Token = "0x6002F3E")]
		public override int EndInvoke(IAsyncResult result) { }

		[Address(RVA = "0x126CC64", Offset = "0x126CC64", Length = "0x14")]
		[Token(Token = "0x6002F3C")]
		public override int Invoke(Byte[] buffer, int offset, int count) { }

	}

	[Token(Token = "0x2000640")]
	private sealed class WriteDelegate : MulticastDelegate
	{

		[Address(RVA = "0x126CD24", Offset = "0x126CD24", Length = "0xA0")]
		[Token(Token = "0x6002F3F")]
		public WriteDelegate(object object, IntPtr method) { }

		[Address(RVA = "0x126CDD8", Offset = "0x126CDD8", Length = "0x84")]
		[Token(Token = "0x6002F41")]
		public override IAsyncResult BeginInvoke(Byte[] buffer, int offset, int count, AsyncCallback callback, object object) { }

		[Address(RVA = "0x126CE5C", Offset = "0x126CE5C", Length = "0xC")]
		[Token(Token = "0x6002F42")]
		public override void EndInvoke(IAsyncResult result) { }

		[Address(RVA = "0x126CDC4", Offset = "0x126CDC4", Length = "0x14")]
		[Token(Token = "0x6002F40")]
		public override void Invoke(Byte[] buffer, int offset, int count) { }

	}

	[Token(Token = "0x40018F7")]
	private static Byte[] buf_recycle; //Field offset: 0x0
	[Token(Token = "0x40018F8")]
	private static readonly object buf_recycle_lock; //Field offset: 0x8
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40018F9")]
	private Byte[] buf; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x40018FA")]
	private string name; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x40018FB")]
	private SafeFileHandle safeHandle; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x40018FC")]
	private bool isExposed; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x40018FD")]
	private long append_startpos; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x40018FE")]
	private FileAccess access; //Field offset: 0x50
	[FieldOffset(Offset = "0x54")]
	[Token(Token = "0x40018FF")]
	private bool owner; //Field offset: 0x54
	[FieldOffset(Offset = "0x55")]
	[Token(Token = "0x4001900")]
	private bool async; //Field offset: 0x55
	[FieldOffset(Offset = "0x56")]
	[Token(Token = "0x4001901")]
	private bool canseek; //Field offset: 0x56
	[FieldOffset(Offset = "0x57")]
	[Token(Token = "0x4001902")]
	private bool anonymous; //Field offset: 0x57
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x4001903")]
	private bool buf_dirty; //Field offset: 0x58
	[FieldOffset(Offset = "0x5C")]
	[Token(Token = "0x4001904")]
	private int buf_size; //Field offset: 0x5C
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x4001905")]
	private int buf_length; //Field offset: 0x60
	[FieldOffset(Offset = "0x64")]
	[Token(Token = "0x4001906")]
	private int buf_offset; //Field offset: 0x64
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x4001907")]
	private long buf_start; //Field offset: 0x68

	[Token(Token = "0x1700077A")]
	public virtual bool CanRead
	{
		[Address(RVA = "0x126A860", Offset = "0x126A860", Length = "0x14")]
		[Token(Token = "0x6002F18")]
		 get { } //Length: 20
	}

	[Token(Token = "0x1700077C")]
	public virtual bool CanSeek
	{
		[Address(RVA = "0x126A888", Offset = "0x126A888", Length = "0x8")]
		[Token(Token = "0x6002F1A")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700077B")]
	public virtual bool CanWrite
	{
		[Address(RVA = "0x126A874", Offset = "0x126A874", Length = "0x14")]
		[Token(Token = "0x6002F19")]
		 get { } //Length: 20
	}

	[Token(Token = "0x1700077E")]
	public virtual long Length
	{
		[Address(RVA = "0x126A898", Offset = "0x126A898", Length = "0x164")]
		[Token(Token = "0x6002F1C")]
		 get { } //Length: 356
	}

	[Token(Token = "0x1700077D")]
	public override string Name
	{
		[Address(RVA = "0x126A890", Offset = "0x126A890", Length = "0x8")]
		[Token(Token = "0x6002F1B")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700077F")]
	public virtual long Position
	{
		[Address(RVA = "0x126AA0C", Offset = "0x126AA0C", Length = "0x170")]
		[Token(Token = "0x6002F1D")]
		 get { } //Length: 368
		[Address(RVA = "0x126AB7C", Offset = "0x126AB7C", Length = "0x84")]
		[Token(Token = "0x6002F1E")]
		 set { } //Length: 132
	}

	[Token(Token = "0x17000780")]
	public override SafeFileHandle SafeFileHandle
	{
		[Address(RVA = "0x126AC00", Offset = "0x126AC00", Length = "0x3C")]
		[Token(Token = "0x6002F1F")]
		 get { } //Length: 60
	}

	[Address(RVA = "0x126C898", Offset = "0x126C898", Length = "0x32C")]
	[Token(Token = "0x6002F3A")]
	private static FileStream() { }

	[Address(RVA = "0x1269D5C", Offset = "0x1269D5C", Length = "0x6E8")]
	[Token(Token = "0x6002F16")]
	internal FileStream(string path, FileMode mode, FileAccess access, FileShare share, int bufferSize, bool anonymous, FileOptions options) { }

	[Address(RVA = "0x1259DA4", Offset = "0x1259DA4", Length = "0x20")]
	[Token(Token = "0x6002F15")]
	public FileStream(string path, FileMode mode, FileAccess access, FileShare share, int bufferSize, FileOptions options) { }

	[Address(RVA = "0x126A444", Offset = "0x126A444", Length = "0x28")]
	[Token(Token = "0x6002F14")]
	public FileStream(string path, FileMode mode, FileAccess access, FileShare share, int bufferSize, bool useAsync) { }

	[Address(RVA = "0x12698B0", Offset = "0x12698B0", Length = "0x198")]
	[Token(Token = "0x6002F10")]
	internal FileStream(IntPtr handle, FileAccess access, bool ownsHandle, int bufferSize, bool isAsync, bool isConsoleWrapper) { }

	[Address(RVA = "0x1261314", Offset = "0x1261314", Length = "0x24")]
	[Token(Token = "0x6002F12")]
	public FileStream(string path, FileMode mode, FileAccess access, FileShare share) { }

	[Address(RVA = "0x1269D28", Offset = "0x1269D28", Length = "0x34")]
	[Token(Token = "0x6002F11")]
	public FileStream(string path, FileMode mode) { }

	[Address(RVA = "0x1261A68", Offset = "0x1261A68", Length = "0x20")]
	[Token(Token = "0x6002F13")]
	public FileStream(string path, FileMode mode, FileAccess access, FileShare share, int bufferSize) { }

	[Address(RVA = "0x126B54C", Offset = "0x126B54C", Length = "0x294")]
	[Token(Token = "0x6002F25")]
	public virtual IAsyncResult BeginRead(Byte[] array, int offset, int numBytes, AsyncCallback userCallback, object stateObject) { }

	[Address(RVA = "0x126BDA4", Offset = "0x126BDA4", Length = "0x2E0")]
	[Token(Token = "0x6002F29")]
	public virtual IAsyncResult BeginWrite(Byte[] array, int offset, int numBytes, AsyncCallback userCallback, object stateObject) { }

	[Address(RVA = "0x126C550", Offset = "0x126C550", Length = "0x340")]
	[Token(Token = "0x6002F2E")]
	protected virtual void Dispose(bool disposing) { }

	[Address(RVA = "0x126B7E0", Offset = "0x126B7E0", Length = "0x160")]
	[Token(Token = "0x6002F26")]
	public virtual int EndRead(IAsyncResult asyncResult) { }

	[Address(RVA = "0x126C084", Offset = "0x126C084", Length = "0x160")]
	[Token(Token = "0x6002F2A")]
	public virtual void EndWrite(IAsyncResult asyncResult) { }

	[Address(RVA = "0x126A838", Offset = "0x126A838", Length = "0x28")]
	[Token(Token = "0x6002F20")]
	private void ExposeHandle() { }

	[Address(RVA = "0x126C4BC", Offset = "0x126C4BC", Length = "0x94")]
	[Token(Token = "0x6002F2D")]
	protected virtual void Finalize() { }

	[Address(RVA = "0x126C448", Offset = "0x126C448", Length = "0x74")]
	[Token(Token = "0x6002F2C")]
	public virtual void Flush() { }

	[Address(RVA = "0x126AC3C", Offset = "0x126AC3C", Length = "0x184")]
	[Token(Token = "0x6002F33")]
	private void FlushBuffer() { }

	[Address(RVA = "0x126A9FC", Offset = "0x126A9FC", Length = "0x10")]
	[Token(Token = "0x6002F34")]
	private void FlushBufferIfDirty() { }

	[Address(RVA = "0x126A860", Offset = "0x126A860", Length = "0x14")]
	[Token(Token = "0x6002F18")]
	public virtual bool get_CanRead() { }

	[Address(RVA = "0x126A888", Offset = "0x126A888", Length = "0x8")]
	[Token(Token = "0x6002F1A")]
	public virtual bool get_CanSeek() { }

	[Address(RVA = "0x126A874", Offset = "0x126A874", Length = "0x14")]
	[Token(Token = "0x6002F19")]
	public virtual bool get_CanWrite() { }

	[Address(RVA = "0x126A898", Offset = "0x126A898", Length = "0x164")]
	[Token(Token = "0x6002F1C")]
	public virtual long get_Length() { }

	[Address(RVA = "0x126A890", Offset = "0x126A890", Length = "0x8")]
	[Token(Token = "0x6002F1B")]
	public override string get_Name() { }

	[Address(RVA = "0x126AA0C", Offset = "0x126AA0C", Length = "0x170")]
	[Token(Token = "0x6002F1D")]
	public virtual long get_Position() { }

	[Address(RVA = "0x126AC00", Offset = "0x126AC00", Length = "0x3C")]
	[Token(Token = "0x6002F1F")]
	public override SafeFileHandle get_SafeFileHandle() { }

	[Address(RVA = "0x126A46C", Offset = "0x126A46C", Length = "0xB0")]
	[Token(Token = "0x6002F39")]
	private string GetSecureFileName(string filename, bool full) { }

	[Address(RVA = "0x126A51C", Offset = "0x126A51C", Length = "0x8C")]
	[Token(Token = "0x6002F38")]
	private string GetSecureFileName(string filename) { }

	[Address(RVA = "0x1269A48", Offset = "0x1269A48", Length = "0x2E0")]
	[Token(Token = "0x6002F17")]
	private void Init(SafeFileHandle safeHandle, FileAccess access, bool ownsHandle, int bufferSize, bool isAsync, bool isConsoleWrapper) { }

	[Address(RVA = "0x126A5A8", Offset = "0x126A5A8", Length = "0x290")]
	[Token(Token = "0x6002F37")]
	private void InitBuffer(int size, bool isZeroSize) { }

	[Address(RVA = "0x126B1A8", Offset = "0x126B1A8", Length = "0x24C")]
	[Token(Token = "0x6002F23")]
	public virtual int Read(out Byte[] array, int offset, int count) { }

	[Address(RVA = "0x126C890", Offset = "0x126C890", Length = "0x4")]
	[Token(Token = "0x6002F2F")]
	public virtual Task<Int32> ReadAsync(Byte[] buffer, int offset, int count, CancellationToken cancellationToken) { }

	[Address(RVA = "0x126ADC0", Offset = "0x126ADC0", Length = "0x140")]
	[Token(Token = "0x6002F21")]
	public virtual int ReadByte() { }

	[Address(RVA = "0x126AF00", Offset = "0x126AF00", Length = "0x124")]
	[Token(Token = "0x6002F36")]
	private int ReadData(SafeHandle safeHandle, Byte[] buf, int offset, int count) { }

	[Address(RVA = "0x126B3F4", Offset = "0x126B3F4", Length = "0xA0")]
	[Token(Token = "0x6002F24")]
	private int ReadInternal(Byte[] dest, int offset, int count) { }

	[Address(RVA = "0x126B494", Offset = "0x126B494", Length = "0xB8")]
	[Token(Token = "0x6002F31")]
	private int ReadSegment(Byte[] dest, int dest_offset, int count) { }

	[Address(RVA = "0x126B024", Offset = "0x126B024", Length = "0x30")]
	[Token(Token = "0x6002F35")]
	private void RefillBuffer() { }

	[Address(RVA = "0x126C1E4", Offset = "0x126C1E4", Length = "0x264")]
	[Token(Token = "0x6002F2B")]
	public virtual long Seek(long offset, SeekOrigin origin) { }

	[Address(RVA = "0x126AB7C", Offset = "0x126AB7C", Length = "0x84")]
	[Token(Token = "0x6002F1E")]
	public virtual void set_Position(long value) { }

	[Address(RVA = "0x126B940", Offset = "0x126B940", Length = "0x224")]
	[Token(Token = "0x6002F27")]
	public virtual void Write(Byte[] array, int offset, int count) { }

	[Address(RVA = "0x126C894", Offset = "0x126C894", Length = "0x4")]
	[Token(Token = "0x6002F30")]
	public virtual Task WriteAsync(Byte[] buffer, int offset, int count, CancellationToken cancellationToken) { }

	[Address(RVA = "0x126B054", Offset = "0x126B054", Length = "0x154")]
	[Token(Token = "0x6002F22")]
	public virtual void WriteByte(byte value) { }

	[Address(RVA = "0x126BB64", Offset = "0x126BB64", Length = "0x1C8")]
	[Token(Token = "0x6002F28")]
	private void WriteInternal(Byte[] src, int offset, int count) { }

	[Address(RVA = "0x126BD2C", Offset = "0x126BD2C", Length = "0x78")]
	[Token(Token = "0x6002F32")]
	private int WriteSegment(Byte[] src, int src_offset, int count) { }

}

