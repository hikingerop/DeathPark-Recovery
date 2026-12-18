namespace Internal.Runtime.Augments;

[Token(Token = "0x2000062")]
internal class ReflectionExecutionDomainCallbacks
{

	[Address(RVA = "0x11414D0", Offset = "0x11414D0", Length = "0x8")]
	[Token(Token = "0x60001FD")]
	public ReflectionExecutionDomainCallbacks() { }

	[Address(RVA = "0x11414D8", Offset = "0x11414D8", Length = "0x54")]
	[Token(Token = "0x60001FC")]
	internal Exception CreateMissingMetadataException(Type attributeType) { }

}

