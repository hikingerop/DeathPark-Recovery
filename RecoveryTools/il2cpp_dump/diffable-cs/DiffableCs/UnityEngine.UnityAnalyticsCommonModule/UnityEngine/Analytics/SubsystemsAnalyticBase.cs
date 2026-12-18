namespace UnityEngine.Analytics;

[ExcludeFromDocs]
[RequiredByNativeCode(GenerateProxy = True)]
[Token(Token = "0x2000002")]
public class SubsystemsAnalyticBase : AnalyticsEventBase
{
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000001")]
	public string subsystem; //Field offset: 0x30

	[Address(RVA = "0x1D0F7E8", Offset = "0x1D0F7E8", Length = "0x64")]
	[Token(Token = "0x6000001")]
	public SubsystemsAnalyticBase(string eventName) { }

}

