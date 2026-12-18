namespace UnityEngine;

[Flags]
[Token(Token = "0x20000F9")]
public enum RenderTextureCreationFlags
{
	MipMap = 1,
	AutoGenerateMips = 2,
	SRGB = 4,
	EyeTexture = 8,
	EnableRandomWrite = 16,
	CreatedFromScript = 32,
	AllowVerticalFlip = 128,
	NoResolvedColorSurface = 256,
	DynamicallyScalable = 1024,
	BindMS = 2048,
	DynamicallyScalableExplicit = 131072,
}

