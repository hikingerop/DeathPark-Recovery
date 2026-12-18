namespace System.Security.Cryptography;

[ComVisible(True)]
[Token(Token = "0x20002E6")]
public sealed class RijndaelManagedTransform : ICryptoTransform, IDisposable
{
	[Token(Token = "0x4000C6C")]
	private static readonly Byte[] s_Sbox; //Field offset: 0x0
	[Token(Token = "0x4000C6D")]
	private static readonly Int32[] s_Rcon; //Field offset: 0x8
	[Token(Token = "0x4000C6E")]
	private static readonly Int32[] s_T; //Field offset: 0x10
	[Token(Token = "0x4000C6F")]
	private static readonly Int32[] s_TF; //Field offset: 0x18
	[Token(Token = "0x4000C70")]
	private static readonly Int32[] s_iT; //Field offset: 0x20
	[Token(Token = "0x4000C71")]
	private static readonly Int32[] s_iTF; //Field offset: 0x28
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000C5A")]
	private CipherMode m_cipherMode; //Field offset: 0x10
	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x4000C5B")]
	private PaddingMode m_paddingValue; //Field offset: 0x14
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000C5C")]
	private RijndaelManagedTransformMode m_transformMode; //Field offset: 0x18
	[FieldOffset(Offset = "0x1C")]
	[Token(Token = "0x4000C5D")]
	private int m_blockSizeBits; //Field offset: 0x1C
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000C5E")]
	private int m_blockSizeBytes; //Field offset: 0x20
	[FieldOffset(Offset = "0x24")]
	[Token(Token = "0x4000C5F")]
	private int m_inputBlockSize; //Field offset: 0x24
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000C60")]
	private int m_outputBlockSize; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000C61")]
	private Int32[] m_encryptKeyExpansion; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000C62")]
	private Int32[] m_decryptKeyExpansion; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000C63")]
	private int m_Nr; //Field offset: 0x40
	[FieldOffset(Offset = "0x44")]
	[Token(Token = "0x4000C64")]
	private int m_Nb; //Field offset: 0x44
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x4000C65")]
	private int m_Nk; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4000C66")]
	private Int32[] m_encryptindex; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x4000C67")]
	private Int32[] m_decryptindex; //Field offset: 0x58
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x4000C68")]
	private Int32[] m_IV; //Field offset: 0x60
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x4000C69")]
	private Int32[] m_lastBlockBuffer; //Field offset: 0x68
	[FieldOffset(Offset = "0x70")]
	[Token(Token = "0x4000C6A")]
	private Byte[] m_depadBuffer; //Field offset: 0x70
	[FieldOffset(Offset = "0x78")]
	[Token(Token = "0x4000C6B")]
	private Byte[] m_shiftRegister; //Field offset: 0x78

	[Token(Token = "0x17000281")]
	public override bool CanTransformMultipleBlocks
	{
		[Address(RVA = "0x1173998", Offset = "0x1173998", Length = "0x8")]
		[Token(Token = "0x6001839")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700027F")]
	public override int InputBlockSize
	{
		[Address(RVA = "0x1173988", Offset = "0x1173988", Length = "0x8")]
		[Token(Token = "0x6001837")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000280")]
	public override int OutputBlockSize
	{
		[Address(RVA = "0x1173990", Offset = "0x1173990", Length = "0x8")]
		[Token(Token = "0x6001838")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x1175B60", Offset = "0x1175B60", Length = "0x1EC")]
	[Token(Token = "0x6001847")]
	private static RijndaelManagedTransform() { }

	[Address(RVA = "0x1172D4C", Offset = "0x1172D4C", Length = "0x618")]
	[Token(Token = "0x6001834")]
	internal RijndaelManagedTransform(Byte[] rgbKey, CipherMode mode, Byte[] rgbIV, int blockSize, int feedbackSize, PaddingMode PaddingValue, RijndaelManagedTransformMode transformMode) { }

	[Address(RVA = "0x1175888", Offset = "0x1175888", Length = "0x1D8")]
	[Token(Token = "0x6001840")]
	private void Dec(Int32* decryptindex, Int32* decryptKeyExpansion, Int32* iT, Int32* iTF, Int32* work, Int32* temp) { }

	[Address(RVA = "0x1174880", Offset = "0x1174880", Length = "0xB04")]
	[Token(Token = "0x600183E")]
	private int DecryptData(Byte[] inputBuffer, int inputOffset, int inputCount, ref Byte[] outputBuffer, int outputOffset, PaddingMode paddingMode, bool fLast) { }

	[Address(RVA = "0x11738C4", Offset = "0x11738C4", Length = "0x8")]
	[Token(Token = "0x6001835")]
	public override void Dispose() { }

	[Address(RVA = "0x11738CC", Offset = "0x11738CC", Length = "0xBC")]
	[Token(Token = "0x6001836")]
	private void Dispose(bool disposing) { }

	[Address(RVA = "0x11756B8", Offset = "0x11756B8", Length = "0x1D0")]
	[Token(Token = "0x600183F")]
	private void Enc(Int32* encryptindex, Int32* encryptKeyExpansion, Int32* T, Int32* TF, Int32* work, Int32* temp) { }

	[Address(RVA = "0x1173C60", Offset = "0x1173C60", Length = "0xC20")]
	[Token(Token = "0x600183D")]
	private int EncryptData(Byte[] inputBuffer, int inputOffset, int inputCount, ref Byte[] outputBuffer, int outputOffset, PaddingMode paddingMode, bool fLast) { }

	[Address(RVA = "0x1173364", Offset = "0x1173364", Length = "0x560")]
	[Token(Token = "0x6001841")]
	private void GenerateKeyExpansion(Byte[] rgbKey) { }

	[Address(RVA = "0x1173998", Offset = "0x1173998", Length = "0x8")]
	[Token(Token = "0x6001839")]
	public override bool get_CanTransformMultipleBlocks() { }

	[Address(RVA = "0x1173988", Offset = "0x1173988", Length = "0x8")]
	[Token(Token = "0x6001837")]
	public override int get_InputBlockSize() { }

	[Address(RVA = "0x1173990", Offset = "0x1173990", Length = "0x8")]
	[Token(Token = "0x6001838")]
	public override int get_OutputBlockSize() { }

	[Address(RVA = "0x1175B2C", Offset = "0x1175B2C", Length = "0x24")]
	[Token(Token = "0x6001846")]
	private static int MulX(int x) { }

	[Address(RVA = "0x1175650", Offset = "0x1175650", Length = "0x68")]
	[Token(Token = "0x600183C")]
	public void Reset() { }

	[Address(RVA = "0x1175B58", Offset = "0x1175B58", Length = "0x8")]
	[Token(Token = "0x6001842")]
	private static int rot1(int val) { }

	[Address(RVA = "0x1175B50", Offset = "0x1175B50", Length = "0x8")]
	[Token(Token = "0x6001843")]
	private static int rot2(int val) { }

	[Address(RVA = "0x1175A60", Offset = "0x1175A60", Length = "0x8")]
	[Token(Token = "0x6001844")]
	private static int rot3(int val) { }

	[Address(RVA = "0x1175A68", Offset = "0x1175A68", Length = "0xC4")]
	[Token(Token = "0x6001845")]
	private static int SubWord(int a) { }

	[Address(RVA = "0x11739A0", Offset = "0x11739A0", Length = "0x2C0")]
	[Token(Token = "0x600183A")]
	public override int TransformBlock(Byte[] inputBuffer, int inputOffset, int inputCount, Byte[] outputBuffer, int outputOffset) { }

	[Address(RVA = "0x1175384", Offset = "0x1175384", Length = "0x2CC")]
	[Token(Token = "0x600183B")]
	public override Byte[] TransformFinalBlock(Byte[] inputBuffer, int inputOffset, int inputCount) { }

}

