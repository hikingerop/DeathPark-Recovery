namespace UnityEngine.Rendering;

[Flags]
[Token(Token = "0x20002E8")]
public enum FoveatedRenderingCaps
{
	None = 0,
	FoveationImage = 1,
	NonUniformRaster = 2,
	ModeChangeOnlyBeforeRenderTargetSet = 4,
}

