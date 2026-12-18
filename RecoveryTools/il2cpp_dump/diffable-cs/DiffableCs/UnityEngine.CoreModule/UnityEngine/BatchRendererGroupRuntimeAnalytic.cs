namespace UnityEngine;

[ExcludeFromDocs]
[RequiredByNativeCode(GenerateProxy = True)]
[Token(Token = "0x2000095")]
internal class BatchRendererGroupRuntimeAnalytic : AnalyticsEventBase
{
	[FieldOffset(Offset = "0x2C")]
	[Token(Token = "0x40001C7")]
	private int brgRuntimeStatus; //Field offset: 0x2C

	[Address(RVA = "0x19F56C8", Offset = "0x19F56C8", Length = "0x74")]
	[Token(Token = "0x60001E2")]
	private BatchRendererGroupRuntimeAnalytic() { }

	[Address(RVA = "0x19F573C", Offset = "0x19F573C", Length = "0x50")]
	[RequiredByNativeCode]
	[Token(Token = "0x60001E3")]
	public static BatchRendererGroupRuntimeAnalytic CreateBatchRendererGroupRuntimeAnalytic() { }

}

