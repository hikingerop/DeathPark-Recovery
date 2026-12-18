namespace System.Security.Cryptography;

[ComVisible(True)]
[Token(Token = "0x20002F1")]
public class SHA384Managed : SHA384
{
	[Token(Token = "0x4000C92")]
	private static readonly UInt64[] _K; //Field offset: 0x0
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000C8E")]
	private Byte[] _buffer; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000C8F")]
	private ulong _count; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000C90")]
	private UInt64[] _stateSHA384; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000C91")]
	private UInt64[] _W; //Field offset: 0x40

	[Address(RVA = "0x117A5EC", Offset = "0x117A5EC", Length = "0x184")]
	[Token(Token = "0x6001895")]
	private Byte[] _EndHash() { }

	[Address(RVA = "0x117A424", Offset = "0x117A424", Length = "0x1C4")]
	[Token(Token = "0x6001894")]
	private void _HashData(Byte[] partIn, int ibStart, int cbSize) { }

	[Address(RVA = "0x117AF30", Offset = "0x117AF30", Length = "0x94")]
	[Token(Token = "0x600189F")]
	private static SHA384Managed() { }

	[Address(RVA = "0x11713C0", Offset = "0x11713C0", Length = "0x128")]
	[Token(Token = "0x600188F")]
	public SHA384Managed() { }

	[Address(RVA = "0x117ADF0", Offset = "0x117ADF0", Length = "0x10")]
	[Token(Token = "0x6001898")]
	private static ulong Ch(ulong x, ulong y, ulong z) { }

	[Address(RVA = "0x117A420", Offset = "0x117A420", Length = "0x4")]
	[Token(Token = "0x6001891")]
	protected virtual void HashCore(Byte[] rgb, int ibStart, int cbSize) { }

	[Address(RVA = "0x117A5E8", Offset = "0x117A5E8", Length = "0x4")]
	[Token(Token = "0x6001892")]
	protected virtual Byte[] HashFinal() { }

	[Address(RVA = "0x117A3DC", Offset = "0x117A3DC", Length = "0x44")]
	[Token(Token = "0x6001890")]
	public virtual void Initialize() { }

	[Address(RVA = "0x117A2DC", Offset = "0x117A2DC", Length = "0x100")]
	[Token(Token = "0x6001893")]
	private void InitializeState() { }

	[Address(RVA = "0x117AE5C", Offset = "0x117AE5C", Length = "0x14")]
	[Token(Token = "0x6001899")]
	private static ulong Maj(ulong x, ulong y, ulong z) { }

	[Address(RVA = "0x117AE70", Offset = "0x117AE70", Length = "0x8")]
	[Token(Token = "0x6001897")]
	private static ulong RotateRight(ulong x, int n) { }

	[Address(RVA = "0x117ACEC", Offset = "0x117ACEC", Length = "0xA8")]
	[Token(Token = "0x600189E")]
	private static void SHA384Expand(UInt64* x) { }

	[Address(RVA = "0x117A770", Offset = "0x117A770", Length = "0x57C")]
	[Token(Token = "0x6001896")]
	private static void SHATransform(UInt64* expandedBuffer, UInt64* state, Byte* block) { }

	[Address(RVA = "0x117AE78", Offset = "0x117AE78", Length = "0x5C")]
	[Token(Token = "0x600189C")]
	private static ulong sigma_0(ulong x) { }

	[Address(RVA = "0x117AE00", Offset = "0x117AE00", Length = "0x5C")]
	[Token(Token = "0x600189A")]
	private static ulong Sigma_0(ulong x) { }

	[Address(RVA = "0x117AED4", Offset = "0x117AED4", Length = "0x5C")]
	[Token(Token = "0x600189D")]
	private static ulong sigma_1(ulong x) { }

	[Address(RVA = "0x117AD94", Offset = "0x117AD94", Length = "0x5C")]
	[Token(Token = "0x600189B")]
	private static ulong Sigma_1(ulong x) { }

}

