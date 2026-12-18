namespace System.Security.Cryptography;

[ComVisible(True)]
[Token(Token = "0x20002F3")]
public class SHA512Managed : SHA512
{
	[Token(Token = "0x4000C97")]
	private static readonly UInt64[] _K; //Field offset: 0x0
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000C93")]
	private Byte[] _buffer; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000C94")]
	private ulong _count; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000C95")]
	private UInt64[] _stateSHA512; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000C96")]
	private UInt64[] _W; //Field offset: 0x40

	[Address(RVA = "0x117B420", Offset = "0x117B420", Length = "0x180")]
	[Token(Token = "0x60018A8")]
	private Byte[] _EndHash() { }

	[Address(RVA = "0x117B258", Offset = "0x117B258", Length = "0x1C4")]
	[Token(Token = "0x60018A7")]
	private void _HashData(Byte[] partIn, int ibStart, int cbSize) { }

	[Address(RVA = "0x117BF94", Offset = "0x117BF94", Length = "0x94")]
	[Token(Token = "0x60018B2")]
	private static SHA512Managed() { }

	[Address(RVA = "0x117B034", Offset = "0x117B034", Length = "0xD4")]
	[Token(Token = "0x60018A2")]
	public SHA512Managed() { }

	[Address(RVA = "0x117BE54", Offset = "0x117BE54", Length = "0x10")]
	[Token(Token = "0x60018AB")]
	private static ulong Ch(ulong x, ulong y, ulong z) { }

	[Address(RVA = "0x117B254", Offset = "0x117B254", Length = "0x4")]
	[Token(Token = "0x60018A4")]
	protected virtual void HashCore(Byte[] rgb, int ibStart, int cbSize) { }

	[Address(RVA = "0x117B41C", Offset = "0x117B41C", Length = "0x4")]
	[Token(Token = "0x60018A5")]
	protected virtual Byte[] HashFinal() { }

	[Address(RVA = "0x117B210", Offset = "0x117B210", Length = "0x44")]
	[Token(Token = "0x60018A3")]
	public virtual void Initialize() { }

	[Address(RVA = "0x117B110", Offset = "0x117B110", Length = "0x100")]
	[Token(Token = "0x60018A6")]
	private void InitializeState() { }

	[Address(RVA = "0x117BEC0", Offset = "0x117BEC0", Length = "0x14")]
	[Token(Token = "0x60018AC")]
	private static ulong Maj(ulong x, ulong y, ulong z) { }

	[Address(RVA = "0x117BED4", Offset = "0x117BED4", Length = "0x8")]
	[Token(Token = "0x60018AA")]
	private static ulong RotateRight(ulong x, int n) { }

	[Address(RVA = "0x117BD50", Offset = "0x117BD50", Length = "0xA8")]
	[Token(Token = "0x60018B1")]
	private static void SHA512Expand(UInt64* x) { }

	[Address(RVA = "0x117B5A0", Offset = "0x117B5A0", Length = "0x578")]
	[Token(Token = "0x60018A9")]
	private static void SHATransform(UInt64* expandedBuffer, UInt64* state, Byte* block) { }

	[Address(RVA = "0x117BEDC", Offset = "0x117BEDC", Length = "0x5C")]
	[Token(Token = "0x60018AF")]
	private static ulong sigma_0(ulong x) { }

	[Address(RVA = "0x117BE64", Offset = "0x117BE64", Length = "0x5C")]
	[Token(Token = "0x60018AD")]
	private static ulong Sigma_0(ulong x) { }

	[Address(RVA = "0x117BF38", Offset = "0x117BF38", Length = "0x5C")]
	[Token(Token = "0x60018B0")]
	private static ulong sigma_1(ulong x) { }

	[Address(RVA = "0x117BDF8", Offset = "0x117BDF8", Length = "0x5C")]
	[Token(Token = "0x60018AE")]
	private static ulong Sigma_1(ulong x) { }

}

