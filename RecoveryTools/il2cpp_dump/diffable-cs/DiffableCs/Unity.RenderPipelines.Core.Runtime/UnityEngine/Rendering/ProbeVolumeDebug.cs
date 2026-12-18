namespace UnityEngine.Rendering;

[Token(Token = "0x200011B")]
internal class ProbeVolumeDebug : IDebugData
{
	[Token(Token = "0x400051C")]
	public static Vector3 currentOffset; //Field offset: 0x0
	[Token(Token = "0x400051D")]
	internal static int s_ActiveAdjustmentVolumes; //Field offset: 0xC
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000500")]
	public bool drawProbes; //Field offset: 0x10
	[FieldOffset(Offset = "0x11")]
	[Token(Token = "0x4000501")]
	public bool drawBricks; //Field offset: 0x11
	[FieldOffset(Offset = "0x12")]
	[Token(Token = "0x4000502")]
	public bool drawCells; //Field offset: 0x12
	[FieldOffset(Offset = "0x13")]
	[Token(Token = "0x4000503")]
	public bool realtimeSubdivision; //Field offset: 0x13
	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x4000504")]
	public int subdivisionCellUpdatePerFrame; //Field offset: 0x14
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000505")]
	public float subdivisionDelayInSeconds; //Field offset: 0x18
	[FieldOffset(Offset = "0x1C")]
	[Token(Token = "0x4000506")]
	public DebugProbeShadingMode probeShading; //Field offset: 0x1C
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000507")]
	public float probeSize; //Field offset: 0x20
	[FieldOffset(Offset = "0x24")]
	[Token(Token = "0x4000508")]
	public float subdivisionViewCullingDistance; //Field offset: 0x24
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000509")]
	public float probeCullingDistance; //Field offset: 0x28
	[FieldOffset(Offset = "0x2C")]
	[Token(Token = "0x400050A")]
	public int maxSubdivToVisualize; //Field offset: 0x2C
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x400050B")]
	public int minSubdivToVisualize; //Field offset: 0x30
	[FieldOffset(Offset = "0x34")]
	[Token(Token = "0x400050C")]
	public float exposureCompensation; //Field offset: 0x34
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x400050D")]
	public bool drawProbeSamplingDebug; //Field offset: 0x38
	[FieldOffset(Offset = "0x3C")]
	[Token(Token = "0x400050E")]
	public float probeSamplingDebugSize; //Field offset: 0x3C
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x400050F")]
	public bool debugWithSamplingNoise; //Field offset: 0x40
	[FieldOffset(Offset = "0x44")]
	[Token(Token = "0x4000510")]
	public uint samplingRenderingLayer; //Field offset: 0x44
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x4000511")]
	public bool drawVirtualOffsetPush; //Field offset: 0x48
	[FieldOffset(Offset = "0x4C")]
	[Token(Token = "0x4000512")]
	public float offsetSize; //Field offset: 0x4C
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4000513")]
	public bool freezeStreaming; //Field offset: 0x50
	[FieldOffset(Offset = "0x51")]
	[Token(Token = "0x4000514")]
	public bool displayCellStreamingScore; //Field offset: 0x51
	[FieldOffset(Offset = "0x52")]
	[Token(Token = "0x4000515")]
	public bool displayIndexFragmentation; //Field offset: 0x52
	[FieldOffset(Offset = "0x54")]
	[Token(Token = "0x4000516")]
	public int otherStateIndex; //Field offset: 0x54
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x4000517")]
	public bool verboseStreamingLog; //Field offset: 0x58
	[FieldOffset(Offset = "0x59")]
	[Token(Token = "0x4000518")]
	public bool debugStreaming; //Field offset: 0x59
	[FieldOffset(Offset = "0x5A")]
	[Token(Token = "0x4000519")]
	public bool autoDrawProbes; //Field offset: 0x5A
	[FieldOffset(Offset = "0x5B")]
	[Token(Token = "0x400051A")]
	public bool isolationProbeDebug; //Field offset: 0x5B
	[FieldOffset(Offset = "0x5C")]
	[Token(Token = "0x400051B")]
	public byte visibleLayers; //Field offset: 0x5C

	[Address(RVA = "0x191D10C", Offset = "0x191D10C", Length = "0xB8")]
	[Token(Token = "0x6000987")]
	public ProbeVolumeDebug() { }

	[Address(RVA = "0x191D2AC", Offset = "0x191D2AC", Length = "0x6C")]
	[CompilerGenerated]
	[Token(Token = "0x600098A")]
	private void <GetReset>b__32_0() { }

	[Address(RVA = "0x191D230", Offset = "0x191D230", Length = "0x7C")]
	[Token(Token = "0x6000989")]
	public override Action GetReset() { }

	[Address(RVA = "0x191D1C4", Offset = "0x191D1C4", Length = "0x6C")]
	[Token(Token = "0x6000988")]
	private void Init() { }

}

