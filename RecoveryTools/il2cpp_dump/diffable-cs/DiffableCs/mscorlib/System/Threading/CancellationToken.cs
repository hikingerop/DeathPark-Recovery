namespace System.Threading;

[DebuggerDisplay("IsCancellationRequested = {IsCancellationRequested}")]
[IsReadOnly]
[Token(Token = "0x20001D5")]
public struct CancellationToken
{
	[CompilerGenerated]
	[Token(Token = "0x20001D6")]
	private sealed class <>c
	{
		[Token(Token = "0x40008F3")]
		public static readonly <>c <>9; //Field offset: 0x0

		[Address(RVA = "0x12F7C84", Offset = "0x12F7C84", Length = "0x5C")]
		[Token(Token = "0x6001104")]
		private static <>c() { }

		[Address(RVA = "0x12F7CE0", Offset = "0x12F7CE0", Length = "0x8")]
		[Token(Token = "0x6001105")]
		public <>c() { }

		[Address(RVA = "0x12F7CE8", Offset = "0x12F7CE8", Length = "0x6C")]
		[Token(Token = "0x6001106")]
		internal void <.cctor>b__26_0(object obj) { }

	}

	[Token(Token = "0x40008F2")]
	private static readonly Action<Object> s_actionToActionObjShunt; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40008F1")]
	private readonly CancellationTokenSource _source; //Field offset: 0x0

	[Token(Token = "0x17000188")]
	public bool CanBeCanceled
	{
		[Address(RVA = "0x12F7244", Offset = "0x12F7244", Length = "0x10")]
		[Token(Token = "0x60010F6")]
		 get { } //Length: 16
	}

	[Token(Token = "0x17000187")]
	public bool IsCancellationRequested
	{
		[Address(RVA = "0x12F71FC", Offset = "0x12F71FC", Length = "0x2C")]
		[Token(Token = "0x60010F5")]
		 get { } //Length: 44
	}

	[Token(Token = "0x17000186")]
	public static CancellationToken None
	{
		[Address(RVA = "0x12F71F4", Offset = "0x12F71F4", Length = "0x8")]
		[Token(Token = "0x60010F4")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x12F7BC0", Offset = "0x12F7BC0", Length = "0xC4")]
	[Token(Token = "0x6001103")]
	private static CancellationToken() { }

	[Address(RVA = "0x12F7254", Offset = "0x12F7254", Length = "0x8")]
	[Token(Token = "0x60010F7")]
	internal CancellationToken(CancellationTokenSource source) { }

	[Address(RVA = "0x12F725C", Offset = "0x12F725C", Length = "0x94")]
	[Token(Token = "0x60010F8")]
	public CancellationToken(bool canceled) { }

	[Address(RVA = "0x12F78F4", Offset = "0x12F78F4", Length = "0x10")]
	[Token(Token = "0x60010FC")]
	public bool Equals(CancellationToken other) { }

	[Address(RVA = "0x12F7904", Offset = "0x12F7904", Length = "0xA8")]
	[Token(Token = "0x60010FD")]
	public virtual bool Equals(object other) { }

	[Address(RVA = "0x12F7244", Offset = "0x12F7244", Length = "0x10")]
	[Token(Token = "0x60010F6")]
	public bool get_CanBeCanceled() { }

	[Address(RVA = "0x12F71FC", Offset = "0x12F71FC", Length = "0x2C")]
	[Token(Token = "0x60010F5")]
	public bool get_IsCancellationRequested() { }

	[Address(RVA = "0x12F71F4", Offset = "0x12F71F4", Length = "0x8")]
	[Token(Token = "0x60010F4")]
	public static CancellationToken get_None() { }

	[Address(RVA = "0x12F79AC", Offset = "0x12F79AC", Length = "0x74")]
	[Token(Token = "0x60010FE")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x12F7514", Offset = "0x12F7514", Length = "0x9C")]
	[Token(Token = "0x60010FA")]
	internal CancellationTokenRegistration InternalRegisterWithoutEC(Action<Object> callback, object state) { }

	[Address(RVA = "0x12F7A20", Offset = "0x12F7A20", Length = "0x64")]
	[Token(Token = "0x60010FF")]
	public static bool op_Equality(CancellationToken left, CancellationToken right) { }

	[Address(RVA = "0x12F7A84", Offset = "0x12F7A84", Length = "0x64")]
	[Token(Token = "0x6001100")]
	public static bool op_Inequality(CancellationToken left, CancellationToken right) { }

	[Address(RVA = "0x12F72F0", Offset = "0x12F72F0", Length = "0xF8")]
	[Token(Token = "0x60010F9")]
	public CancellationTokenRegistration Register(Action callback) { }

	[Address(RVA = "0x12F73E8", Offset = "0x12F73E8", Length = "0x12C")]
	[Token(Token = "0x60010FB")]
	public CancellationTokenRegistration Register(Action<Object> callback, object state, bool useSynchronizationContext, bool useExecutionContext) { }

	[Address(RVA = "0x12F7AE8", Offset = "0x12F7AE8", Length = "0x80")]
	[Token(Token = "0x6001101")]
	public void ThrowIfCancellationRequested() { }

	[Address(RVA = "0x12F7B68", Offset = "0x12F7B68", Length = "0x58")]
	[Token(Token = "0x6001102")]
	private void ThrowOperationCanceledException() { }

}

