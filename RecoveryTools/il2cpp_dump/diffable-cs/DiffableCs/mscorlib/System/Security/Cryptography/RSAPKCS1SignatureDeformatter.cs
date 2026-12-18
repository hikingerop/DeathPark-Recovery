namespace System.Security.Cryptography;

[ComVisible(True)]
[Token(Token = "0x2000305")]
public class RSAPKCS1SignatureDeformatter : AsymmetricSignatureDeformatter
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000CCE")]
	private RSA rsa; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000CCF")]
	private string hashName; //Field offset: 0x18

	[Address(RVA = "0x1180330", Offset = "0x1180330", Length = "0x8")]
	[Token(Token = "0x6001926")]
	public RSAPKCS1SignatureDeformatter() { }

	[Address(RVA = "0x1184DEC", Offset = "0x1184DEC", Length = "0x34")]
	[Token(Token = "0x6001927")]
	public RSAPKCS1SignatureDeformatter(AsymmetricAlgorithm key) { }

	[Address(RVA = "0x1184E20", Offset = "0x1184E20", Length = "0x58")]
	[Token(Token = "0x6001928")]
	public virtual void SetHashAlgorithm(string strName) { }

	[Address(RVA = "0x1184E78", Offset = "0x1184E78", Length = "0xEC")]
	[Token(Token = "0x6001929")]
	public virtual void SetKey(AsymmetricAlgorithm key) { }

	[Address(RVA = "0x1184F64", Offset = "0x1184F64", Length = "0x150")]
	[Token(Token = "0x600192A")]
	public virtual bool VerifySignature(Byte[] rgbHash, Byte[] rgbSignature) { }

}

