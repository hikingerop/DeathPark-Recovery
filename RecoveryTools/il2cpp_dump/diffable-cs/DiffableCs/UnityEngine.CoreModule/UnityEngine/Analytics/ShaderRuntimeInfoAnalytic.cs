namespace UnityEngine.Analytics;

[ExcludeFromDocs]
[RequiredByNativeCode(GenerateProxy = True)]
[Token(Token = "0x20002C3")]
internal class ShaderRuntimeInfoAnalytic : AnalyticsEventBase
{
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x400074A")]
	public long VariantsRequested; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x400074B")]
	public long VariantsRequestedMissing; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x400074C")]
	public long VariantsRequestedUnsupported; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x400074D")]
	public long VariantsRequestedCompiled; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x400074E")]
	public long VariantsRequestedViaWarmup; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x400074F")]
	public long VariantsUnused; //Field offset: 0x58
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x4000750")]
	public int VariantsCompilationTimeTotal; //Field offset: 0x60
	[FieldOffset(Offset = "0x64")]
	[Token(Token = "0x4000751")]
	public int VariantsCompilationTimeMax; //Field offset: 0x64
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x4000752")]
	public int VariantsCompilationTimeMedian; //Field offset: 0x68
	[FieldOffset(Offset = "0x6C")]
	[Token(Token = "0x4000753")]
	public int VariantsWarmupTimeTotal; //Field offset: 0x6C
	[FieldOffset(Offset = "0x70")]
	[Token(Token = "0x4000754")]
	public int VariantsWarmupTimeMax; //Field offset: 0x70
	[FieldOffset(Offset = "0x74")]
	[Token(Token = "0x4000755")]
	public int VariantsWarmupTimeMedian; //Field offset: 0x74
	[FieldOffset(Offset = "0x78")]
	[Token(Token = "0x4000756")]
	public bool UseProgressiveWarmup; //Field offset: 0x78
	[FieldOffset(Offset = "0x7C")]
	[Token(Token = "0x4000757")]
	public int ShaderChunkSizeMin; //Field offset: 0x7C
	[FieldOffset(Offset = "0x80")]
	[Token(Token = "0x4000758")]
	public int ShaderChunkSizeMax; //Field offset: 0x80
	[FieldOffset(Offset = "0x84")]
	[Token(Token = "0x4000759")]
	public int ShaderChunkSizeAvg; //Field offset: 0x84
	[FieldOffset(Offset = "0x88")]
	[Token(Token = "0x400075A")]
	public int ShaderChunkCountMin; //Field offset: 0x88
	[FieldOffset(Offset = "0x8C")]
	[Token(Token = "0x400075B")]
	public int ShaderChunkCountMax; //Field offset: 0x8C
	[FieldOffset(Offset = "0x90")]
	[Token(Token = "0x400075C")]
	public int ShaderChunkCountAvg; //Field offset: 0x90

	[Address(RVA = "0x1A4CC3C", Offset = "0x1A4CC3C", Length = "0xA0")]
	[Token(Token = "0x6000EB5")]
	private ShaderRuntimeInfoAnalytic() { }

	[Address(RVA = "0x1A4CCDC", Offset = "0x1A4CCDC", Length = "0x50")]
	[RequiredByNativeCode]
	[Token(Token = "0x6000EB6")]
	public static ShaderRuntimeInfoAnalytic CreateShaderRuntimeInfoAnalytic() { }

}

