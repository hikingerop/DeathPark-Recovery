namespace System.Security.Cryptography;

[ComVisible(True)]
[Token(Token = "0x20002D1")]
public abstract class DSA : AsymmetricAlgorithm
{

	[Address(RVA = "0x116F0C4", Offset = "0x116F0C4", Length = "0x8")]
	[Token(Token = "0x60017D5")]
	protected DSA() { }

	[Address(RVA = "0x116F0CC", Offset = "0x116F0CC", Length = "0x54")]
	[Token(Token = "0x60017D6")]
	public static DSA Create() { }

	[Token(Token = "0x60017DA")]
	public abstract DSAParameters ExportParameters(bool includePrivateParameters) { }

	[Address(RVA = "0x116F120", Offset = "0x116F120", Length = "0x630")]
	[Token(Token = "0x60017D8")]
	public virtual void FromXmlString(string xmlString) { }

	[Token(Token = "0x60017DB")]
	public abstract void ImportParameters(DSAParameters parameters) { }

	[Address(RVA = "0x116F750", Offset = "0x116F750", Length = "0x8B0")]
	[Token(Token = "0x60017D9")]
	public virtual string ToXmlString(bool includePrivateParameters) { }

	[Token(Token = "0x60017D7")]
	public abstract bool VerifySignature(Byte[] rgbHash, Byte[] rgbSignature) { }

}

