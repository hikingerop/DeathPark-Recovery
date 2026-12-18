namespace System.Xml;

[Token(Token = "0x200003A")]
internal class TernaryTreeReadOnly
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400012F")]
	private Byte[] nodeBuffer; //Field offset: 0x10

	[Address(RVA = "0x16067AC", Offset = "0x16067AC", Length = "0x28")]
	[Token(Token = "0x60001A0")]
	public TernaryTreeReadOnly(Byte[] nodeBuffer) { }

	[Address(RVA = "0x160552C", Offset = "0x160552C", Length = "0x134")]
	[Token(Token = "0x60001A1")]
	public byte FindCaseInsensitiveString(string stringToFind) { }

}

