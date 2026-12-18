namespace Firebase;

[Token(Token = "0x2000011")]
internal class FutureVoid : FutureBase
{
	[CompilerGenerated]
	[Token(Token = "0x2000014")]
	private sealed class <>c__DisplayClass5_0
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000034")]
		public FutureVoid fu; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000035")]
		public TaskCompletionSource<Int32> tcs; //Field offset: 0x18

		[Address(RVA = "0xED9B00", Offset = "0xED9B00", Length = "0x8")]
		[Token(Token = "0x600008B")]
		public <>c__DisplayClass5_0() { }

		[Address(RVA = "0xEDA214", Offset = "0xEDA214", Length = "0x23C")]
		[Token(Token = "0x600008C")]
		internal void <GetTask>b__0() { }

	}

	[Token(Token = "0x2000012")]
	internal sealed class Action : MulticastDelegate
	{

		[Address(RVA = "0xED9B08", Offset = "0xED9B08", Length = "0x88")]
		[Token(Token = "0x6000087")]
		public Action(object object, IntPtr method) { }

		[Address(RVA = "0xEDA1EC", Offset = "0xEDA1EC", Length = "0x14")]
		[Token(Token = "0x6000088")]
		public override void Invoke() { }

	}

	[Token(Token = "0x2000013")]
	public sealed class SWIG_CompletionDelegate : MulticastDelegate
	{

		[Address(RVA = "0xED9E38", Offset = "0xED9E38", Length = "0x8C")]
		[Token(Token = "0x6000089")]
		public SWIG_CompletionDelegate(object object, IntPtr method) { }

		[Address(RVA = "0xEDA200", Offset = "0xEDA200", Length = "0x14")]
		[Token(Token = "0x600008A")]
		public override void Invoke(int index) { }

	}

	[Token(Token = "0x400002F")]
	private static Dictionary<Int32, Action> Callbacks; //Field offset: 0x0
	[Token(Token = "0x4000030")]
	private static int CallbackIndex; //Field offset: 0x8
	[Token(Token = "0x4000031")]
	private static object CallbackLock; //Field offset: 0x10
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x400002E")]
	private HandleRef swigCPtr; //Field offset: 0x28
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000032")]
	private IntPtr callbackData; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000033")]
	private SWIG_CompletionDelegate SWIG_CompletionCB; //Field offset: 0x40

	[Address(RVA = "0xEDA170", Offset = "0xEDA170", Length = "0x7C")]
	[Token(Token = "0x6000086")]
	private static FutureVoid() { }

	[Address(RVA = "0xED9424", Offset = "0xED9424", Length = "0xCC")]
	[Token(Token = "0x600007D")]
	internal FutureVoid(IntPtr cPtr, bool cMemoryOwn) { }

	[Address(RVA = "0xED956C", Offset = "0xED956C", Length = "0x1BC")]
	[Token(Token = "0x600007E")]
	public virtual void Dispose(bool disposing) { }

	[Address(RVA = "0xED9910", Offset = "0xED9910", Length = "0x1F0")]
	[Token(Token = "0x600007F")]
	public static Task GetTask(FutureVoid fu) { }

	[Address(RVA = "0xED9728", Offset = "0xED9728", Length = "0x16C")]
	[Token(Token = "0x6000082")]
	private void SetCompletionData(IntPtr data) { }

	[Address(RVA = "0xED9B90", Offset = "0xED9B90", Length = "0x250")]
	[Token(Token = "0x6000081")]
	public void SetOnCompletionCallback(Action userCompletionCallback) { }

	[Address(RVA = "0xED9230", Offset = "0xED9230", Length = "0x1F4")]
	[MonoPInvokeCallback(typeof(SWIG_CompletionDelegate))]
	[Token(Token = "0x6000083")]
	private static void SWIG_CompletionDispatcher(int key) { }

	[Address(RVA = "0xED9FA4", Offset = "0xED9FA4", Length = "0xB4")]
	[Token(Token = "0x6000085")]
	public static void SWIG_FreeCompletionData(IntPtr data) { }

	[Address(RVA = "0xED9EC4", Offset = "0xED9EC4", Length = "0xE0")]
	[Token(Token = "0x6000084")]
	internal IntPtr SWIG_OnCompletion(SWIG_CompletionDelegate cs_callback, int cs_key) { }

	[Address(RVA = "0xED9DE0", Offset = "0xED9DE0", Length = "0x58")]
	[Token(Token = "0x6000080")]
	private void ThrowIfDisposed() { }

}

