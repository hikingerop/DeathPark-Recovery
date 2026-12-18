namespace System.Security.Cryptography;

[ComVisible(True)]
[Token(Token = "0x2000308")]
public sealed class SHA1CryptoServiceProvider : SHA1
{
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000CD5")]
	private SHA1Internal sha; //Field offset: 0x28

	[Address(RVA = "0x1180340", Offset = "0x1180340", Length = "0x60")]
	[Token(Token = "0x6001935")]
	public SHA1CryptoServiceProvider() { }

	[Address(RVA = "0x1186428", Offset = "0x1186428", Length = "0x8")]
	[Token(Token = "0x6001937")]
	protected virtual void Dispose(bool disposing) { }

	[Address(RVA = "0x1186398", Offset = "0x1186398", Length = "0x90")]
	[Token(Token = "0x6001936")]
	protected virtual void Finalize() { }

	[Address(RVA = "0x1186430", Offset = "0x1186430", Length = "0x20")]
	[Token(Token = "0x6001938")]
	protected virtual void HashCore(Byte[] rgb, int ibStart, int cbSize) { }

	[Address(RVA = "0x1186450", Offset = "0x1186450", Length = "0x1C")]
	[Token(Token = "0x6001939")]
	protected virtual Byte[] HashFinal() { }

	[Address(RVA = "0x118646C", Offset = "0x118646C", Length = "0x14")]
	[Token(Token = "0x600193A")]
	public virtual void Initialize() { }

}

