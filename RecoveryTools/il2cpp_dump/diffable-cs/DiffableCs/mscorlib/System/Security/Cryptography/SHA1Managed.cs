namespace System.Security.Cryptography;

[ComVisible(True)]
[Token(Token = "0x20002ED")]
public class SHA1Managed : SHA1
{
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000C85")]
	private Byte[] _buffer; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000C86")]
	private long _count; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000C87")]
	private UInt32[] _stateSHA1; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000C88")]
	private UInt32[] _expandedBuffer; //Field offset: 0x40

	[Address(RVA = "0x1178F98", Offset = "0x1178F98", Length = "0x184")]
	[Token(Token = "0x6001877")]
	private Byte[] _EndHash() { }

	[Address(RVA = "0x1178E14", Offset = "0x1178E14", Length = "0x180")]
	[Token(Token = "0x6001876")]
	private void _HashData(Byte[] partIn, int ibStart, int cbSize) { }

	[Address(RVA = "0x1170F9C", Offset = "0x1170F9C", Length = "0x128")]
	[Token(Token = "0x6001871")]
	public SHA1Managed() { }

	[Address(RVA = "0x1178E10", Offset = "0x1178E10", Length = "0x4")]
	[Token(Token = "0x6001873")]
	protected virtual void HashCore(Byte[] rgb, int ibStart, int cbSize) { }

	[Address(RVA = "0x1178F94", Offset = "0x1178F94", Length = "0x4")]
	[Token(Token = "0x6001874")]
	protected virtual Byte[] HashFinal() { }

	[Address(RVA = "0x1178DCC", Offset = "0x1178DCC", Length = "0x44")]
	[Token(Token = "0x6001872")]
	public virtual void Initialize() { }

	[Address(RVA = "0x1178D48", Offset = "0x1178D48", Length = "0x84")]
	[Token(Token = "0x6001875")]
	private void InitializeState() { }

	[Address(RVA = "0x11794FC", Offset = "0x11794FC", Length = "0x3C")]
	[Token(Token = "0x6001879")]
	private static void SHAExpand(UInt32* x) { }

	[Address(RVA = "0x117911C", Offset = "0x117911C", Length = "0x3E0")]
	[Token(Token = "0x6001878")]
	private static void SHATransform(UInt32* expandedBuffer, UInt32* state, Byte* block) { }

}

