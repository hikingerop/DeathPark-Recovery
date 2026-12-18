namespace UnityEngine.VFX;

[NativeHeader("VFXScriptingClasses.h")]
[NativeHeader("Modules/VFX/Public/VisualEffectAsset.h")]
[Token(Token = "0x200000C")]
[UsedByNativeCode]
public class VisualEffectAsset : VisualEffectObject
{
	[Token(Token = "0x4000017")]
	public static readonly int PlayEventID; //Field offset: 0x0
	[Token(Token = "0x4000018")]
	public static readonly int StopEventID; //Field offset: 0x4

	[Address(RVA = "0x1D18018", Offset = "0x1D18018", Length = "0xA0")]
	[Token(Token = "0x600001F")]
	private static VisualEffectAsset() { }

}

