namespace UnityEngine.ProBuilder;

[Token(Token = "0x2000012")]
public static class BuiltinMaterials
{
	[Token(Token = "0x4000042")]
	private static bool s_IsInitialized; //Field offset: 0x0
	[Token(Token = "0x4000043")]
	public const string faceShader = "Hidden/ProBuilder/FaceHighlight"; //Field offset: 0x0
	[Token(Token = "0x4000044")]
	public const string lineShader = "Hidden/ProBuilder/LineBillboard"; //Field offset: 0x0
	[Token(Token = "0x4000045")]
	public const string lineShaderMetal = "Hidden/ProBuilder/LineBillboardMetal"; //Field offset: 0x0
	[Token(Token = "0x4000046")]
	public const string pointShader = "Hidden/ProBuilder/PointBillboard"; //Field offset: 0x0
	[Token(Token = "0x4000047")]
	public const string wireShader = "Hidden/ProBuilder/FaceHighlight"; //Field offset: 0x0
	[Token(Token = "0x4000048")]
	public const string dotShader = "Hidden/ProBuilder/VertexShader"; //Field offset: 0x0
	[Token(Token = "0x4000049")]
	internal static readonly Color previewColor; //Field offset: 0x4
	[Token(Token = "0x400004A")]
	private static Shader s_SelectionPickerShader; //Field offset: 0x18
	[Token(Token = "0x400004B")]
	private static bool s_GeometryShadersSupported; //Field offset: 0x20
	[Token(Token = "0x400004C")]
	private static Material s_DefaultMaterial; //Field offset: 0x28
	[Token(Token = "0x400004D")]
	private static Material s_FacePickerMaterial; //Field offset: 0x30
	[Token(Token = "0x400004E")]
	private static Material s_VertexPickerMaterial; //Field offset: 0x38
	[Token(Token = "0x400004F")]
	private static Material s_EdgePickerMaterial; //Field offset: 0x40
	[Token(Token = "0x4000050")]
	private static Material s_UnityDefaultDiffuse; //Field offset: 0x48
	[Token(Token = "0x4000051")]
	private static Material s_ShapePreviewMaterial; //Field offset: 0x50
	[Token(Token = "0x4000052")]
	private static string k_EdgePickerMaterial; //Field offset: 0x58
	[Token(Token = "0x4000053")]
	private static string k_FacePickerMaterial; //Field offset: 0x60
	[Token(Token = "0x4000054")]
	private static string k_VertexPickerMaterial; //Field offset: 0x68
	[Token(Token = "0x4000055")]
	private static string k_EdgePickerShader; //Field offset: 0x70
	[Token(Token = "0x4000056")]
	private static string k_FacePickerShader; //Field offset: 0x78
	[Token(Token = "0x4000057")]
	private static string k_VertexPickerShader; //Field offset: 0x80

	[Token(Token = "0x1700001F")]
	internal static Material colliderMaterial
	{
		[Address(RVA = "0x17F4A4C", Offset = "0x17F4A4C", Length = "0xFC")]
		[Token(Token = "0x6000073")]
		internal get { } //Length: 252
	}

	[Token(Token = "0x17000019")]
	public static Material defaultMaterial
	{
		[Address(RVA = "0x17F4568", Offset = "0x17F4568", Length = "0xD4")]
		[Token(Token = "0x600006D")]
		 get { } //Length: 212
	}

	[Token(Token = "0x1700001D")]
	internal static Material edgePickerMaterial
	{
		[Address(RVA = "0x17F48F4", Offset = "0x17F48F4", Length = "0x5C")]
		[Token(Token = "0x6000071")]
		internal get { } //Length: 92
	}

	[Token(Token = "0x1700001B")]
	internal static Material facePickerMaterial
	{
		[Address(RVA = "0x17F483C", Offset = "0x17F483C", Length = "0x5C")]
		[Token(Token = "0x600006F")]
		internal get { } //Length: 92
	}

	[Token(Token = "0x17000018")]
	public static bool geometryShadersSupported
	{
		[Address(RVA = "0x17F450C", Offset = "0x17F450C", Length = "0x5C")]
		[Token(Token = "0x600006C")]
		 get { } //Length: 92
	}

	[Token(Token = "0x1700001A")]
	internal static Shader selectionPickerShader
	{
		[Address(RVA = "0x17F47E0", Offset = "0x17F47E0", Length = "0x5C")]
		[Token(Token = "0x600006E")]
		internal get { } //Length: 92
	}

	[Token(Token = "0x17000020")]
	internal static Material ShapePreviewMaterial
	{
		[Address(RVA = "0x17F4FCC", Offset = "0x17F4FCC", Length = "0xD4")]
		[Token(Token = "0x6000077")]
		internal get { } //Length: 212
	}

	[Token(Token = "0x1700001E")]
	internal static Material triggerMaterial
	{
		[Address(RVA = "0x17F4950", Offset = "0x17F4950", Length = "0xFC")]
		[Token(Token = "0x6000072")]
		internal get { } //Length: 252
	}

	[Token(Token = "0x1700001C")]
	internal static Material vertexPickerMaterial
	{
		[Address(RVA = "0x17F4898", Offset = "0x17F4898", Length = "0x5C")]
		[Token(Token = "0x6000070")]
		internal get { } //Length: 92
	}

	[Address(RVA = "0x17F50A0", Offset = "0x17F50A0", Length = "0x10C")]
	[Token(Token = "0x6000078")]
	private static BuiltinMaterials() { }

	[Address(RVA = "0x17F4A4C", Offset = "0x17F4A4C", Length = "0xFC")]
	[Token(Token = "0x6000073")]
	internal static Material get_colliderMaterial() { }

	[Address(RVA = "0x17F4568", Offset = "0x17F4568", Length = "0xD4")]
	[Token(Token = "0x600006D")]
	public static Material get_defaultMaterial() { }

	[Address(RVA = "0x17F48F4", Offset = "0x17F48F4", Length = "0x5C")]
	[Token(Token = "0x6000071")]
	internal static Material get_edgePickerMaterial() { }

	[Address(RVA = "0x17F483C", Offset = "0x17F483C", Length = "0x5C")]
	[Token(Token = "0x600006F")]
	internal static Material get_facePickerMaterial() { }

	[Address(RVA = "0x17F450C", Offset = "0x17F450C", Length = "0x5C")]
	[Token(Token = "0x600006C")]
	public static bool get_geometryShadersSupported() { }

	[Address(RVA = "0x17F47E0", Offset = "0x17F47E0", Length = "0x5C")]
	[Token(Token = "0x600006E")]
	internal static Shader get_selectionPickerShader() { }

	[Address(RVA = "0x17F4FCC", Offset = "0x17F4FCC", Length = "0xD4")]
	[Token(Token = "0x6000077")]
	internal static Material get_ShapePreviewMaterial() { }

	[Address(RVA = "0x17F4950", Offset = "0x17F4950", Length = "0xFC")]
	[Token(Token = "0x6000072")]
	internal static Material get_triggerMaterial() { }

	[Address(RVA = "0x17F4898", Offset = "0x17F4898", Length = "0x5C")]
	[Token(Token = "0x6000070")]
	internal static Material get_vertexPickerMaterial() { }

	[Address(RVA = "0x17F463C", Offset = "0x17F463C", Length = "0x1A4")]
	[Token(Token = "0x6000075")]
	internal static Material GetDefaultMaterial() { }

	[Address(RVA = "0x17F4B48", Offset = "0x17F4B48", Length = "0x29C")]
	[Token(Token = "0x6000074")]
	internal static Material GetLegacyDiffuse() { }

	[Address(RVA = "0x17F4DE4", Offset = "0x17F4DE4", Length = "0x1E8")]
	[Token(Token = "0x6000076")]
	private static Material GetPreviewMaterial() { }

	[Address(RVA = "0x17F4068", Offset = "0x17F4068", Length = "0x424")]
	[Token(Token = "0x600006B")]
	private static void Init() { }

}

