namespace System.Security.Cryptography;

[ComVisible(True)]
[Token(Token = "0x20002FB")]
public abstract class SymmetricAlgorithm : IDisposable
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000C9D")]
	protected int BlockSizeValue; //Field offset: 0x10
	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x4000C9E")]
	protected int FeedbackSizeValue; //Field offset: 0x14
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000C9F")]
	protected Byte[] IVValue; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000CA0")]
	protected Byte[] KeyValue; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000CA1")]
	protected KeySizes[] LegalBlockSizesValue; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000CA2")]
	protected KeySizes[] LegalKeySizesValue; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000CA3")]
	protected int KeySizeValue; //Field offset: 0x38
	[FieldOffset(Offset = "0x3C")]
	[Token(Token = "0x4000CA4")]
	protected CipherMode ModeValue; //Field offset: 0x3C
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000CA5")]
	protected PaddingMode PaddingValue; //Field offset: 0x40

	[Token(Token = "0x17000289")]
	public override int BlockSize
	{
		[Address(RVA = "0x117C4B4", Offset = "0x117C4B4", Length = "0x8")]
		[Token(Token = "0x60018C2")]
		 get { } //Length: 8
		[Address(RVA = "0x117C4BC", Offset = "0x117C4BC", Length = "0xEC")]
		[Token(Token = "0x60018C3")]
		 set { } //Length: 236
	}

	[Token(Token = "0x1700028A")]
	public override int FeedbackSize
	{
		[Address(RVA = "0x117C5A8", Offset = "0x117C5A8", Length = "0x8")]
		[Token(Token = "0x60018C4")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700028B")]
	public override Byte[] IV
	{
		[Address(RVA = "0x117C5B0", Offset = "0x117C5B0", Length = "0x94")]
		[Token(Token = "0x60018C5")]
		 get { } //Length: 148
		[Address(RVA = "0x117C644", Offset = "0x117C644", Length = "0x150")]
		[Token(Token = "0x60018C6")]
		 set { } //Length: 336
	}

	[Token(Token = "0x1700028C")]
	public override Byte[] Key
	{
		[Address(RVA = "0x117C794", Offset = "0x117C794", Length = "0x94")]
		[Token(Token = "0x60018C7")]
		 get { } //Length: 148
		[Address(RVA = "0x117C828", Offset = "0x117C828", Length = "0x154")]
		[Token(Token = "0x60018C8")]
		 set { } //Length: 340
	}

	[Token(Token = "0x1700028E")]
	public override int KeySize
	{
		[Address(RVA = "0x117CA94", Offset = "0x117CA94", Length = "0x8")]
		[Token(Token = "0x60018CA")]
		 get { } //Length: 8
		[Address(RVA = "0x117CA9C", Offset = "0x117CA9C", Length = "0x7C")]
		[Token(Token = "0x60018CB")]
		 set { } //Length: 124
	}

	[Token(Token = "0x1700028D")]
	public override KeySizes[] LegalKeySizes
	{
		[Address(RVA = "0x117CA1C", Offset = "0x117CA1C", Length = "0x78")]
		[Token(Token = "0x60018C9")]
		 get { } //Length: 120
	}

	[Token(Token = "0x1700028F")]
	public override CipherMode Mode
	{
		[Address(RVA = "0x117CB18", Offset = "0x117CB18", Length = "0x8")]
		[Token(Token = "0x60018CC")]
		 get { } //Length: 8
		[Address(RVA = "0x117CB20", Offset = "0x117CB20", Length = "0x6C")]
		[Token(Token = "0x60018CD")]
		 set { } //Length: 108
	}

	[Token(Token = "0x17000290")]
	public override PaddingMode Padding
	{
		[Address(RVA = "0x117CB8C", Offset = "0x117CB8C", Length = "0x8")]
		[Token(Token = "0x60018CE")]
		 get { } //Length: 8
		[Address(RVA = "0x117CB94", Offset = "0x117CB94", Length = "0x6C")]
		[Token(Token = "0x60018CF")]
		 set { } //Length: 108
	}

	[Address(RVA = "0x117C344", Offset = "0x117C344", Length = "0x24")]
	[Token(Token = "0x60018BE")]
	protected SymmetricAlgorithm() { }

	[Address(RVA = "0x117C3D4", Offset = "0x117C3D4", Length = "0x94")]
	[Token(Token = "0x60018C0")]
	public void Clear() { }

	[Address(RVA = "0x117CC00", Offset = "0x117CC00", Length = "0xA0")]
	[Token(Token = "0x60018D1")]
	public static SymmetricAlgorithm Create(string algName) { }

	[Token(Token = "0x60018D5")]
	public abstract ICryptoTransform CreateDecryptor(Byte[] rgbKey, Byte[] rgbIV) { }

	[Address(RVA = "0x117CD48", Offset = "0x117CD48", Length = "0x50")]
	[Token(Token = "0x60018D4")]
	public override ICryptoTransform CreateDecryptor() { }

	[Token(Token = "0x60018D3")]
	public abstract ICryptoTransform CreateEncryptor(Byte[] rgbKey, Byte[] rgbIV) { }

	[Address(RVA = "0x117CCF8", Offset = "0x117CCF8", Length = "0x50")]
	[Token(Token = "0x60018D2")]
	public override ICryptoTransform CreateEncryptor() { }

	[Address(RVA = "0x117C368", Offset = "0x117C368", Length = "0x6C")]
	[Token(Token = "0x60018BF")]
	public override void Dispose() { }

	[Address(RVA = "0x117C468", Offset = "0x117C468", Length = "0x4C")]
	[Token(Token = "0x60018C1")]
	protected override void Dispose(bool disposing) { }

	[Token(Token = "0x60018D7")]
	public abstract void GenerateIV() { }

	[Token(Token = "0x60018D6")]
	public abstract void GenerateKey() { }

	[Address(RVA = "0x117C4B4", Offset = "0x117C4B4", Length = "0x8")]
	[Token(Token = "0x60018C2")]
	public override int get_BlockSize() { }

	[Address(RVA = "0x117C5A8", Offset = "0x117C5A8", Length = "0x8")]
	[Token(Token = "0x60018C4")]
	public override int get_FeedbackSize() { }

	[Address(RVA = "0x117C5B0", Offset = "0x117C5B0", Length = "0x94")]
	[Token(Token = "0x60018C5")]
	public override Byte[] get_IV() { }

	[Address(RVA = "0x117C794", Offset = "0x117C794", Length = "0x94")]
	[Token(Token = "0x60018C7")]
	public override Byte[] get_Key() { }

	[Address(RVA = "0x117CA94", Offset = "0x117CA94", Length = "0x8")]
	[Token(Token = "0x60018CA")]
	public override int get_KeySize() { }

	[Address(RVA = "0x117CA1C", Offset = "0x117CA1C", Length = "0x78")]
	[Token(Token = "0x60018C9")]
	public override KeySizes[] get_LegalKeySizes() { }

	[Address(RVA = "0x117CB18", Offset = "0x117CB18", Length = "0x8")]
	[Token(Token = "0x60018CC")]
	public override CipherMode get_Mode() { }

	[Address(RVA = "0x117CB8C", Offset = "0x117CB8C", Length = "0x8")]
	[Token(Token = "0x60018CE")]
	public override PaddingMode get_Padding() { }

	[Address(RVA = "0x117C4BC", Offset = "0x117C4BC", Length = "0xEC")]
	[Token(Token = "0x60018C3")]
	public override void set_BlockSize(int value) { }

	[Address(RVA = "0x117C644", Offset = "0x117C644", Length = "0x150")]
	[Token(Token = "0x60018C6")]
	public override void set_IV(Byte[] value) { }

	[Address(RVA = "0x117C828", Offset = "0x117C828", Length = "0x154")]
	[Token(Token = "0x60018C8")]
	public override void set_Key(Byte[] value) { }

	[Address(RVA = "0x117CA9C", Offset = "0x117CA9C", Length = "0x7C")]
	[Token(Token = "0x60018CB")]
	public override void set_KeySize(int value) { }

	[Address(RVA = "0x117CB20", Offset = "0x117CB20", Length = "0x6C")]
	[Token(Token = "0x60018CD")]
	public override void set_Mode(CipherMode value) { }

	[Address(RVA = "0x117CB94", Offset = "0x117CB94", Length = "0x6C")]
	[Token(Token = "0x60018CF")]
	public override void set_Padding(PaddingMode value) { }

	[Address(RVA = "0x117C97C", Offset = "0x117C97C", Length = "0xA0")]
	[Token(Token = "0x60018D0")]
	public bool ValidKeySize(int bitLength) { }

}

