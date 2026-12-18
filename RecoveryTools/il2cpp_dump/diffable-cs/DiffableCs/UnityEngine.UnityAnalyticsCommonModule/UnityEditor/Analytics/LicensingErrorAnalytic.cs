namespace UnityEditor.Analytics;

[ExcludeFromDocs]
[RequiredByNativeCode(GenerateProxy = True)]
[Token(Token = "0x200000F")]
public class LicensingErrorAnalytic : AnalyticsEventBase
{
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x400002F")]
	public string licensingErrorType; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000030")]
	public string additionalData; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000031")]
	public string errorMessage; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x4000032")]
	public string correlationId; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4000033")]
	public string sessionId; //Field offset: 0x50

	[Address(RVA = "0x1D0FE24", Offset = "0x1D0FE24", Length = "0x74")]
	[Token(Token = "0x6000017")]
	public LicensingErrorAnalytic() { }

	[Address(RVA = "0x1D0FE98", Offset = "0x1D0FE98", Length = "0x50")]
	[RequiredByNativeCode]
	[Token(Token = "0x6000018")]
	internal static LicensingErrorAnalytic CreateLicensingErrorAnalytic() { }

}

