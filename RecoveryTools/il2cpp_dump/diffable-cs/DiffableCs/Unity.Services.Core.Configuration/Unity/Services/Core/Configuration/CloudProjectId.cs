namespace Unity.Services.Core.Configuration;

[Token(Token = "0x2000002")]
internal class CloudProjectId : ICloudProjectId, IServiceComponent
{

	[Address(RVA = "0x1998A24", Offset = "0x1998A24", Length = "0x8")]
	[Token(Token = "0x6000002")]
	public CloudProjectId() { }

	[Address(RVA = "0x19989D4", Offset = "0x19989D4", Length = "0x50")]
	[Token(Token = "0x6000001")]
	public override string GetCloudProjectId() { }

}

