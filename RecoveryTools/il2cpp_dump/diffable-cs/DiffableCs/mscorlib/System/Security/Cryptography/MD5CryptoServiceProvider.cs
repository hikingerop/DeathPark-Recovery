namespace System.Security.Cryptography;

[ComVisible(True)]
[Token(Token = "0x2000302")]
public sealed class MD5CryptoServiceProvider : MD5
{
	[Token(Token = "0x4000CC4")]
	private static readonly UInt32[] K; //Field offset: 0x0
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000CBF")]
	private UInt32[] _H; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000CC0")]
	private UInt32[] buff; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000CC1")]
	private ulong count; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000CC2")]
	private Byte[] _ProcessingBuffer; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x4000CC3")]
	private int _ProcessingBufferCount; //Field offset: 0x48

	[Address(RVA = "0x1183A88", Offset = "0x1183A88", Length = "0x94")]
	[Token(Token = "0x6001918")]
	private static MD5CryptoServiceProvider() { }

	[Address(RVA = "0x118027C", Offset = "0x118027C", Length = "0xB4")]
	[Token(Token = "0x600190F")]
	public MD5CryptoServiceProvider() { }

	[Address(RVA = "0x1183998", Offset = "0x1183998", Length = "0xF0")]
	[Token(Token = "0x6001917")]
	internal void AddLength(ulong length, Byte[] buffer, int position) { }

	[Address(RVA = "0x11828B4", Offset = "0x11828B4", Length = "0x70")]
	[Token(Token = "0x6001911")]
	protected virtual void Dispose(bool disposing) { }

	[Address(RVA = "0x1182824", Offset = "0x1182824", Length = "0x90")]
	[Token(Token = "0x6001910")]
	protected virtual void Finalize() { }

	[Address(RVA = "0x1182924", Offset = "0x1182924", Length = "0x100")]
	[Token(Token = "0x6001912")]
	protected virtual void HashCore(Byte[] rgb, int ibStart, int cbSize) { }

	[Address(RVA = "0x1183694", Offset = "0x1183694", Length = "0xD8")]
	[Token(Token = "0x6001913")]
	protected virtual Byte[] HashFinal() { }

	[Address(RVA = "0x1183924", Offset = "0x1183924", Length = "0x74")]
	[Token(Token = "0x6001914")]
	public virtual void Initialize() { }

	[Address(RVA = "0x1182A24", Offset = "0x1182A24", Length = "0xC70")]
	[Token(Token = "0x6001915")]
	private void ProcessBlock(Byte[] inputBuffer, int inputOffset) { }

	[Address(RVA = "0x118376C", Offset = "0x118376C", Length = "0x1B8")]
	[Token(Token = "0x6001916")]
	private void ProcessFinalBlock(Byte[] inputBuffer, int inputOffset, int inputCount) { }

}

