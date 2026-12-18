namespace UnityEngine.Android;

[Token(Token = "0x2000014")]
public class AndroidAssetPackInfo
{
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000040")]
	private readonly string <name>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000041")]
	private readonly AndroidAssetPackStatus <status>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000042")]
	private readonly ulong <size>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000043")]
	private readonly ulong <bytesDownloaded>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000044")]
	private readonly float <transferProgress>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x34")]
	[Token(Token = "0x4000045")]
	private readonly AndroidAssetPackError <error>k__BackingField; //Field offset: 0x34

	[Address(RVA = "0x19E1AD4", Offset = "0x19E1AD4", Length = "0x64")]
	[Token(Token = "0x6000223")]
	internal AndroidAssetPackInfo(string name, AndroidAssetPackStatus status, ulong size, ulong bytesDownloaded, float transferProgress, AndroidAssetPackError error) { }

	[Address(RVA = "0x19E1B38", Offset = "0x19E1B38", Length = "0x1C")]
	[Token(Token = "0x6000224")]
	internal static bool DownloadInProgress(AndroidAssetPackStatus status) { }

}

