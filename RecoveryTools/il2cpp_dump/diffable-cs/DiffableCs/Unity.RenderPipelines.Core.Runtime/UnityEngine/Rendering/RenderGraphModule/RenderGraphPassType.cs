namespace UnityEngine.Rendering.RenderGraphModule;

[Token(Token = "0x2000255")]
internal enum RenderGraphPassType
{
	Legacy = 0,
	Unsafe = 1,
	Raster = 2,
	Compute = 3,
}

