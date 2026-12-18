namespace System.Net;

[Token(Token = "0x200022E")]
internal sealed class FileWebStream : FileStream, ICloseEx
{
	[FieldOffset(Offset = "0x70")]
	[Token(Token = "0x40008D1")]
	private FileWebRequest m_request; //Field offset: 0x70

	[Address(RVA = "0x17728AC", Offset = "0x17728AC", Length = "0x9C")]
	[Token(Token = "0x6000E6B")]
	public FileWebStream(FileWebRequest request, string path, FileMode mode, FileAccess access, FileShare sharing) { }

	[Address(RVA = "0x1773510", Offset = "0x1773510", Length = "0xB4")]
	[Token(Token = "0x6000E6C")]
	public FileWebStream(FileWebRequest request, string path, FileMode mode, FileAccess access, FileShare sharing, int length, bool async) { }

	[Address(RVA = "0x17738B8", Offset = "0x17738B8", Length = "0xE0")]
	[Token(Token = "0x6000E71")]
	public virtual IAsyncResult BeginRead(Byte[] buffer, int offset, int size, AsyncCallback callback, object state) { }

	[Address(RVA = "0x1773A38", Offset = "0x1773A38", Length = "0xE0")]
	[Token(Token = "0x6000E73")]
	public virtual IAsyncResult BeginWrite(Byte[] buffer, int offset, int size, AsyncCallback callback, object state) { }

	[Address(RVA = "0x1773774", Offset = "0x1773774", Length = "0x7C")]
	[Token(Token = "0x6000E75")]
	private void CheckError() { }

	[Address(RVA = "0x17735C4", Offset = "0x17735C4", Length = "0xAC")]
	[Token(Token = "0x6000E6D")]
	protected virtual void Dispose(bool disposing) { }

	[Address(RVA = "0x1773998", Offset = "0x1773998", Length = "0xA0")]
	[Token(Token = "0x6000E72")]
	public virtual int EndRead(IAsyncResult ar) { }

	[Address(RVA = "0x1773B18", Offset = "0x1773B18", Length = "0xA0")]
	[Token(Token = "0x6000E74")]
	public virtual void EndWrite(IAsyncResult ar) { }

	[Address(RVA = "0x17736AC", Offset = "0x17736AC", Length = "0xC8")]
	[Token(Token = "0x6000E6F")]
	public virtual int Read(Byte[] buffer, int offset, int size) { }

	[Address(RVA = "0x1773670", Offset = "0x1773670", Length = "0x3C")]
	[Token(Token = "0x6000E6E")]
	private override void System.Net.ICloseEx.CloseEx(CloseExState closeState) { }

	[Address(RVA = "0x17737F0", Offset = "0x17737F0", Length = "0xC8")]
	[Token(Token = "0x6000E70")]
	public virtual void Write(Byte[] buffer, int offset, int size) { }

}

