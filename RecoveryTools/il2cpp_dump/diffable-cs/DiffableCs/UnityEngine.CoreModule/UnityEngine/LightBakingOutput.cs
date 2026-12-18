namespace UnityEngine;

[NativeHeader("Runtime/Camera/SharedLightData.h")]
[Token(Token = "0x20000DB")]
public struct LightBakingOutput
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400026C")]
	public int probeOcclusionLightIndex; //Field offset: 0x0
	[FieldOffset(Offset = "0x4")]
	[Token(Token = "0x400026D")]
	public int occlusionMaskChannel; //Field offset: 0x4
	[FieldOffset(Offset = "0x8")]
	[NativeName("lightmapBakeMode.lightmapBakeType")]
	[Token(Token = "0x400026E")]
	public LightmapBakeType lightmapBakeType; //Field offset: 0x8
	[FieldOffset(Offset = "0xC")]
	[NativeName("lightmapBakeMode.mixedLightingMode")]
	[Token(Token = "0x400026F")]
	public MixedLightingMode mixedLightingMode; //Field offset: 0xC
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000270")]
	public bool isBaked; //Field offset: 0x10

}

