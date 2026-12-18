namespace Unity.Services.Core.Device;

[Token(Token = "0x2000002")]
internal class InstallationId : IInstallationId, IServiceComponent
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000001")]
	internal string Identifier; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000002")]
	internal IUserIdentifierProvider UnityAdsIdentifierProvider; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000003")]
	internal IUserIdentifierProvider UnityAnalyticsIdentifierProvider; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000004")]
	internal IUserIdentifierProvider UnityEngineIdentifierProvider; //Field offset: 0x28

	[Address(RVA = "0x199A1A8", Offset = "0x199A1A8", Length = "0xC4")]
	[Token(Token = "0x6000001")]
	public InstallationId() { }

	[Address(RVA = "0x199A284", Offset = "0x199A284", Length = "0x308")]
	[Token(Token = "0x6000002")]
	public void CreateIdentifier() { }

	[Address(RVA = "0x199A624", Offset = "0x199A624", Length = "0x30")]
	[Token(Token = "0x6000005")]
	private static string GenerateGuid() { }

	[Address(RVA = "0x199A58C", Offset = "0x199A58C", Length = "0x44")]
	[Token(Token = "0x6000003")]
	private static string ReadIdentifierFromFile() { }

	[Address(RVA = "0x199A5D0", Offset = "0x199A5D0", Length = "0x54")]
	[Token(Token = "0x6000004")]
	private static void WriteIdentifierToFile(string identifier) { }

}

