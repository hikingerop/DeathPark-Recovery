namespace System;

[Token(Token = "0x20000F4")]
public class ObjectDisposedException : InvalidOperationException
{
	[FieldOffset(Offset = "0x90")]
	[Token(Token = "0x4000382")]
	private string _objectName; //Field offset: 0x90

	[Token(Token = "0x17000092")]
	public virtual string Message
	{
		[Address(RVA = "0x12A6CAC", Offset = "0x12A6CAC", Length = "0xB4")]
		[Token(Token = "0x60008DF")]
		 get { } //Length: 180
	}

	[Token(Token = "0x17000093")]
	public string ObjectName
	{
		[Address(RVA = "0x12A6C54", Offset = "0x12A6C54", Length = "0x24")]
		[Token(Token = "0x60008E0")]
		 get { } //Length: 36
	}

	[Address(RVA = "0x12A6A0C", Offset = "0x12A6A0C", Length = "0x60")]
	[Token(Token = "0x60008DA")]
	private ObjectDisposedException() { }

	[Address(RVA = "0x12A6AA4", Offset = "0x12A6AA4", Length = "0x6C")]
	[Token(Token = "0x60008DB")]
	public ObjectDisposedException(string objectName) { }

	[Address(RVA = "0x12A6A6C", Offset = "0x12A6A6C", Length = "0x38")]
	[Token(Token = "0x60008DC")]
	public ObjectDisposedException(string objectName, string message) { }

	[Address(RVA = "0x12A6B10", Offset = "0x12A6B10", Length = "0x88")]
	[Token(Token = "0x60008DD")]
	protected ObjectDisposedException(SerializationInfo info, StreamingContext context) { }

	[Address(RVA = "0x12A6CAC", Offset = "0x12A6CAC", Length = "0xB4")]
	[Token(Token = "0x60008DF")]
	public virtual string get_Message() { }

	[Address(RVA = "0x12A6C54", Offset = "0x12A6C54", Length = "0x24")]
	[Token(Token = "0x60008E0")]
	public string get_ObjectName() { }

	[Address(RVA = "0x12A6B98", Offset = "0x12A6B98", Length = "0xBC")]
	[Token(Token = "0x60008DE")]
	public virtual void GetObjectData(SerializationInfo info, StreamingContext context) { }

}

