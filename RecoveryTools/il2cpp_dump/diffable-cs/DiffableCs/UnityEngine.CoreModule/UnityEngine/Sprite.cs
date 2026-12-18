namespace UnityEngine;

[ExcludeFromPreset]
[NativeHeader("Runtime/Graphics/SpriteUtility.h")]
[NativeHeader("Runtime/2D/Common/SpriteDataAccess.h")]
[NativeHeader("Runtime/2D/Common/ScriptBindings/SpritesMarshalling.h")]
[NativeType("Runtime/Graphics/SpriteFrame.h")]
[Token(Token = "0x200007F")]
public sealed class Sprite : object
{

	[Token(Token = "0x1700002E")]
	public Texture2D associatedAlphaSplitTexture
	{
		[Address(RVA = "0x19F1CC4", Offset = "0x19F1CC4", Length = "0x94")]
		[NativeMethod("GetAlphaTexture")]
		[Token(Token = "0x6000151")]
		 get { } //Length: 148
	}

	[Token(Token = "0x1700002B")]
	public Vector4 border
	{
		[Address(RVA = "0x19F1A68", Offset = "0x19F1A68", Length = "0x94")]
		[Token(Token = "0x600014E")]
		 get { } //Length: 148
	}

	[Token(Token = "0x17000029")]
	public Bounds bounds
	{
		[Address(RVA = "0x19F18A8", Offset = "0x19F18A8", Length = "0xA4")]
		[Token(Token = "0x600014C")]
		 get { } //Length: 164
	}

	[Token(Token = "0x17000030")]
	public bool packed
	{
		[Address(RVA = "0x19F1E60", Offset = "0x19F1E60", Length = "0x18")]
		[Token(Token = "0x6000153")]
		 get { } //Length: 24
	}

	[Token(Token = "0x17000031")]
	public SpritePackingRotation packingRotation
	{
		[Address(RVA = "0x19F1E78", Offset = "0x19F1E78", Length = "0x4")]
		[Token(Token = "0x6000154")]
		 get { } //Length: 4
	}

	[Token(Token = "0x1700002F")]
	public Vector2 pivot
	{
		[Address(RVA = "0x19F1D94", Offset = "0x19F1D94", Length = "0x88")]
		[NativeMethod("GetPivotInPixels")]
		[Token(Token = "0x6000152")]
		 get { } //Length: 136
	}

	[Token(Token = "0x1700002D")]
	public float pixelsPerUnit
	{
		[Address(RVA = "0x19F1C10", Offset = "0x19F1C10", Length = "0x78")]
		[NativeMethod("GetPixelsToUnits")]
		[Token(Token = "0x6000150")]
		 get { } //Length: 120
	}

	[Token(Token = "0x1700002A")]
	public Rect rect
	{
		[Address(RVA = "0x19F1990", Offset = "0x19F1990", Length = "0x94")]
		[Token(Token = "0x600014D")]
		 get { } //Length: 148
	}

	[Token(Token = "0x1700002C")]
	public Texture2D texture
	{
		[Address(RVA = "0x19F1B40", Offset = "0x19F1B40", Length = "0x94")]
		[Token(Token = "0x600014F")]
		 get { } //Length: 148
	}

	[Token(Token = "0x17000033")]
	public UInt16[] triangles
	{
		[Address(RVA = "0x19F1F30", Offset = "0x19F1F30", Length = "0x78")]
		[FreeFunction("SpriteAccessLegacy::GetSpriteIndices", HasExplicitThis = True)]
		[Token(Token = "0x6000156")]
		 get { } //Length: 120
	}

	[Token(Token = "0x17000034")]
	public Vector2[] uv
	{
		[Address(RVA = "0x19F1FE4", Offset = "0x19F1FE4", Length = "0x78")]
		[FreeFunction("SpriteAccessLegacy::GetSpriteUVs", HasExplicitThis = True)]
		[Token(Token = "0x6000157")]
		 get { } //Length: 120
	}

	[Token(Token = "0x17000032")]
	public Vector2[] vertices
	{
		[Address(RVA = "0x19F1E7C", Offset = "0x19F1E7C", Length = "0x78")]
		[FreeFunction("SpriteAccessLegacy::GetSpriteVertices", HasExplicitThis = True)]
		[Token(Token = "0x6000155")]
		 get { } //Length: 120
	}

	[Address(RVA = "0x19F12C0", Offset = "0x19F12C0", Length = "0x58")]
	[RequiredByNativeCode]
	[Token(Token = "0x6000145")]
	private Sprite() { }

	[Address(RVA = "0x19F260C", Offset = "0x19F260C", Length = "0x14")]
	[Token(Token = "0x600015E")]
	public static Sprite Create(Texture2D texture, Rect rect, Vector2 pivot) { }

	[Address(RVA = "0x19F2600", Offset = "0x19F2600", Length = "0xC")]
	[Token(Token = "0x600015D")]
	public static Sprite Create(Texture2D texture, Rect rect, Vector2 pivot, float pixelsPerUnit) { }

	[Address(RVA = "0x19F25F8", Offset = "0x19F25F8", Length = "0x8")]
	[Token(Token = "0x600015C")]
	public static Sprite Create(Texture2D texture, Rect rect, Vector2 pivot, float pixelsPerUnit, uint extrude) { }

	[Address(RVA = "0x19F2510", Offset = "0x19F2510", Length = "0xE8")]
	[Token(Token = "0x600015B")]
	public static Sprite Create(Texture2D texture, Rect rect, Vector2 pivot, float pixelsPerUnit, uint extrude, SpriteMeshType meshType) { }

	[Address(RVA = "0x19F24FC", Offset = "0x19F24FC", Length = "0x14")]
	[Token(Token = "0x600015A")]
	public static Sprite Create(Texture2D texture, Rect rect, Vector2 pivot, float pixelsPerUnit, uint extrude, SpriteMeshType meshType, Vector4 border) { }

	[Address(RVA = "0x19F2098", Offset = "0x19F2098", Length = "0x10")]
	[Token(Token = "0x6000158")]
	public static Sprite Create(Texture2D texture, Rect rect, Vector2 pivot, float pixelsPerUnit, uint extrude, SpriteMeshType meshType, Vector4 border, bool generateFallbackPhysicsShape) { }

	[Address(RVA = "0x19F20A8", Offset = "0x19F20A8", Length = "0x454")]
	[Token(Token = "0x6000159")]
	public static Sprite Create(Texture2D texture, Rect rect, Vector2 pivot, float pixelsPerUnit, uint extrude, SpriteMeshType meshType, Vector4 border, bool generateFallbackPhysicsShape, SecondarySpriteTexture[] secondaryTextures) { }

	[Address(RVA = "0x19F1708", Offset = "0x19F1708", Length = "0x104")]
	[FreeFunction("SpritesBindings::CreateSprite", ThrowsException = True)]
	[Token(Token = "0x600014B")]
	internal static Sprite CreateSprite(Texture2D texture, Rect rect, Vector2 pivot, float pixelsPerUnit, uint extrude, SpriteMeshType meshType, Vector4 border, bool generateFallbackPhysicsShape, SecondarySpriteTexture[] secondaryTexture) { }

	[Address(RVA = "0x19F180C", Offset = "0x19F180C", Length = "0x9C")]
	[Token(Token = "0x6000164")]
	private static IntPtr CreateSprite_Injected(IntPtr texture, in Rect rect, in Vector2 pivot, float pixelsPerUnit, uint extrude, SpriteMeshType meshType, in Vector4 border, bool generateFallbackPhysicsShape, SecondarySpriteTexture[] secondaryTexture) { }

	[Address(RVA = "0x19F1CC4", Offset = "0x19F1CC4", Length = "0x94")]
	[NativeMethod("GetAlphaTexture")]
	[Token(Token = "0x6000151")]
	public Texture2D get_associatedAlphaSplitTexture() { }

	[Address(RVA = "0x19F1D58", Offset = "0x19F1D58", Length = "0x3C")]
	[Token(Token = "0x600016A")]
	private static IntPtr get_associatedAlphaSplitTexture_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x19F1A68", Offset = "0x19F1A68", Length = "0x94")]
	[Token(Token = "0x600014E")]
	public Vector4 get_border() { }

	[Address(RVA = "0x19F1AFC", Offset = "0x19F1AFC", Length = "0x44")]
	[Token(Token = "0x6000167")]
	private static void get_border_Injected(IntPtr _unity_self, out Vector4 ret) { }

	[Address(RVA = "0x19F18A8", Offset = "0x19F18A8", Length = "0xA4")]
	[Token(Token = "0x600014C")]
	public Bounds get_bounds() { }

	[Address(RVA = "0x19F194C", Offset = "0x19F194C", Length = "0x44")]
	[Token(Token = "0x6000165")]
	private static void get_bounds_Injected(IntPtr _unity_self, out Bounds ret) { }

	[Address(RVA = "0x19F1E60", Offset = "0x19F1E60", Length = "0x18")]
	[Token(Token = "0x6000153")]
	public bool get_packed() { }

	[Address(RVA = "0x19F1E78", Offset = "0x19F1E78", Length = "0x4")]
	[Token(Token = "0x6000154")]
	public SpritePackingRotation get_packingRotation() { }

	[Address(RVA = "0x19F1D94", Offset = "0x19F1D94", Length = "0x88")]
	[NativeMethod("GetPivotInPixels")]
	[Token(Token = "0x6000152")]
	public Vector2 get_pivot() { }

	[Address(RVA = "0x19F1E1C", Offset = "0x19F1E1C", Length = "0x44")]
	[Token(Token = "0x600016B")]
	private static void get_pivot_Injected(IntPtr _unity_self, out Vector2 ret) { }

	[Address(RVA = "0x19F1C10", Offset = "0x19F1C10", Length = "0x78")]
	[NativeMethod("GetPixelsToUnits")]
	[Token(Token = "0x6000150")]
	public float get_pixelsPerUnit() { }

	[Address(RVA = "0x19F1C88", Offset = "0x19F1C88", Length = "0x3C")]
	[Token(Token = "0x6000169")]
	private static float get_pixelsPerUnit_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x19F1990", Offset = "0x19F1990", Length = "0x94")]
	[Token(Token = "0x600014D")]
	public Rect get_rect() { }

	[Address(RVA = "0x19F1A24", Offset = "0x19F1A24", Length = "0x44")]
	[Token(Token = "0x6000166")]
	private static void get_rect_Injected(IntPtr _unity_self, out Rect ret) { }

	[Address(RVA = "0x19F1B40", Offset = "0x19F1B40", Length = "0x94")]
	[Token(Token = "0x600014F")]
	public Texture2D get_texture() { }

	[Address(RVA = "0x19F1BD4", Offset = "0x19F1BD4", Length = "0x3C")]
	[Token(Token = "0x6000168")]
	private static IntPtr get_texture_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x19F1F30", Offset = "0x19F1F30", Length = "0x78")]
	[FreeFunction("SpriteAccessLegacy::GetSpriteIndices", HasExplicitThis = True)]
	[Token(Token = "0x6000156")]
	public UInt16[] get_triangles() { }

	[Address(RVA = "0x19F1FA8", Offset = "0x19F1FA8", Length = "0x3C")]
	[Token(Token = "0x600016D")]
	private static UInt16[] get_triangles_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x19F1FE4", Offset = "0x19F1FE4", Length = "0x78")]
	[FreeFunction("SpriteAccessLegacy::GetSpriteUVs", HasExplicitThis = True)]
	[Token(Token = "0x6000157")]
	public Vector2[] get_uv() { }

	[Address(RVA = "0x19F205C", Offset = "0x19F205C", Length = "0x3C")]
	[Token(Token = "0x600016E")]
	private static Vector2[] get_uv_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x19F1E7C", Offset = "0x19F1E7C", Length = "0x78")]
	[FreeFunction("SpriteAccessLegacy::GetSpriteVertices", HasExplicitThis = True)]
	[Token(Token = "0x6000155")]
	public Vector2[] get_vertices() { }

	[Address(RVA = "0x19F1EF4", Offset = "0x19F1EF4", Length = "0x3C")]
	[Token(Token = "0x600016C")]
	private static Vector2[] get_vertices_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x19F1480", Offset = "0x19F1480", Length = "0x94")]
	[Token(Token = "0x6000148")]
	internal Vector4 GetInnerUVs() { }

	[Address(RVA = "0x19F1514", Offset = "0x19F1514", Length = "0x44")]
	[Token(Token = "0x6000161")]
	private static void GetInnerUVs_Injected(IntPtr _unity_self, out Vector4 ret) { }

	[Address(RVA = "0x19F1558", Offset = "0x19F1558", Length = "0x94")]
	[Token(Token = "0x6000149")]
	internal Vector4 GetOuterUVs() { }

	[Address(RVA = "0x19F15EC", Offset = "0x19F15EC", Length = "0x44")]
	[Token(Token = "0x6000162")]
	private static void GetOuterUVs_Injected(IntPtr _unity_self, out Vector4 ret) { }

	[Address(RVA = "0x19F13CC", Offset = "0x19F13CC", Length = "0x78")]
	[Token(Token = "0x6000147")]
	internal int GetPacked() { }

	[Address(RVA = "0x19F1444", Offset = "0x19F1444", Length = "0x3C")]
	[Token(Token = "0x6000160")]
	private static int GetPacked_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x19F1318", Offset = "0x19F1318", Length = "0x78")]
	[Token(Token = "0x6000146")]
	internal int GetPackingRotation() { }

	[Address(RVA = "0x19F1390", Offset = "0x19F1390", Length = "0x3C")]
	[Token(Token = "0x600015F")]
	private static int GetPackingRotation_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x19F1630", Offset = "0x19F1630", Length = "0x94")]
	[Token(Token = "0x600014A")]
	internal Vector4 GetPadding() { }

	[Address(RVA = "0x19F16C4", Offset = "0x19F16C4", Length = "0x44")]
	[Token(Token = "0x6000163")]
	private static void GetPadding_Injected(IntPtr _unity_self, out Vector4 ret) { }

}

