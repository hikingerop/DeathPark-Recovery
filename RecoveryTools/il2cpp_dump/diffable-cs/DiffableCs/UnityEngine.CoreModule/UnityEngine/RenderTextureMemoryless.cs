namespace UnityEngine;

[Flags]
[Token(Token = "0x20000FB")]
public enum RenderTextureMemoryless
{
	None = 0,
	Color = 1,
	Depth = 2,
	MSAA = 4,
}

