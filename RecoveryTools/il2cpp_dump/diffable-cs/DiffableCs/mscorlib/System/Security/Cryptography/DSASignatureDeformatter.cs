namespace System.Security.Cryptography;

[ComVisible(True)]
[Token(Token = "0x20002D2")]
public class DSASignatureDeformatter : AsymmetricSignatureDeformatter
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000C3A")]
	private DSA _dsaKey; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000C3B")]
	private string _oid; //Field offset: 0x18

	[Address(RVA = "0x1170000", Offset = "0x1170000", Length = "0x80")]
	[Token(Token = "0x60017DC")]
	public DSASignatureDeformatter() { }

	[Address(RVA = "0x1170080", Offset = "0x1170080", Length = "0xF4")]
	[Token(Token = "0x60017DD")]
	public DSASignatureDeformatter(AsymmetricAlgorithm key) { }

	[Address(RVA = "0x1170260", Offset = "0x1170260", Length = "0xC8")]
	[Token(Token = "0x60017DF")]
	public virtual void SetHashAlgorithm(string strName) { }

	[Address(RVA = "0x1170174", Offset = "0x1170174", Length = "0xEC")]
	[Token(Token = "0x60017DE")]
	public virtual void SetKey(AsymmetricAlgorithm key) { }

	[Address(RVA = "0x1170328", Offset = "0x1170328", Length = "0xE4")]
	[Token(Token = "0x60017E0")]
	public virtual bool VerifySignature(Byte[] rgbHash, Byte[] rgbSignature) { }

}

