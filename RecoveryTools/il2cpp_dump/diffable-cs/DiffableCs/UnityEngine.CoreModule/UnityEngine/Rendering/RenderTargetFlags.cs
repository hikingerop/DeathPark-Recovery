namespace UnityEngine.Rendering;

[Flags]
[Token(Token = "0x20002DE")]
public enum RenderTargetFlags
{
	None = 0,
	ReadOnlyDepth = 1,
	ReadOnlyStencil = 2,
	ReadOnlyDepthStencil = 3,
}

