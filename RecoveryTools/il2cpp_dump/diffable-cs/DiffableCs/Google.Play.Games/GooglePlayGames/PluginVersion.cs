namespace GooglePlayGames;

[Token(Token = "0x200001F")]
public class PluginVersion
{
	[Token(Token = "0x400005C")]
	public const int VersionInt = 131072; //Field offset: 0x0
	[Token(Token = "0x400005D")]
	public const string VersionString = "2.0.0"; //Field offset: 0x0
	[Token(Token = "0x400005E")]
	public const string VersionKey = "20000"; //Field offset: 0x0

	[Address(RVA = "0x10D32D0", Offset = "0x10D32D0", Length = "0x8")]
	[Token(Token = "0x60000C5")]
	public PluginVersion() { }

}

