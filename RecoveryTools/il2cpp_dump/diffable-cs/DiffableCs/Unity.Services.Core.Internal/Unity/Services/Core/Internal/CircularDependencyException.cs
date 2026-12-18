namespace Unity.Services.Core.Internal;

[Token(Token = "0x2000014")]
public class CircularDependencyException : ServicesInitializationException
{

	[Address(RVA = "0x199B784", Offset = "0x199B784", Length = "0x8")]
	[Token(Token = "0x6000011")]
	public CircularDependencyException() { }

}

