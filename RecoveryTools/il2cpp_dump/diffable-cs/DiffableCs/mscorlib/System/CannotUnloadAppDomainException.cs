namespace System;

[Token(Token = "0x200013B")]
public class CannotUnloadAppDomainException : SystemException
{

	[Address(RVA = "0x12B8E84", Offset = "0x12B8E84", Length = "0x58")]
	[Token(Token = "0x6000BFE")]
	public CannotUnloadAppDomainException() { }

	[Address(RVA = "0x12B8EDC", Offset = "0x12B8EDC", Length = "0x20")]
	[Token(Token = "0x6000BFF")]
	public CannotUnloadAppDomainException(string message) { }

	[Address(RVA = "0x12B8EFC", Offset = "0x12B8EFC", Length = "0x4")]
	[Token(Token = "0x6000C00")]
	protected CannotUnloadAppDomainException(SerializationInfo info, StreamingContext context) { }

}

