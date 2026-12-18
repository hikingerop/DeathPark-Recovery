namespace System.Threading;

[Token(Token = "0x20001E9")]
public class Lock
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000925")]
	private object _lock; //Field offset: 0x10

	[Address(RVA = "0x12FB108", Offset = "0x12FB108", Length = "0x60")]
	[Token(Token = "0x6001164")]
	public Lock() { }

	[Address(RVA = "0x12FB0D8", Offset = "0x12FB0D8", Length = "0x8")]
	[Token(Token = "0x6001162")]
	public void Acquire() { }

	[Address(RVA = "0x12FB0F8", Offset = "0x12FB0F8", Length = "0x8")]
	[Token(Token = "0x6001163")]
	public void Release() { }

}

