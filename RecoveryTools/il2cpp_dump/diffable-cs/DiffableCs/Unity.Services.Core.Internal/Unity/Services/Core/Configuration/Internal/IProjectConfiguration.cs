namespace Unity.Services.Core.Configuration.Internal;

[Token(Token = "0x200000F")]
public interface IProjectConfiguration : IServiceComponent
{

	[Token(Token = "0x6000009")]
	public string GetString(string key, string defaultValue = null) { }

}

