namespace System.Security.Cryptography;

[Token(Token = "0x2000307")]
internal class SHA1Internal
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000CD0")]
	private UInt32[] _H; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000CD1")]
	private ulong count; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000CD2")]
	private Byte[] _ProcessingBuffer; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000CD3")]
	private int _ProcessingBufferCount; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000CD4")]
	private UInt32[] buff; //Field offset: 0x30

	[Address(RVA = "0x11850B4", Offset = "0x11850B4", Length = "0xA8")]
	[Token(Token = "0x600192C")]
	public SHA1Internal() { }

	[Address(RVA = "0x11862A8", Offset = "0x11862A8", Length = "0xF0")]
	[Token(Token = "0x6001934")]
	internal void AddLength(ulong length, Byte[] buffer, int position) { }

	[Address(RVA = "0x1186124", Offset = "0x1186124", Length = "0x184")]
	[Token(Token = "0x6001932")]
	private static void FillBuff(UInt32[] buff) { }

	[Address(RVA = "0x11851E4", Offset = "0x11851E4", Length = "0x100")]
	[Token(Token = "0x600192D")]
	public void HashCore(Byte[] rgb, int ibStart, int cbSize) { }

	[Address(RVA = "0x11857E0", Offset = "0x11857E0", Length = "0xDC")]
	[Token(Token = "0x600192E")]
	public Byte[] HashFinal() { }

	[Address(RVA = "0x1185A84", Offset = "0x1185A84", Length = "0x6A0")]
	[Token(Token = "0x6001931")]
	private static void InitialiseBuff(UInt32[] buff, Byte[] input, uint inputOffset) { }

	[Address(RVA = "0x118515C", Offset = "0x118515C", Length = "0x88")]
	[Token(Token = "0x600192F")]
	public void Initialize() { }

	[Address(RVA = "0x11852E4", Offset = "0x11852E4", Length = "0x4FC")]
	[Token(Token = "0x6001930")]
	private void ProcessBlock(Byte[] inputBuffer, uint inputOffset) { }

	[Address(RVA = "0x11858BC", Offset = "0x11858BC", Length = "0x1C8")]
	[Token(Token = "0x6001933")]
	private void ProcessFinalBlock(Byte[] inputBuffer, int inputOffset, int inputCount) { }

}

