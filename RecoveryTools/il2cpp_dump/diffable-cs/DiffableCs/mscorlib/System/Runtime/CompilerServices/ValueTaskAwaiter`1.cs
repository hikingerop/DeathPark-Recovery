namespace System.Runtime.CompilerServices;

[IsReadOnly]
[Token(Token = "0x2000465")]
public struct ValueTaskAwaiter : ICriticalNotifyCompletion
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40011BA")]
	private readonly ValueTask<TResult> _value; //Field offset: 0x0

	[Token(Token = "0x17000402")]
	public bool IsCompleted
	{
		[Address(RVA = "0x108A5B4", Offset = "0x108A5B4", Length = "0x78")]
		[Token(Token = "0x6002035")]
		 get { } //Length: 120
	}

	[Address(RVA = "0x108A4C8", Offset = "0x108A4C8", Length = "0xEC")]
	[Token(Token = "0x6002034")]
	internal ValueTaskAwaiter`1(ValueTask<TResult> value) { }

	[Address(RVA = "0x108A5B4", Offset = "0x108A5B4", Length = "0x78")]
	[Token(Token = "0x6002035")]
	public bool get_IsCompleted() { }

	[Address(RVA = "0x108A62C", Offset = "0x108A62C", Length = "0x110")]
	[StackTraceHidden]
	[Token(Token = "0x6002036")]
	public TResult GetResult() { }

	[Address(RVA = "0x108A73C", Offset = "0x108A73C", Length = "0x2FC")]
	[Token(Token = "0x6002037")]
	public override void UnsafeOnCompleted(Action continuation) { }

}

