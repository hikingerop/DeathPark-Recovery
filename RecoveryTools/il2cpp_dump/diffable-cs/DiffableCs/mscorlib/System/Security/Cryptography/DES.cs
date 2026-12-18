namespace System.Security.Cryptography;

[ComVisible(True)]
[Token(Token = "0x20002CE")]
public abstract class DES : SymmetricAlgorithm
{
	[Token(Token = "0x4000C30")]
	private static KeySizes[] s_legalBlockSizes; //Field offset: 0x0
	[Token(Token = "0x4000C31")]
	private static KeySizes[] s_legalKeySizes; //Field offset: 0x8

	[Token(Token = "0x1700026D")]
	public virtual Byte[] Key
	{
		[Address(RVA = "0x116E424", Offset = "0x116E424", Length = "0xE8")]
		[Token(Token = "0x60017C8")]
		 get { } //Length: 232
		[Address(RVA = "0x116E848", Offset = "0x116E848", Length = "0x1FC")]
		[Token(Token = "0x60017C9")]
		 set { } //Length: 508
	}

	[Address(RVA = "0x116EC0C", Offset = "0x116EC0C", Length = "0x114")]
	[Token(Token = "0x60017CF")]
	private static DES() { }

	[Address(RVA = "0x116E3A8", Offset = "0x116E3A8", Length = "0x7C")]
	[Token(Token = "0x60017C7")]
	protected DES() { }

	[Address(RVA = "0x116EA44", Offset = "0x116EA44", Length = "0x50")]
	[Token(Token = "0x60017CA")]
	public static DES Create() { }

	[Address(RVA = "0x116E424", Offset = "0x116E424", Length = "0xE8")]
	[Token(Token = "0x60017C8")]
	public virtual Byte[] get_Key() { }

	[Address(RVA = "0x116EB54", Offset = "0x116EB54", Length = "0x20")]
	[Token(Token = "0x60017CD")]
	private static bool IsLegalKeySize(Byte[] rgbKey) { }

	[Address(RVA = "0x116E63C", Offset = "0x116E63C", Length = "0x20C")]
	[Token(Token = "0x60017CC")]
	public static bool IsSemiWeakKey(Byte[] rgbKey) { }

	[Address(RVA = "0x116E50C", Offset = "0x116E50C", Length = "0x130")]
	[Token(Token = "0x60017CB")]
	public static bool IsWeakKey(Byte[] rgbKey) { }

	[Address(RVA = "0x116EB74", Offset = "0x116EB74", Length = "0x98")]
	[Token(Token = "0x60017CE")]
	private static ulong QuadWordFromBigEndian(Byte[] block) { }

	[Address(RVA = "0x116E848", Offset = "0x116E848", Length = "0x1FC")]
	[Token(Token = "0x60017C9")]
	public virtual void set_Key(Byte[] value) { }

}

