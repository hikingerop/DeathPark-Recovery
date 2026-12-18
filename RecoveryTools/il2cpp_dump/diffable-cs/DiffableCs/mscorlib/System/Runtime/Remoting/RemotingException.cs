namespace System.Runtime.Remoting;

[ComVisible(True)]
[Token(Token = "0x200032C")]
public class RemotingException : SystemException
{

	[Address(RVA = "0x1196918", Offset = "0x1196918", Length = "0x8")]
	[Token(Token = "0x6001A32")]
	public RemotingException() { }

	[Address(RVA = "0x118C1AC", Offset = "0x118C1AC", Length = "0x8")]
	[Token(Token = "0x6001A33")]
	public RemotingException(string message) { }

	[Address(RVA = "0x1196920", Offset = "0x1196920", Length = "0x8")]
	[Token(Token = "0x6001A34")]
	protected RemotingException(SerializationInfo info, StreamingContext context) { }

	[Address(RVA = "0x1193B64", Offset = "0x1193B64", Length = "0x8")]
	[Token(Token = "0x6001A35")]
	public RemotingException(string message, Exception InnerException) { }

}

