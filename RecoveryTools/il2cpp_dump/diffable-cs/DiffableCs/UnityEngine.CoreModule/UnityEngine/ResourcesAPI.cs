namespace UnityEngine;

[Token(Token = "0x200014A")]
public class ResourcesAPI
{
	[Token(Token = "0x4000580")]
	private static ResourcesAPI s_DefaultAPI; //Field offset: 0x0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[Token(Token = "0x4000581")]
	private static ResourcesAPI <overrideAPI>k__BackingField; //Field offset: 0x8

	[Token(Token = "0x1700019C")]
	internal static ResourcesAPI ActiveAPI
	{
		[Address(RVA = "0x1A2B1C4", Offset = "0x1A2B1C4", Length = "0xA8")]
		[Token(Token = "0x600097E")]
		internal get { } //Length: 168
	}

	[Token(Token = "0x1700019D")]
	public static ResourcesAPI overrideAPI
	{
		[Address(RVA = "0x1A2B26C", Offset = "0x1A2B26C", Length = "0x58")]
		[CompilerGenerated]
		[Token(Token = "0x600097F")]
		 get { } //Length: 88
	}

	[Address(RVA = "0x1A2B324", Offset = "0x1A2B324", Length = "0x5C")]
	[Token(Token = "0x6000985")]
	private static ResourcesAPI() { }

	[Address(RVA = "0x1A2B2C4", Offset = "0x1A2B2C4", Length = "0x8")]
	[Token(Token = "0x6000980")]
	protected private ResourcesAPI() { }

	[Address(RVA = "0x1A2B2CC", Offset = "0x1A2B2CC", Length = "0x3C")]
	[Token(Token = "0x6000981")]
	protected private override Object[] FindObjectsOfTypeAll(Type systemTypeInstance) { }

	[Address(RVA = "0x1A2B308", Offset = "0x1A2B308", Length = "0x8")]
	[Token(Token = "0x6000982")]
	protected private override Shader FindShaderByName(string name) { }

	[Address(RVA = "0x1A2B1C4", Offset = "0x1A2B1C4", Length = "0xA8")]
	[Token(Token = "0x600097E")]
	internal static ResourcesAPI get_ActiveAPI() { }

	[Address(RVA = "0x1A2B26C", Offset = "0x1A2B26C", Length = "0x58")]
	[CompilerGenerated]
	[Token(Token = "0x600097F")]
	public static ResourcesAPI get_overrideAPI() { }

	[Address(RVA = "0x1A2B310", Offset = "0x1A2B310", Length = "0xC")]
	[Token(Token = "0x6000983")]
	protected private override object Load(string path, Type systemTypeInstance) { }

	[Address(RVA = "0x1A2B31C", Offset = "0x1A2B31C", Length = "0x8")]
	[Token(Token = "0x6000984")]
	protected private override void UnloadAsset(object assetToUnload) { }

}

