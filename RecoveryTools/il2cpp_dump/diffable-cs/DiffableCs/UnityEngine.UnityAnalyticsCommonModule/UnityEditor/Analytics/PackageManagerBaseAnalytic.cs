namespace UnityEditor.Analytics;

[ExcludeFromDocs]
[RequiredByNativeCode(GenerateProxy = True)]
[Token(Token = "0x2000015")]
public class PackageManagerBaseAnalytic : AnalyticsEventBase
{
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000042")]
	public long start_ts; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000043")]
	public long duration; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000044")]
	public bool blocking; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x4000045")]
	public string package_id; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4000046")]
	public int status_code; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x4000047")]
	public string error_message; //Field offset: 0x58

	[Address(RVA = "0x1D102BC", Offset = "0x1D102BC", Length = "0x64")]
	[Token(Token = "0x6000023")]
	public PackageManagerBaseAnalytic(string eventName) { }

}

