namespace UnityEditor.Analytics;

[ExcludeFromDocs]
[RequiredByNativeCode(GenerateProxy = True)]
[Token(Token = "0x2000021")]
public class StallSummaryAnalytic : AnalyticsEventBase
{
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000061")]
	public double Duration; //Field offset: 0x30

	[Address(RVA = "0x1D10A2C", Offset = "0x1D10A2C", Length = "0x74")]
	[Token(Token = "0x600003A")]
	public StallSummaryAnalytic() { }

	[Address(RVA = "0x1D10AA0", Offset = "0x1D10AA0", Length = "0x50")]
	[RequiredByNativeCode]
	[Token(Token = "0x600003B")]
	internal static StallSummaryAnalytic CreateStallSummaryAnalytic() { }

}

