namespace Firebase;

[Token(Token = "0x2000004")]
public sealed class InitializationException : Exception
{
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x8C")]
	[Token(Token = "0x400000B")]
	private InitResult <InitResult>k__BackingField; //Field offset: 0x8C

	[Token(Token = "0x17000002")]
	public private InitResult InitResult
	{
		[Address(RVA = "0xED2A5C", Offset = "0xED2A5C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000003")]
		 get { } //Length: 8
		[Address(RVA = "0xED2A64", Offset = "0xED2A64", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000004")]
		private set { } //Length: 8
	}

	[Address(RVA = "0xED2A6C", Offset = "0xED2A6C", Length = "0x74")]
	[Token(Token = "0x6000005")]
	public InitializationException(InitResult result, string message) { }

	[Address(RVA = "0xED2AE0", Offset = "0xED2AE0", Length = "0x84")]
	[Token(Token = "0x6000006")]
	public InitializationException(InitResult result, string message, Exception inner) { }

	[Address(RVA = "0xED2A5C", Offset = "0xED2A5C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000003")]
	public InitResult get_InitResult() { }

	[Address(RVA = "0xED2A64", Offset = "0xED2A64", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000004")]
	private void set_InitResult(InitResult value) { }

}

