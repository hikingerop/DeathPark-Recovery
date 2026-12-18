namespace UnityEngine.Rendering;

[GenerateHLSL(PackingRules::Exact (0), True, False, False, 1, False, False, False, -1, ".\\Library\\PackageCache\\com.unity.render-pipelines.core@8e5ef103a380\\Runtime\\Lighting\\ProbeVolume\\ShaderVariablesProbeVolumes.cs")]
[Token(Token = "0x200013F")]
internal class APVDefinitions
{
	[Token(Token = "0x40005FE")]
	public static int probeIndexChunkSize; //Field offset: 0x0
	[Token(Token = "0x40005FF")]
	public const float probeValidityThreshold = 0.05; //Field offset: 0x0
	[Token(Token = "0x4000600")]
	public static int probeMaxRegionCount; //Field offset: 0x4
	[Token(Token = "0x4000601")]
	public static Color32[] layerMaskColors; //Field offset: 0x8
	[Token(Token = "0x4000602")]
	public static Color debugEmptyColor; //Field offset: 0x10

	[Address(RVA = "0x192558C", Offset = "0x192558C", Length = "0xE4")]
	[Token(Token = "0x6000A21")]
	private static APVDefinitions() { }

	[Address(RVA = "0x1925584", Offset = "0x1925584", Length = "0x8")]
	[Token(Token = "0x6000A20")]
	public APVDefinitions() { }

}

