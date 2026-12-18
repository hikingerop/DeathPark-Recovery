namespace Mono.Security.Cryptography;

[Token(Token = "0x2000045")]
internal class MD2Managed : MD2
{
	[Token(Token = "0x400014D")]
	private static readonly Byte[] PI_SUBST; //Field offset: 0x0
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000148")]
	private Byte[] state; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000149")]
	private Byte[] checksum; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x400014A")]
	private Byte[] buffer; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x400014B")]
	private int count; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x400014C")]
	private Byte[] x; //Field offset: 0x48

	[Address(RVA = "0x1135DF8", Offset = "0x1135DF8", Length = "0x94")]
	[Token(Token = "0x6000135")]
	private static MD2Managed() { }

	[Address(RVA = "0x113581C", Offset = "0x113581C", Length = "0xB4")]
	[Token(Token = "0x6000130")]
	public MD2Managed() { }

	[Address(RVA = "0x11359C8", Offset = "0x11359C8", Length = "0xDC")]
	[Token(Token = "0x6000132")]
	protected virtual void HashCore(Byte[] array, int ibStart, int cbSize) { }

	[Address(RVA = "0x1135D08", Offset = "0x1135D08", Length = "0xF0")]
	[Token(Token = "0x6000133")]
	protected virtual Byte[] HashFinal() { }

	[Address(RVA = "0x1135968", Offset = "0x1135968", Length = "0x60")]
	[Token(Token = "0x6000131")]
	public virtual void Initialize() { }

	[Address(RVA = "0x1135AA4", Offset = "0x1135AA4", Length = "0x264")]
	[Token(Token = "0x6000134")]
	private void MD2Transform(Byte[] state, Byte[] checksum, Byte[] block, int index) { }

	[Address(RVA = "0x11358D0", Offset = "0x11358D0", Length = "0x98")]
	[Token(Token = "0x600012F")]
	private Byte[] Padding(int nLength) { }

}

