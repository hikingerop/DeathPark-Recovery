namespace UnityEngine.UIElements;

[Token(Token = "0x200000E")]
public static class BackgroundPropertyHelper
{

	[Address(RVA = "0x1B210D8", Offset = "0x1B210D8", Length = "0x34")]
	[Token(Token = "0x600003F")]
	public static BackgroundPosition ConvertScaleModeToBackgroundPosition(ScaleMode scaleMode = 0) { }

	[Address(RVA = "0x1B215D4", Offset = "0x1B215D4", Length = "0x8")]
	[Token(Token = "0x6000040")]
	public static BackgroundRepeat ConvertScaleModeToBackgroundRepeat(ScaleMode scaleMode = 0) { }

	[Address(RVA = "0x1B215E4", Offset = "0x1B215E4", Length = "0xA0")]
	[Token(Token = "0x6000041")]
	public static BackgroundSize ConvertScaleModeToBackgroundSize(ScaleMode scaleMode = 0) { }

	[Address(RVA = "0x1B216E8", Offset = "0x1B216E8", Length = "0x378")]
	[Token(Token = "0x6000042")]
	public static ScaleMode ResolveUnityBackgroundScaleMode(BackgroundPosition backgroundPositionX, BackgroundPosition backgroundPositionY, BackgroundRepeat backgroundRepeat, BackgroundSize backgroundSize, out bool valid) { }

}

