namespace System.Threading.Tasks;

[Token(Token = "0x2000228")]
internal static class TaskToApm
{
	[CompilerGenerated]
	[Token(Token = "0x200022A")]
	private sealed class <>c__DisplayClass3_0
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40009FC")]
		public AsyncCallback callback; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40009FD")]
		public IAsyncResult asyncResult; //Field offset: 0x18

		[Address(RVA = "0x1308030", Offset = "0x1308030", Length = "0x8")]
		[Token(Token = "0x6001309")]
		public <>c__DisplayClass3_0() { }

		[Address(RVA = "0x1308130", Offset = "0x1308130", Length = "0x24")]
		[Token(Token = "0x600130A")]
		internal void <InvokeCallbackWhenTaskCompletes>b__0() { }

	}

	[Token(Token = "0x2000229")]
	private sealed class TaskWrapperAsyncResult : IAsyncResult
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40009F9")]
		internal readonly Task Task; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40009FA")]
		private readonly object _state; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x40009FB")]
		private readonly bool _completedSynchronously; //Field offset: 0x20

		[Token(Token = "0x170001C3")]
		private override object System.IAsyncResult.AsyncState
		{
			[Address(RVA = "0x1308068", Offset = "0x1308068", Length = "0x8")]
			[Token(Token = "0x6001305")]
			private get { } //Length: 8
		}

		[Token(Token = "0x170001C6")]
		private override WaitHandle System.IAsyncResult.AsyncWaitHandle
		{
			[Address(RVA = "0x130808C", Offset = "0x130808C", Length = "0xA4")]
			[Token(Token = "0x6001308")]
			private get { } //Length: 164
		}

		[Token(Token = "0x170001C4")]
		private override bool System.IAsyncResult.CompletedSynchronously
		{
			[Address(RVA = "0x1308070", Offset = "0x1308070", Length = "0x8")]
			[Token(Token = "0x6001306")]
			private get { } //Length: 8
		}

		[Token(Token = "0x170001C5")]
		private override bool System.IAsyncResult.IsCompleted
		{
			[Address(RVA = "0x1308078", Offset = "0x1308078", Length = "0x14")]
			[Token(Token = "0x6001307")]
			private get { } //Length: 20
		}

		[Address(RVA = "0x1307E1C", Offset = "0x1307E1C", Length = "0x3C")]
		[Token(Token = "0x6001304")]
		internal TaskWrapperAsyncResult(Task task, object state, bool completedSynchronously) { }

		[Address(RVA = "0x1308068", Offset = "0x1308068", Length = "0x8")]
		[Token(Token = "0x6001305")]
		private override object System.IAsyncResult.get_AsyncState() { }

		[Address(RVA = "0x130808C", Offset = "0x130808C", Length = "0xA4")]
		[Token(Token = "0x6001308")]
		private override WaitHandle System.IAsyncResult.get_AsyncWaitHandle() { }

		[Address(RVA = "0x1308070", Offset = "0x1308070", Length = "0x8")]
		[Token(Token = "0x6001306")]
		private override bool System.IAsyncResult.get_CompletedSynchronously() { }

		[Address(RVA = "0x1308078", Offset = "0x1308078", Length = "0x14")]
		[Token(Token = "0x6001307")]
		private override bool System.IAsyncResult.get_IsCompleted() { }

	}


	[Address(RVA = "0x1307CCC", Offset = "0x1307CCC", Length = "0xEC")]
	[Token(Token = "0x6001300")]
	public static IAsyncResult Begin(Task task, AsyncCallback callback, object state) { }

	[Address(RVA = "0x1307F4C", Offset = "0x1307F4C", Length = "0xE0")]
	[Token(Token = "0x6001301")]
	public static void End(IAsyncResult asyncResult) { }

	[Address(RVA = "0xF56784", Offset = "0xF56784", Length = "0x17C")]
	[Token(Token = "0x6001302")]
	public static TResult End(IAsyncResult asyncResult) { }

	[Address(RVA = "0x1307E58", Offset = "0x1307E58", Length = "0xF4")]
	[Token(Token = "0x6001303")]
	private static void InvokeCallbackWhenTaskCompletes(Task antecedent, AsyncCallback callback, IAsyncResult asyncResult) { }

}

