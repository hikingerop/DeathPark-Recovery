namespace UnityEngine.TextCore.Text;

[ExcludeFromPreset]
[HelpURL("https://docs.unity3d.com/2023.3/Documentation/Manual/UIE-sprite.html")]
[Token(Token = "0x2000032")]
public class SpriteAsset : TextAsset
{
	[CompilerGenerated]
	[Token(Token = "0x2000033")]
	private sealed class <>c
	{
		[Token(Token = "0x400014A")]
		public static readonly <>c <>9; //Field offset: 0x0
		[Token(Token = "0x400014B")]
		public static Func<SpriteGlyph, UInt32> <>9__44_0; //Field offset: 0x8
		[Token(Token = "0x400014C")]
		public static Func<SpriteCharacter, UInt32> <>9__45_0; //Field offset: 0x10

		[Address(RVA = "0x1AF713C", Offset = "0x1AF713C", Length = "0x5C")]
		[Token(Token = "0x6000143")]
		private static <>c() { }

		[Address(RVA = "0x1AF7198", Offset = "0x1AF7198", Length = "0x8")]
		[Token(Token = "0x6000144")]
		public <>c() { }

		[Address(RVA = "0x1AF71B8", Offset = "0x1AF71B8", Length = "0x14")]
		[Token(Token = "0x6000146")]
		internal uint <SortCharacterTable>b__45_0(SpriteCharacter c) { }

		[Address(RVA = "0x1AF71A0", Offset = "0x1AF71A0", Length = "0x18")]
		[Token(Token = "0x6000145")]
		internal uint <SortGlyphTable>b__44_0(SpriteGlyph item) { }

	}

	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x400013E")]
	internal Dictionary<Int32, Int32> m_NameLookup; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x400013F")]
	internal Dictionary<UInt32, Int32> m_GlyphIndexLookup; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[SerializeField]
	[Token(Token = "0x4000140")]
	internal FaceInfo m_FaceInfo; //Field offset: 0x48
	[FieldOffset(Offset = "0xA8")]
	[FormerlySerializedAs("spriteSheet")]
	[SerializeField]
	[Token(Token = "0x4000141")]
	internal Texture m_SpriteAtlasTexture; //Field offset: 0xA8
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0xB0")]
	[Token(Token = "0x4000142")]
	private float <width>k__BackingField; //Field offset: 0xB0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0xB4")]
	[Token(Token = "0x4000143")]
	private float <height>k__BackingField; //Field offset: 0xB4
	[FieldOffset(Offset = "0xB8")]
	[SerializeField]
	[Token(Token = "0x4000144")]
	private List<SpriteCharacter> m_SpriteCharacterTable; //Field offset: 0xB8
	[FieldOffset(Offset = "0xC0")]
	[Token(Token = "0x4000145")]
	internal Dictionary<UInt32, SpriteCharacter> m_SpriteCharacterLookup; //Field offset: 0xC0
	[FieldOffset(Offset = "0xC8")]
	[SerializeField]
	[Token(Token = "0x4000146")]
	private List<SpriteGlyph> m_SpriteGlyphTable; //Field offset: 0xC8
	[FieldOffset(Offset = "0xD0")]
	[Token(Token = "0x4000147")]
	internal Dictionary<UInt32, SpriteGlyph> m_SpriteGlyphLookup; //Field offset: 0xD0
	[FieldOffset(Offset = "0xD8")]
	[SerializeField]
	[Token(Token = "0x4000148")]
	public List<SpriteAsset> fallbackSpriteAssets; //Field offset: 0xD8
	[FieldOffset(Offset = "0xE0")]
	[Token(Token = "0x4000149")]
	internal bool m_IsSpriteAssetLookupTablesDirty; //Field offset: 0xE0

	[Token(Token = "0x1700002C")]
	public internal FaceInfo faceInfo
	{
		[Address(RVA = "0x1AF5D14", Offset = "0x1AF5D14", Length = "0x10")]
		[Token(Token = "0x6000126")]
		 get { } //Length: 16
		[Address(RVA = "0x1AF5D24", Offset = "0x1AF5D24", Length = "0xC")]
		[Token(Token = "0x6000127")]
		internal set { } //Length: 12
	}

	[Token(Token = "0x1700002F")]
	internal float height
	{
		[Address(RVA = "0x1AF5D9C", Offset = "0x1AF5D9C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600012C")]
		internal get { } //Length: 8
		[Address(RVA = "0x1AF5DA4", Offset = "0x1AF5DA4", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600012D")]
		private set { } //Length: 8
	}

	[Token(Token = "0x17000031")]
	public internal Dictionary<UInt32, SpriteCharacter> spriteCharacterLookupTable
	{
		[Address(RVA = "0x1AF6318", Offset = "0x1AF6318", Length = "0x24")]
		[Token(Token = "0x6000130")]
		 get { } //Length: 36
		[Address(RVA = "0x1AF633C", Offset = "0x1AF633C", Length = "0x8")]
		[Token(Token = "0x6000131")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x17000030")]
	public internal List<SpriteCharacter> spriteCharacterTable
	{
		[Address(RVA = "0x1AF5DAC", Offset = "0x1AF5DAC", Length = "0x24")]
		[Token(Token = "0x600012E")]
		 get { } //Length: 36
		[Address(RVA = "0x1AF6310", Offset = "0x1AF6310", Length = "0x8")]
		[Token(Token = "0x600012F")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x17000032")]
	public internal List<SpriteGlyph> spriteGlyphTable
	{
		[Address(RVA = "0x1AF6344", Offset = "0x1AF6344", Length = "0x8")]
		[Token(Token = "0x6000132")]
		 get { } //Length: 8
		[Address(RVA = "0x1AF634C", Offset = "0x1AF634C", Length = "0x8")]
		[Token(Token = "0x6000133")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x1700002D")]
	public internal Texture spriteSheet
	{
		[Address(RVA = "0x1AF5D30", Offset = "0x1AF5D30", Length = "0x8")]
		[Token(Token = "0x6000128")]
		 get { } //Length: 8
		[Address(RVA = "0x1AF5D38", Offset = "0x1AF5D38", Length = "0x54")]
		[Token(Token = "0x6000129")]
		internal set { } //Length: 84
	}

	[Token(Token = "0x1700002E")]
	internal float width
	{
		[Address(RVA = "0x1AF5D8C", Offset = "0x1AF5D8C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600012A")]
		internal get { } //Length: 8
		[Address(RVA = "0x1AF5D94", Offset = "0x1AF5D94", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600012B")]
		private set { } //Length: 8
	}

	[Address(RVA = "0x1AF706C", Offset = "0x1AF706C", Length = "0xC8")]
	[Token(Token = "0x6000142")]
	public SpriteAsset() { }

	[Address(RVA = "0x1AF6354", Offset = "0x1AF6354", Length = "0x4")]
	[Token(Token = "0x6000134")]
	private void Awake() { }

	[Address(RVA = "0x1AF5D14", Offset = "0x1AF5D14", Length = "0x10")]
	[Token(Token = "0x6000126")]
	public FaceInfo get_faceInfo() { }

	[Address(RVA = "0x1AF5D9C", Offset = "0x1AF5D9C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600012C")]
	internal float get_height() { }

	[Address(RVA = "0x1AF6318", Offset = "0x1AF6318", Length = "0x24")]
	[Token(Token = "0x6000130")]
	public Dictionary<UInt32, SpriteCharacter> get_spriteCharacterLookupTable() { }

	[Address(RVA = "0x1AF5DAC", Offset = "0x1AF5DAC", Length = "0x24")]
	[Token(Token = "0x600012E")]
	public List<SpriteCharacter> get_spriteCharacterTable() { }

	[Address(RVA = "0x1AF6344", Offset = "0x1AF6344", Length = "0x8")]
	[Token(Token = "0x6000132")]
	public List<SpriteGlyph> get_spriteGlyphTable() { }

	[Address(RVA = "0x1AF5D30", Offset = "0x1AF5D30", Length = "0x8")]
	[Token(Token = "0x6000128")]
	public Texture get_spriteSheet() { }

	[Address(RVA = "0x1AF5D8C", Offset = "0x1AF5D8C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600012A")]
	internal float get_width() { }

	[Address(RVA = "0x1AF6380", Offset = "0x1AF6380", Length = "0x8C")]
	[Token(Token = "0x6000136")]
	public int GetSpriteIndexFromHashcode(int hashCode) { }

	[Address(RVA = "0x1AF64A4", Offset = "0x1AF64A4", Length = "0x40")]
	[Token(Token = "0x6000138")]
	public int GetSpriteIndexFromName(string name) { }

	[Address(RVA = "0x1AF640C", Offset = "0x1AF640C", Length = "0x98")]
	[Token(Token = "0x6000137")]
	public int GetSpriteIndexFromUnicode(uint unicode) { }

	[Address(RVA = "0x1AF68A0", Offset = "0x1AF68A0", Length = "0x2F8")]
	[Token(Token = "0x600013C")]
	public static SpriteAsset SearchForSpriteByHashCode(SpriteAsset spriteAsset, int hashCode, bool includeFallbacks, out int spriteIndex, TextSettings textSettings = null) { }

	[Address(RVA = "0x1AF6D2C", Offset = "0x1AF6D2C", Length = "0xC4")]
	[Token(Token = "0x600013E")]
	private static SpriteAsset SearchForSpriteByHashCodeInternal(SpriteAsset spriteAsset, int hashCode, bool searchFallbacks, HashSet<Int32> searchedSpriteAssets, out int spriteIndex) { }

	[Address(RVA = "0x1AF6B98", Offset = "0x1AF6B98", Length = "0x194")]
	[Token(Token = "0x600013D")]
	private static SpriteAsset SearchForSpriteByHashCodeInternal(List<SpriteAsset> spriteAssets, int hashCode, bool searchFallbacks, HashSet<Int32> searchedSpriteAssets, out int spriteIndex) { }

	[Address(RVA = "0x1AF64E4", Offset = "0x1AF64E4", Length = "0x168")]
	[Token(Token = "0x6000139")]
	public static SpriteAsset SearchForSpriteByUnicode(SpriteAsset spriteAsset, uint unicode, bool includeFallbacks, out int spriteIndex) { }

	[Address(RVA = "0x1AF664C", Offset = "0x1AF664C", Length = "0x190")]
	[Token(Token = "0x600013A")]
	private static SpriteAsset SearchForSpriteByUnicodeInternal(List<SpriteAsset> spriteAssets, uint unicode, bool includeFallbacks, HashSet<Int32> searchedSpriteAssets, out int spriteIndex) { }

	[Address(RVA = "0x1AF67DC", Offset = "0x1AF67DC", Length = "0xC4")]
	[Token(Token = "0x600013B")]
	private static SpriteAsset SearchForSpriteByUnicodeInternal(SpriteAsset spriteAsset, uint unicode, bool includeFallbacks, HashSet<Int32> searchedSpriteAssets, out int spriteIndex) { }

	[Address(RVA = "0x1AF5D24", Offset = "0x1AF5D24", Length = "0xC")]
	[Token(Token = "0x6000127")]
	internal void set_faceInfo(FaceInfo value) { }

	[Address(RVA = "0x1AF5DA4", Offset = "0x1AF5DA4", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600012D")]
	private void set_height(float value) { }

	[Address(RVA = "0x1AF633C", Offset = "0x1AF633C", Length = "0x8")]
	[Token(Token = "0x6000131")]
	internal void set_spriteCharacterLookupTable(Dictionary<UInt32, SpriteCharacter> value) { }

	[Address(RVA = "0x1AF6310", Offset = "0x1AF6310", Length = "0x8")]
	[Token(Token = "0x600012F")]
	internal void set_spriteCharacterTable(List<SpriteCharacter> value) { }

	[Address(RVA = "0x1AF634C", Offset = "0x1AF634C", Length = "0x8")]
	[Token(Token = "0x6000133")]
	internal void set_spriteGlyphTable(List<SpriteGlyph> value) { }

	[Address(RVA = "0x1AF5D38", Offset = "0x1AF5D38", Length = "0x54")]
	[Token(Token = "0x6000129")]
	internal void set_spriteSheet(Texture value) { }

	[Address(RVA = "0x1AF5D94", Offset = "0x1AF5D94", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600012B")]
	private void set_width(float value) { }

	[Address(RVA = "0x1AF6F20", Offset = "0x1AF6F20", Length = "0x134")]
	[Token(Token = "0x6000140")]
	internal void SortCharacterTable() { }

	[Address(RVA = "0x1AF7054", Offset = "0x1AF7054", Length = "0x18")]
	[Token(Token = "0x6000141")]
	internal void SortGlyphAndCharacterTables() { }

	[Address(RVA = "0x1AF6DF0", Offset = "0x1AF6DF0", Length = "0x130")]
	[Token(Token = "0x600013F")]
	public void SortGlyphTable() { }

	[Address(RVA = "0x1AF5DD0", Offset = "0x1AF5DD0", Length = "0x540")]
	[Token(Token = "0x6000135")]
	public void UpdateLookupTables() { }

}

