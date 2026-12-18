namespace System.Threading;

[ComVisible(True)]
[Token(Token = "0x2000206")]
public sealed class ThreadAbortException : SystemException
{

	[Address(RVA = "0x13016F0", Offset = "0x13016F0", Length = "0x7C")]
	[Token(Token = "0x6001247")]
	private ThreadAbortException() { }

	[Address(RVA = "0x130176C", Offset = "0x130176C", Length = "0x8")]
	[Token(Token = "0x6001248")]
	internal ThreadAbortException(SerializationInfo info, StreamingContext context) { }

}

