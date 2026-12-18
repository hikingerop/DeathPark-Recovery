namespace UnityEditor.Analytics;

[ExcludeFromDocs]
[RequiredByNativeCode(GenerateProxy = True)]
[Token(Token = "0x2000022")]
internal class StallMarkerAnalytic : AnalyticsEventBase
{
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000062")]
	public string Name; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000063")]
	public bool HasProgressMarkup; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000064")]
	public double Duration; //Field offset: 0x40

	[Address(RVA = "0x1D10AF0", Offset = "0x1D10AF0", Length = "0x74")]
	[Token(Token = "0x600003C")]
	public StallMarkerAnalytic() { }

	[Address(RVA = "0x1D10B64", Offset = "0x1D10B64", Length = "0x50")]
	[RequiredByNativeCode]
	[Token(Token = "0x600003D")]
	internal static StallMarkerAnalytic CreateStallMarkerAnalytic() { }

}

