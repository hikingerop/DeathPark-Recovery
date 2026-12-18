namespace Unity.Services.Core;

[Token(Token = "0x2000006")]
internal class UnityProjectNotLinkedException : ServicesInitializationException
{

	[Address(RVA = "0x1999BE0", Offset = "0x1999BE0", Length = "0x4")]
	[Token(Token = "0x600000A")]
	public UnityProjectNotLinkedException(string message) { }

}

