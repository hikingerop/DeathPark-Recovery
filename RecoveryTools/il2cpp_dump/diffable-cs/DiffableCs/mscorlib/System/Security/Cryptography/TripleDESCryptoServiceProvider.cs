namespace System.Security.Cryptography;

[ComVisible(True)]
[Token(Token = "0x20002FD")]
public sealed class TripleDESCryptoServiceProvider : TripleDES
{

	[Address(RVA = "0x117D244", Offset = "0x117D244", Length = "0x60")]
	[Token(Token = "0x60018E0")]
	public TripleDESCryptoServiceProvider() { }

	[Address(RVA = "0x117DA40", Offset = "0x117DA40", Length = "0x108")]
	[Token(Token = "0x60018E2")]
	public virtual ICryptoTransform CreateDecryptor(Byte[] rgbKey, Byte[] rgbIV) { }

	[Address(RVA = "0x117D63C", Offset = "0x117D63C", Length = "0x108")]
	[Token(Token = "0x60018E1")]
	public virtual ICryptoTransform CreateEncryptor(Byte[] rgbKey, Byte[] rgbIV) { }

	[Address(RVA = "0x117DCA0", Offset = "0x117DCA0", Length = "0x68")]
	[Token(Token = "0x60018E4")]
	public virtual void GenerateIV() { }

	[Address(RVA = "0x117DB48", Offset = "0x117DB48", Length = "0xC0")]
	[Token(Token = "0x60018E3")]
	public virtual void GenerateKey() { }

}

