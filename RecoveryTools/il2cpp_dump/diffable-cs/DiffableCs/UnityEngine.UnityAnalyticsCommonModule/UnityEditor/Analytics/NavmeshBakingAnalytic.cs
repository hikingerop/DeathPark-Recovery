namespace UnityEditor.Analytics;

[ExcludeFromDocs]
[RequiredByNativeCode(GenerateProxy = True)]
[Token(Token = "0x2000012")]
public class NavmeshBakingAnalytic : AnalyticsEventBase
{
	[FieldOffset(Offset = "0x2C")]
	[Token(Token = "0x400003B")]
	private bool new_nav_api; //Field offset: 0x2C
	[FieldOffset(Offset = "0x2D")]
	[Token(Token = "0x400003C")]
	private bool bake_at_runtime; //Field offset: 0x2D
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x400003D")]
	private int height_meshes_count; //Field offset: 0x30
	[FieldOffset(Offset = "0x34")]
	[Token(Token = "0x400003E")]
	private int offmesh_links_count; //Field offset: 0x34

	[Address(RVA = "0x1D10070", Offset = "0x1D10070", Length = "0x74")]
	[Token(Token = "0x600001D")]
	public NavmeshBakingAnalytic() { }

	[Address(RVA = "0x1D100E4", Offset = "0x1D100E4", Length = "0x50")]
	[RequiredByNativeCode]
	[Token(Token = "0x600001E")]
	internal static NavmeshBakingAnalytic CreateNavmeshBakingAnalytic() { }

}

