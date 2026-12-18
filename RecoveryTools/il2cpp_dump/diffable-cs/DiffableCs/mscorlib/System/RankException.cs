namespace System;

[Token(Token = "0x20000FD")]
public class RankException : SystemException
{

	[Address(RVA = "0x12A909C", Offset = "0x12A909C", Length = "0x58")]
	[Token(Token = "0x6000916")]
	public RankException() { }

	[Address(RVA = "0x12A90F4", Offset = "0x12A90F4", Length = "0x20")]
	[Token(Token = "0x6000917")]
	public RankException(string message) { }

	[Address(RVA = "0x12A9114", Offset = "0x12A9114", Length = "0x4")]
	[Token(Token = "0x6000918")]
	protected RankException(SerializationInfo info, StreamingContext context) { }

}

