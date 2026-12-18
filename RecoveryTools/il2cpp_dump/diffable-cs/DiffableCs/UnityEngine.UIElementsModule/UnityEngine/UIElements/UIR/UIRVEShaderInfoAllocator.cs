namespace UnityEngine.UIElements.UIR;

[Token(Token = "0x2000565")]
internal class UIRVEShaderInfoAllocator
{
	[Token(Token = "0x40012F7")]
	private static readonly Vector2Int identityTransformTexel; //Field offset: 0x0
	[Token(Token = "0x40012F8")]
	private static readonly Vector2Int infiniteClipRectTexel; //Field offset: 0x8
	[Token(Token = "0x40012F9")]
	private static readonly Vector2Int fullOpacityTexel; //Field offset: 0x10
	[Token(Token = "0x40012FA")]
	private static readonly Vector2Int clearColorTexel; //Field offset: 0x18
	[Token(Token = "0x40012FB")]
	private static readonly Vector2Int defaultTextCoreSettingsTexel; //Field offset: 0x20
	[Token(Token = "0x40012FC")]
	private static readonly Matrix4x4 identityTransformValue; //Field offset: 0x28
	[Token(Token = "0x40012FD")]
	private static readonly Vector4 identityTransformRow0Value; //Field offset: 0x68
	[Token(Token = "0x40012FE")]
	private static readonly Vector4 identityTransformRow1Value; //Field offset: 0x78
	[Token(Token = "0x40012FF")]
	private static readonly Vector4 identityTransformRow2Value; //Field offset: 0x88
	[Token(Token = "0x4001300")]
	private static readonly Vector4 infiniteClipRectValue; //Field offset: 0x98
	[Token(Token = "0x4001301")]
	private static readonly Vector4 fullOpacityValue; //Field offset: 0xA8
	[Token(Token = "0x4001302")]
	private static readonly Vector4 clearColorValue; //Field offset: 0xB8
	[Token(Token = "0x4001303")]
	private static readonly TextCoreSettings defaultTextCoreSettingsValue; //Field offset: 0xC8
	[Token(Token = "0x4001304")]
	public static readonly BMPAlloc identityTransform; //Field offset: 0x108
	[Token(Token = "0x4001305")]
	public static readonly BMPAlloc infiniteClipRect; //Field offset: 0x110
	[Token(Token = "0x4001306")]
	public static readonly BMPAlloc fullOpacity; //Field offset: 0x118
	[Token(Token = "0x4001307")]
	public static readonly BMPAlloc clearColor; //Field offset: 0x120
	[Token(Token = "0x4001308")]
	public static readonly BMPAlloc defaultTextCoreSettings; //Field offset: 0x128
	[Token(Token = "0x4001309")]
	private static int s_DefaultShaderInfoTextureRefCount; //Field offset: 0x130
	[Token(Token = "0x400130A")]
	private static Texture2D s_DefaultShaderInfoTexture; //Field offset: 0x138
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40012EF")]
	private BaseShaderInfoStorage m_Storage; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40012F0")]
	private BitmapAllocator32 m_TransformAllocator; //Field offset: 0x18
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x40012F1")]
	private BitmapAllocator32 m_ClipRectAllocator; //Field offset: 0x38
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x40012F2")]
	private BitmapAllocator32 m_OpacityAllocator; //Field offset: 0x58
	[FieldOffset(Offset = "0x78")]
	[Token(Token = "0x40012F3")]
	private BitmapAllocator32 m_ColorAllocator; //Field offset: 0x78
	[FieldOffset(Offset = "0x98")]
	[Token(Token = "0x40012F4")]
	private BitmapAllocator32 m_TextSettingsAllocator; //Field offset: 0x98
	[FieldOffset(Offset = "0xB8")]
	[Token(Token = "0x40012F5")]
	private bool m_StorageReallyCreated; //Field offset: 0xB8
	[FieldOffset(Offset = "0xBC")]
	[Token(Token = "0x40012F6")]
	private ColorSpace m_ColorSpace; //Field offset: 0xBC

	[Token(Token = "0x170009BC")]
	public Texture atlas
	{
		[Address(RVA = "0x1BE4BB4", Offset = "0x1BE4BB4", Length = "0x84")]
		[Token(Token = "0x6002654")]
		 get { } //Length: 132
	}

	[Token(Token = "0x170009BB")]
	private static int pageHeight
	{
		[Address(RVA = "0x1BE4680", Offset = "0x1BE4680", Length = "0x8")]
		[Token(Token = "0x600264F")]
		private get { } //Length: 8
	}

	[Token(Token = "0x170009BA")]
	private static int pageWidth
	{
		[Address(RVA = "0x1BE4678", Offset = "0x1BE4678", Length = "0x8")]
		[Token(Token = "0x600264E")]
		private get { } //Length: 8
	}

	[Address(RVA = "0x1BE55C0", Offset = "0x1BE55C0", Length = "0x1BC")]
	[Token(Token = "0x600266D")]
	private static UIRVEShaderInfoAllocator() { }

	[Address(RVA = "0x1BE4C38", Offset = "0x1BE4C38", Length = "0x174")]
	[Token(Token = "0x6002655")]
	public UIRVEShaderInfoAllocator(ColorSpace colorSpace) { }

	[Address(RVA = "0x1BE4688", Offset = "0x1BE4688", Length = "0x2BC")]
	[Token(Token = "0x6002650")]
	private static void AcquireDefaultShaderInfoTexture() { }

	[Address(RVA = "0x1BE0334", Offset = "0x1BE0334", Length = "0x28")]
	[Token(Token = "0x600265A")]
	public BMPAlloc AllocClipRect() { }

	[Address(RVA = "0x1BE0FE4", Offset = "0x1BE0FE4", Length = "0x28")]
	[Token(Token = "0x600265C")]
	public BMPAlloc AllocColor() { }

	[Address(RVA = "0x1BE035C", Offset = "0x1BE035C", Length = "0x28")]
	[Token(Token = "0x600265B")]
	public BMPAlloc AllocOpacity() { }

	[Address(RVA = "0x1BE0BEC", Offset = "0x1BE0BEC", Length = "0x28")]
	[Token(Token = "0x600265D")]
	public BMPAlloc AllocTextCoreSettings(TextCoreSettings settings) { }

	[Address(RVA = "0x1BE49FC", Offset = "0x1BE49FC", Length = "0x50")]
	[Token(Token = "0x6002652")]
	private static Vector2Int AllocToTexelCoord(ref BitmapAllocator32 allocator, BMPAlloc alloc) { }

	[Address(RVA = "0x1BDF11C", Offset = "0x1BDF11C", Length = "0x28")]
	[Token(Token = "0x6002659")]
	public BMPAlloc AllocTransform() { }

	[Address(RVA = "0x1BE4A4C", Offset = "0x1BE4A4C", Length = "0x168")]
	[Token(Token = "0x6002653")]
	private static bool AtlasRectMatchesPage(ref BitmapAllocator32 allocator, BMPAlloc defAlloc, RectInt atlasRect) { }

	[Address(RVA = "0x1BE52DC", Offset = "0x1BE52DC", Length = "0xFC")]
	[Token(Token = "0x6002669")]
	public Color32 ClipRectAllocToVertexData(BMPAlloc alloc) { }

	[Address(RVA = "0x1BE53D8", Offset = "0x1BE53D8", Length = "0xF4")]
	[Token(Token = "0x600266B")]
	public Color32 ColorAllocToVertexData(BMPAlloc alloc) { }

	[Address(RVA = "0x1BE5164", Offset = "0x1BE5164", Length = "0x64")]
	[Token(Token = "0x6002657")]
	public void Dispose() { }

	[Address(RVA = "0x1BDFCF8", Offset = "0x1BDFCF8", Length = "0x98")]
	[Token(Token = "0x6002664")]
	public void FreeClipRect(BMPAlloc alloc) { }

	[Address(RVA = "0x1BDFC60", Offset = "0x1BDFC60", Length = "0x98")]
	[Token(Token = "0x6002666")]
	public void FreeColor(BMPAlloc alloc) { }

	[Address(RVA = "0x1BDFBC8", Offset = "0x1BDFBC8", Length = "0x98")]
	[Token(Token = "0x6002665")]
	public void FreeOpacity(BMPAlloc alloc) { }

	[Address(RVA = "0x1BDFB30", Offset = "0x1BDFB30", Length = "0x98")]
	[Token(Token = "0x6002667")]
	public void FreeTextCoreSettings(BMPAlloc alloc) { }

	[Address(RVA = "0x1BDFD90", Offset = "0x1BDFD90", Length = "0x98")]
	[Token(Token = "0x6002663")]
	public void FreeTransform(BMPAlloc alloc) { }

	[Address(RVA = "0x1BE4BB4", Offset = "0x1BE4BB4", Length = "0x84")]
	[Token(Token = "0x6002654")]
	public Texture get_atlas() { }

	[Address(RVA = "0x1BE4680", Offset = "0x1BE4680", Length = "0x8")]
	[Token(Token = "0x600264F")]
	private static int get_pageHeight() { }

	[Address(RVA = "0x1BE4678", Offset = "0x1BE4678", Length = "0x8")]
	[Token(Token = "0x600264E")]
	private static int get_pageWidth() { }

	[Address(RVA = "0x1BE51C8", Offset = "0x1BE51C8", Length = "0x18")]
	[Token(Token = "0x6002658")]
	public void IssuePendingStorageChanges() { }

	[Address(RVA = "0x1BDD064", Offset = "0x1BDD064", Length = "0xF4")]
	[Token(Token = "0x600266A")]
	public Color32 OpacityAllocToVertexData(BMPAlloc alloc) { }

	[Address(RVA = "0x1BE4DAC", Offset = "0x1BE4DAC", Length = "0x3B8")]
	[Token(Token = "0x6002656")]
	private void ReallyCreateStorage() { }

	[Address(RVA = "0x1BE4944", Offset = "0x1BE4944", Length = "0xB8")]
	[Token(Token = "0x6002651")]
	private static void ReleaseDefaultShaderInfoTexture() { }

	[Address(RVA = "0x1BE0480", Offset = "0x1BE0480", Length = "0x110")]
	[Token(Token = "0x600265F")]
	public void SetClipRectValue(BMPAlloc alloc, Vector4 clipRect) { }

	[Address(RVA = "0x1BE100C", Offset = "0x1BE100C", Length = "0x158")]
	[Token(Token = "0x6002661")]
	public void SetColorValue(BMPAlloc alloc, Color color) { }

	[Address(RVA = "0x1BE0384", Offset = "0x1BE0384", Length = "0xFC")]
	[Token(Token = "0x6002660")]
	public void SetOpacityValue(BMPAlloc alloc, float opacity) { }

	[Address(RVA = "0x1BE0C14", Offset = "0x1BE0C14", Length = "0x2C0")]
	[Token(Token = "0x6002662")]
	public void SetTextCoreSettingValue(BMPAlloc alloc, TextCoreSettings settings) { }

	[Address(RVA = "0x1BDF534", Offset = "0x1BDF534", Length = "0x15C")]
	[Token(Token = "0x600265E")]
	public void SetTransformValue(BMPAlloc alloc, Matrix4x4 xform) { }

	[Address(RVA = "0x1BE54CC", Offset = "0x1BE54CC", Length = "0xF4")]
	[Token(Token = "0x600266C")]
	public Color32 TextCoreSettingsToVertexData(BMPAlloc alloc) { }

	[Address(RVA = "0x1BE51E0", Offset = "0x1BE51E0", Length = "0xFC")]
	[Token(Token = "0x6002668")]
	public Color32 TransformAllocToVertexData(BMPAlloc alloc) { }

}

