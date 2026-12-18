namespace UnityEngine.Analytics;

[RequiredByNativeCode(GenerateProxy = True)]
[Token(Token = "0x20002C1")]
internal class BatchRenderGroupUsageAnalytic : AnalyticsEventBase
{
	[FieldOffset(Offset = "0x2C")]
	[Token(Token = "0x4000744")]
	public int maxBRGInstance; //Field offset: 0x2C
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000745")]
	public int maxMeshCount; //Field offset: 0x30
	[FieldOffset(Offset = "0x34")]
	[Token(Token = "0x4000746")]
	public int maxMaterialCount; //Field offset: 0x34
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000747")]
	public int maxDrawCommandBatch; //Field offset: 0x38

	[Address(RVA = "0x1A4CA94", Offset = "0x1A4CA94", Length = "0x84")]
	[Token(Token = "0x6000EB1")]
	public BatchRenderGroupUsageAnalytic() { }

	[Address(RVA = "0x1A4CB18", Offset = "0x1A4CB18", Length = "0x50")]
	[RequiredByNativeCode]
	[Token(Token = "0x6000EB2")]
	public static BatchRenderGroupUsageAnalytic CreateBatchRenderGroupUsageAnalytic() { }

}

