namespace UnityEngine.UIElements;

[Token(Token = "0x2000008")]
internal class DynamicAtlas : AtlasBase
{
	[Token(Token = "0x2000009")]
	public class TextureInfo : LinkedPoolItem<TextureInfo>
	{
		[Token(Token = "0x4000017")]
		public static readonly LinkedPool<TextureInfo> pool; //Field offset: 0x0
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000013")]
		public DynamicAtlasPage page; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000014")]
		public int counter; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000015")]
		public Alloc2D alloc; //Field offset: 0x28
		[FieldOffset(Offset = "0x58")]
		[Token(Token = "0x4000016")]
		public RectInt rect; //Field offset: 0x58

		[Address(RVA = "0x1B20F30", Offset = "0x1B20F30", Length = "0x130")]
		[Token(Token = "0x600002A")]
		private static TextureInfo() { }

		[Address(RVA = "0x1B20EBC", Offset = "0x1B20EBC", Length = "0x48")]
		[Token(Token = "0x6000029")]
		public TextureInfo() { }

		[Address(RVA = "0x1B20E6C", Offset = "0x1B20E6C", Length = "0x50")]
		[Token(Token = "0x6000027")]
		private static TextureInfo Create() { }

		[Address(RVA = "0x1B20F04", Offset = "0x1B20F04", Length = "0x2C")]
		[Token(Token = "0x6000028")]
		private static void Reset(TextureInfo info) { }

	}

	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000009")]
	private Dictionary<Texture, TextureInfo> m_Database; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400000A")]
	private DynamicAtlasPage m_PointPage; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x400000B")]
	private DynamicAtlasPage m_BilinearPage; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x400000C")]
	private ColorSpace m_ColorSpace; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x400000D")]
	private List<IPanel> m_Panels; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x400000E")]
	private int m_MinAtlasSize; //Field offset: 0x40
	[FieldOffset(Offset = "0x44")]
	[Token(Token = "0x400000F")]
	private int m_MaxAtlasSize; //Field offset: 0x44
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x4000010")]
	private int m_MaxSubTextureSize; //Field offset: 0x48
	[FieldOffset(Offset = "0x4C")]
	[Token(Token = "0x4000011")]
	private DynamicAtlasFilters m_ActiveFilters; //Field offset: 0x4C
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4000012")]
	private DynamicAtlasCustomFilter m_CustomFilter; //Field offset: 0x50

	[Token(Token = "0x17000005")]
	public DynamicAtlasFilters activeFilters
	{
		[Address(RVA = "0x1B20D0C", Offset = "0x1B20D0C", Length = "0x24")]
		[Token(Token = "0x6000022")]
		 set { } //Length: 36
	}

	[Token(Token = "0x17000007")]
	public DynamicAtlasCustomFilter customFilter
	{
		[Address(RVA = "0x1B20D54", Offset = "0x1B20D54", Length = "0x48")]
		[Token(Token = "0x6000025")]
		 set { } //Length: 72
	}

	[Token(Token = "0x17000004")]
	public static DynamicAtlasFilters defaultFilters
	{
		[Address(RVA = "0x1B20D04", Offset = "0x1B20D04", Length = "0x8")]
		[Token(Token = "0x6000021")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000001")]
	internal bool isInitialized
	{
		[Address(RVA = "0x1B20300", Offset = "0x1B20300", Length = "0x20")]
		[Token(Token = "0x6000014")]
		internal get { } //Length: 32
	}

	[Token(Token = "0x17000003")]
	public int maxAtlasSize
	{
		[Address(RVA = "0x1B20CE0", Offset = "0x1B20CE0", Length = "0x24")]
		[Token(Token = "0x6000020")]
		 set { } //Length: 36
	}

	[Token(Token = "0x17000006")]
	public int maxSubTextureSize
	{
		[Address(RVA = "0x1B20CB4", Offset = "0x1B20CB4", Length = "0x8")]
		[Token(Token = "0x6000023")]
		 get { } //Length: 8
		[Address(RVA = "0x1B20D30", Offset = "0x1B20D30", Length = "0x24")]
		[Token(Token = "0x6000024")]
		 set { } //Length: 36
	}

	[Token(Token = "0x17000002")]
	public int minAtlasSize
	{
		[Address(RVA = "0x1B20CBC", Offset = "0x1B20CBC", Length = "0x24")]
		[Token(Token = "0x600001F")]
		 set { } //Length: 36
	}

	[Address(RVA = "0x1B20D9C", Offset = "0x1B20D9C", Length = "0xD0")]
	[Token(Token = "0x6000026")]
	public DynamicAtlas() { }

	[Address(RVA = "0x1B20440", Offset = "0x1B20440", Length = "0x78")]
	[Token(Token = "0x6000019")]
	private void DestroyPages() { }

	[Address(RVA = "0x1B20D04", Offset = "0x1B20D04", Length = "0x8")]
	[Token(Token = "0x6000021")]
	public static DynamicAtlasFilters get_defaultFilters() { }

	[Address(RVA = "0x1B20300", Offset = "0x1B20300", Length = "0x20")]
	[Token(Token = "0x6000014")]
	internal bool get_isInitialized() { }

	[Address(RVA = "0x1B20CB4", Offset = "0x1B20CB4", Length = "0x8")]
	[Token(Token = "0x6000023")]
	public int get_maxSubTextureSize() { }

	[Address(RVA = "0x1B2056C", Offset = "0x1B2056C", Length = "0x108")]
	[Token(Token = "0x6000018")]
	private void InitPages() { }

	[Address(RVA = "0x1B20B4C", Offset = "0x1B20B4C", Length = "0x30")]
	[Token(Token = "0x600001D")]
	internal static bool IsTextureFormatSupported(TextureFormat format) { }

	[Address(RVA = "0x1B20B7C", Offset = "0x1B20B7C", Length = "0x138")]
	[Token(Token = "0x600001E")]
	public override bool IsTextureValid(Texture2D texture, FilterMode atlasFilterMode) { }

	[Address(RVA = "0x1B20320", Offset = "0x1B20320", Length = "0x88")]
	[Token(Token = "0x6000015")]
	protected virtual void OnAssignedToPanel(IPanel panel) { }

	[Address(RVA = "0x1B203A8", Offset = "0x1B203A8", Length = "0x98")]
	[Token(Token = "0x6000016")]
	protected virtual void OnRemovedFromPanel(IPanel panel) { }

	[Address(RVA = "0x1B20AE4", Offset = "0x1B20AE4", Length = "0x68")]
	[Token(Token = "0x600001C")]
	protected virtual void OnUpdateDynamicTextures(IPanel panel) { }

	[Address(RVA = "0x1B204B8", Offset = "0x1B204B8", Length = "0xB4")]
	[Token(Token = "0x6000017")]
	public virtual void Reset() { }

	[Address(RVA = "0x1B209B8", Offset = "0x1B209B8", Length = "0x12C")]
	[Token(Token = "0x600001B")]
	public virtual void ReturnAtlas(VisualElement ve, Texture2D src, TextureId atlas) { }

	[Address(RVA = "0x1B20D0C", Offset = "0x1B20D0C", Length = "0x24")]
	[Token(Token = "0x6000022")]
	public void set_activeFilters(DynamicAtlasFilters value) { }

	[Address(RVA = "0x1B20D54", Offset = "0x1B20D54", Length = "0x48")]
	[Token(Token = "0x6000025")]
	public void set_customFilter(DynamicAtlasCustomFilter value) { }

	[Address(RVA = "0x1B20CE0", Offset = "0x1B20CE0", Length = "0x24")]
	[Token(Token = "0x6000020")]
	public void set_maxAtlasSize(int value) { }

	[Address(RVA = "0x1B20D30", Offset = "0x1B20D30", Length = "0x24")]
	[Token(Token = "0x6000024")]
	public void set_maxSubTextureSize(int value) { }

	[Address(RVA = "0x1B20CBC", Offset = "0x1B20CBC", Length = "0x24")]
	[Token(Token = "0x600001F")]
	public void set_minAtlasSize(int value) { }

	[Address(RVA = "0x1B20674", Offset = "0x1B20674", Length = "0x344")]
	[Token(Token = "0x600001A")]
	public virtual bool TryGetAtlas(VisualElement ve, Texture2D src, out TextureId atlas, out RectInt atlasRect) { }

}

