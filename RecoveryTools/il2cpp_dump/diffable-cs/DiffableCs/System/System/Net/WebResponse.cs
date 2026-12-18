namespace System.Net;

[Token(Token = "0x200020A")]
public abstract class WebResponse : MarshalByRefObject, ISerializable, IDisposable
{
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400082C")]
	private bool m_IsFromCache; //Field offset: 0x18

	[Token(Token = "0x170002DD")]
	public override WebHeaderCollection Headers
	{
		[Address(RVA = "0x17646E8", Offset = "0x17646E8", Length = "0x28")]
		[Token(Token = "0x6000D96")]
		 get { } //Length: 40
	}

	[Token(Token = "0x170002DB")]
	public override bool IsFromCache
	{
		[Address(RVA = "0x1764690", Offset = "0x1764690", Length = "0x8")]
		[Token(Token = "0x6000D93")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170002DC")]
	public override Uri ResponseUri
	{
		[Address(RVA = "0x17646C0", Offset = "0x17646C0", Length = "0x28")]
		[Token(Token = "0x6000D95")]
		 get { } //Length: 40
	}

	[Address(RVA = "0x1764574", Offset = "0x1764574", Length = "0x8")]
	[Token(Token = "0x6000D8C")]
	protected WebResponse() { }

	[Address(RVA = "0x176457C", Offset = "0x176457C", Length = "0x8")]
	[Token(Token = "0x6000D8D")]
	protected WebResponse(SerializationInfo serializationInfo, StreamingContext streamingContext) { }

	[Address(RVA = "0x1764594", Offset = "0x1764594", Length = "0x4")]
	[Token(Token = "0x6000D90")]
	public override void Close() { }

	[Address(RVA = "0x1764598", Offset = "0x1764598", Length = "0x6C")]
	[Token(Token = "0x6000D91")]
	public override void Dispose() { }

	[Address(RVA = "0x1764604", Offset = "0x1764604", Length = "0x8C")]
	[Token(Token = "0x6000D92")]
	protected override void Dispose(bool disposing) { }

	[Address(RVA = "0x17646E8", Offset = "0x17646E8", Length = "0x28")]
	[Token(Token = "0x6000D96")]
	public override WebHeaderCollection get_Headers() { }

	[Address(RVA = "0x1764690", Offset = "0x1764690", Length = "0x8")]
	[Token(Token = "0x6000D93")]
	public override bool get_IsFromCache() { }

	[Address(RVA = "0x17646C0", Offset = "0x17646C0", Length = "0x28")]
	[Token(Token = "0x6000D95")]
	public override Uri get_ResponseUri() { }

	[Address(RVA = "0x1764590", Offset = "0x1764590", Length = "0x4")]
	[Token(Token = "0x6000D8F")]
	protected override void GetObjectData(SerializationInfo serializationInfo, StreamingContext streamingContext) { }

	[Address(RVA = "0x1764698", Offset = "0x1764698", Length = "0x28")]
	[Token(Token = "0x6000D94")]
	public override Stream GetResponseStream() { }

	[Address(RVA = "0x1764584", Offset = "0x1764584", Length = "0xC")]
	[Token(Token = "0x6000D8E")]
	private override void System.Runtime.Serialization.ISerializable.GetObjectData(SerializationInfo serializationInfo, StreamingContext streamingContext) { }

}

