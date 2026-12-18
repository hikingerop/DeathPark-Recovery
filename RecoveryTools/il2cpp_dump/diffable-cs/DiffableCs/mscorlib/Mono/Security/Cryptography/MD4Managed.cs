namespace Mono.Security.Cryptography;

[Token(Token = "0x2000047")]
internal class MD4Managed : MD4
{
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x400014E")]
	private UInt32[] state; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x400014F")]
	private Byte[] buffer; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000150")]
	private UInt32[] count; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000151")]
	private UInt32[] x; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x4000152")]
	private Byte[] digest; //Field offset: 0x48

	[Address(RVA = "0x1135EFC", Offset = "0x1135EFC", Length = "0xE4")]
	[Token(Token = "0x6000138")]
	public MD4Managed() { }

	[Address(RVA = "0x1136B60", Offset = "0x1136B60", Length = "0xCC")]
	[Token(Token = "0x6000145")]
	private void Decode(UInt32[] output, Byte[] input, int index) { }

	[Address(RVA = "0x1136924", Offset = "0x1136924", Length = "0xF8")]
	[Token(Token = "0x6000144")]
	private void Encode(Byte[] output, UInt32[] input) { }

	[Address(RVA = "0x1136A94", Offset = "0x1136A94", Length = "0x10")]
	[Token(Token = "0x600013D")]
	private uint F(uint x, uint y, uint z) { }

	[Address(RVA = "0x1136AD0", Offset = "0x1136AD0", Length = "0x28")]
	[Token(Token = "0x6000141")]
	private void FF(ref uint a, uint b, uint c, uint d, uint x, byte s) { }

	[Address(RVA = "0x1136AA4", Offset = "0x1136AA4", Length = "0x14")]
	[Token(Token = "0x600013E")]
	private uint G(uint x, uint y, uint z) { }

	[Address(RVA = "0x1136AF8", Offset = "0x1136AF8", Length = "0x38")]
	[Token(Token = "0x6000142")]
	private void GG(ref uint a, uint b, uint c, uint d, uint x, byte s) { }

	[Address(RVA = "0x1136AB8", Offset = "0x1136AB8", Length = "0xC")]
	[Token(Token = "0x600013F")]
	private uint H(uint x, uint y, uint z) { }

	[Address(RVA = "0x1136094", Offset = "0x1136094", Length = "0x124")]
	[Token(Token = "0x600013A")]
	protected virtual void HashCore(Byte[] array, int ibStart, int cbSize) { }

	[Address(RVA = "0x1136828", Offset = "0x1136828", Length = "0xFC")]
	[Token(Token = "0x600013B")]
	protected virtual Byte[] HashFinal() { }

	[Address(RVA = "0x1136B30", Offset = "0x1136B30", Length = "0x30")]
	[Token(Token = "0x6000143")]
	private void HH(ref uint a, uint b, uint c, uint d, uint x, byte s) { }

	[Address(RVA = "0x1135FE0", Offset = "0x1135FE0", Length = "0xB4")]
	[Token(Token = "0x6000139")]
	public virtual void Initialize() { }

	[Address(RVA = "0x11361B8", Offset = "0x11361B8", Length = "0x670")]
	[Token(Token = "0x6000146")]
	private void MD4Transform(UInt32[] state, Byte[] block, int index) { }

	[Address(RVA = "0x1136A1C", Offset = "0x1136A1C", Length = "0x78")]
	[Token(Token = "0x600013C")]
	private Byte[] Padding(int nLength) { }

	[Address(RVA = "0x1136AC4", Offset = "0x1136AC4", Length = "0xC")]
	[Token(Token = "0x6000140")]
	private uint ROL(uint x, byte n) { }

}

