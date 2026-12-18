namespace UnityEngine.Rendering;

[Flags]
[Token(Token = "0x2000308")]
public enum SubPassFlags
{
	None = 0,
	ReadOnlyDepth = 2,
	ReadOnlyStencil = 4,
	ReadOnlyDepthStencil = 6,
}

