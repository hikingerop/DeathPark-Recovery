namespace Unity.Services.Core.Internal;

[Token(Token = "0x2000026")]
internal class DependencyTreePackageHashException : HashException
{

	[Address(RVA = "0x199FA88", Offset = "0x199FA88", Length = "0x4")]
	[Token(Token = "0x600005E")]
	public DependencyTreePackageHashException(int hash, string message) { }

	[Address(RVA = "0x199F990", Offset = "0x199F990", Length = "0x4")]
	[Token(Token = "0x600005F")]
	public DependencyTreePackageHashException(int hash, string message, Exception inner) { }

}

