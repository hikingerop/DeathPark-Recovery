namespace System.Security.Cryptography;

[ComVisible(True)]
[Token(Token = "0x20002EF")]
public class SHA256Managed : SHA256
{
	[Token(Token = "0x4000C8D")]
	private static readonly UInt32[] _K; //Field offset: 0x0
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000C89")]
	private Byte[] _buffer; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000C8A")]
	private long _count; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000C8B")]
	private UInt32[] _stateSHA256; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000C8C")]
	private UInt32[] _W; //Field offset: 0x40

	[Address(RVA = "0x117987C", Offset = "0x117987C", Length = "0x184")]
	[Token(Token = "0x6001882")]
	private Byte[] _EndHash() { }

	[Address(RVA = "0x11796B0", Offset = "0x11796B0", Length = "0x1C8")]
	[Token(Token = "0x6001881")]
	private void _HashData(Byte[] partIn, int ibStart, int cbSize) { }

	[Address(RVA = "0x117A1D8", Offset = "0x117A1D8", Length = "0x94")]
	[Token(Token = "0x600188C")]
	private static SHA256Managed() { }

	[Address(RVA = "0x117119C", Offset = "0x117119C", Length = "0x128")]
	[Token(Token = "0x600187C")]
	public SHA256Managed() { }

	[Address(RVA = "0x117A098", Offset = "0x117A098", Length = "0x10")]
	[Token(Token = "0x6001885")]
	private static uint Ch(uint x, uint y, uint z) { }

	[Address(RVA = "0x11796AC", Offset = "0x11796AC", Length = "0x4")]
	[Token(Token = "0x600187E")]
	protected virtual void HashCore(Byte[] rgb, int ibStart, int cbSize) { }

	[Address(RVA = "0x1179878", Offset = "0x1179878", Length = "0x4")]
	[Token(Token = "0x600187F")]
	protected virtual Byte[] HashFinal() { }

	[Address(RVA = "0x1179668", Offset = "0x1179668", Length = "0x44")]
	[Token(Token = "0x600187D")]
	public virtual void Initialize() { }

	[Address(RVA = "0x11795A8", Offset = "0x11795A8", Length = "0xC0")]
	[Token(Token = "0x6001880")]
	private void InitializeState() { }

	[Address(RVA = "0x117A104", Offset = "0x117A104", Length = "0x14")]
	[Token(Token = "0x6001886")]
	private static uint Maj(uint x, uint y, uint z) { }

	[Address(RVA = "0x117A118", Offset = "0x117A118", Length = "0x8")]
	[Token(Token = "0x6001884")]
	private static uint RotateRight(uint x, int n) { }

	[Address(RVA = "0x1179F94", Offset = "0x1179F94", Length = "0xA8")]
	[Token(Token = "0x600188B")]
	private static void SHA256Expand(UInt32* x) { }

	[Address(RVA = "0x1179A00", Offset = "0x1179A00", Length = "0x594")]
	[Token(Token = "0x6001883")]
	private static void SHATransform(UInt32* expandedBuffer, UInt32* state, Byte* block) { }

	[Address(RVA = "0x117A120", Offset = "0x117A120", Length = "0x5C")]
	[Token(Token = "0x6001887")]
	private static uint sigma_0(uint x) { }

	[Address(RVA = "0x117A0A8", Offset = "0x117A0A8", Length = "0x5C")]
	[Token(Token = "0x6001889")]
	private static uint Sigma_0(uint x) { }

	[Address(RVA = "0x117A17C", Offset = "0x117A17C", Length = "0x5C")]
	[Token(Token = "0x6001888")]
	private static uint sigma_1(uint x) { }

	[Address(RVA = "0x117A03C", Offset = "0x117A03C", Length = "0x5C")]
	[Token(Token = "0x600188A")]
	private static uint Sigma_1(uint x) { }

}

