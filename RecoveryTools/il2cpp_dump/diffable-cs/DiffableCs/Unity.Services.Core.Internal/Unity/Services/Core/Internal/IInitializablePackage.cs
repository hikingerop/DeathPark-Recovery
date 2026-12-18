namespace Unity.Services.Core.Internal;

[Token(Token = "0x2000028")]
public interface IInitializablePackage
{

	[Token(Token = "0x6000061")]
	public Task Initialize(CoreRegistry registry) { }

}

