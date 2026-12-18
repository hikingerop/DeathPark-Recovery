namespace System.Threading;

[ComVisible(True)]
[Token(Token = "0x2000207")]
public class ThreadInterruptedException : SystemException
{

	[Address(RVA = "0x1301774", Offset = "0x1301774", Length = "0x7C")]
	[Token(Token = "0x6001249")]
	public ThreadInterruptedException() { }

	[Address(RVA = "0x13017F0", Offset = "0x13017F0", Length = "0x8")]
	[Token(Token = "0x600124A")]
	protected ThreadInterruptedException(SerializationInfo info, StreamingContext context) { }

}

