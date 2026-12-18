namespace Unity.Services.Core.Configuration.Internal;

[Token(Token = "0x200000D")]
public interface ICloudProjectId : IServiceComponent
{

	[Token(Token = "0x6000008")]
	public string GetCloudProjectId() { }

}

