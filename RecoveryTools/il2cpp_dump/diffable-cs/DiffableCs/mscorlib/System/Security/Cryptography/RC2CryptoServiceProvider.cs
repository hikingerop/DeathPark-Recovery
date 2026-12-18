namespace System.Security.Cryptography;

[ComVisible(True)]
[Token(Token = "0x20002E2")]
public sealed class RC2CryptoServiceProvider : RC2
{
	[Token(Token = "0x4000C54")]
	private static KeySizes[] s_legalKeySizes; //Field offset: 0x0
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x4000C53")]
	private bool m_use40bitSalt; //Field offset: 0x48

	[Token(Token = "0x1700027E")]
	public virtual int EffectiveKeySize
	{
		[Address(RVA = "0x117262C", Offset = "0x117262C", Length = "0x8")]
		[Token(Token = "0x6001826")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x11728AC", Offset = "0x11728AC", Length = "0xBC")]
	[Token(Token = "0x600182B")]
	private static RC2CryptoServiceProvider() { }

	[Address(RVA = "0x11724C8", Offset = "0x11724C8", Length = "0x164")]
	[Token(Token = "0x6001825")]
	public RC2CryptoServiceProvider() { }

	[Address(RVA = "0x11726FC", Offset = "0x11726FC", Length = "0xC8")]
	[Token(Token = "0x6001828")]
	public virtual ICryptoTransform CreateDecryptor(Byte[] rgbKey, Byte[] rgbIV) { }

	[Address(RVA = "0x1172634", Offset = "0x1172634", Length = "0xC8")]
	[Token(Token = "0x6001827")]
	public virtual ICryptoTransform CreateEncryptor(Byte[] rgbKey, Byte[] rgbIV) { }

	[Address(RVA = "0x1172840", Offset = "0x1172840", Length = "0x6C")]
	[Token(Token = "0x600182A")]
	public virtual void GenerateIV() { }

	[Address(RVA = "0x11727C4", Offset = "0x11727C4", Length = "0x7C")]
	[Token(Token = "0x6001829")]
	public virtual void GenerateKey() { }

	[Address(RVA = "0x117262C", Offset = "0x117262C", Length = "0x8")]
	[Token(Token = "0x6001826")]
	public virtual int get_EffectiveKeySize() { }

}

