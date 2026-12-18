namespace UnityEngine;

[NativeHeader("Runtime/Graphics/ColorGamut.h")]
[Token(Token = "0x20000F0")]
[UsedByNativeCode]
public enum TransferFunction
{
	Unknown = -1,
	sRGB = 0,
	BT1886 = 1,
	PQ = 2,
	Linear = 3,
	Gamma22 = 4,
}

