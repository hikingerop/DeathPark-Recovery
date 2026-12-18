namespace Firebase;

[Token(Token = "0x2000003")]
internal class Dispatcher
{
	[CompilerGenerated]
	[Token(Token = "0x2000005")]
	private sealed class <>c__DisplayClass4_0
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000006")]
		public CallbackStorage<TResult> result; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000007")]
		public Func<TResult> callback; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000008")]
		public EventWaitHandle waitHandle; //Field offset: 0x0

		[Address(RVA = "0xF6F24C", Offset = "0xF6F24C", Length = "0x8")]
		[Token(Token = "0x6000011")]
		public <>c__DisplayClass4_0`1() { }

		[Address(RVA = "0xF6F254", Offset = "0xF6F254", Length = "0x24C")]
		[Token(Token = "0x6000012")]
		internal void <Run>b__0() { }

	}

	[CompilerGenerated]
	[Token(Token = "0x2000006")]
	private sealed class <>c__DisplayClass5_0
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000009")]
		public TaskCompletionSource<TResult> tcs; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400000A")]
		public Func<TResult> callback; //Field offset: 0x0

		[Address(RVA = "0xF6FF90", Offset = "0xF6FF90", Length = "0x8")]
		[Token(Token = "0x6000013")]
		public <>c__DisplayClass5_0`1() { }

		[Address(RVA = "0xF6FF98", Offset = "0xF6FF98", Length = "0x1BC")]
		[Token(Token = "0x6000014")]
		internal void <RunAsync>b__0() { }

	}

	[Token(Token = "0x2000004")]
	private class CallbackStorage
	{
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000004")]
		private TResult <Result>k__BackingField; //Field offset: 0x0
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000005")]
		private Exception <Exception>k__BackingField; //Field offset: 0x0

		[Token(Token = "0x17000003")]
		public Exception Exception
		{
			[Address(RVA = "0xFA3B4C", Offset = "0xFA3B4C", Length = "0x28")]
			[CompilerGenerated]
			[Token(Token = "0x600000E")]
			 get { } //Length: 40
			[Address(RVA = "0xFA3B74", Offset = "0xFA3B74", Length = "0x48")]
			[CompilerGenerated]
			[Token(Token = "0x600000F")]
			 set { } //Length: 72
		}

		[Token(Token = "0x17000002")]
		public TResult Result
		{
			[Address(RVA = "0xFA3A60", Offset = "0xFA3A60", Length = "0x3C")]
			[CompilerGenerated]
			[Token(Token = "0x600000C")]
			 get { } //Length: 60
			[Address(RVA = "0xFA3A9C", Offset = "0xFA3A9C", Length = "0xB0")]
			[CompilerGenerated]
			[Token(Token = "0x600000D")]
			 set { } //Length: 176
		}

		[Address(RVA = "0xFA3BBC", Offset = "0xFA3BBC", Length = "0x8")]
		[Token(Token = "0x6000010")]
		public CallbackStorage`1() { }

		[Address(RVA = "0xFA3B4C", Offset = "0xFA3B4C", Length = "0x28")]
		[CompilerGenerated]
		[Token(Token = "0x600000E")]
		public Exception get_Exception() { }

		[Address(RVA = "0xFA3A60", Offset = "0xFA3A60", Length = "0x3C")]
		[CompilerGenerated]
		[Token(Token = "0x600000C")]
		public TResult get_Result() { }

		[Address(RVA = "0xFA3B74", Offset = "0xFA3B74", Length = "0x48")]
		[CompilerGenerated]
		[Token(Token = "0x600000F")]
		public void set_Exception(Exception value) { }

		[Address(RVA = "0xFA3A9C", Offset = "0xFA3A9C", Length = "0xB0")]
		[CompilerGenerated]
		[Token(Token = "0x600000D")]
		public void set_Result(TResult value) { }

	}

	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000002")]
	private int ownerThreadId; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000003")]
	private Queue<Action> queue; //Field offset: 0x18

	[Address(RVA = "0xEE2844", Offset = "0xEE2844", Length = "0x9C")]
	[Token(Token = "0x6000006")]
	public Dispatcher() { }

	[Address(RVA = "0xEE28E0", Offset = "0xEE28E0", Length = "0x34")]
	[Token(Token = "0x600000A")]
	internal bool ManagesThisThread() { }

	[Address(RVA = "0xEE2914", Offset = "0xEE2914", Length = "0x164")]
	[Token(Token = "0x600000B")]
	public void PollJobs() { }

	[Address(RVA = "0xF125C8", Offset = "0xF125C8", Length = "0x3B8")]
	[Token(Token = "0x6000007")]
	public TResult Run(Func<TResult> callback) { }

	[Address(RVA = "0xF12980", Offset = "0xF12980", Length = "0x1F0")]
	[Token(Token = "0x6000008")]
	public Task<TResult> RunAsync(Func<TResult> callback) { }

	[Address(RVA = "0xF12B70", Offset = "0xF12B70", Length = "0x230")]
	[Token(Token = "0x6000009")]
	internal static Task<TResult> RunAsyncNow(Func<TResult> callback) { }

}

