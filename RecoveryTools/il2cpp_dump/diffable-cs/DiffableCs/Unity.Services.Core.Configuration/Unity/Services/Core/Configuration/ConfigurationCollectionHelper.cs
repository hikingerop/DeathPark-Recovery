namespace Unity.Services.Core.Configuration;

[Extension]
[Token(Token = "0x2000003")]
internal static class ConfigurationCollectionHelper
{

	[Address(RVA = "0x1998A2C", Offset = "0x1998A2C", Length = "0x90")]
	[Extension]
	[Token(Token = "0x6000003")]
	public static void FillWith(IDictionary<String, ConfigurationEntry> self, SerializableProjectConfiguration config) { }

	[Address(RVA = "0x1998C4C", Offset = "0x1998C4C", Length = "0x454")]
	[Extension]
	[Token(Token = "0x6000004")]
	public static void FillWith(IDictionary<String, ConfigurationEntry> self, InitializationOptions options) { }

	[Address(RVA = "0x1998ABC", Offset = "0x1998ABC", Length = "0x190")]
	[Extension]
	[Token(Token = "0x6000005")]
	private static void SetOrCreateEntry(IDictionary<String, ConfigurationEntry> self, string key, ConfigurationEntry entry) { }

}

