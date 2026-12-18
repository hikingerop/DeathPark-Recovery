namespace System.IO.Compression;

[Token(Token = "0x20001C1")]
internal class DeflateStreamNative
{
	[Token(Token = "0x20001C3")]
	private sealed class SafeDeflateStreamHandle : SafeHandle
	{

		[Token(Token = "0x17000268")]
		public virtual bool IsInvalid
		{
			[Address(RVA = "0x174B464", Offset = "0x174B464", Length = "0x10")]
			[Token(Token = "0x6000BB3")]
			 get { } //Length: 16
		}

		[Address(RVA = "0x174B43C", Offset = "0x174B43C", Length = "0x10")]
		[Token(Token = "0x6000BB4")]
		private SafeDeflateStreamHandle() { }

		[Address(RVA = "0x174B464", Offset = "0x174B464", Length = "0x10")]
		[Token(Token = "0x6000BB3")]
		public virtual bool get_IsInvalid() { }

		[Address(RVA = "0x174B474", Offset = "0x174B474", Length = "0x88")]
		[Token(Token = "0x6000BB5")]
		protected virtual bool ReleaseHandle() { }

	}

	[Token(Token = "0x20001C2")]
	[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
	private sealed class UnmanagedReadOrWrite : MulticastDelegate
	{

		[Address(RVA = "0x174ACDC", Offset = "0x174ACDC", Length = "0x8C")]
		[Token(Token = "0x6000BB1")]
		public UnmanagedReadOrWrite(object object, IntPtr method) { }

		[Address(RVA = "0x174B450", Offset = "0x174B450", Length = "0x14")]
		[Token(Token = "0x6000BB2")]
		public override int Invoke(IntPtr buffer, int length, IntPtr data) { }

	}

	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000655")]
	private UnmanagedReadOrWrite feeder; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000656")]
	private Stream base_stream; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000657")]
	private SafeDeflateStreamHandle z_stream; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000658")]
	private GCHandle data; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000659")]
	private bool disposed; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x400065A")]
	private Byte[] io_buffer; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x400065B")]
	private Exception last_error; //Field offset: 0x40

	[Address(RVA = "0x174ACD4", Offset = "0x174ACD4", Length = "0x8")]
	[Token(Token = "0x6000BA0")]
	private DeflateStreamNative() { }

	[Address(RVA = "0x174AEF8", Offset = "0x174AEF8", Length = "0xD4")]
	[Token(Token = "0x6000BAB")]
	private void CheckResult(int result, string where) { }

	[Address(RVA = "0x174B44C", Offset = "0x174B44C", Length = "0x4")]
	[Token(Token = "0x6000BAD")]
	private static int CloseZStream(IntPtr stream) { }

	[Address(RVA = "0x17495E8", Offset = "0x17495E8", Length = "0x13C")]
	[Token(Token = "0x6000BA1")]
	public static DeflateStreamNative Create(Stream compressedStream, CompressionMode mode, bool gzip) { }

	[Address(RVA = "0x174AD68", Offset = "0x174AD68", Length = "0xA4")]
	[Token(Token = "0x6000BAC")]
	private static SafeDeflateStreamHandle CreateZStream(CompressionMode compress, bool gzip, UnmanagedReadOrWrite feeder, IntPtr data) { }

	[Address(RVA = "0x1749870", Offset = "0x1749870", Length = "0xF8")]
	[Token(Token = "0x6000BA3")]
	public void Dispose(bool disposing) { }

	[Address(RVA = "0x174AE0C", Offset = "0x174AE0C", Length = "0x88")]
	[Token(Token = "0x6000BA2")]
	protected virtual void Finalize() { }

	[Address(RVA = "0x1749F24", Offset = "0x1749F24", Length = "0x54")]
	[Token(Token = "0x6000BA4")]
	public void Flush() { }

	[Address(RVA = "0x174AE94", Offset = "0x174AE94", Length = "0x64")]
	[Token(Token = "0x6000BAE")]
	private static int Flush(SafeDeflateStreamHandle stream) { }

	[Address(RVA = "0x17499A8", Offset = "0x17499A8", Length = "0x78")]
	[Token(Token = "0x6000BA5")]
	public int ReadZStream(IntPtr buffer, int length) { }

	[Address(RVA = "0x174AFCC", Offset = "0x174AFCC", Length = "0x7C")]
	[Token(Token = "0x6000BAF")]
	private static int ReadZStream(SafeDeflateStreamHandle stream, IntPtr buffer, int length) { }

	[Address(RVA = "0x174B0C4", Offset = "0x174B0C4", Length = "0x1A4")]
	[Token(Token = "0x6000BA8")]
	private int UnmanagedRead(IntPtr buffer, int length) { }

	[Address(RVA = "0x174AAB4", Offset = "0x174AAB4", Length = "0x110")]
	[MonoPInvokeCallback(typeof(UnmanagedReadOrWrite))]
	[Token(Token = "0x6000BA7")]
	private static int UnmanagedRead(IntPtr buffer, int length, IntPtr data) { }

	[Address(RVA = "0x174ABC4", Offset = "0x174ABC4", Length = "0x110")]
	[MonoPInvokeCallback(typeof(UnmanagedReadOrWrite))]
	[Token(Token = "0x6000BA9")]
	private static int UnmanagedWrite(IntPtr buffer, int length, IntPtr data) { }

	[Address(RVA = "0x174B268", Offset = "0x174B268", Length = "0x1D4")]
	[Token(Token = "0x6000BAA")]
	private int UnmanagedWrite(IntPtr buffer, int length) { }

	[Address(RVA = "0x1749C2C", Offset = "0x1749C2C", Length = "0x6C")]
	[Token(Token = "0x6000BA6")]
	public void WriteZStream(IntPtr buffer, int length) { }

	[Address(RVA = "0x174B048", Offset = "0x174B048", Length = "0x7C")]
	[Token(Token = "0x6000BB0")]
	private static int WriteZStream(SafeDeflateStreamHandle stream, IntPtr buffer, int length) { }

}

