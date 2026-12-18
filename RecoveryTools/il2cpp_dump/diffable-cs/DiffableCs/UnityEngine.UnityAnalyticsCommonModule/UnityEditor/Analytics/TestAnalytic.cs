namespace UnityEditor.Analytics;

[ExcludeFromDocs]
[RequiredByNativeCode(GenerateProxy = True)]
[Token(Token = "0x2000023")]
internal class TestAnalytic : AnalyticsEventBase
{
	[FieldOffset(Offset = "0x2C")]
	[Token(Token = "0x4000065")]
	public int param; //Field offset: 0x2C

	[Address(RVA = "0x1D10BB4", Offset = "0x1D10BB4", Length = "0x74")]
	[Token(Token = "0x600003E")]
	public TestAnalytic() { }

	[Address(RVA = "0x1D10C28", Offset = "0x1D10C28", Length = "0x50")]
	[RequiredByNativeCode]
	[Token(Token = "0x600003F")]
	public static TestAnalytic CreateTestAnalytic() { }

}

