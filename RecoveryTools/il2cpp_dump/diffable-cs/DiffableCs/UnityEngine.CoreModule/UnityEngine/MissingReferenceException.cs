namespace UnityEngine;

[Token(Token = "0x200018D")]
public class MissingReferenceException : Exception
{

	[Address(RVA = "0x1A35DA4", Offset = "0x1A35DA4", Length = "0x80")]
	[Token(Token = "0x6000AD4")]
	public MissingReferenceException() { }

	[Address(RVA = "0x1A33384", Offset = "0x1A33384", Length = "0x78")]
	[Token(Token = "0x6000AD5")]
	public MissingReferenceException(string message) { }

	[Address(RVA = "0x1A35E24", Offset = "0x1A35E24", Length = "0x80")]
	[Token(Token = "0x6000AD6")]
	protected MissingReferenceException(SerializationInfo info, StreamingContext context) { }

}

