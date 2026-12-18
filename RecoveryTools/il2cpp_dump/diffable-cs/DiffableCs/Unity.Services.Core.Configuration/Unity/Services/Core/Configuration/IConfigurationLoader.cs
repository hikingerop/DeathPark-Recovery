namespace Unity.Services.Core.Configuration;

[Token(Token = "0x2000007")]
internal interface IConfigurationLoader
{

	[Token(Token = "0x6000010")]
	public Task<SerializableProjectConfiguration> GetConfigAsync() { }

}

