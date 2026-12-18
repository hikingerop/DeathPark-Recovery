namespace System.Threading.Tasks;

[Token(Token = "0x200024B")]
internal sealed class UnwrapPromise : Task<TResult>, ITaskCompletionAction
{
	[CompilerGenerated]
	[Token(Token = "0x200024C")]
	private sealed class <>c
	{
		[Token(Token = "0x4000A7A")]
		public static readonly <>c<TResult> <>9; //Field offset: 0x0
		[Token(Token = "0x4000A7B")]
		public static WaitCallback <>9__8_0; //Field offset: 0x0

		[Address(RVA = "0xF67F84", Offset = "0xF67F84", Length = "0xD8")]
		[Token(Token = "0x6001418")]
		private static <>c() { }

		[Address(RVA = "0xF6805C", Offset = "0xF6805C", Length = "0x8")]
		[Token(Token = "0x6001419")]
		public <>c() { }

		[Address(RVA = "0xF68064", Offset = "0xF68064", Length = "0x118")]
		[Token(Token = "0x600141A")]
		internal void <InvokeCoreAsync>b__8_0(object state) { }

	}

	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000A78")]
	private byte _state; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000A79")]
	private readonly bool _lookForOce; //Field offset: 0x0

	[Token(Token = "0x170001F3")]
	public override bool InvokeMayRunArbitraryCode
	{
		[Address(RVA = "0x1081078", Offset = "0x1081078", Length = "0x8")]
		[Token(Token = "0x6001417")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x108045C", Offset = "0x108045C", Length = "0x204")]
	[Token(Token = "0x6001410")]
	public UnwrapPromise`1(Task outerTask, bool lookForOce) { }

	[Address(RVA = "0x1081078", Offset = "0x1081078", Length = "0x8")]
	[Token(Token = "0x6001417")]
	public override bool get_InvokeMayRunArbitraryCode() { }

	[Address(RVA = "0x1080660", Offset = "0x1080660", Length = "0x138")]
	[Token(Token = "0x6001411")]
	public override void Invoke(Task completingTask) { }

	[Address(RVA = "0x1080798", Offset = "0x1080798", Length = "0xB0")]
	[Token(Token = "0x6001412")]
	private void InvokeCore(Task completingTask) { }

	[Address(RVA = "0x1080848", Offset = "0x1080848", Length = "0x174")]
	[Token(Token = "0x6001413")]
	private void InvokeCoreAsync(Task completingTask) { }

	[Address(RVA = "0x10809BC", Offset = "0x10809BC", Length = "0x1BC")]
	[Token(Token = "0x6001414")]
	private void ProcessCompletedOuterTask(Task task) { }

	[Address(RVA = "0x1080FC4", Offset = "0x1080FC4", Length = "0xB4")]
	[Token(Token = "0x6001416")]
	private void ProcessInnerTask(Task task) { }

	[Address(RVA = "0x1080B78", Offset = "0x1080B78", Length = "0x44C")]
	[Token(Token = "0x6001415")]
	private bool TrySetFromTask(Task task, bool lookForOce) { }

}

