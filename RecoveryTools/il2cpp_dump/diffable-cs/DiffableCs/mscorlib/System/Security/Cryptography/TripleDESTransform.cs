namespace System.Security.Cryptography;

[Token(Token = "0x2000309")]
internal class TripleDESTransform : SymmetricTransform
{
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x4000CD6")]
	private DESTransform E1; //Field offset: 0x58
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x4000CD7")]
	private DESTransform D2; //Field offset: 0x60
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x4000CD8")]
	private DESTransform E3; //Field offset: 0x68
	[FieldOffset(Offset = "0x70")]
	[Token(Token = "0x4000CD9")]
	private DESTransform D1; //Field offset: 0x70
	[FieldOffset(Offset = "0x78")]
	[Token(Token = "0x4000CDA")]
	private DESTransform E2; //Field offset: 0x78
	[FieldOffset(Offset = "0x80")]
	[Token(Token = "0x4000CDB")]
	private DESTransform D3; //Field offset: 0x80

	[Address(RVA = "0x117D744", Offset = "0x117D744", Length = "0x2FC")]
	[Token(Token = "0x600193B")]
	public TripleDESTransform(TripleDES algo, bool encryption, Byte[] key, Byte[] iv) { }

	[Address(RVA = "0x1186524", Offset = "0x1186524", Length = "0x120")]
	[Token(Token = "0x600193C")]
	protected virtual void ECB(Byte[] input, Byte[] output) { }

	[Address(RVA = "0x1186480", Offset = "0x1186480", Length = "0xA4")]
	[Token(Token = "0x600193D")]
	internal static Byte[] GetStrongKey() { }

}

