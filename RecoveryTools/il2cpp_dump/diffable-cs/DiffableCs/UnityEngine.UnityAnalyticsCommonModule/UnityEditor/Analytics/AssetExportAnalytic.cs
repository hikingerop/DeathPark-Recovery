namespace UnityEditor.Analytics;

[ExcludeFromDocs]
[RequiredByNativeCode(GenerateProxy = True)]
[Token(Token = "0x2000020")]
internal class AssetExportAnalytic : AnalyticsEventBase
{
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x400005C")]
	public string package_name; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x400005D")]
	public string error_message; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x400005E")]
	public int items_count; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x400005F")]
	public String[] asset_extensions; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4000060")]
	public bool include_upm_dependencies; //Field offset: 0x50

	[Address(RVA = "0x1D10968", Offset = "0x1D10968", Length = "0x74")]
	[Token(Token = "0x6000038")]
	public AssetExportAnalytic() { }

	[Address(RVA = "0x1D109DC", Offset = "0x1D109DC", Length = "0x50")]
	[RequiredByNativeCode]
	[Token(Token = "0x6000039")]
	public static AssetExportAnalytic CreateAssetExportAnalytic() { }

}

