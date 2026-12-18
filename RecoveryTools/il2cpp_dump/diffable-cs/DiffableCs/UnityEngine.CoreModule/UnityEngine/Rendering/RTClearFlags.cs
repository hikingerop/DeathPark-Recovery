namespace UnityEngine.Rendering;

[Flags]
[Token(Token = "0x20002EB")]
public enum RTClearFlags
{
	None = 0,
	Color = 1,
	Depth = 2,
	Stencil = 4,
	All = 7,
	DepthStencil = 6,
	ColorDepth = 3,
	ColorStencil = 5,
}

