namespace Unity.Services.Core.Configuration;

[Token(Token = "0x2000008")]
internal class ProjectConfiguration : IProjectConfiguration, IServiceComponent
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000004")]
	private readonly IReadOnlyDictionary<String, ConfigurationEntry> m_ConfigValues; //Field offset: 0x10
	[CompilerGenerated]
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000005")]
	private readonly IJsonSerializer <Serializer>k__BackingField; //Field offset: 0x18

	[Address(RVA = "0x19992A4", Offset = "0x19992A4", Length = "0x2C")]
	[Token(Token = "0x6000011")]
	public ProjectConfiguration(IReadOnlyDictionary<String, ConfigurationEntry> configValues, IJsonSerializer serializer) { }

	[Address(RVA = "0x19992D0", Offset = "0x19992D0", Length = "0xD8")]
	[Token(Token = "0x6000012")]
	public override string GetString(string key, string defaultValue = null) { }

}

