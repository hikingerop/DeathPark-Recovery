namespace UnityEditor.Analytics;

[ExcludeFromDocs]
[RequiredByNativeCode(GenerateProxy = True)]
[Token(Token = "0x200001E")]
internal class AssetImportStatusAnalytic : AnalyticsEventBase
{
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000050")]
	public string package_name; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000051")]
	public int package_items_count; //Field offset: 0x38
	[FieldOffset(Offset = "0x3C")]
	[Token(Token = "0x4000052")]
	public int package_import_status; //Field offset: 0x3C
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000053")]
	public string error_message; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x4000054")]
	public int project_assets_count; //Field offset: 0x48
	[FieldOffset(Offset = "0x4C")]
	[Token(Token = "0x4000055")]
	public int unselected_assets_count; //Field offset: 0x4C
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4000056")]
	public int selected_new_assets_count; //Field offset: 0x50
	[FieldOffset(Offset = "0x54")]
	[Token(Token = "0x4000057")]
	public int selected_changed_assets_count; //Field offset: 0x54
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x4000058")]
	public int unchanged_assets_count; //Field offset: 0x58
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x4000059")]
	public String[] selected_asset_extensions; //Field offset: 0x60

	[Address(RVA = "0x1D107E0", Offset = "0x1D107E0", Length = "0x74")]
	[Token(Token = "0x6000034")]
	public AssetImportStatusAnalytic() { }

	[Address(RVA = "0x1D10854", Offset = "0x1D10854", Length = "0x50")]
	[RequiredByNativeCode]
	[Token(Token = "0x6000035")]
	public static AssetImportStatusAnalytic CreateAssetImportStatusAnalytic() { }

}

