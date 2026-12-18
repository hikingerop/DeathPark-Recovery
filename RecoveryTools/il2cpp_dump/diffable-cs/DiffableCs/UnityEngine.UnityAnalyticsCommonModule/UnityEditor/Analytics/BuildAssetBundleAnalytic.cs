namespace UnityEditor.Analytics;

[ExcludeFromDocs]
[RequiredByNativeCode(GenerateProxy = True)]
[Token(Token = "0x200000D")]
public class BuildAssetBundleAnalytic : AnalyticsEventBase
{
	[FieldOffset(Offset = "0x2C")]
	[Token(Token = "0x4000028")]
	public bool success; //Field offset: 0x2C
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000029")]
	public string error; //Field offset: 0x30

	[Address(RVA = "0x1D0FC9C", Offset = "0x1D0FC9C", Length = "0x74")]
	[Token(Token = "0x6000013")]
	public BuildAssetBundleAnalytic() { }

	[Address(RVA = "0x1D0FD10", Offset = "0x1D0FD10", Length = "0x50")]
	[RequiredByNativeCode]
	[Token(Token = "0x6000014")]
	internal static BuildAssetBundleAnalytic CreateBuildAssetBundleAnalytic() { }

}

