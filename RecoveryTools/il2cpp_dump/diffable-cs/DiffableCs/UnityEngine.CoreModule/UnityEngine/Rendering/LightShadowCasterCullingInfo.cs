namespace UnityEngine.Rendering;

[Token(Token = "0x2000315")]
public struct LightShadowCasterCullingInfo
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000940")]
	public RangeInt splitRange; //Field offset: 0x0
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x4000941")]
	public BatchCullingProjectionType projectionType; //Field offset: 0x8
	[FieldOffset(Offset = "0xC")]
	[Token(Token = "0x4000942")]
	public ushort splitExclusionMask; //Field offset: 0xC

}

