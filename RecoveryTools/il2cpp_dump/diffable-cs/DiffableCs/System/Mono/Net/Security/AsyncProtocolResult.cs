namespace Mono.Net.Security;

[Token(Token = "0x2000049")]
internal class AsyncProtocolResult
{
	[CompilerGenerated]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40000A3")]
	private readonly int <UserResult>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40000A4")]
	private readonly ExceptionDispatchInfo <Error>k__BackingField; //Field offset: 0x18

	[Token(Token = "0x1700001B")]
	public ExceptionDispatchInfo Error
	{
		[Address(RVA = "0x142B0F4", Offset = "0x142B0F4", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60000B3")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700001A")]
	public int UserResult
	{
		[Address(RVA = "0x142B0EC", Offset = "0x142B0EC", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60000B2")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x142B0FC", Offset = "0x142B0FC", Length = "0x28")]
	[Token(Token = "0x60000B4")]
	public AsyncProtocolResult(int result) { }

	[Address(RVA = "0x142B124", Offset = "0x142B124", Length = "0x28")]
	[Token(Token = "0x60000B5")]
	public AsyncProtocolResult(ExceptionDispatchInfo error) { }

	[Address(RVA = "0x142B0F4", Offset = "0x142B0F4", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60000B3")]
	public ExceptionDispatchInfo get_Error() { }

	[Address(RVA = "0x142B0EC", Offset = "0x142B0EC", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60000B2")]
	public int get_UserResult() { }

}

