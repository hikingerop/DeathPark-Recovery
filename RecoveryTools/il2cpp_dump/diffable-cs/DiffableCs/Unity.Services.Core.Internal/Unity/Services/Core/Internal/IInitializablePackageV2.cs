namespace Unity.Services.Core.Internal;

[Token(Token = "0x2000029")]
public interface IInitializablePackageV2 : IInitializablePackage
{

	[Token(Token = "0x6000062")]
	public Task InitializeInstanceAsync(CoreRegistry registry) { }

}

