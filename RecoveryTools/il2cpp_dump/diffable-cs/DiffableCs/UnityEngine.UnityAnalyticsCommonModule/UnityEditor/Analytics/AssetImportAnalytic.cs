namespace UnityEditor.Analytics;

[ExcludeFromDocs]
[RequiredByNativeCode(GenerateProxy = True)]
[Token(Token = "0x200001F")]
internal class AssetImportAnalytic : AnalyticsEventBase
{
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x400005A")]
	public string package_name; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x400005B")]
	public int package_import_choice; //Field offset: 0x38

	[Address(RVA = "0x1D108A4", Offset = "0x1D108A4", Length = "0x74")]
	[Token(Token = "0x6000036")]
	public AssetImportAnalytic() { }

	[Address(RVA = "0x1D10918", Offset = "0x1D10918", Length = "0x50")]
	[RequiredByNativeCode]
	[Token(Token = "0x6000037")]
	public static AssetImportAnalytic CreateAssetImportAnalytic() { }

}

