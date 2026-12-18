namespace Unity.Services.Core.Configuration;

[Token(Token = "0x2000005")]
internal static class ConfigurationUtils
{
	[CompilerGenerated]
	[Token(Token = "0x4000003")]
	private static IConfigurationLoader <ConfigurationLoader>k__BackingField; //Field offset: 0x0

	[Token(Token = "0x17000003")]
	public static IConfigurationLoader ConfigurationLoader
	{
		[Address(RVA = "0x1999174", Offset = "0x1999174", Length = "0x58")]
		[CompilerGenerated]
		[Token(Token = "0x600000D")]
		 get { } //Length: 88
	}

	[Address(RVA = "0x19991CC", Offset = "0x19991CC", Length = "0xA8")]
	[Token(Token = "0x600000E")]
	private static ConfigurationUtils() { }

	[Address(RVA = "0x1999174", Offset = "0x1999174", Length = "0x58")]
	[CompilerGenerated]
	[Token(Token = "0x600000D")]
	public static IConfigurationLoader get_ConfigurationLoader() { }

}

