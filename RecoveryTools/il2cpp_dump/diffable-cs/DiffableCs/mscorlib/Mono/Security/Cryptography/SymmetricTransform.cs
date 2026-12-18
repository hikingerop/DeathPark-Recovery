namespace Mono.Security.Cryptography;

[Token(Token = "0x200004B")]
internal abstract class SymmetricTransform : ICryptoTransform, IDisposable
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000164")]
	protected SymmetricAlgorithm algo; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000165")]
	protected bool encrypt; //Field offset: 0x18
	[FieldOffset(Offset = "0x1C")]
	[Token(Token = "0x4000166")]
	protected int BlockSizeByte; //Field offset: 0x1C
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000167")]
	protected Byte[] temp; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000168")]
	protected Byte[] temp2; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000169")]
	private Byte[] workBuff; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x400016A")]
	private Byte[] workout; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x400016B")]
	protected PaddingMode padmode; //Field offset: 0x40
	[FieldOffset(Offset = "0x44")]
	[Token(Token = "0x400016C")]
	protected int FeedBackByte; //Field offset: 0x44
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x400016D")]
	private bool m_disposed; //Field offset: 0x48
	[FieldOffset(Offset = "0x49")]
	[Token(Token = "0x400016E")]
	protected bool lastBlock; //Field offset: 0x49
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x400016F")]
	private RandomNumberGenerator _rng; //Field offset: 0x50

	[Token(Token = "0x17000024")]
	public override bool CanTransformMultipleBlocks
	{
		[Address(RVA = "0x113A48C", Offset = "0x113A48C", Length = "0x8")]
		[Token(Token = "0x6000164")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000025")]
	public override int InputBlockSize
	{
		[Address(RVA = "0x113A494", Offset = "0x113A494", Length = "0x8")]
		[Token(Token = "0x6000165")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000027")]
	private bool KeepLastBlock
	{
		[Address(RVA = "0x113ADBC", Offset = "0x113ADBC", Length = "0x24")]
		[Token(Token = "0x600016F")]
		private get { } //Length: 36
	}

	[Token(Token = "0x17000026")]
	public override int OutputBlockSize
	{
		[Address(RVA = "0x113A49C", Offset = "0x113A49C", Length = "0x8")]
		[Token(Token = "0x6000166")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x113A088", Offset = "0x113A088", Length = "0x2B0")]
	[Token(Token = "0x6000160")]
	public SymmetricTransform(SymmetricAlgorithm symmAlgo, bool encryption, Byte[] rgbIV) { }

	[Address(RVA = "0x113A6AC", Offset = "0x113A6AC", Length = "0x164")]
	[Token(Token = "0x6000169")]
	protected override void CBC(Byte[] input, Byte[] output) { }

	[Address(RVA = "0x113A810", Offset = "0x113A810", Length = "0x1C8")]
	[Token(Token = "0x600016A")]
	protected override void CFB(Byte[] input, Byte[] output) { }

	[Address(RVA = "0x113AA70", Offset = "0x113AA70", Length = "0x144")]
	[Token(Token = "0x600016D")]
	private void CheckInput(Byte[] inputBuffer, int inputOffset, int inputCount) { }

	[Address(RVA = "0x113AA24", Offset = "0x113AA24", Length = "0x4C")]
	[Token(Token = "0x600016C")]
	protected override void CTS(Byte[] input, Byte[] output) { }

	[Address(RVA = "0x113A434", Offset = "0x113A434", Length = "0x58")]
	[Token(Token = "0x6000163")]
	protected override void Dispose(bool disposing) { }

	[Token(Token = "0x6000168")]
	protected abstract void ECB(Byte[] input, Byte[] output) { }

	[Address(RVA = "0x113B4B8", Offset = "0x113B4B8", Length = "0x298")]
	[Token(Token = "0x6000174")]
	protected override Byte[] FinalDecrypt(Byte[] inputBuffer, int inputOffset, int inputCount) { }

	[Address(RVA = "0x113B224", Offset = "0x113B224", Length = "0x294")]
	[Token(Token = "0x6000173")]
	protected override Byte[] FinalEncrypt(Byte[] inputBuffer, int inputOffset, int inputCount) { }

	[Address(RVA = "0x113A338", Offset = "0x113A338", Length = "0x90")]
	[Token(Token = "0x6000161")]
	protected virtual void Finalize() { }

	[Address(RVA = "0x113A48C", Offset = "0x113A48C", Length = "0x8")]
	[Token(Token = "0x6000164")]
	public override bool get_CanTransformMultipleBlocks() { }

	[Address(RVA = "0x113A494", Offset = "0x113A494", Length = "0x8")]
	[Token(Token = "0x6000165")]
	public override int get_InputBlockSize() { }

	[Address(RVA = "0x113ADBC", Offset = "0x113ADBC", Length = "0x24")]
	[Token(Token = "0x600016F")]
	private bool get_KeepLastBlock() { }

	[Address(RVA = "0x113A49C", Offset = "0x113A49C", Length = "0x8")]
	[Token(Token = "0x6000166")]
	public override int get_OutputBlockSize() { }

	[Address(RVA = "0x113ADE0", Offset = "0x113ADE0", Length = "0x1B8")]
	[Token(Token = "0x6000170")]
	private int InternalTransformBlock(Byte[] inputBuffer, int inputOffset, int inputCount, Byte[] outputBuffer, int outputOffset) { }

	[Address(RVA = "0x113A9D8", Offset = "0x113A9D8", Length = "0x4C")]
	[Token(Token = "0x600016B")]
	protected override void OFB(Byte[] input, Byte[] output) { }

	[Address(RVA = "0x113AF98", Offset = "0x113AF98", Length = "0xB0")]
	[Token(Token = "0x6000171")]
	private void Random(Byte[] buffer, int start, int length) { }

	[Address(RVA = "0x113A3C8", Offset = "0x113A3C8", Length = "0x6C")]
	[Token(Token = "0x6000162")]
	private override void System.IDisposable.Dispose() { }

	[Address(RVA = "0x113B048", Offset = "0x113B048", Length = "0x198")]
	[Token(Token = "0x6000172")]
	private void ThrowBadPaddingException(PaddingMode padding, int length, int position) { }

	[Address(RVA = "0x113A4A4", Offset = "0x113A4A4", Length = "0x170")]
	[Token(Token = "0x6000167")]
	protected override void Transform(Byte[] input, Byte[] output) { }

	[Address(RVA = "0x113ABB4", Offset = "0x113ABB4", Length = "0x208")]
	[Token(Token = "0x600016E")]
	public override int TransformBlock(Byte[] inputBuffer, int inputOffset, int inputCount, Byte[] outputBuffer, int outputOffset) { }

	[Address(RVA = "0x113B750", Offset = "0x113B750", Length = "0xBC")]
	[Token(Token = "0x6000175")]
	public override Byte[] TransformFinalBlock(Byte[] inputBuffer, int inputOffset, int inputCount) { }

}

