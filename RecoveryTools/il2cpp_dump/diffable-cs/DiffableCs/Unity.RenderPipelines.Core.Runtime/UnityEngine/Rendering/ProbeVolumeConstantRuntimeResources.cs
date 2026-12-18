namespace UnityEngine.Rendering;

[Token(Token = "0x200012D")]
internal static class ProbeVolumeConstantRuntimeResources
{
	[Token(Token = "0x40005AB")]
	private static ComputeBuffer m_SkySamplingDirectionsBuffer; //Field offset: 0x0
	[Token(Token = "0x40005AD")]
	private const int NB_SKY_PRECOMPUTED_DIRECTIONS = 255; //Field offset: 0x0
	[Token(Token = "0x40005AC")]
	private static ComputeBuffer m_AntiLeakDataBuffer; //Field offset: 0x8
	[Token(Token = "0x40005AE")]
	private static Vector3[] k_SkyDirections; //Field offset: 0x10
	[Token(Token = "0x40005AF")]
	private static UInt32[] k_AntiLeakData; //Field offset: 0x18

	[Address(RVA = "0x1922B10", Offset = "0x1922B10", Length = "0xDC")]
	[Token(Token = "0x60009E0")]
	private static ProbeVolumeConstantRuntimeResources() { }

	[Address(RVA = "0x1922A58", Offset = "0x1922A58", Length = "0xB8")]
	[Token(Token = "0x60009DE")]
	internal static void Cleanup() { }

	[Address(RVA = "0x1922808", Offset = "0x1922808", Length = "0x1F8")]
	[Token(Token = "0x60009DF")]
	private static Vector3[] GenerateSkyDirections() { }

	[Address(RVA = "0x1922644", Offset = "0x1922644", Length = "0x60")]
	[Token(Token = "0x60009DB")]
	internal static void GetRuntimeResources(ref RuntimeResources rr) { }

	[Address(RVA = "0x1922A00", Offset = "0x1922A00", Length = "0x58")]
	[Token(Token = "0x60009DD")]
	public static Vector3[] GetSkySamplingDirections() { }

	[Address(RVA = "0x19226A4", Offset = "0x19226A4", Length = "0x164")]
	[Token(Token = "0x60009DC")]
	internal static void Initialize() { }

}

