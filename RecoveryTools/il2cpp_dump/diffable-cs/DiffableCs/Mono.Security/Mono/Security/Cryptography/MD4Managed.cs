namespace Mono.Security.Cryptography;

[Token(Token = "0x2000039")]
public class MD4Managed : MD4
{
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000209")]
	private UInt32[] state; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x400020A")]
	private Byte[] buffer; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x400020B")]
	private UInt32[] count; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x400020C")]
	private UInt32[] x; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x400020D")]
	private Byte[] digest; //Field offset: 0x48

	[Address(RVA = "0x1109C00", Offset = "0x1109C00", Length = "0xE4")]
	[Token(Token = "0x6000165")]
	public MD4Managed() { }

	[Address(RVA = "0x110A864", Offset = "0x110A864", Length = "0xCC")]
	[Token(Token = "0x6000172")]
	private void Decode(UInt32[] output, Byte[] input, int index) { }

	[Address(RVA = "0x110A628", Offset = "0x110A628", Length = "0xF8")]
	[Token(Token = "0x6000171")]
	private void Encode(Byte[] output, UInt32[] input) { }

	[Address(RVA = "0x110A798", Offset = "0x110A798", Length = "0x10")]
	[Token(Token = "0x600016A")]
	private uint F(uint x, uint y, uint z) { }

	[Address(RVA = "0x110A7D4", Offset = "0x110A7D4", Length = "0x28")]
	[Token(Token = "0x600016E")]
	private void FF(ref uint a, uint b, uint c, uint d, uint x, byte s) { }

	[Address(RVA = "0x110A7A8", Offset = "0x110A7A8", Length = "0x14")]
	[Token(Token = "0x600016B")]
	private uint G(uint x, uint y, uint z) { }

	[Address(RVA = "0x110A7FC", Offset = "0x110A7FC", Length = "0x38")]
	[Token(Token = "0x600016F")]
	private void GG(ref uint a, uint b, uint c, uint d, uint x, byte s) { }

	[Address(RVA = "0x110A7BC", Offset = "0x110A7BC", Length = "0xC")]
	[Token(Token = "0x600016C")]
	private uint H(uint x, uint y, uint z) { }

	[Address(RVA = "0x1109D98", Offset = "0x1109D98", Length = "0x124")]
	[Token(Token = "0x6000167")]
	protected virtual void HashCore(Byte[] array, int ibStart, int cbSize) { }

	[Address(RVA = "0x110A52C", Offset = "0x110A52C", Length = "0xFC")]
	[Token(Token = "0x6000168")]
	protected virtual Byte[] HashFinal() { }

	[Address(RVA = "0x110A834", Offset = "0x110A834", Length = "0x30")]
	[Token(Token = "0x6000170")]
	private void HH(ref uint a, uint b, uint c, uint d, uint x, byte s) { }

	[Address(RVA = "0x1109CE4", Offset = "0x1109CE4", Length = "0xB4")]
	[Token(Token = "0x6000166")]
	public virtual void Initialize() { }

	[Address(RVA = "0x1109EBC", Offset = "0x1109EBC", Length = "0x670")]
	[Token(Token = "0x6000173")]
	private void MD4Transform(UInt32[] state, Byte[] block, int index) { }

	[Address(RVA = "0x110A720", Offset = "0x110A720", Length = "0x78")]
	[Token(Token = "0x6000169")]
	private Byte[] Padding(int nLength) { }

	[Address(RVA = "0x110A7C8", Offset = "0x110A7C8", Length = "0xC")]
	[Token(Token = "0x600016D")]
	private uint ROL(uint x, byte n) { }

}

