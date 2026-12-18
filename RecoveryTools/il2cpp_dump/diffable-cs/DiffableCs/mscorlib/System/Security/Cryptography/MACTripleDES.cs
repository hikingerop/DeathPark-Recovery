namespace System.Security.Cryptography;

[ComVisible(True)]
[Token(Token = "0x20002DD")]
public class MACTripleDES : KeyedHashAlgorithm
{
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000C47")]
	private ICryptoTransform m_encryptor; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000C48")]
	private CryptoStream _cs; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000C49")]
	private TailStream _ts; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x4000C4A")]
	private int m_bytesPerBlock; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4000C4B")]
	private TripleDES des; //Field offset: 0x50

	[Address(RVA = "0x117178C", Offset = "0x117178C", Length = "0x130")]
	[Token(Token = "0x6001806")]
	public MACTripleDES() { }

	[Address(RVA = "0x1171C70", Offset = "0x1171C70", Length = "0xE8")]
	[Token(Token = "0x600180A")]
	protected virtual void Dispose(bool disposing) { }

	[Address(RVA = "0x11718C4", Offset = "0x11718C4", Length = "0x160")]
	[Token(Token = "0x6001808")]
	protected virtual void HashCore(Byte[] rgbData, int ibStart, int cbSize) { }

	[Address(RVA = "0x1171AB4", Offset = "0x1171AB4", Length = "0x144")]
	[Token(Token = "0x6001809")]
	protected virtual Byte[] HashFinal() { }

	[Address(RVA = "0x11718BC", Offset = "0x11718BC", Length = "0x8")]
	[Token(Token = "0x6001807")]
	public virtual void Initialize() { }

}

