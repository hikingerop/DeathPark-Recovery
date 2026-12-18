namespace UnityEngine.Android;

[Token(Token = "0x2000015")]
public class AndroidAssetPackState
{
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000046")]
	private readonly string <name>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000047")]
	private readonly AndroidAssetPackStatus <status>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x1C")]
	[Token(Token = "0x4000048")]
	private readonly AndroidAssetPackError <error>k__BackingField; //Field offset: 0x1C

	[Address(RVA = "0x19E1B54", Offset = "0x19E1B54", Length = "0x3C")]
	[Token(Token = "0x6000225")]
	internal AndroidAssetPackState(string name, AndroidAssetPackStatus status, AndroidAssetPackError error) { }

}

