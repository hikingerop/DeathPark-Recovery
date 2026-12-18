namespace System.Security.Cryptography;

[Token(Token = "0x20002C2")]
public abstract class HashAlgorithm : IDisposable, ICryptoTransform
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000C0A")]
	private bool _disposed; //Field offset: 0x10
	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x4000C0B")]
	protected int HashSizeValue; //Field offset: 0x14
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000C0C")]
	protected private Byte[] HashValue; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000C0D")]
	protected int State; //Field offset: 0x20

	[Token(Token = "0x17000267")]
	public override bool CanTransformMultipleBlocks
	{
		[Address(RVA = "0x116D86C", Offset = "0x116D86C", Length = "0x8")]
		[Token(Token = "0x600179D")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000264")]
	public override Byte[] Hash
	{
		[Address(RVA = "0x116D36C", Offset = "0x116D36C", Length = "0xEC")]
		[Token(Token = "0x6001794")]
		 get { } //Length: 236
	}

	[Token(Token = "0x17000263")]
	public override int HashSize
	{
		[Address(RVA = "0x116D364", Offset = "0x116D364", Length = "0x8")]
		[Token(Token = "0x6001793")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000265")]
	public override int InputBlockSize
	{
		[Address(RVA = "0x116D85C", Offset = "0x116D85C", Length = "0x8")]
		[Token(Token = "0x600179B")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000266")]
	public override int OutputBlockSize
	{
		[Address(RVA = "0x116D864", Offset = "0x116D864", Length = "0x8")]
		[Token(Token = "0x600179C")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x116D2DC", Offset = "0x116D2DC", Length = "0x8")]
	[Token(Token = "0x6001791")]
	protected HashAlgorithm() { }

	[Address(RVA = "0x116D544", Offset = "0x116D544", Length = "0xA8")]
	[Token(Token = "0x6001797")]
	private Byte[] CaptureHashCodeAndReinitialize() { }

	[Address(RVA = "0x116D7B8", Offset = "0x116D7B8", Length = "0x94")]
	[Token(Token = "0x6001799")]
	public void Clear() { }

	[Address(RVA = "0x116D4A0", Offset = "0x116D4A0", Length = "0xA4")]
	[Token(Token = "0x6001795")]
	public Byte[] ComputeHash(Byte[] buffer) { }

	[Address(RVA = "0x116D5EC", Offset = "0x116D5EC", Length = "0x160")]
	[Token(Token = "0x6001796")]
	public Byte[] ComputeHash(Byte[] buffer, int offset, int count) { }

	[Address(RVA = "0x116D2E4", Offset = "0x116D2E4", Length = "0x80")]
	[Token(Token = "0x6001792")]
	public static HashAlgorithm Create(string hashName) { }

	[Address(RVA = "0x116D74C", Offset = "0x116D74C", Length = "0x6C")]
	[Token(Token = "0x6001798")]
	public override void Dispose() { }

	[Address(RVA = "0x116D84C", Offset = "0x116D84C", Length = "0x10")]
	[Token(Token = "0x600179A")]
	protected override void Dispose(bool disposing) { }

	[Address(RVA = "0x116D86C", Offset = "0x116D86C", Length = "0x8")]
	[Token(Token = "0x600179D")]
	public override bool get_CanTransformMultipleBlocks() { }

	[Address(RVA = "0x116D36C", Offset = "0x116D36C", Length = "0xEC")]
	[Token(Token = "0x6001794")]
	public override Byte[] get_Hash() { }

	[Address(RVA = "0x116D364", Offset = "0x116D364", Length = "0x8")]
	[Token(Token = "0x6001793")]
	public override int get_HashSize() { }

	[Address(RVA = "0x116D85C", Offset = "0x116D85C", Length = "0x8")]
	[Token(Token = "0x600179B")]
	public override int get_InputBlockSize() { }

	[Address(RVA = "0x116D864", Offset = "0x116D864", Length = "0x8")]
	[Token(Token = "0x600179C")]
	public override int get_OutputBlockSize() { }

	[Token(Token = "0x60017A1")]
	protected abstract void HashCore(Byte[] array, int ibStart, int cbSize) { }

	[Token(Token = "0x60017A2")]
	protected abstract Byte[] HashFinal() { }

	[Token(Token = "0x60017A3")]
	public abstract void Initialize() { }

	[Address(RVA = "0x116D874", Offset = "0x116D874", Length = "0x9C")]
	[Token(Token = "0x600179E")]
	public override int TransformBlock(Byte[] inputBuffer, int inputOffset, int inputCount, Byte[] outputBuffer, int outputOffset) { }

	[Address(RVA = "0x116DA54", Offset = "0x116DA54", Length = "0x13C")]
	[Token(Token = "0x600179F")]
	public override Byte[] TransformFinalBlock(Byte[] inputBuffer, int inputOffset, int inputCount) { }

	[Address(RVA = "0x116D910", Offset = "0x116D910", Length = "0x144")]
	[Token(Token = "0x60017A0")]
	private void ValidateTransformBlock(Byte[] inputBuffer, int inputOffset, int inputCount) { }

}

