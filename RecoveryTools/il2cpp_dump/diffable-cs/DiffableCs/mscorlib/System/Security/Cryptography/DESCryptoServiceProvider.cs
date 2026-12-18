namespace System.Security.Cryptography;

[ComVisible(True)]
[Token(Token = "0x20002CF")]
public sealed class DESCryptoServiceProvider : DES
{

	[Address(RVA = "0x116EA94", Offset = "0x116EA94", Length = "0xC0")]
	[Token(Token = "0x60017D0")]
	public DESCryptoServiceProvider() { }

	[Address(RVA = "0x116EE50", Offset = "0x116EE50", Length = "0x130")]
	[Token(Token = "0x60017D2")]
	public virtual ICryptoTransform CreateDecryptor(Byte[] rgbKey, Byte[] rgbIV) { }

	[Address(RVA = "0x116ED20", Offset = "0x116ED20", Length = "0x130")]
	[Token(Token = "0x60017D1")]
	public virtual ICryptoTransform CreateEncryptor(Byte[] rgbKey, Byte[] rgbIV) { }

	[Address(RVA = "0x116F058", Offset = "0x116F058", Length = "0x6C")]
	[Token(Token = "0x60017D4")]
	public virtual void GenerateIV() { }

	[Address(RVA = "0x116EF80", Offset = "0x116EF80", Length = "0xD8")]
	[Token(Token = "0x60017D3")]
	public virtual void GenerateKey() { }

}

