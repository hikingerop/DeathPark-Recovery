namespace System.Security.Cryptography;

[ComVisible(True)]
[Token(Token = "0x20002E1")]
public abstract class RC2 : SymmetricAlgorithm
{
	[Token(Token = "0x4000C51")]
	private static KeySizes[] s_legalBlockSizes; //Field offset: 0x0
	[Token(Token = "0x4000C52")]
	private static KeySizes[] s_legalKeySizes; //Field offset: 0x8
	[FieldOffset(Offset = "0x44")]
	[Token(Token = "0x4000C50")]
	protected int EffectiveKeySizeValue; //Field offset: 0x44

	[Token(Token = "0x1700027C")]
	public override int EffectiveKeySize
	{
		[Address(RVA = "0x1172324", Offset = "0x1172324", Length = "0x1C")]
		[Token(Token = "0x6001821")]
		 get { } //Length: 28
	}

	[Token(Token = "0x1700027D")]
	public virtual int KeySize
	{
		[Address(RVA = "0x1172340", Offset = "0x1172340", Length = "0x8")]
		[Token(Token = "0x6001822")]
		 get { } //Length: 8
		[Address(RVA = "0x1172348", Offset = "0x1172348", Length = "0x6C")]
		[Token(Token = "0x6001823")]
		 set { } //Length: 108
	}

	[Address(RVA = "0x11723B4", Offset = "0x11723B4", Length = "0x114")]
	[Token(Token = "0x6001824")]
	private static RC2() { }

	[Address(RVA = "0x11722A8", Offset = "0x11722A8", Length = "0x7C")]
	[Token(Token = "0x6001820")]
	protected RC2() { }

	[Address(RVA = "0x1172324", Offset = "0x1172324", Length = "0x1C")]
	[Token(Token = "0x6001821")]
	public override int get_EffectiveKeySize() { }

	[Address(RVA = "0x1172340", Offset = "0x1172340", Length = "0x8")]
	[Token(Token = "0x6001822")]
	public virtual int get_KeySize() { }

	[Address(RVA = "0x1172348", Offset = "0x1172348", Length = "0x6C")]
	[Token(Token = "0x6001823")]
	public virtual void set_KeySize(int value) { }

}

