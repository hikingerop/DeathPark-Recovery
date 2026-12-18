namespace System.Threading;

[Token(Token = "0x20001FF")]
internal class OSSpecificSynchronizationContext : SynchronizationContext
{
	[CompilerGenerated]
	[Token(Token = "0x2000202")]
	private sealed class <>c
	{
		[Token(Token = "0x400096E")]
		public static readonly <>c <>9; //Field offset: 0x0
		[Token(Token = "0x400096F")]
		public static CreateValueCallback<Object, OSSpecificSynchronizationContext> <>9__3_0; //Field offset: 0x8

		[Address(RVA = "0x1300554", Offset = "0x1300554", Length = "0x5C")]
		[Token(Token = "0x6001201")]
		private static <>c() { }

		[Address(RVA = "0x13005B0", Offset = "0x13005B0", Length = "0x8")]
		[Token(Token = "0x6001202")]
		public <>c() { }

		[Address(RVA = "0x13005B8", Offset = "0x13005B8", Length = "0x5C")]
		[Token(Token = "0x6001203")]
		internal OSSpecificSynchronizationContext <Get>b__3_0(object _osContext) { }

	}

	[Token(Token = "0x2000201")]
	private class InvocationContext
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400096C")]
		private SendOrPostCallback m_Delegate; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x400096D")]
		private object m_State; //Field offset: 0x18

		[Address(RVA = "0x1300460", Offset = "0x1300460", Length = "0x2C")]
		[Token(Token = "0x60011FF")]
		public InvocationContext(SendOrPostCallback d, object state) { }

		[Address(RVA = "0x1300490", Offset = "0x1300490", Length = "0x24")]
		[Token(Token = "0x6001200")]
		public void Invoke() { }

	}

	[Token(Token = "0x2000200")]
	private sealed class InvocationEntryDelegate : MulticastDelegate
	{

		[Address(RVA = "0x13003D4", Offset = "0x13003D4", Length = "0x8C")]
		[Token(Token = "0x60011FD")]
		public InvocationEntryDelegate(object object, IntPtr method) { }

		[Address(RVA = "0x1300540", Offset = "0x1300540", Length = "0x14")]
		[Token(Token = "0x60011FE")]
		public override void Invoke(IntPtr arg) { }

	}

	[Token(Token = "0x400096B")]
	private static readonly ConditionalWeakTable<Object, OSSpecificSynchronizationContext> s_ContextCache; //Field offset: 0x0
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400096A")]
	private object m_OSSynchronizationContext; //Field offset: 0x18

	[Address(RVA = "0x13004B4", Offset = "0x13004B4", Length = "0x8C")]
	[Token(Token = "0x60011FC")]
	private static OSSpecificSynchronizationContext() { }

	[Address(RVA = "0x13001BC", Offset = "0x13001BC", Length = "0x28")]
	[Token(Token = "0x60011F4")]
	private OSSpecificSynchronizationContext(object osContext) { }

	[Address(RVA = "0x13001E8", Offset = "0x13001E8", Length = "0x60")]
	[Token(Token = "0x60011F6")]
	public virtual SynchronizationContext CreateCopy() { }

	[Address(RVA = "0x12FFE28", Offset = "0x12FFE28", Length = "0x158")]
	[Token(Token = "0x60011F5")]
	public static OSSpecificSynchronizationContext Get() { }

	[Address(RVA = "0x13001E4", Offset = "0x13001E4", Length = "0x4")]
	[Token(Token = "0x60011FA")]
	private static object GetOSContext() { }

	[Address(RVA = "0x12FFFD8", Offset = "0x12FFFD8", Length = "0x1E4")]
	[MonoPInvokeCallback(typeof(InvocationEntryDelegate))]
	[Token(Token = "0x60011F9")]
	private static void InvocationEntry(IntPtr arg) { }

	[Address(RVA = "0x1300280", Offset = "0x1300280", Length = "0x154")]
	[Token(Token = "0x60011F8")]
	public virtual void Post(SendOrPostCallback d, object state) { }

	[Address(RVA = "0x130048C", Offset = "0x130048C", Length = "0x4")]
	[Token(Token = "0x60011FB")]
	private static void PostInternal(object osSynchronizationContext, IntPtr callback, IntPtr arg) { }

	[Address(RVA = "0x1300248", Offset = "0x1300248", Length = "0x38")]
	[Token(Token = "0x60011F7")]
	public virtual void Send(SendOrPostCallback d, object state) { }

}

