namespace System.Net;

[Token(Token = "0x200022F")]
public class FileWebResponse : WebResponse, ISerializable, ICloseEx
{
	[FieldOffset(Offset = "0x19")]
	[Token(Token = "0x40008D2")]
	private bool m_closed; //Field offset: 0x19
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40008D3")]
	private long m_contentLength; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40008D4")]
	private FileAccess m_fileAccess; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x40008D5")]
	private WebHeaderCollection m_headers; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x40008D6")]
	private Stream m_stream; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x40008D7")]
	private Uri m_uri; //Field offset: 0x40

	[Token(Token = "0x17000321")]
	public virtual WebHeaderCollection Headers
	{
		[Address(RVA = "0x1773F78", Offset = "0x1773F78", Length = "0x18")]
		[Token(Token = "0x6000E7A")]
		 get { } //Length: 24
	}

	[Token(Token = "0x17000322")]
	public virtual Uri ResponseUri
	{
		[Address(RVA = "0x1774004", Offset = "0x1774004", Length = "0x18")]
		[Token(Token = "0x6000E7B")]
		 get { } //Length: 24
	}

	[Address(RVA = "0x1772C80", Offset = "0x1772C80", Length = "0x2D0")]
	[Token(Token = "0x6000E76")]
	internal FileWebResponse(FileWebRequest request, Uri uri, FileAccess access, bool asyncHint) { }

	[Address(RVA = "0x1773BB8", Offset = "0x1773BB8", Length = "0x230")]
	[Obsolete("Serialization is obsoleted for this type. http://go.microsoft.com/fwlink/?linkid=14202")]
	[Token(Token = "0x6000E77")]
	protected FileWebResponse(SerializationInfo serializationInfo, StreamingContext streamingContext) { }

	[Address(RVA = "0x1773F90", Offset = "0x1773F90", Length = "0x74")]
	[Token(Token = "0x6000E7C")]
	private void CheckDisposed() { }

	[Address(RVA = "0x177401C", Offset = "0x177401C", Length = "0x98")]
	[Token(Token = "0x6000E7D")]
	public virtual void Close() { }

	[Address(RVA = "0x1773F78", Offset = "0x1773F78", Length = "0x18")]
	[Token(Token = "0x6000E7A")]
	public virtual WebHeaderCollection get_Headers() { }

	[Address(RVA = "0x1774004", Offset = "0x1774004", Length = "0x18")]
	[Token(Token = "0x6000E7B")]
	public virtual Uri get_ResponseUri() { }

	[Address(RVA = "0x1773DF4", Offset = "0x1773DF4", Length = "0x184")]
	[Token(Token = "0x6000E79")]
	protected virtual void GetObjectData(SerializationInfo serializationInfo, StreamingContext streamingContext) { }

	[Address(RVA = "0x1774214", Offset = "0x1774214", Length = "0x54")]
	[Token(Token = "0x6000E7F")]
	public virtual Stream GetResponseStream() { }

	[Address(RVA = "0x17740B4", Offset = "0x17740B4", Length = "0x160")]
	[Token(Token = "0x6000E7E")]
	private override void System.Net.ICloseEx.CloseEx(CloseExState closeState) { }

	[Address(RVA = "0x1773DE8", Offset = "0x1773DE8", Length = "0xC")]
	[Token(Token = "0x6000E78")]
	private override void System.Runtime.Serialization.ISerializable.GetObjectData(SerializationInfo serializationInfo, StreamingContext streamingContext) { }

}

