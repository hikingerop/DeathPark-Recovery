namespace UnityEditor.Analytics;

[ExcludeFromDocs]
[RequiredByNativeCode(GenerateProxy = True)]
[Token(Token = "0x2000013")]
public class ProjectSettingsInformationAnalytic : AnalyticsEventBase
{
	[FieldOffset(Offset = "0x2C")]
	[Token(Token = "0x400003F")]
	private int agent_types_count; //Field offset: 0x2C
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000040")]
	private int areas_count; //Field offset: 0x30

	[Address(RVA = "0x1D10134", Offset = "0x1D10134", Length = "0x74")]
	[Token(Token = "0x600001F")]
	public ProjectSettingsInformationAnalytic() { }

	[Address(RVA = "0x1D101A8", Offset = "0x1D101A8", Length = "0x50")]
	[RequiredByNativeCode]
	[Token(Token = "0x6000020")]
	internal static ProjectSettingsInformationAnalytic CreateProjectSettingsInformationAnalytic() { }

}

