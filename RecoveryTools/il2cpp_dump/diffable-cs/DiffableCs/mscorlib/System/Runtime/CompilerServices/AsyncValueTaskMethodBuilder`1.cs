namespace System.Runtime.CompilerServices;

[Token(Token = "0x2000447")]
public struct AsyncValueTaskMethodBuilder
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40011A8")]
	private AsyncTaskMethodBuilder<TResult> _methodBuilder; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40011A9")]
	private TResult _result; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40011AA")]
	private bool _haveResult; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40011AB")]
	private bool _useBuilder; //Field offset: 0x0

	[Token(Token = "0x170003F3")]
	public ValueTask<TResult> Task
	{
		[Address(RVA = "0xF8E174", Offset = "0xF8E174", Length = "0x300")]
		[Token(Token = "0x6001FFF")]
		 get { } //Length: 768
	}

	[Address(RVA = "0xEEC42C", Offset = "0xEEC42C", Length = "0xF8")]
	[Token(Token = "0x6002000")]
	public void AwaitUnsafeOnCompleted(ref TAwaiter awaiter, ref TStateMachine stateMachine) { }

	[Address(RVA = "0xF8DD00", Offset = "0xF8DD00", Length = "0x40")]
	[Token(Token = "0x6001FFA")]
	public static AsyncValueTaskMethodBuilder<TResult> Create() { }

	[Address(RVA = "0xF8E174", Offset = "0xF8E174", Length = "0x300")]
	[Token(Token = "0x6001FFF")]
	public ValueTask<TResult> get_Task() { }

	[Address(RVA = "0xF8E0BC", Offset = "0xF8E0BC", Length = "0xB8")]
	[Token(Token = "0x6001FFE")]
	public void SetException(Exception exception) { }

	[Address(RVA = "0xF8DDF0", Offset = "0xF8DDF0", Length = "0x2CC")]
	[Token(Token = "0x6001FFD")]
	public void SetResult(TResult result) { }

	[Address(RVA = "0xF8DD40", Offset = "0xF8DD40", Length = "0xB0")]
	[Token(Token = "0x6001FFC")]
	public void SetStateMachine(IAsyncStateMachine stateMachine) { }

	[Address(RVA = "0xEEC524", Offset = "0xEEC524", Length = "0x9C")]
	[Token(Token = "0x6001FFB")]
	public void Start(ref TStateMachine stateMachine) { }

}

