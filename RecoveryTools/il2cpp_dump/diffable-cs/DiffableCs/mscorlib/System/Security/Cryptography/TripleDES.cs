namespace System.Security.Cryptography;

[ComVisible(True)]
[Token(Token = "0x20002FC")]
public abstract class TripleDES : SymmetricAlgorithm
{
	[Token(Token = "0x4000CA6")]
	private static KeySizes[] s_legalBlockSizes; //Field offset: 0x0
	[Token(Token = "0x4000CA7")]
	private static KeySizes[] s_legalKeySizes; //Field offset: 0x8

	[Token(Token = "0x17000291")]
	public virtual Byte[] Key
	{
		[Address(RVA = "0x117CE20", Offset = "0x117CE20", Length = "0xC8")]
		[Token(Token = "0x60018D9")]
		 get { } //Length: 200
		[Address(RVA = "0x117D020", Offset = "0x117D020", Length = "0x1D4")]
		[Token(Token = "0x60018DA")]
		 set { } //Length: 468
	}

	[Address(RVA = "0x117D520", Offset = "0x117D520", Length = "0x114")]
	[Token(Token = "0x60018DF")]
	private static TripleDES() { }

	[Address(RVA = "0x117CD98", Offset = "0x117CD98", Length = "0x88")]
	[Token(Token = "0x60018D8")]
	protected TripleDES() { }

	[Address(RVA = "0x117D1F4", Offset = "0x117D1F4", Length = "0x50")]
	[Token(Token = "0x60018DB")]
	public static TripleDES Create() { }

	[Address(RVA = "0x117D38C", Offset = "0x117D38C", Length = "0x194")]
	[Token(Token = "0x60018DD")]
	private static bool EqualBytes(Byte[] rgbKey, int start1, int start2, int count) { }

	[Address(RVA = "0x117CE20", Offset = "0x117CE20", Length = "0xC8")]
	[Token(Token = "0x60018D9")]
	public virtual Byte[] get_Key() { }

	[Address(RVA = "0x117D2A4", Offset = "0x117D2A4", Length = "0x1C")]
	[Token(Token = "0x60018DE")]
	private static bool IsLegalKeySize(Byte[] rgbKey) { }

	[Address(RVA = "0x117CEE8", Offset = "0x117CEE8", Length = "0x138")]
	[Token(Token = "0x60018DC")]
	public static bool IsWeakKey(Byte[] rgbKey) { }

	[Address(RVA = "0x117D020", Offset = "0x117D020", Length = "0x1D4")]
	[Token(Token = "0x60018DA")]
	public virtual void set_Key(Byte[] value) { }

}

