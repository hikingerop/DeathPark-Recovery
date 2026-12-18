namespace System.Security.Cryptography;

[Token(Token = "0x2000014")]
public sealed class AesCryptoServiceProvider : Aes
{

	[Token(Token = "0x1700000A")]
	public virtual int FeedbackSize
	{
		[Address(RVA = "0x13AA680", Offset = "0x13AA680", Length = "0x8")]
		[Token(Token = "0x6000044")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000007")]
	public virtual Byte[] IV
	{
		[Address(RVA = "0x13AA650", Offset = "0x13AA650", Length = "0x8")]
		[Token(Token = "0x600003E")]
		 get { } //Length: 8
		[Address(RVA = "0x13AA658", Offset = "0x13AA658", Length = "0x8")]
		[Token(Token = "0x600003F")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000008")]
	public virtual Byte[] Key
	{
		[Address(RVA = "0x13AA660", Offset = "0x13AA660", Length = "0x8")]
		[Token(Token = "0x6000040")]
		 get { } //Length: 8
		[Address(RVA = "0x13AA668", Offset = "0x13AA668", Length = "0x8")]
		[Token(Token = "0x6000041")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000009")]
	public virtual int KeySize
	{
		[Address(RVA = "0x13AA670", Offset = "0x13AA670", Length = "0x8")]
		[Token(Token = "0x6000042")]
		 get { } //Length: 8
		[Address(RVA = "0x13AA678", Offset = "0x13AA678", Length = "0x8")]
		[Token(Token = "0x6000043")]
		 set { } //Length: 8
	}

	[Token(Token = "0x1700000B")]
	public virtual CipherMode Mode
	{
		[Address(RVA = "0x13AA688", Offset = "0x13AA688", Length = "0x8")]
		[Token(Token = "0x6000045")]
		 get { } //Length: 8
		[Address(RVA = "0x13AA690", Offset = "0x13AA690", Length = "0x5C")]
		[Token(Token = "0x6000046")]
		 set { } //Length: 92
	}

	[Token(Token = "0x1700000C")]
	public virtual PaddingMode Padding
	{
		[Address(RVA = "0x13AA6EC", Offset = "0x13AA6EC", Length = "0x8")]
		[Token(Token = "0x6000047")]
		 get { } //Length: 8
		[Address(RVA = "0x13AA6F4", Offset = "0x13AA6F4", Length = "0x8")]
		[Token(Token = "0x6000048")]
		 set { } //Length: 8
	}

	[Address(RVA = "0x13A9D08", Offset = "0x13A9D08", Length = "0x64")]
	[Token(Token = "0x6000039")]
	public AesCryptoServiceProvider() { }

	[Address(RVA = "0x13AA6FC", Offset = "0x13AA6FC", Length = "0x50")]
	[Token(Token = "0x6000049")]
	public virtual ICryptoTransform CreateDecryptor() { }

	[Address(RVA = "0x13A9DB4", Offset = "0x13A9DB4", Length = "0xF0")]
	[Token(Token = "0x600003C")]
	public virtual ICryptoTransform CreateDecryptor(Byte[] key, Byte[] iv) { }

	[Address(RVA = "0x13AA74C", Offset = "0x13AA74C", Length = "0x50")]
	[Token(Token = "0x600004A")]
	public virtual ICryptoTransform CreateEncryptor() { }

	[Address(RVA = "0x13AA560", Offset = "0x13AA560", Length = "0xF0")]
	[Token(Token = "0x600003D")]
	public virtual ICryptoTransform CreateEncryptor(Byte[] key, Byte[] iv) { }

	[Address(RVA = "0x13AA79C", Offset = "0x13AA79C", Length = "0x8")]
	[Token(Token = "0x600004B")]
	protected virtual void Dispose(bool disposing) { }

	[Address(RVA = "0x13A9D6C", Offset = "0x13A9D6C", Length = "0x24")]
	[Token(Token = "0x600003A")]
	public virtual void GenerateIV() { }

	[Address(RVA = "0x13A9D90", Offset = "0x13A9D90", Length = "0x24")]
	[Token(Token = "0x600003B")]
	public virtual void GenerateKey() { }

	[Address(RVA = "0x13AA680", Offset = "0x13AA680", Length = "0x8")]
	[Token(Token = "0x6000044")]
	public virtual int get_FeedbackSize() { }

	[Address(RVA = "0x13AA650", Offset = "0x13AA650", Length = "0x8")]
	[Token(Token = "0x600003E")]
	public virtual Byte[] get_IV() { }

	[Address(RVA = "0x13AA660", Offset = "0x13AA660", Length = "0x8")]
	[Token(Token = "0x6000040")]
	public virtual Byte[] get_Key() { }

	[Address(RVA = "0x13AA670", Offset = "0x13AA670", Length = "0x8")]
	[Token(Token = "0x6000042")]
	public virtual int get_KeySize() { }

	[Address(RVA = "0x13AA688", Offset = "0x13AA688", Length = "0x8")]
	[Token(Token = "0x6000045")]
	public virtual CipherMode get_Mode() { }

	[Address(RVA = "0x13AA6EC", Offset = "0x13AA6EC", Length = "0x8")]
	[Token(Token = "0x6000047")]
	public virtual PaddingMode get_Padding() { }

	[Address(RVA = "0x13AA658", Offset = "0x13AA658", Length = "0x8")]
	[Token(Token = "0x600003F")]
	public virtual void set_IV(Byte[] value) { }

	[Address(RVA = "0x13AA668", Offset = "0x13AA668", Length = "0x8")]
	[Token(Token = "0x6000041")]
	public virtual void set_Key(Byte[] value) { }

	[Address(RVA = "0x13AA678", Offset = "0x13AA678", Length = "0x8")]
	[Token(Token = "0x6000043")]
	public virtual void set_KeySize(int value) { }

	[Address(RVA = "0x13AA690", Offset = "0x13AA690", Length = "0x5C")]
	[Token(Token = "0x6000046")]
	public virtual void set_Mode(CipherMode value) { }

	[Address(RVA = "0x13AA6F4", Offset = "0x13AA6F4", Length = "0x8")]
	[Token(Token = "0x6000048")]
	public virtual void set_Padding(PaddingMode value) { }

}

