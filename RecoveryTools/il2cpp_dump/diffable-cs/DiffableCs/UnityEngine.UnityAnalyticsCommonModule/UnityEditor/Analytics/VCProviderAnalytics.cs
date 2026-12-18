namespace UnityEditor.Analytics;

[ExcludeFromDocs]
[RequiredByNativeCode(GenerateProxy = True)]
[Token(Token = "0x2000024")]
public class VCProviderAnalytics : AnalyticsEventBase
{
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000066")]
	public string Mode; //Field offset: 0x30

	[Address(RVA = "0x1D10C78", Offset = "0x1D10C78", Length = "0x74")]
	[Token(Token = "0x6000040")]
	public VCProviderAnalytics() { }

	[Address(RVA = "0x1D10CEC", Offset = "0x1D10CEC", Length = "0x50")]
	[RequiredByNativeCode]
	[Token(Token = "0x6000041")]
	internal static VCProviderAnalytics CreateVCProviderAnalytics() { }

}

