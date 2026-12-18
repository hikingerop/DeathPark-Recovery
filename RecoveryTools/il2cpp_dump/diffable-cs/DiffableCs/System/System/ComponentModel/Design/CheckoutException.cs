namespace System.ComponentModel.Design;

[Token(Token = "0x200016F")]
public class CheckoutException : ExternalException
{
	[Token(Token = "0x4000594")]
	public static readonly CheckoutException Canceled; //Field offset: 0x0

	[Address(RVA = "0x17417AC", Offset = "0x17417AC", Length = "0x7C")]
	[Token(Token = "0x60008FB")]
	private static CheckoutException() { }

	[Address(RVA = "0x1741794", Offset = "0x1741794", Length = "0x8")]
	[Token(Token = "0x60008F8")]
	public CheckoutException() { }

	[Address(RVA = "0x174179C", Offset = "0x174179C", Length = "0x8")]
	[Token(Token = "0x60008F9")]
	public CheckoutException(string message, int errorCode) { }

	[Address(RVA = "0x17417A4", Offset = "0x17417A4", Length = "0x8")]
	[Token(Token = "0x60008FA")]
	protected CheckoutException(SerializationInfo info, StreamingContext context) { }

}

