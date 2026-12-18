namespace System.Reflection;

[Token(Token = "0x20004BA")]
public class InvalidFilterCriteriaException : ApplicationException
{

	[Address(RVA = "0x11E510C", Offset = "0x11E510C", Length = "0x60")]
	[Token(Token = "0x600217F")]
	public InvalidFilterCriteriaException() { }

	[Address(RVA = "0x11E516C", Offset = "0x11E516C", Length = "0x28")]
	[Token(Token = "0x6002180")]
	public InvalidFilterCriteriaException(string message) { }

	[Address(RVA = "0x11E5194", Offset = "0x11E5194", Length = "0x24")]
	[Token(Token = "0x6002181")]
	public InvalidFilterCriteriaException(string message, Exception inner) { }

	[Address(RVA = "0x11E51B8", Offset = "0x11E51B8", Length = "0x8")]
	[Token(Token = "0x6002182")]
	protected InvalidFilterCriteriaException(SerializationInfo info, StreamingContext context) { }

}

