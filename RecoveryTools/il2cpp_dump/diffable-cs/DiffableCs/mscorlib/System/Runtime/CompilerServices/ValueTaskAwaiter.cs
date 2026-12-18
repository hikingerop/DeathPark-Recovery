namespace System.Runtime.CompilerServices;

[IsReadOnly]
[Token(Token = "0x2000463")]
public struct ValueTaskAwaiter : ICriticalNotifyCompletion
{
	[CompilerGenerated]
	[Token(Token = "0x2000464")]
	private sealed class <>c
	{
		[Token(Token = "0x40011B9")]
		public static readonly <>c <>9; //Field offset: 0x0

		[Address(RVA = "0x11DAEF8", Offset = "0x11DAEF8", Length = "0x5C")]
		[Token(Token = "0x6002031")]
		private static <>c() { }

		[Address(RVA = "0x11DAF54", Offset = "0x11DAF54", Length = "0x8")]
		[Token(Token = "0x6002032")]
		public <>c() { }

		[Address(RVA = "0x11DAF5C", Offset = "0x11DAF5C", Length = "0x74")]
		[Token(Token = "0x6002033")]
		internal void <.cctor>b__9_0(object state) { }

	}

	[Token(Token = "0x40011B7")]
	internal static readonly Action<Object> s_invokeActionDelegate; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40011B8")]
	private readonly ValueTask _value; //Field offset: 0x0

	[Token(Token = "0x17000401")]
	public bool IsCompleted
	{
		[Address(RVA = "0x11DAA20", Offset = "0x11DAA20", Length = "0x140")]
		[Token(Token = "0x600202D")]
		 get { } //Length: 320
	}

	[Address(RVA = "0x11DAE34", Offset = "0x11DAE34", Length = "0xC4")]
	[Token(Token = "0x6002030")]
	private static ValueTaskAwaiter() { }

	[Address(RVA = "0x11DAA18", Offset = "0x11DAA18", Length = "0x8")]
	[Token(Token = "0x600202C")]
	internal ValueTaskAwaiter(ValueTask value) { }

	[Address(RVA = "0x11DAA20", Offset = "0x11DAA20", Length = "0x140")]
	[Token(Token = "0x600202D")]
	public bool get_IsCompleted() { }

	[Address(RVA = "0x11DAB60", Offset = "0x11DAB60", Length = "0x138")]
	[StackTraceHidden]
	[Token(Token = "0x600202E")]
	public void GetResult() { }

	[Address(RVA = "0x11DAC98", Offset = "0x11DAC98", Length = "0x18C")]
	[Token(Token = "0x600202F")]
	public override void UnsafeOnCompleted(Action continuation) { }

}

