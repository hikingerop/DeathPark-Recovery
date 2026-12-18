namespace Firebase;

[Token(Token = "0x2000015")]
internal class FutureBool : FutureBase
{
	[CompilerGenerated]
	[Token(Token = "0x2000018")]
	private sealed class <>c__DisplayClass5_0
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400003C")]
		public FutureBool fu; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x400003D")]
		public TaskCompletionSource<Boolean> tcs; //Field offset: 0x18

		[Address(RVA = "0xEDAD20", Offset = "0xEDAD20", Length = "0x8")]
		[Token(Token = "0x600009C")]
		public <>c__DisplayClass5_0() { }

		[Address(RVA = "0xEDB580", Offset = "0xEDB580", Length = "0x24C")]
		[Token(Token = "0x600009D")]
		internal void <GetTask>b__0() { }

	}

	[Token(Token = "0x2000016")]
	internal sealed class Action : MulticastDelegate
	{

		[Address(RVA = "0xEDAD28", Offset = "0xEDAD28", Length = "0x88")]
		[Token(Token = "0x6000098")]
		public Action(object object, IntPtr method) { }

		[Address(RVA = "0xEDB558", Offset = "0xEDB558", Length = "0x14")]
		[Token(Token = "0x6000099")]
		public override void Invoke() { }

	}

	[Token(Token = "0x2000017")]
	public sealed class SWIG_CompletionDelegate : MulticastDelegate
	{

		[Address(RVA = "0xEDB058", Offset = "0xEDB058", Length = "0x8C")]
		[Token(Token = "0x600009A")]
		public SWIG_CompletionDelegate(object object, IntPtr method) { }

		[Address(RVA = "0xEDB56C", Offset = "0xEDB56C", Length = "0x14")]
		[Token(Token = "0x600009B")]
		public override void Invoke(int index) { }

	}

	[Token(Token = "0x4000037")]
	private static Dictionary<Int32, Action> Callbacks; //Field offset: 0x0
	[Token(Token = "0x4000038")]
	private static int CallbackIndex; //Field offset: 0x8
	[Token(Token = "0x4000039")]
	private static object CallbackLock; //Field offset: 0x10
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000036")]
	private HandleRef swigCPtr; //Field offset: 0x28
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x400003A")]
	private IntPtr callbackData; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x400003B")]
	private SWIG_CompletionDelegate SWIG_CompletionCB; //Field offset: 0x40

	[Address(RVA = "0xEDB4DC", Offset = "0xEDB4DC", Length = "0x7C")]
	[Token(Token = "0x6000097")]
	private static FutureBool() { }

	[Address(RVA = "0xEDA644", Offset = "0xEDA644", Length = "0xCC")]
	[Token(Token = "0x600008D")]
	internal FutureBool(IntPtr cPtr, bool cMemoryOwn) { }

	[Address(RVA = "0xEDA78C", Offset = "0xEDA78C", Length = "0x1BC")]
	[Token(Token = "0x600008E")]
	public virtual void Dispose(bool disposing) { }

	[Address(RVA = "0xEDB390", Offset = "0xEDB390", Length = "0xC8")]
	[Token(Token = "0x6000096")]
	public bool GetResult() { }

	[Address(RVA = "0xEDAB30", Offset = "0xEDAB30", Length = "0x1F0")]
	[Token(Token = "0x600008F")]
	public static Task<Boolean> GetTask(FutureBool fu) { }

	[Address(RVA = "0xEDA948", Offset = "0xEDA948", Length = "0x16C")]
	[Token(Token = "0x6000092")]
	private void SetCompletionData(IntPtr data) { }

	[Address(RVA = "0xEDADB0", Offset = "0xEDADB0", Length = "0x250")]
	[Token(Token = "0x6000091")]
	public void SetOnCompletionCallback(Action userCompletionCallback) { }

	[Address(RVA = "0xEDA450", Offset = "0xEDA450", Length = "0x1F4")]
	[MonoPInvokeCallback(typeof(SWIG_CompletionDelegate))]
	[Token(Token = "0x6000093")]
	private static void SWIG_CompletionDispatcher(int key) { }

	[Address(RVA = "0xEDB1C4", Offset = "0xEDB1C4", Length = "0xB4")]
	[Token(Token = "0x6000095")]
	public static void SWIG_FreeCompletionData(IntPtr data) { }

	[Address(RVA = "0xEDB0E4", Offset = "0xEDB0E4", Length = "0xE0")]
	[Token(Token = "0x6000094")]
	internal IntPtr SWIG_OnCompletion(SWIG_CompletionDelegate cs_callback, int cs_key) { }

	[Address(RVA = "0xEDB000", Offset = "0xEDB000", Length = "0x58")]
	[Token(Token = "0x6000090")]
	private void ThrowIfDisposed() { }

}

