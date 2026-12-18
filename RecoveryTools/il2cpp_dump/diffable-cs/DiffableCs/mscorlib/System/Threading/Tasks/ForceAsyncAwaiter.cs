namespace System.Threading.Tasks;

[IsReadOnly]
[Token(Token = "0x2000232")]
internal struct ForceAsyncAwaiter : ICriticalNotifyCompletion
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000A0F")]
	private readonly Task _task; //Field offset: 0x0

	[Token(Token = "0x170001CC")]
	public bool IsCompleted
	{
		[Address(RVA = "0x1309010", Offset = "0x1309010", Length = "0x8")]
		[Token(Token = "0x6001331")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x1309000", Offset = "0x1309000", Length = "0x8")]
	[Token(Token = "0x600132F")]
	internal ForceAsyncAwaiter(Task task) { }

	[Address(RVA = "0x1309010", Offset = "0x1309010", Length = "0x8")]
	[Token(Token = "0x6001331")]
	public bool get_IsCompleted() { }

	[Address(RVA = "0x1309008", Offset = "0x1309008", Length = "0x8")]
	[Token(Token = "0x6001330")]
	public ForceAsyncAwaiter GetAwaiter() { }

	[Address(RVA = "0x1309018", Offset = "0x1309018", Length = "0x28")]
	[Token(Token = "0x6001332")]
	public void GetResult() { }

	[Address(RVA = "0x1309040", Offset = "0x1309040", Length = "0x54")]
	[Token(Token = "0x6001333")]
	public override void UnsafeOnCompleted(Action action) { }

}

