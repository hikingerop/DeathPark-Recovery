namespace Newtonsoft.Json.Utilities;

[Nullable(0)]
[NullableContext(1)]
[Token(Token = "0x200003E")]
internal class Base64Encoder
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000143")]
	private readonly Char[] _charsLine; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000144")]
	private readonly TextWriter _writer; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Nullable(2)]
	[Token(Token = "0x4000145")]
	private Byte[] _leftOverBytes; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000146")]
	private int _leftOverBytesCount; //Field offset: 0x28

	[Address(RVA = "0x1333554", Offset = "0x1333554", Length = "0x8C")]
	[Token(Token = "0x60001D4")]
	public Base64Encoder(TextWriter writer) { }

	[Address(RVA = "0x13336F0", Offset = "0x13336F0", Length = "0x1A0")]
	[Token(Token = "0x60001D6")]
	public void Encode(Byte[] buffer, int index, int count) { }

	[Address(RVA = "0x1333A4C", Offset = "0x1333A4C", Length = "0xB8")]
	[Token(Token = "0x60001D9")]
	public void Flush() { }

	[Address(RVA = "0x1333890", Offset = "0x1333890", Length = "0x9C")]
	[Token(Token = "0x60001D8")]
	private bool FulfillFromLeftover(Byte[] buffer, int index, ref int count) { }

	[Address(RVA = "0x133394C", Offset = "0x133394C", Length = "0x100")]
	[Token(Token = "0x60001D7")]
	private void StoreLeftOverBytes(Byte[] buffer, int index, ref int count) { }

	[Address(RVA = "0x133362C", Offset = "0x133362C", Length = "0xC4")]
	[Token(Token = "0x60001D5")]
	private void ValidateEncode(Byte[] buffer, int index, int count) { }

	[Address(RVA = "0x133392C", Offset = "0x133392C", Length = "0x20")]
	[Token(Token = "0x60001DA")]
	private void WriteChars(Char[] chars, int index, int count) { }

}

