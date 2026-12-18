namespace System.Reflection;

[Token(Token = "0x200049A")]
public sealed class AmbiguousMatchException : SystemException
{

	[Address(RVA = "0x11E35E8", Offset = "0x11E35E8", Length = "0x5C")]
	[Token(Token = "0x6002128")]
	public AmbiguousMatchException() { }

	[Address(RVA = "0x11E3644", Offset = "0x11E3644", Length = "0x24")]
	[Token(Token = "0x6002129")]
	public AmbiguousMatchException(string message) { }

	[Address(RVA = "0x11E3668", Offset = "0x11E3668", Length = "0x8")]
	[Token(Token = "0x600212A")]
	internal AmbiguousMatchException(SerializationInfo info, StreamingContext context) { }

}

