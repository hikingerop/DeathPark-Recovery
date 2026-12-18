namespace System.Security.Cryptography;

[ComVisible(True)]
[Token(Token = "0x20002EA")]
public abstract class RSA : AsymmetricAlgorithm
{

	[Address(RVA = "0x1177854", Offset = "0x1177854", Length = "0x8")]
	[Token(Token = "0x6001857")]
	protected RSA() { }

	[Address(RVA = "0x117785C", Offset = "0x117785C", Length = "0x6C")]
	[Token(Token = "0x6001858")]
	public static RSA Create() { }

	[Address(RVA = "0x11778F4", Offset = "0x11778F4", Length = "0x58")]
	[Token(Token = "0x6001859")]
	public override Byte[] EncryptValue(Byte[] rgb) { }

	[Token(Token = "0x600185C")]
	public abstract RSAParameters ExportParameters(bool includePrivateParameters) { }

	[Address(RVA = "0x117794C", Offset = "0x117794C", Length = "0x53C")]
	[Token(Token = "0x600185A")]
	public virtual void FromXmlString(string xmlString) { }

	[Token(Token = "0x600185D")]
	public abstract void ImportParameters(RSAParameters parameters) { }

	[Address(RVA = "0x1177E88", Offset = "0x1177E88", Length = "0x428")]
	[Token(Token = "0x600185B")]
	public virtual string ToXmlString(bool includePrivateParameters) { }

}

