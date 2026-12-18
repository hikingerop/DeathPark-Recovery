namespace UnityEngine.UIElements.UIR;

[Token(Token = "0x2000558")]
internal static class Shaders
{
	[Token(Token = "0x40012A8")]
	public static readonly string k_AtlasBlit; //Field offset: 0x0
	[Token(Token = "0x40012A9")]
	public static readonly string k_Editor; //Field offset: 0x8
	[Token(Token = "0x40012AA")]
	public static readonly string k_Runtime; //Field offset: 0x10
	[Token(Token = "0x40012AB")]
	public static readonly string k_RuntimeWorld; //Field offset: 0x18
	[Token(Token = "0x40012AC")]
	public static readonly string k_ColorConversionBlit; //Field offset: 0x20
	[Token(Token = "0x40012AD")]
	public static readonly string k_ForceGammaKeyword; //Field offset: 0x28
	[Token(Token = "0x40012AE")]
	private static Material s_RuntimeMaterial; //Field offset: 0x30
	[Token(Token = "0x40012AF")]
	private static Material s_RuntimeWorldMaterial; //Field offset: 0x38
	[Token(Token = "0x40012B0")]
	private static Material s_EditorMaterial; //Field offset: 0x40
	[Token(Token = "0x40012B1")]
	private static int s_RefCount; //Field offset: 0x48

	[Token(Token = "0x170009B3")]
	public static Material editorMaterial
	{
		[Address(RVA = "0x1BE1760", Offset = "0x1BE1760", Length = "0x5C")]
		[Token(Token = "0x6002611")]
		 get { } //Length: 92
	}

	[Token(Token = "0x170009B1")]
	public static Material runtimeMaterial
	{
		[Address(RVA = "0x1BE1534", Offset = "0x1BE1534", Length = "0x5C")]
		[Token(Token = "0x600260F")]
		 get { } //Length: 92
	}

	[Token(Token = "0x170009B2")]
	public static Material runtimeWorldMaterial
	{
		[Address(RVA = "0x1BE1704", Offset = "0x1BE1704", Length = "0x5C")]
		[Token(Token = "0x6002610")]
		 get { } //Length: 92
	}

	[Address(RVA = "0x1BE1960", Offset = "0x1BE1960", Length = "0x104")]
	[Token(Token = "0x6002615")]
	private static Shaders() { }

	[Address(RVA = "0x1BE17BC", Offset = "0x1BE17BC", Length = "0x60")]
	[Token(Token = "0x6002613")]
	public static void Acquire() { }

	[Address(RVA = "0x1BE1760", Offset = "0x1BE1760", Length = "0x5C")]
	[Token(Token = "0x6002611")]
	public static Material get_editorMaterial() { }

	[Address(RVA = "0x1BE1534", Offset = "0x1BE1534", Length = "0x5C")]
	[Token(Token = "0x600260F")]
	public static Material get_runtimeMaterial() { }

	[Address(RVA = "0x1BE1704", Offset = "0x1BE1704", Length = "0x5C")]
	[Token(Token = "0x6002610")]
	public static Material get_runtimeWorldMaterial() { }

	[Address(RVA = "0x1BE1590", Offset = "0x1BE1590", Length = "0x174")]
	[Token(Token = "0x6002612")]
	private static Material GetOrCreateMaterial(ref Material material, string shaderName) { }

	[Address(RVA = "0x1BE181C", Offset = "0x1BE181C", Length = "0x144")]
	[Token(Token = "0x6002614")]
	public static void Release() { }

}

