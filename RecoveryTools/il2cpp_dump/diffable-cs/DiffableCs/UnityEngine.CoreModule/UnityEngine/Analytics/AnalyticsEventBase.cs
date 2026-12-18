namespace UnityEngine.Analytics;

[RequiredByNativeCode(GenerateProxy = True)]
[Token(Token = "0x20002C0")]
public class AnalyticsEventBase
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000740")]
	private string eventName; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000741")]
	private int eventVersion; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000742")]
	private string eventPrefix; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000743")]
	private SendEventOptions sendEventOptions; //Field offset: 0x28

	[Address(RVA = "0x1A4CA4C", Offset = "0x1A4CA4C", Length = "0x48")]
	[Token(Token = "0x6000EB0")]
	public AnalyticsEventBase(string eventName, int eventVersion, SendEventOptions sendEventOptions = 0, string eventPrefix = "") { }

}

