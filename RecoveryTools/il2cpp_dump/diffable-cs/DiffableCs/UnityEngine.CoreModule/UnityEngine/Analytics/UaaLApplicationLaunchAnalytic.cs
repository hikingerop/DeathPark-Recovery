namespace UnityEngine.Analytics;

[RequiredByNativeCode(GenerateProxy = True)]
[Token(Token = "0x20002C2")]
internal class UaaLApplicationLaunchAnalytic : AnalyticsEventBase
{
	[FieldOffset(Offset = "0x2C")]
	[Token(Token = "0x4000748")]
	public int launch_type; //Field offset: 0x2C
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000749")]
	public int launch_process_type; //Field offset: 0x30

	[Address(RVA = "0x1A4CB68", Offset = "0x1A4CB68", Length = "0x84")]
	[Token(Token = "0x6000EB3")]
	public UaaLApplicationLaunchAnalytic() { }

	[Address(RVA = "0x1A4CBEC", Offset = "0x1A4CBEC", Length = "0x50")]
	[RequiredByNativeCode]
	[Token(Token = "0x6000EB4")]
	public static UaaLApplicationLaunchAnalytic CreateUaaLApplicationLaunchAnalytic() { }

}

