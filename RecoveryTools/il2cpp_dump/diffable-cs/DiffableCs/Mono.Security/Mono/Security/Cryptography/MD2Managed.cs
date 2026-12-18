namespace Mono.Security.Cryptography;

[Token(Token = "0x2000037")]
public class MD2Managed : MD2
{
	[Token(Token = "0x4000208")]
	private static readonly Byte[] PI_SUBST; //Field offset: 0x0
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000203")]
	private Byte[] state; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000204")]
	private Byte[] checksum; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000205")]
	private Byte[] buffer; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000206")]
	private int count; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x4000207")]
	private Byte[] x; //Field offset: 0x48

	[Address(RVA = "0x1109AFC", Offset = "0x1109AFC", Length = "0x94")]
	[Token(Token = "0x6000162")]
	private static MD2Managed() { }

	[Address(RVA = "0x1109520", Offset = "0x1109520", Length = "0xB4")]
	[Token(Token = "0x600015D")]
	public MD2Managed() { }

	[Address(RVA = "0x11096CC", Offset = "0x11096CC", Length = "0xDC")]
	[Token(Token = "0x600015F")]
	protected virtual void HashCore(Byte[] array, int ibStart, int cbSize) { }

	[Address(RVA = "0x1109A0C", Offset = "0x1109A0C", Length = "0xF0")]
	[Token(Token = "0x6000160")]
	protected virtual Byte[] HashFinal() { }

	[Address(RVA = "0x110966C", Offset = "0x110966C", Length = "0x60")]
	[Token(Token = "0x600015E")]
	public virtual void Initialize() { }

	[Address(RVA = "0x11097A8", Offset = "0x11097A8", Length = "0x264")]
	[Token(Token = "0x6000161")]
	private void MD2Transform(Byte[] state, Byte[] checksum, Byte[] block, int index) { }

	[Address(RVA = "0x11095D4", Offset = "0x11095D4", Length = "0x98")]
	[Token(Token = "0x600015C")]
	private Byte[] Padding(int nLength) { }

}

