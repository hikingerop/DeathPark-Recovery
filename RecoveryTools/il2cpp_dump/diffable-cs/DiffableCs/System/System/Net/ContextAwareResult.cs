namespace System.Net;

[Token(Token = "0x20001C4")]
internal class ContextAwareResult : LazyAsyncResult
{
	[CompilerGenerated]
	[Token(Token = "0x20001C6")]
	private sealed class <>c
	{
		[Token(Token = "0x4000666")]
		public static readonly <>c <>9; //Field offset: 0x0
		[Token(Token = "0x4000667")]
		public static ContextCallback <>9__17_0; //Field offset: 0x8

		[Address(RVA = "0x174BF04", Offset = "0x174BF04", Length = "0x5C")]
		[Token(Token = "0x6000BC2")]
		private static <>c() { }

		[Address(RVA = "0x174BF60", Offset = "0x174BF60", Length = "0x8")]
		[Token(Token = "0x6000BC3")]
		public <>c() { }

		[Address(RVA = "0x174BF68", Offset = "0x174BF68", Length = "0x80")]
		[Token(Token = "0x6000BC4")]
		internal void <Complete>b__17_0(object s) { }

	}

	[Flags]
	[Token(Token = "0x20001C5")]
	private enum StateFlags
	{
		None = 0,
		CaptureIdentity = 1,
		CaptureContext = 2,
		ThreadSafeContextCopy = 4,
		PostBlockStarted = 8,
		PostBlockFinished = 16,
	}

	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x400065C")]
	private ExecutionContext _context; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x400065D")]
	private object _lock; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x400065E")]
	private StateFlags _flags; //Field offset: 0x50

	[Address(RVA = "0x174B504", Offset = "0x174B504", Length = "0x8")]
	[Token(Token = "0x6000BB8")]
	internal ContextAwareResult(object myObject, object myState, AsyncCallback myCallBack) { }

	[Address(RVA = "0x174B50C", Offset = "0x174B50C", Length = "0x50")]
	[Token(Token = "0x6000BB9")]
	internal ContextAwareResult(bool captureIdentity, bool forceCaptureContext, object myObject, object myState, AsyncCallback myCallBack) { }

	[Address(RVA = "0x174B55C", Offset = "0x174B55C", Length = "0x78")]
	[Token(Token = "0x6000BBA")]
	internal ContextAwareResult(bool captureIdentity, bool forceCaptureContext, bool threadSafeContextCopy, object myObject, object myState, AsyncCallback myCallBack) { }

	[Address(RVA = "0x174B714", Offset = "0x174B714", Length = "0x3E0")]
	[Token(Token = "0x6000BBF")]
	private bool CaptureOrComplete(ref ExecutionContext cachedContext, bool returnContext) { }

	[Address(RVA = "0x174BAF4", Offset = "0x174BAF4", Length = "0xA8")]
	[Token(Token = "0x6000BBE")]
	protected virtual void Cleanup() { }

	[Address(RVA = "0x174B500", Offset = "0x174B500", Length = "0x4")]
	[Token(Token = "0x6000BB7")]
	private void CleanupInternal() { }

	[Address(RVA = "0x174BB9C", Offset = "0x174BB9C", Length = "0x2B4")]
	[Token(Token = "0x6000BC0")]
	protected virtual void Complete(IntPtr userToken) { }

	[Address(RVA = "0x174BE50", Offset = "0x174BE50", Length = "0xB4")]
	[Token(Token = "0x6000BC1")]
	private void CompleteCallback() { }

	[Address(RVA = "0x174B6D4", Offset = "0x174B6D4", Length = "0x40")]
	[Token(Token = "0x6000BBD")]
	internal bool FinishPostingAsyncOp() { }

	[Address(RVA = "0x174B4FC", Offset = "0x174B4FC", Length = "0x4")]
	[Token(Token = "0x6000BB6")]
	private void SafeCaptureIdentity() { }

	[Address(RVA = "0x174B5D4", Offset = "0x174B5D4", Length = "0x8")]
	[Token(Token = "0x6000BBB")]
	internal object StartPostingAsyncOp() { }

	[Address(RVA = "0x174B5DC", Offset = "0x174B5DC", Length = "0xF8")]
	[Token(Token = "0x6000BBC")]
	internal object StartPostingAsyncOp(bool lockCapture) { }

}

