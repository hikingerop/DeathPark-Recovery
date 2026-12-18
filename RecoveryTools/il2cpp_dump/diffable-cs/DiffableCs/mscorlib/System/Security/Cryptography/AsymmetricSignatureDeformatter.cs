namespace System.Security.Cryptography;

[ComVisible(True)]
[Token(Token = "0x20002C5")]
public abstract class AsymmetricSignatureDeformatter
{

	[Address(RVA = "0x116DF70", Offset = "0x116DF70", Length = "0x8")]
	[Token(Token = "0x60017AE")]
	protected AsymmetricSignatureDeformatter() { }

	[Token(Token = "0x60017B0")]
	public abstract void SetHashAlgorithm(string strName) { }

	[Token(Token = "0x60017AF")]
	public abstract void SetKey(AsymmetricAlgorithm key) { }

	[Token(Token = "0x60017B1")]
	public abstract bool VerifySignature(Byte[] rgbHash, Byte[] rgbSignature) { }

}

