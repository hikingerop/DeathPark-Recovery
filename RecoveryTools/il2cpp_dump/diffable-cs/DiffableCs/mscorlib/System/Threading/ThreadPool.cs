namespace System.Threading;

[Token(Token = "0x2000213")]
public static class ThreadPool
{
	[CompilerGenerated]
	[Token(Token = "0x2000214")]
	private sealed class <>c__DisplayClass17_0
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40009A1")]
		public Action<TState> callBack; //Field offset: 0x0

		[Address(RVA = "0xF6C774", Offset = "0xF6C774", Length = "0x8")]
		[Token(Token = "0x6001286")]
		public <>c__DisplayClass17_0`1() { }

		[Address(RVA = "0xF6C77C", Offset = "0xF6C77C", Length = "0xE8")]
		[Token(Token = "0x6001287")]
		internal void <QueueUserWorkItem>b__0(object x) { }

	}


	[Token(Token = "0x170001BC")]
	internal static bool IsThreadPoolThread
	{
		[Address(RVA = "0x13044C0", Offset = "0x13044C0", Length = "0x20")]
		[Token(Token = "0x6001285")]
		internal get { } //Length: 32
	}

	[Address(RVA = "0x13042E4", Offset = "0x13042E4", Length = "0x94")]
	[Token(Token = "0x600127E")]
	private static void EnsureVMInitialized() { }

	[Address(RVA = "0x13044C0", Offset = "0x13044C0", Length = "0x20")]
	[Token(Token = "0x6001285")]
	internal static bool get_IsThreadPoolThread() { }

	[Address(RVA = "0x130449C", Offset = "0x130449C", Length = "0x4")]
	[Token(Token = "0x6001284")]
	private static void InitializeVMTp(ref bool enableWorkerTracking) { }

	[Address(RVA = "0x13044A0", Offset = "0x13044A0", Length = "0x4")]
	[Token(Token = "0x600127F")]
	internal static bool NotifyWorkItemComplete() { }

	[Address(RVA = "0x13044A8", Offset = "0x13044A8", Length = "0x10")]
	[Token(Token = "0x6001281")]
	internal static void NotifyWorkItemProgress() { }

	[Address(RVA = "0x13044B8", Offset = "0x13044B8", Length = "0x4")]
	[Token(Token = "0x6001282")]
	internal static void NotifyWorkItemProgressNative() { }

	[Address(RVA = "0x13044BC", Offset = "0x13044BC", Length = "0x4")]
	[Token(Token = "0x6001283")]
	internal static void NotifyWorkItemQueued() { }

	[Address(RVA = "0x130401C", Offset = "0x130401C", Length = "0x28")]
	[Token(Token = "0x6001276")]
	public static bool QueueUserWorkItem(WaitCallback callBack, object state) { }

	[Address(RVA = "0x13042B8", Offset = "0x13042B8", Length = "0x2C")]
	[Token(Token = "0x6001277")]
	public static bool QueueUserWorkItem(WaitCallback callBack) { }

	[Address(RVA = "0xF5727C", Offset = "0xF5727C", Length = "0x1D0")]
	[Token(Token = "0x6001279")]
	public static bool QueueUserWorkItem(Action<TState> callBack, TState state, bool preferLocal) { }

	[Address(RVA = "0x130419C", Offset = "0x130419C", Length = "0x11C")]
	[Token(Token = "0x600127A")]
	private static bool QueueUserWorkItemHelper(WaitCallback callBack, object state, ref StackCrawlMark stackMark, bool compressStack, bool forceGlobal = true) { }

	[Address(RVA = "0x1303DA4", Offset = "0x1303DA4", Length = "0x1C8")]
	[Token(Token = "0x6001274")]
	private static RegisteredWaitHandle RegisterWaitForSingleObject(WaitHandle waitObject, WaitOrTimerCallback callBack, object state, uint millisecondsTimeOutInterval, bool executeOnlyOnce, ref StackCrawlMark stackMark, bool compressStack) { }

	[Address(RVA = "0x130406C", Offset = "0x130406C", Length = "0x130")]
	[Token(Token = "0x6001275")]
	public static RegisteredWaitHandle RegisterWaitForSingleObject(WaitHandle waitObject, WaitOrTimerCallback callBack, object state, TimeSpan timeout, bool executeOnlyOnce) { }

	[Address(RVA = "0x13044A4", Offset = "0x13044A4", Length = "0x4")]
	[Token(Token = "0x6001280")]
	internal static void ReportThreadStatus(bool isWorking) { }

	[Address(RVA = "0x1304498", Offset = "0x1304498", Length = "0x4")]
	[Token(Token = "0x600127D")]
	internal static bool RequestWorkerThread() { }

	[Address(RVA = "0x13043F8", Offset = "0x13043F8", Length = "0xA0")]
	[Token(Token = "0x600127C")]
	internal static bool TryPopCustomWorkItem(IThreadPoolWorkItem workItem) { }

	[Address(RVA = "0x1304378", Offset = "0x1304378", Length = "0x80")]
	[Token(Token = "0x600127B")]
	internal static void UnsafeQueueCustomWorkItem(IThreadPoolWorkItem workItem, bool forceGlobal) { }

	[Address(RVA = "0x1304044", Offset = "0x1304044", Length = "0x28")]
	[Token(Token = "0x6001278")]
	public static bool UnsafeQueueUserWorkItem(WaitCallback callBack, object state) { }

}

