namespace System.Security.Cryptography;

[ComVisible(True)]
[Token(Token = "0x20002D4")]
public abstract class HMAC : KeyedHashAlgorithm
{
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000C3D")]
	private int blockSizeValue; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000C3E")]
	internal string m_hashName; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000C3F")]
	internal HashAlgorithm m_hash1; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x4000C40")]
	internal HashAlgorithm m_hash2; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4000C41")]
	private Byte[] m_inner; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x4000C42")]
	private Byte[] m_outer; //Field offset: 0x58
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x4000C43")]
	private bool m_hashing; //Field offset: 0x60

	[Token(Token = "0x1700026E")]
	protected int BlockSizeValue
	{
		[Address(RVA = "0x117048C", Offset = "0x117048C", Length = "0x8")]
		[Token(Token = "0x60017E2")]
		 get { } //Length: 8
		[Address(RVA = "0x1170494", Offset = "0x1170494", Length = "0x8")]
		[Token(Token = "0x60017E3")]
		 set { } //Length: 8
	}

	[Token(Token = "0x1700026F")]
	public virtual Byte[] Key
	{
		[Address(RVA = "0x11706D8", Offset = "0x11706D8", Length = "0x78")]
		[Token(Token = "0x60017E6")]
		 get { } //Length: 120
		[Address(RVA = "0x1170750", Offset = "0x1170750", Length = "0x64")]
		[Token(Token = "0x60017E7")]
		 set { } //Length: 100
	}

	[Address(RVA = "0x1170BE8", Offset = "0x1170BE8", Length = "0x10")]
	[Token(Token = "0x60017ED")]
	protected HMAC() { }

	[Address(RVA = "0x11707B4", Offset = "0x11707B4", Length = "0x68")]
	[Token(Token = "0x60017E8")]
	public static HMAC Create() { }

	[Address(RVA = "0x1170A58", Offset = "0x1170A58", Length = "0x148")]
	[Token(Token = "0x60017EC")]
	protected virtual void Dispose(bool disposing) { }

	[Address(RVA = "0x117048C", Offset = "0x117048C", Length = "0x8")]
	[Token(Token = "0x60017E2")]
	protected int get_BlockSizeValue() { }

	[Address(RVA = "0x11706D8", Offset = "0x11706D8", Length = "0x78")]
	[Token(Token = "0x60017E6")]
	public virtual Byte[] get_Key() { }

	[Address(RVA = "0x117088C", Offset = "0x117088C", Length = "0x88")]
	[Token(Token = "0x60017EA")]
	protected virtual void HashCore(Byte[] rgb, int ib, int cb) { }

	[Address(RVA = "0x1170914", Offset = "0x1170914", Length = "0x144")]
	[Token(Token = "0x60017EB")]
	protected virtual Byte[] HashFinal() { }

	[Address(RVA = "0x1170844", Offset = "0x1170844", Length = "0x48")]
	[Token(Token = "0x60017E9")]
	public virtual void Initialize() { }

	[Address(RVA = "0x1170608", Offset = "0x1170608", Length = "0xD0")]
	[Token(Token = "0x60017E5")]
	internal void InitializeKey(Byte[] key) { }

	[Address(RVA = "0x1170494", Offset = "0x1170494", Length = "0x8")]
	[Token(Token = "0x60017E3")]
	protected void set_BlockSizeValue(int value) { }

	[Address(RVA = "0x1170750", Offset = "0x1170750", Length = "0x64")]
	[Token(Token = "0x60017E7")]
	public virtual void set_Key(Byte[] value) { }

	[Address(RVA = "0x117049C", Offset = "0x117049C", Length = "0x16C")]
	[Token(Token = "0x60017E4")]
	private void UpdateIOPadBuffers() { }

}

