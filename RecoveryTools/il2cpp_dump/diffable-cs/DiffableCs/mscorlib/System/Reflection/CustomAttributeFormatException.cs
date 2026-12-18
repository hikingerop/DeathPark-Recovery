namespace System.Reflection;

[Token(Token = "0x20004AE")]
public class CustomAttributeFormatException : FormatException
{

	[Address(RVA = "0x11E3A74", Offset = "0x11E3A74", Length = "0x60")]
	[Token(Token = "0x6002148")]
	public CustomAttributeFormatException() { }

	[Address(RVA = "0x11E3AD4", Offset = "0x11E3AD4", Length = "0x28")]
	[Token(Token = "0x6002149")]
	public CustomAttributeFormatException(string message) { }

	[Address(RVA = "0x11E3AFC", Offset = "0x11E3AFC", Length = "0x24")]
	[Token(Token = "0x600214A")]
	public CustomAttributeFormatException(string message, Exception inner) { }

	[Address(RVA = "0x11E3B20", Offset = "0x11E3B20", Length = "0x8")]
	[Token(Token = "0x600214B")]
	protected CustomAttributeFormatException(SerializationInfo info, StreamingContext context) { }

}

