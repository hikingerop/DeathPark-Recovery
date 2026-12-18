namespace System.Security.Cryptography;

[Token(Token = "0x2000300")]
internal class DESTransform : SymmetricTransform
{
	[Token(Token = "0x4000CAB")]
	internal static readonly int KEY_BIT_SIZE; //Field offset: 0x0
	[Token(Token = "0x4000CAC")]
	internal static readonly int KEY_BYTE_SIZE; //Field offset: 0x4
	[Token(Token = "0x4000CAD")]
	internal static readonly int BLOCK_BIT_SIZE; //Field offset: 0x8
	[Token(Token = "0x4000CAE")]
	internal static readonly int BLOCK_BYTE_SIZE; //Field offset: 0xC
	[Token(Token = "0x4000CB2")]
	private static readonly UInt32[] spBoxes; //Field offset: 0x10
	[Token(Token = "0x4000CB3")]
	private static readonly Byte[] PC1; //Field offset: 0x18
	[Token(Token = "0x4000CB4")]
	private static readonly Byte[] leftRotTotal; //Field offset: 0x20
	[Token(Token = "0x4000CB5")]
	private static readonly Byte[] PC2; //Field offset: 0x28
	[Token(Token = "0x4000CB6")]
	internal static readonly UInt32[] ipTab; //Field offset: 0x30
	[Token(Token = "0x4000CB7")]
	internal static readonly UInt32[] fpTab; //Field offset: 0x38
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x4000CAF")]
	private Byte[] keySchedule; //Field offset: 0x58
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x4000CB0")]
	private Byte[] byteBuff; //Field offset: 0x60
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x4000CB1")]
	private UInt32[] dwordBuff; //Field offset: 0x68

	[Address(RVA = "0x118214C", Offset = "0x118214C", Length = "0x200")]
	[Token(Token = "0x6001903")]
	private static DESTransform() { }

	[Address(RVA = "0x1181140", Offset = "0x1181140", Length = "0x22C")]
	[Token(Token = "0x60018FB")]
	internal DESTransform(SymmetricAlgorithm symmAlgo, bool encryption, Byte[] key, Byte[] iv) { }

	[Address(RVA = "0x1181CAC", Offset = "0x1181CAC", Length = "0x60")]
	[Token(Token = "0x60018FE")]
	private static void BSwap(Byte[] byteBuff) { }

	[Address(RVA = "0x11817C4", Offset = "0x11817C4", Length = "0x22C")]
	[Token(Token = "0x60018FC")]
	private uint CipherFunct(uint r, int n) { }

	[Address(RVA = "0x11820A8", Offset = "0x11820A8", Length = "0xA4")]
	[Token(Token = "0x6001901")]
	protected virtual void ECB(Byte[] input, Byte[] output) { }

	[Address(RVA = "0x118136C", Offset = "0x118136C", Length = "0xD0")]
	[Token(Token = "0x6001902")]
	internal static Byte[] GetStrongKey() { }

	[Address(RVA = "0x11819F0", Offset = "0x11819F0", Length = "0x2BC")]
	[Token(Token = "0x60018FD")]
	internal static void Permutation(Byte[] input, Byte[] output, UInt32[] permTab, bool preSwap) { }

	[Address(RVA = "0x1181D0C", Offset = "0x1181D0C", Length = "0x39C")]
	[Token(Token = "0x6001900")]
	public void ProcessBlock(Byte[] input, Byte[] output) { }

	[Address(RVA = "0x118143C", Offset = "0x118143C", Length = "0x388")]
	[Token(Token = "0x60018FF")]
	internal void SetKey(Byte[] key) { }

}

