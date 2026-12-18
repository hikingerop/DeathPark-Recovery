namespace System.Threading.Tasks;

[AsyncMethodBuilder(typeof(AsyncValueTaskMethodBuilder))]
[IsReadOnly]
[Token(Token = "0x200022B")]
public struct ValueTask : IEquatable<ValueTask>
{
	[Token(Token = "0x200022C")]
	private sealed class ValueTaskSourceAsTask : Task<VoidTaskResult>
	{
		[CompilerGenerated]
		[Token(Token = "0x200022D")]
		private sealed class <>c
		{
			[Token(Token = "0x4000A05")]
			public static readonly <>c <>9; //Field offset: 0x0

			[Address(RVA = "0x1308C7C", Offset = "0x1308C7C", Length = "0x5C")]
			[Token(Token = "0x6001319")]
			private static <>c() { }

			[Address(RVA = "0x1308CD8", Offset = "0x1308CD8", Length = "0x8")]
			[Token(Token = "0x600131A")]
			public <>c() { }

			[Address(RVA = "0x1308CE0", Offset = "0x1308CE0", Length = "0x2A8")]
			[Token(Token = "0x600131B")]
			internal void <.cctor>b__4_0(object state) { }

		}

		[Token(Token = "0x4000A02")]
		private static readonly Action<Object> s_completionAction; //Field offset: 0x0
		[FieldOffset(Offset = "0x58")]
		[Token(Token = "0x4000A03")]
		private IValueTaskSource _source; //Field offset: 0x58
		[FieldOffset(Offset = "0x60")]
		[Token(Token = "0x4000A04")]
		private readonly short _token; //Field offset: 0x60

		[Address(RVA = "0x1308BB8", Offset = "0x1308BB8", Length = "0xC4")]
		[Token(Token = "0x6001318")]
		private static ValueTaskSourceAsTask() { }

		[Address(RVA = "0x13087A8", Offset = "0x13087A8", Length = "0x120")]
		[Token(Token = "0x6001317")]
		public ValueTaskSourceAsTask(IValueTaskSource source, short token) { }

	}

	[Token(Token = "0x40009FE")]
	private static readonly Task s_canceledTask; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40009FF")]
	internal readonly object _obj; //Field offset: 0x0
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x4000A00")]
	internal readonly short _token; //Field offset: 0x8
	[FieldOffset(Offset = "0xA")]
	[Token(Token = "0x4000A01")]
	internal readonly bool _continueOnCapturedContext; //Field offset: 0xA

	[Token(Token = "0x170001C7")]
	internal static Task CompletedTask
	{
		[Address(RVA = "0x1308154", Offset = "0x1308154", Length = "0x88")]
		[Token(Token = "0x600130B")]
		internal get { } //Length: 136
	}

	[Token(Token = "0x170001C8")]
	public bool IsCompleted
	{
		[Address(RVA = "0x13088C8", Offset = "0x13088C8", Length = "0x104")]
		[Token(Token = "0x6001313")]
		 get { } //Length: 260
	}

	[Address(RVA = "0x1308ADC", Offset = "0x1308ADC", Length = "0x88")]
	[Token(Token = "0x6001316")]
	private static ValueTask() { }

	[Address(RVA = "0x13081DC", Offset = "0x13081DC", Length = "0x38")]
	[Token(Token = "0x600130C")]
	public ValueTask(Task task) { }

	[Address(RVA = "0x1308214", Offset = "0x1308214", Length = "0x3C")]
	[Token(Token = "0x600130D")]
	public ValueTask(IValueTaskSource source, short token) { }

	[Address(RVA = "0x1308344", Offset = "0x1308344", Length = "0xCC")]
	[Token(Token = "0x6001311")]
	public Task AsTask() { }

	[Address(RVA = "0x1308268", Offset = "0x1308268", Length = "0xB8")]
	[Token(Token = "0x600130F")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0x1308320", Offset = "0x1308320", Length = "0x24")]
	[Token(Token = "0x6001310")]
	public override bool Equals(ValueTask other) { }

	[Address(RVA = "0x1308154", Offset = "0x1308154", Length = "0x88")]
	[Token(Token = "0x600130B")]
	internal static Task get_CompletedTask() { }

	[Address(RVA = "0x13088C8", Offset = "0x13088C8", Length = "0x104")]
	[Token(Token = "0x6001313")]
	public bool get_IsCompleted() { }

	[Address(RVA = "0x1308AD0", Offset = "0x1308AD0", Length = "0xC")]
	[Token(Token = "0x6001315")]
	public ValueTaskAwaiter GetAwaiter() { }

	[Address(RVA = "0x1308250", Offset = "0x1308250", Length = "0x18")]
	[Token(Token = "0x600130E")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x1308410", Offset = "0x1308410", Length = "0x2D4")]
	[Token(Token = "0x6001312")]
	private Task GetTaskForValueTaskSource(IValueTaskSource t) { }

	[Address(RVA = "0x13089CC", Offset = "0x13089CC", Length = "0x104")]
	[StackTraceHidden]
	[Token(Token = "0x6001314")]
	internal void ThrowIfCompletedUnsuccessfully() { }

}

