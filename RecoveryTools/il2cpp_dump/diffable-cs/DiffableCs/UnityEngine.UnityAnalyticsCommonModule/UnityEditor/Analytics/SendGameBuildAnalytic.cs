namespace UnityEditor.Analytics;

[ExcludeFromDocs]
[RequiredByNativeCode(GenerateProxy = True)]
[Token(Token = "0x2000014")]
public class SendGameBuildAnalytic : AnalyticsEventBase
{
	[FieldOffset(Offset = "0x2C")]
	[Token(Token = "0x4000041")]
	private int navmesh_count; //Field offset: 0x2C

	[Address(RVA = "0x1D101F8", Offset = "0x1D101F8", Length = "0x74")]
	[Token(Token = "0x6000021")]
	public SendGameBuildAnalytic() { }

	[Address(RVA = "0x1D1026C", Offset = "0x1D1026C", Length = "0x50")]
	[RequiredByNativeCode]
	[Token(Token = "0x6000022")]
	internal static SendGameBuildAnalytic CreateSendGameBuildAnalytic() { }

}

