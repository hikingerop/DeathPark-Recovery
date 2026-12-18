namespace System.Security.Cryptography;

[ComVisible(True)]
[Token(Token = "0x20002E8")]
public class RIPEMD160Managed : RIPEMD160
{
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000C72")]
	private Byte[] _buffer; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000C73")]
	private long _count; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000C74")]
	private UInt32[] _stateMD160; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000C75")]
	private UInt32[] _blockDWords; //Field offset: 0x40

	[Address(RVA = "0x117600C", Offset = "0x117600C", Length = "0x184")]
	[Token(Token = "0x6001850")]
	private Byte[] _EndHash() { }

	[Address(RVA = "0x1175E88", Offset = "0x1175E88", Length = "0x180")]
	[Token(Token = "0x600184F")]
	private void _HashData(Byte[] partIn, int ibStart, int cbSize) { }

	[Address(RVA = "0x1170DB8", Offset = "0x1170DB8", Length = "0x128")]
	[Token(Token = "0x600184A")]
	public RIPEMD160Managed() { }

	[Address(RVA = "0x1177810", Offset = "0x1177810", Length = "0xC")]
	[Token(Token = "0x6001852")]
	private static uint F(uint x, uint y, uint z) { }

	[Address(RVA = "0x117781C", Offset = "0x117781C", Length = "0x10")]
	[Token(Token = "0x6001853")]
	private static uint G(uint x, uint y, uint z) { }

	[Address(RVA = "0x117782C", Offset = "0x117782C", Length = "0xC")]
	[Token(Token = "0x6001854")]
	private static uint H(uint x, uint y, uint z) { }

	[Address(RVA = "0x1175E84", Offset = "0x1175E84", Length = "0x4")]
	[Token(Token = "0x600184C")]
	protected virtual void HashCore(Byte[] rgb, int ibStart, int cbSize) { }

	[Address(RVA = "0x1176008", Offset = "0x1176008", Length = "0x4")]
	[Token(Token = "0x600184D")]
	protected virtual Byte[] HashFinal() { }

	[Address(RVA = "0x1177838", Offset = "0x1177838", Length = "0x10")]
	[Token(Token = "0x6001855")]
	private static uint I(uint x, uint y, uint z) { }

	[Address(RVA = "0x1175E40", Offset = "0x1175E40", Length = "0x44")]
	[Token(Token = "0x600184B")]
	public virtual void Initialize() { }

	[Address(RVA = "0x1175DBC", Offset = "0x1175DBC", Length = "0x84")]
	[Token(Token = "0x600184E")]
	private void InitializeState() { }

	[Address(RVA = "0x1177848", Offset = "0x1177848", Length = "0xC")]
	[Token(Token = "0x6001856")]
	private static uint J(uint x, uint y, uint z) { }

	[Address(RVA = "0x1176190", Offset = "0x1176190", Length = "0x1680")]
	[Token(Token = "0x6001851")]
	private static void MDTransform(UInt32* blockDWords, UInt32* state, Byte* block) { }

}

