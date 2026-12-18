namespace System.Threading.Tasks;

[AsyncMethodBuilder(typeof(AsyncValueTaskMethodBuilder`1))]
[IsReadOnly]
[Token(Token = "0x200022E")]
public struct ValueTask : IEquatable<ValueTask`1<TResult>>
{
	[Token(Token = "0x200022F")]
	private sealed class ValueTaskSourceAsTask : Task<TResult>
	{
		[CompilerGenerated]
		[Token(Token = "0x2000230")]
		private sealed class <>c
		{
			[Token(Token = "0x4000A0E")]
			public static readonly <>c<TResult> <>9; //Field offset: 0x0

			[Address(RVA = "0xF6859C", Offset = "0xF6859C", Length = "0xD8")]
			[Token(Token = "0x600132B")]
			private static <>c() { }

			[Address(RVA = "0xF68674", Offset = "0xF68674", Length = "0x8")]
			[Token(Token = "0x600132C")]
			public <>c() { }

			[Address(RVA = "0xF6867C", Offset = "0xF6867C", Length = "0x3F0")]
			[Token(Token = "0x600132D")]
			internal void <.cctor>b__4_0(object state) { }

		}

		[Token(Token = "0x4000A0B")]
		private static readonly Action<Object> s_completionAction; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000A0C")]
		private IValueTaskSource<TResult> _source; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000A0D")]
		private readonly short _token; //Field offset: 0x0

		[Address(RVA = "0x108ABA8", Offset = "0x108ABA8", Length = "0x154")]
		[Token(Token = "0x600132A")]
		private static ValueTaskSourceAsTask() { }

		[Address(RVA = "0x108AA38", Offset = "0x108AA38", Length = "0x170")]
		[Token(Token = "0x6001329")]
		public ValueTaskSourceAsTask(IValueTaskSource<TResult> source, short token) { }

	}

	[Token(Token = "0x4000A06")]
	private static Task<TResult> s_canceledTask; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000A07")]
	internal readonly object _obj; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000A08")]
	internal readonly TResult _result; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000A09")]
	internal readonly short _token; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000A0A")]
	internal readonly bool _continueOnCapturedContext; //Field offset: 0x0

	[Token(Token = "0x170001C9")]
	public bool IsCompleted
	{
		[Address(RVA = "0x108C26C", Offset = "0x108C26C", Length = "0x190")]
		[Token(Token = "0x6001324")]
		 get { } //Length: 400
	}

	[Token(Token = "0x170001CA")]
	public bool IsCompletedSuccessfully
	{
		[Address(RVA = "0x108C3FC", Offset = "0x108C3FC", Length = "0x190")]
		[Token(Token = "0x6001325")]
		 get { } //Length: 400
	}

	[Token(Token = "0x170001CB")]
	public TResult Result
	{
		[Address(RVA = "0x108C58C", Offset = "0x108C58C", Length = "0x2E8")]
		[Token(Token = "0x6001326")]
		 get { } //Length: 744
	}

	[Address(RVA = "0x108ACFC", Offset = "0x108ACFC", Length = "0x1E4")]
	[Token(Token = "0x600131C")]
	public ValueTask`1(TResult result) { }

	[Address(RVA = "0x108AEE0", Offset = "0x108AEE0", Length = "0x154")]
	[Token(Token = "0x600131D")]
	public ValueTask`1(Task<TResult> task) { }

	[Address(RVA = "0x108B034", Offset = "0x108B034", Length = "0x160")]
	[Token(Token = "0x600131E")]
	public ValueTask`1(IValueTaskSource<TResult> source, short token) { }

	[Address(RVA = "0x108B9B8", Offset = "0x108B9B8", Length = "0x260")]
	[Token(Token = "0x6001322")]
	public Task<TResult> AsTask() { }

	[Address(RVA = "0x108B470", Offset = "0x108B470", Length = "0x18C")]
	[Token(Token = "0x6001320")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0x108B5FC", Offset = "0x108B5FC", Length = "0x3BC")]
	[Token(Token = "0x6001321")]
	public override bool Equals(ValueTask<TResult> other) { }

	[Address(RVA = "0x108C26C", Offset = "0x108C26C", Length = "0x190")]
	[Token(Token = "0x6001324")]
	public bool get_IsCompleted() { }

	[Address(RVA = "0x108C3FC", Offset = "0x108C3FC", Length = "0x190")]
	[Token(Token = "0x6001325")]
	public bool get_IsCompletedSuccessfully() { }

	[Address(RVA = "0x108C58C", Offset = "0x108C58C", Length = "0x2E8")]
	[Token(Token = "0x6001326")]
	public TResult get_Result() { }

	[Address(RVA = "0x108C874", Offset = "0x108C874", Length = "0x144")]
	[Token(Token = "0x6001327")]
	public ValueTaskAwaiter<TResult> GetAwaiter() { }

	[Address(RVA = "0x108B194", Offset = "0x108B194", Length = "0x2DC")]
	[Token(Token = "0x600131F")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x108BC18", Offset = "0x108BC18", Length = "0x654")]
	[Token(Token = "0x6001323")]
	private Task<TResult> GetTaskForValueTaskSource(IValueTaskSource<TResult> t) { }

	[Address(RVA = "0x108C9B8", Offset = "0x108C9B8", Length = "0x234")]
	[Token(Token = "0x6001328")]
	public virtual string ToString() { }

}

