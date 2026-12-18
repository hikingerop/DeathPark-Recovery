namespace UnityEngine;

[Token(Token = "0x20000C6")]
public class ColorGamutUtility
{

	[Address(RVA = "0x1A04848", Offset = "0x1A04848", Length = "0x3C")]
	[FreeFunction(IsThreadSafe = True)]
	[Token(Token = "0x60003D5")]
	public static ColorPrimaries GetColorPrimaries(ColorGamut gamut) { }

	[Address(RVA = "0x1A048C0", Offset = "0x1A048C0", Length = "0x3C")]
	[FreeFunction(IsThreadSafe = True)]
	[Token(Token = "0x60003D7")]
	public static TransferFunction GetTransferFunction(ColorGamut gamut) { }

	[Address(RVA = "0x1A04884", Offset = "0x1A04884", Length = "0x3C")]
	[FreeFunction(IsThreadSafe = True)]
	[Token(Token = "0x60003D6")]
	public static WhitePoint GetWhitePoint(ColorGamut gamut) { }

}

