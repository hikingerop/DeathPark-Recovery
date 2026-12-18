namespace UnityEditor.Analytics;

[ExcludeFromDocs]
[RequiredByNativeCode(GenerateProxy = True)]
[Token(Token = "0x2000010")]
public class LicensingInitAnalytic : AnalyticsEventBase
{
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000034")]
	public string licensingProtocolVersion; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000035")]
	public string licensingClientVersion; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000036")]
	public string channelType; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x4000037")]
	public double initTime; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4000038")]
	public bool isLegacy; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x4000039")]
	public string sessionId; //Field offset: 0x58
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x400003A")]
	public string correlationId; //Field offset: 0x60

	[Address(RVA = "0x1D0FEE8", Offset = "0x1D0FEE8", Length = "0x74")]
	[Token(Token = "0x6000019")]
	public LicensingInitAnalytic() { }

	[Address(RVA = "0x1D0FF5C", Offset = "0x1D0FF5C", Length = "0x50")]
	[RequiredByNativeCode]
	[Token(Token = "0x600001A")]
	internal static LicensingInitAnalytic CreateLicensingInitAnalytic() { }

}

