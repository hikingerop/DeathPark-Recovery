namespace Mono.Net.Security;

[Token(Token = "0x200004F")]
internal abstract class AsyncReadOrWriteRequest : AsyncProtocolRequest
{
	[CompilerGenerated]
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x40000C0")]
	private readonly BufferOffsetSize <UserBuffer>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x40000C1")]
	private int <CurrentSize>k__BackingField; //Field offset: 0x40

	[Token(Token = "0x17000021")]
	protected int CurrentSize
	{
		[Address(RVA = "0x142CE28", Offset = "0x142CE28", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60000CC")]
		 get { } //Length: 8
		[Address(RVA = "0x142CE30", Offset = "0x142CE30", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60000CD")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000020")]
	protected BufferOffsetSize UserBuffer
	{
		[Address(RVA = "0x142CE20", Offset = "0x142CE20", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60000CB")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x142CE38", Offset = "0x142CE38", Length = "0x9C")]
	[Token(Token = "0x60000CE")]
	public AsyncReadOrWriteRequest(MobileAuthenticatedStream parent, bool sync, Byte[] buffer, int offset, int size) { }

	[Address(RVA = "0x142CE28", Offset = "0x142CE28", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60000CC")]
	protected int get_CurrentSize() { }

	[Address(RVA = "0x142CE20", Offset = "0x142CE20", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60000CB")]
	protected BufferOffsetSize get_UserBuffer() { }

	[Address(RVA = "0x142CE30", Offset = "0x142CE30", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60000CD")]
	protected void set_CurrentSize(int value) { }

	[Address(RVA = "0x142CED4", Offset = "0x142CED4", Length = "0x5C")]
	[Token(Token = "0x60000CF")]
	public virtual string ToString() { }

}

