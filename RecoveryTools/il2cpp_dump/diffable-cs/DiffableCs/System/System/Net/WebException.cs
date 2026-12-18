namespace System.Net;

[Token(Token = "0x20001FF")]
public class WebException : InvalidOperationException, ISerializable
{
	[FieldOffset(Offset = "0x8C")]
	[Token(Token = "0x40007E0")]
	private WebExceptionStatus m_Status; //Field offset: 0x8C
	[FieldOffset(Offset = "0x90")]
	[Token(Token = "0x40007E1")]
	private WebResponse m_Response; //Field offset: 0x90
	[FieldOffset(Offset = "0x98")]
	[Token(Token = "0x40007E2")]
	private WebExceptionInternalStatus m_InternalStatus; //Field offset: 0x98

	[Token(Token = "0x170002C9")]
	public WebResponse Response
	{
		[Address(RVA = "0x1760024", Offset = "0x1760024", Length = "0x8")]
		[Token(Token = "0x6000D3C")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170002C8")]
	public WebExceptionStatus Status
	{
		[Address(RVA = "0x176001C", Offset = "0x176001C", Length = "0x8")]
		[Token(Token = "0x6000D3B")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x175FDE4", Offset = "0x175FDE4", Length = "0x10")]
	[Token(Token = "0x6000D2F")]
	public WebException() { }

	[Address(RVA = "0x1751A30", Offset = "0x1751A30", Length = "0x14")]
	[Token(Token = "0x6000D30")]
	public WebException(string message) { }

	[Address(RVA = "0x175C1FC", Offset = "0x175C1FC", Length = "0x10")]
	[Token(Token = "0x6000D31")]
	public WebException(string message, Exception innerException) { }

	[Address(RVA = "0x1752E70", Offset = "0x1752E70", Length = "0x14")]
	[Token(Token = "0x6000D32")]
	public WebException(string message, WebExceptionStatus status) { }

	[Address(RVA = "0x175FDF4", Offset = "0x175FDF4", Length = "0x1C")]
	[Token(Token = "0x6000D33")]
	internal WebException(string message, WebExceptionStatus status, WebExceptionInternalStatus internalStatus, Exception innerException) { }

	[Address(RVA = "0x175122C", Offset = "0x175122C", Length = "0x14")]
	[Token(Token = "0x6000D34")]
	public WebException(string message, Exception innerException, WebExceptionStatus status, WebResponse response) { }

	[Address(RVA = "0x175FE28", Offset = "0x175FE28", Length = "0xE0")]
	[Token(Token = "0x6000D35")]
	internal WebException(string message, string data, Exception innerException, WebExceptionStatus status, WebResponse response) { }

	[Address(RVA = "0x175FE10", Offset = "0x175FE10", Length = "0x18")]
	[Token(Token = "0x6000D36")]
	internal WebException(string message, Exception innerException, WebExceptionStatus status, WebResponse response, WebExceptionInternalStatus internalStatus) { }

	[Address(RVA = "0x175FF08", Offset = "0x175FF08", Length = "0xF0")]
	[Token(Token = "0x6000D37")]
	internal WebException(string message, string data, Exception innerException, WebExceptionStatus status, WebResponse response, WebExceptionInternalStatus internalStatus) { }

	[Address(RVA = "0x175FFF8", Offset = "0x175FFF8", Length = "0x10")]
	[Token(Token = "0x6000D38")]
	protected WebException(SerializationInfo serializationInfo, StreamingContext streamingContext) { }

	[Address(RVA = "0x1760024", Offset = "0x1760024", Length = "0x8")]
	[Token(Token = "0x6000D3C")]
	public WebResponse get_Response() { }

	[Address(RVA = "0x176001C", Offset = "0x176001C", Length = "0x8")]
	[Token(Token = "0x6000D3B")]
	public WebExceptionStatus get_Status() { }

	[Address(RVA = "0x1760014", Offset = "0x1760014", Length = "0x8")]
	[Token(Token = "0x6000D3A")]
	public virtual void GetObjectData(SerializationInfo serializationInfo, StreamingContext streamingContext) { }

	[Address(RVA = "0x1760008", Offset = "0x1760008", Length = "0xC")]
	[Token(Token = "0x6000D39")]
	private override void System.Runtime.Serialization.ISerializable.GetObjectData(SerializationInfo serializationInfo, StreamingContext streamingContext) { }

}

