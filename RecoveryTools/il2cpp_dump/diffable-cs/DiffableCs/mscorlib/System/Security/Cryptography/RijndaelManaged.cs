namespace System.Security.Cryptography;

[ComVisible(True)]
[Token(Token = "0x20002E4")]
public sealed class RijndaelManaged : Rijndael
{

	[Address(RVA = "0x1172AF8", Offset = "0x1172AF8", Length = "0xD8")]
	[Token(Token = "0x600182E")]
	public RijndaelManaged() { }

	[Address(RVA = "0x1172CD8", Offset = "0x1172CD8", Length = "0x14")]
	[Token(Token = "0x6001830")]
	public virtual ICryptoTransform CreateDecryptor(Byte[] rgbKey, Byte[] rgbIV) { }

	[Address(RVA = "0x1172BD0", Offset = "0x1172BD0", Length = "0x14")]
	[Token(Token = "0x600182F")]
	public virtual ICryptoTransform CreateEncryptor(Byte[] rgbKey, Byte[] rgbIV) { }

	[Address(RVA = "0x1172D1C", Offset = "0x1172D1C", Length = "0x30")]
	[Token(Token = "0x6001832")]
	public virtual void GenerateIV() { }

	[Address(RVA = "0x1172CEC", Offset = "0x1172CEC", Length = "0x30")]
	[Token(Token = "0x6001831")]
	public virtual void GenerateKey() { }

	[Address(RVA = "0x1172BE4", Offset = "0x1172BE4", Length = "0xF4")]
	[Token(Token = "0x6001833")]
	private ICryptoTransform NewEncryptor(Byte[] rgbKey, CipherMode mode, Byte[] rgbIV, int feedbackSize, RijndaelManagedTransformMode encryptMode) { }

}

