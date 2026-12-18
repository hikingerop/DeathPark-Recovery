namespace CAS;

[Token(Token = "0x2000002")]
public struct AdError
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000001")]
	private readonly int code; //Field offset: 0x0
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x4000002")]
	private readonly string message; //Field offset: 0x8

	[Address(RVA = "0xEBE350", Offset = "0xEBE350", Length = "0xC")]
	[Token(Token = "0x6000001")]
	public AdError(int code, string message) { }

	[Address(RVA = "0xEBE35C", Offset = "0xEBE35C", Length = "0x4")]
	[Token(Token = "0x6000002")]
	public string GetMessage() { }

	[Address(RVA = "0xEBE360", Offset = "0xEBE360", Length = "0xF4")]
	[Token(Token = "0x6000003")]
	public virtual string ToString() { }

}

