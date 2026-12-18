namespace UnityEngine.TextCore.Text;

[ExcludeFromPreset]
[NativeHeader("Modules/TextCoreTextEngine/Native/FontAsset.h")]
[Token(Token = "0x200002E")]
public class FontAsset : TextAsset
{
	[CompilerGenerated]
	[Token(Token = "0x200002F")]
	private sealed class <>c
	{
		[Token(Token = "0x4000139")]
		public static readonly <>c <>9; //Field offset: 0x0
		[Token(Token = "0x400013A")]
		public static Func<Character, UInt32> <>9__189_0; //Field offset: 0x8
		[Token(Token = "0x400013B")]
		public static Func<Glyph, UInt32> <>9__190_0; //Field offset: 0x10

		[Address(RVA = "0x1ADF4A4", Offset = "0x1ADF4A4", Length = "0x5C")]
		[Token(Token = "0x6000115")]
		private static <>c() { }

		[Address(RVA = "0x1ADF500", Offset = "0x1ADF500", Length = "0x8")]
		[Token(Token = "0x6000116")]
		public <>c() { }

		[Address(RVA = "0x1ADF508", Offset = "0x1ADF508", Length = "0x18")]
		[Token(Token = "0x6000117")]
		internal uint <SortCharacterTable>b__189_0(Character c) { }

		[Address(RVA = "0x1ADF520", Offset = "0x1ADF520", Length = "0x18")]
		[Token(Token = "0x6000118")]
		internal uint <SortGlyphTable>b__190_0(Glyph c) { }

	}

	[Token(Token = "0x40000F1")]
	private static Dictionary<Int32, FontAsset> kFontAssetByInstanceId; //Field offset: 0x0
	[Token(Token = "0x4000124")]
	private static readonly List<WeakReference`1<FontAsset>> s_CallbackInstances; //Field offset: 0x8
	[Token(Token = "0x4000125")]
	private static ProfilerMarker k_ReadFontAssetDefinitionMarker; //Field offset: 0x10
	[Token(Token = "0x4000126")]
	private static ProfilerMarker k_AddSynthesizedCharactersMarker; //Field offset: 0x18
	[Token(Token = "0x4000127")]
	private static ProfilerMarker k_TryAddGlyphMarker; //Field offset: 0x20
	[Token(Token = "0x4000128")]
	private static ProfilerMarker k_TryAddCharacterMarker; //Field offset: 0x28
	[Token(Token = "0x4000129")]
	private static ProfilerMarker k_TryAddCharactersMarker; //Field offset: 0x30
	[Token(Token = "0x400012A")]
	private static ProfilerMarker k_UpdateLigatureSubstitutionRecordsMarker; //Field offset: 0x38
	[Token(Token = "0x400012B")]
	private static ProfilerMarker k_UpdateGlyphAdjustmentRecordsMarker; //Field offset: 0x40
	[Token(Token = "0x400012C")]
	private static ProfilerMarker k_UpdateDiacriticalMarkAdjustmentRecordsMarker; //Field offset: 0x48
	[Token(Token = "0x400012D")]
	private static ProfilerMarker k_ClearFontAssetDataMarker; //Field offset: 0x50
	[Token(Token = "0x400012E")]
	private static ProfilerMarker k_UpdateFontAssetDataMarker; //Field offset: 0x58
	[Token(Token = "0x400012F")]
	private static string s_DefaultMaterialSuffix; //Field offset: 0x60
	[Token(Token = "0x4000130")]
	private static HashSet<Int32> k_SearchedFontAssetLookup; //Field offset: 0x68
	[Token(Token = "0x4000131")]
	private static List<FontAsset> k_FontAssets_FontFeaturesUpdateQueue; //Field offset: 0x70
	[Token(Token = "0x4000132")]
	private static HashSet<Int32> k_FontAssets_FontFeaturesUpdateQueueLookup; //Field offset: 0x78
	[Token(Token = "0x4000133")]
	private static List<FontAsset> k_FontAssets_KerningUpdateQueue; //Field offset: 0x80
	[Token(Token = "0x4000134")]
	private static HashSet<Int32> k_FontAssets_KerningUpdateQueueLookup; //Field offset: 0x88
	[Token(Token = "0x4000135")]
	private static List<Texture2D> k_FontAssets_AtlasTexturesUpdateQueue; //Field offset: 0x90
	[Token(Token = "0x4000136")]
	private static HashSet<Int32> k_FontAssets_AtlasTexturesUpdateQueueLookup; //Field offset: 0x98
	[Token(Token = "0x4000137")]
	internal static UInt32[] k_GlyphIndexArray; //Field offset: 0xA0
	[Token(Token = "0x4000138")]
	private static HashSet<Int32> visitedFontAssets; //Field offset: 0xA8
	[FieldOffset(Offset = "0x38")]
	[SerializeField]
	[Token(Token = "0x40000F2")]
	internal string m_SourceFontFileGUID; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[SerializeField]
	[Token(Token = "0x40000F3")]
	internal FontAssetCreationEditorSettings m_fontAssetCreationEditorSettings; //Field offset: 0x40
	[FieldOffset(Offset = "0x98")]
	[SerializeField]
	[Token(Token = "0x40000F4")]
	private Font m_SourceFontFile; //Field offset: 0x98
	[FieldOffset(Offset = "0xA0")]
	[SerializeField]
	[Token(Token = "0x40000F5")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule"})]
	internal string m_SourceFontFilePath; //Field offset: 0xA0
	[FieldOffset(Offset = "0xA8")]
	[SerializeField]
	[Token(Token = "0x40000F6")]
	private AtlasPopulationMode m_AtlasPopulationMode; //Field offset: 0xA8
	[FieldOffset(Offset = "0xAC")]
	[SerializeField]
	[Token(Token = "0x40000F7")]
	internal bool InternalDynamicOS; //Field offset: 0xAC
	[FieldOffset(Offset = "0xAD")]
	[SerializeField]
	[Token(Token = "0x40000F8")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.IMGUIModule", "UnityEngine.UIElementsModule"})]
	internal bool IsEditorFont; //Field offset: 0xAD
	[FieldOffset(Offset = "0xB0")]
	[SerializeField]
	[Token(Token = "0x40000F9")]
	internal FaceInfo m_FaceInfo; //Field offset: 0xB0
	[FieldOffset(Offset = "0x110")]
	[Token(Token = "0x40000FA")]
	private int m_FamilyNameHashCode; //Field offset: 0x110
	[FieldOffset(Offset = "0x114")]
	[Token(Token = "0x40000FB")]
	private int m_StyleNameHashCode; //Field offset: 0x114
	[FieldOffset(Offset = "0x118")]
	[Nullable(1)]
	[SerializeField]
	[Token(Token = "0x40000FC")]
	internal List<Glyph> m_GlyphTable; //Field offset: 0x118
	[FieldOffset(Offset = "0x120")]
	[Token(Token = "0x40000FD")]
	internal Dictionary<UInt32, Glyph> m_GlyphLookupDictionary; //Field offset: 0x120
	[FieldOffset(Offset = "0x128")]
	[SerializeField]
	[Token(Token = "0x40000FE")]
	internal List<Character> m_CharacterTable; //Field offset: 0x128
	[FieldOffset(Offset = "0x130")]
	[Token(Token = "0x40000FF")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.IMGUIModule", "UnityEngine.UIElementsModule"})]
	internal Dictionary<UInt32, Character> m_CharacterLookupDictionary; //Field offset: 0x130
	[FieldOffset(Offset = "0x138")]
	[Token(Token = "0x4000100")]
	internal Texture2D m_AtlasTexture; //Field offset: 0x138
	[FieldOffset(Offset = "0x140")]
	[SerializeField]
	[Token(Token = "0x4000101")]
	internal Texture2D[] m_AtlasTextures; //Field offset: 0x140
	[FieldOffset(Offset = "0x148")]
	[SerializeField]
	[Token(Token = "0x4000102")]
	internal int m_AtlasTextureIndex; //Field offset: 0x148
	[FieldOffset(Offset = "0x14C")]
	[SerializeField]
	[Token(Token = "0x4000103")]
	private bool m_IsMultiAtlasTexturesEnabled; //Field offset: 0x14C
	[FieldOffset(Offset = "0x14D")]
	[SerializeField]
	[Token(Token = "0x4000104")]
	private bool m_GetFontFeatures; //Field offset: 0x14D
	[FieldOffset(Offset = "0x14E")]
	[SerializeField]
	[Token(Token = "0x4000105")]
	private bool m_ClearDynamicDataOnBuild; //Field offset: 0x14E
	[FieldOffset(Offset = "0x150")]
	[SerializeField]
	[Token(Token = "0x4000106")]
	internal int m_AtlasWidth; //Field offset: 0x150
	[FieldOffset(Offset = "0x154")]
	[SerializeField]
	[Token(Token = "0x4000107")]
	internal int m_AtlasHeight; //Field offset: 0x154
	[FieldOffset(Offset = "0x158")]
	[SerializeField]
	[Token(Token = "0x4000108")]
	internal int m_AtlasPadding; //Field offset: 0x158
	[FieldOffset(Offset = "0x15C")]
	[SerializeField]
	[Token(Token = "0x4000109")]
	internal GlyphRenderMode m_AtlasRenderMode; //Field offset: 0x15C
	[FieldOffset(Offset = "0x160")]
	[SerializeField]
	[Token(Token = "0x400010A")]
	private List<GlyphRect> m_UsedGlyphRects; //Field offset: 0x160
	[FieldOffset(Offset = "0x168")]
	[SerializeField]
	[Token(Token = "0x400010B")]
	private List<GlyphRect> m_FreeGlyphRects; //Field offset: 0x168
	[FieldOffset(Offset = "0x170")]
	[SerializeField]
	[Token(Token = "0x400010C")]
	internal FontFeatureTable m_FontFeatureTable; //Field offset: 0x170
	[FieldOffset(Offset = "0x178")]
	[SerializeField]
	[Token(Token = "0x400010D")]
	internal bool m_ShouldReimportFontFeatures; //Field offset: 0x178
	[FieldOffset(Offset = "0x180")]
	[SerializeField]
	[Token(Token = "0x400010E")]
	internal List<FontAsset> m_FallbackFontAssetTable; //Field offset: 0x180
	[FieldOffset(Offset = "0x188")]
	[SerializeField]
	[Token(Token = "0x400010F")]
	private FontWeightPair[] m_FontWeightTable; //Field offset: 0x188
	[FieldOffset(Offset = "0x190")]
	[FormerlySerializedAs("normalStyle")]
	[SerializeField]
	[Token(Token = "0x4000110")]
	internal float m_RegularStyleWeight; //Field offset: 0x190
	[FieldOffset(Offset = "0x194")]
	[FormerlySerializedAs("normalSpacingOffset")]
	[SerializeField]
	[Token(Token = "0x4000111")]
	internal float m_RegularStyleSpacing; //Field offset: 0x194
	[FieldOffset(Offset = "0x198")]
	[FormerlySerializedAs("boldStyle")]
	[SerializeField]
	[Token(Token = "0x4000112")]
	internal float m_BoldStyleWeight; //Field offset: 0x198
	[FieldOffset(Offset = "0x19C")]
	[FormerlySerializedAs("boldSpacing")]
	[SerializeField]
	[Token(Token = "0x4000113")]
	internal float m_BoldStyleSpacing; //Field offset: 0x19C
	[FieldOffset(Offset = "0x1A0")]
	[FormerlySerializedAs("italicStyle")]
	[SerializeField]
	[Token(Token = "0x4000114")]
	internal byte m_ItalicStyleSlant; //Field offset: 0x1A0
	[FieldOffset(Offset = "0x1A1")]
	[FormerlySerializedAs("tabSize")]
	[SerializeField]
	[Token(Token = "0x4000115")]
	internal byte m_TabMultiple; //Field offset: 0x1A1
	[FieldOffset(Offset = "0x1A2")]
	[Token(Token = "0x4000116")]
	internal bool IsFontAssetLookupTablesDirty; //Field offset: 0x1A2
	[FieldOffset(Offset = "0x1A8")]
	[Token(Token = "0x4000117")]
	private IntPtr m_NativeFontAsset; //Field offset: 0x1A8
	[FieldOffset(Offset = "0x1B0")]
	[Token(Token = "0x4000118")]
	private List<Glyph> m_GlyphsToRender; //Field offset: 0x1B0
	[FieldOffset(Offset = "0x1B8")]
	[Token(Token = "0x4000119")]
	private List<Glyph> m_GlyphsRendered; //Field offset: 0x1B8
	[FieldOffset(Offset = "0x1C0")]
	[Token(Token = "0x400011A")]
	private List<UInt32> m_GlyphIndexList; //Field offset: 0x1C0
	[FieldOffset(Offset = "0x1C8")]
	[Token(Token = "0x400011B")]
	private List<UInt32> m_GlyphIndexListNewlyAdded; //Field offset: 0x1C8
	[FieldOffset(Offset = "0x1D0")]
	[Token(Token = "0x400011C")]
	internal List<UInt32> m_GlyphsToAdd; //Field offset: 0x1D0
	[FieldOffset(Offset = "0x1D8")]
	[Token(Token = "0x400011D")]
	internal HashSet<UInt32> m_GlyphsToAddLookup; //Field offset: 0x1D8
	[FieldOffset(Offset = "0x1E0")]
	[Token(Token = "0x400011E")]
	internal List<Character> m_CharactersToAdd; //Field offset: 0x1E0
	[FieldOffset(Offset = "0x1E8")]
	[Token(Token = "0x400011F")]
	internal HashSet<UInt32> m_CharactersToAddLookup; //Field offset: 0x1E8
	[FieldOffset(Offset = "0x1F0")]
	[Token(Token = "0x4000120")]
	internal List<UInt32> s_MissingCharacterList; //Field offset: 0x1F0
	[FieldOffset(Offset = "0x1F8")]
	[Token(Token = "0x4000121")]
	internal HashSet<UInt32> m_MissingUnicodesFromFontFile; //Field offset: 0x1F8
	[FieldOffset(Offset = "0x200")]
	[Token(Token = "0x4000122")]
	internal Dictionary<ValueTuple`2<UInt32, UInt32>, UInt32> m_VariantGlyphIndexes; //Field offset: 0x200
	[FieldOffset(Offset = "0x208")]
	[Token(Token = "0x4000123")]
	internal bool m_IsClone; //Field offset: 0x208

	[Token(Token = "0x1700001D")]
	public internal int atlasHeight
	{
		[Address(RVA = "0x1AD349C", Offset = "0x1AD349C", Length = "0x8")]
		[Token(Token = "0x6000089")]
		 get { } //Length: 8
		[Address(RVA = "0x1AD34A4", Offset = "0x1AD34A4", Length = "0x8")]
		[Token(Token = "0x600008A")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x1700001E")]
	public internal int atlasPadding
	{
		[Address(RVA = "0x1AD34AC", Offset = "0x1AD34AC", Length = "0x8")]
		[Token(Token = "0x600008B")]
		 get { } //Length: 8
		[Address(RVA = "0x1AD34B4", Offset = "0x1AD34B4", Length = "0x8")]
		[Token(Token = "0x600008C")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x1700000E")]
	public AtlasPopulationMode atlasPopulationMode
	{
		[Address(RVA = "0x1AD2B90", Offset = "0x1AD2B90", Length = "0x8")]
		[Token(Token = "0x600006F")]
		 get { } //Length: 8
		[Address(RVA = "0x1AD2B98", Offset = "0x1AD2B98", Length = "0x8")]
		[Token(Token = "0x6000070")]
		 set { } //Length: 8
	}

	[Token(Token = "0x1700001F")]
	public internal GlyphRenderMode atlasRenderMode
	{
		[Address(RVA = "0x1AD34BC", Offset = "0x1AD34BC", Length = "0x8")]
		[Token(Token = "0x600008D")]
		 get { } //Length: 8
		[Address(RVA = "0x1AD34C4", Offset = "0x1AD34C4", Length = "0x8")]
		[Token(Token = "0x600008E")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x17000016")]
	public Texture2D atlasTexture
	{
		[Address(RVA = "0x1AD33B0", Offset = "0x1AD33B0", Length = "0x90")]
		[Token(Token = "0x600007D")]
		 get { } //Length: 144
	}

	[Token(Token = "0x17000018")]
	public int atlasTextureCount
	{
		[Address(RVA = "0x1AD3450", Offset = "0x1AD3450", Length = "0xC")]
		[Token(Token = "0x6000080")]
		 get { } //Length: 12
	}

	[Token(Token = "0x17000017")]
	public Texture2D[] atlasTextures
	{
		[Address(RVA = "0x1AD3440", Offset = "0x1AD3440", Length = "0x8")]
		[Token(Token = "0x600007E")]
		 get { } //Length: 8
		[Address(RVA = "0x1AD3448", Offset = "0x1AD3448", Length = "0x8")]
		[Token(Token = "0x600007F")]
		 set { } //Length: 8
	}

	[Token(Token = "0x1700001C")]
	public internal int atlasWidth
	{
		[Address(RVA = "0x1AD348C", Offset = "0x1AD348C", Length = "0x8")]
		[Token(Token = "0x6000087")]
		 get { } //Length: 8
		[Address(RVA = "0x1AD3494", Offset = "0x1AD3494", Length = "0x8")]
		[Token(Token = "0x6000088")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x17000028")]
	public float boldStyleSpacing
	{
		[Address(RVA = "0x1AD354C", Offset = "0x1AD354C", Length = "0x8")]
		[Token(Token = "0x600009F")]
		 get { } //Length: 8
		[Address(RVA = "0x1AD3554", Offset = "0x1AD3554", Length = "0x8")]
		[Token(Token = "0x60000A0")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000027")]
	public float boldStyleWeight
	{
		[Address(RVA = "0x1AD353C", Offset = "0x1AD353C", Length = "0x8")]
		[Token(Token = "0x600009D")]
		 get { } //Length: 8
		[Address(RVA = "0x1AD3544", Offset = "0x1AD3544", Length = "0x8")]
		[Token(Token = "0x600009E")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000015")]
	public Dictionary<UInt32, Character> characterLookupTable
	{
		[Address(RVA = "0x1AD338C", Offset = "0x1AD338C", Length = "0x24")]
		[Token(Token = "0x600007C")]
		 get { } //Length: 36
	}

	[Token(Token = "0x17000014")]
	public internal List<Character> characterTable
	{
		[Address(RVA = "0x1AD337C", Offset = "0x1AD337C", Length = "0x8")]
		[Token(Token = "0x600007A")]
		 get { } //Length: 8
		[Address(RVA = "0x1AD3384", Offset = "0x1AD3384", Length = "0x8")]
		[Token(Token = "0x600007B")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x1700001B")]
	internal bool clearDynamicDataOnBuild
	{
		[Address(RVA = "0x1AD347C", Offset = "0x1AD347C", Length = "0x8")]
		[Token(Token = "0x6000085")]
		internal get { } //Length: 8
		[Address(RVA = "0x1AD3484", Offset = "0x1AD3484", Length = "0x8")]
		[Token(Token = "0x6000086")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x1700000F")]
	public FaceInfo faceInfo
	{
		[Address(RVA = "0x1AD2BA0", Offset = "0x1AD2BA0", Length = "0x10")]
		[Token(Token = "0x6000071")]
		 get { } //Length: 16
		[Address(RVA = "0x1AD2BB0", Offset = "0x1AD2BB0", Length = "0x30")]
		[Token(Token = "0x6000072")]
		 set { } //Length: 48
	}

	[Token(Token = "0x17000023")]
	public List<FontAsset> fallbackFontAssetTable
	{
		[Address(RVA = "0x1AD34FC", Offset = "0x1AD34FC", Length = "0x8")]
		[Token(Token = "0x6000095")]
		 get { } //Length: 8
		[Address(RVA = "0x1AD3504", Offset = "0x1AD3504", Length = "0x8")]
		[Token(Token = "0x6000096")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000010")]
	internal int familyNameHashCode
	{
		[Address(RVA = "0x1AD2C70", Offset = "0x1AD2C70", Length = "0x30")]
		[Token(Token = "0x6000073")]
		internal get { } //Length: 48
		[Address(RVA = "0x1AD2CA0", Offset = "0x1AD2CA0", Length = "0x8")]
		[Token(Token = "0x6000074")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x1700000C")]
	public FontAssetCreationEditorSettings fontAssetCreationEditorSettings
	{
		[Address(RVA = "0x1AD2B64", Offset = "0x1AD2B64", Length = "0x10")]
		[Token(Token = "0x600006B")]
		 get { } //Length: 16
		[Address(RVA = "0x1AD2B74", Offset = "0x1AD2B74", Length = "0xC")]
		[Token(Token = "0x600006C")]
		 set { } //Length: 12
	}

	[Token(Token = "0x17000022")]
	public internal FontFeatureTable fontFeatureTable
	{
		[Address(RVA = "0x1AD34EC", Offset = "0x1AD34EC", Length = "0x8")]
		[Token(Token = "0x6000093")]
		 get { } //Length: 8
		[Address(RVA = "0x1AD34F4", Offset = "0x1AD34F4", Length = "0x8")]
		[Token(Token = "0x6000094")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x17000024")]
	public internal FontWeightPair[] fontWeightTable
	{
		[Address(RVA = "0x1AD350C", Offset = "0x1AD350C", Length = "0x8")]
		[Token(Token = "0x6000097")]
		 get { } //Length: 8
		[Address(RVA = "0x1AD3514", Offset = "0x1AD3514", Length = "0x8")]
		[Token(Token = "0x6000098")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x17000021")]
	internal List<GlyphRect> freeGlyphRects
	{
		[Address(RVA = "0x1AD34DC", Offset = "0x1AD34DC", Length = "0x8")]
		[Token(Token = "0x6000091")]
		internal get { } //Length: 8
		[Address(RVA = "0x1AD34E4", Offset = "0x1AD34E4", Length = "0x8")]
		[Token(Token = "0x6000092")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x1700001A")]
	public bool getFontFeatures
	{
		[Address(RVA = "0x1AD346C", Offset = "0x1AD346C", Length = "0x8")]
		[Token(Token = "0x6000083")]
		 get { } //Length: 8
		[Address(RVA = "0x1AD3474", Offset = "0x1AD3474", Length = "0x8")]
		[Token(Token = "0x6000084")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000013")]
	public Dictionary<UInt32, Glyph> glyphLookupTable
	{
		[Address(RVA = "0x1AD2CF0", Offset = "0x1AD2CF0", Length = "0x24")]
		[Token(Token = "0x6000079")]
		 get { } //Length: 36
	}

	[Nullable(1)]
	[Token(Token = "0x17000012")]
	public internal List<Glyph> glyphTable
	{
		[Address(RVA = "0x1AD2CE0", Offset = "0x1AD2CE0", Length = "0x8")]
		[NullableContext(1)]
		[Token(Token = "0x6000077")]
		 get { } //Length: 8
		[Address(RVA = "0x1AD2CE8", Offset = "0x1AD2CE8", Length = "0x8")]
		[NullableContext(1)]
		[Token(Token = "0x6000078")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x17000019")]
	public bool isMultiAtlasTexturesEnabled
	{
		[Address(RVA = "0x1AD345C", Offset = "0x1AD345C", Length = "0x8")]
		[Token(Token = "0x6000081")]
		 get { } //Length: 8
		[Address(RVA = "0x1AD3464", Offset = "0x1AD3464", Length = "0x8")]
		[Token(Token = "0x6000082")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000029")]
	public byte italicStyleSlant
	{
		[Address(RVA = "0x1AD355C", Offset = "0x1AD355C", Length = "0x8")]
		[Token(Token = "0x60000A1")]
		 get { } //Length: 8
		[Address(RVA = "0x1AD3564", Offset = "0x1AD3564", Length = "0x8")]
		[Token(Token = "0x60000A2")]
		 set { } //Length: 8
	}

	[Token(Token = "0x1700002B")]
	internal IntPtr nativeFontAsset
	{
		[Address(RVA = "0x1ADD7E0", Offset = "0x1ADD7E0", Length = "0x18")]
		[Token(Token = "0x6000100")]
		[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule"})]
		internal get { } //Length: 24
	}

	[Token(Token = "0x17000026")]
	public float regularStyleSpacing
	{
		[Address(RVA = "0x1AD352C", Offset = "0x1AD352C", Length = "0x8")]
		[Token(Token = "0x600009B")]
		 get { } //Length: 8
		[Address(RVA = "0x1AD3534", Offset = "0x1AD3534", Length = "0x8")]
		[Token(Token = "0x600009C")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000025")]
	public float regularStyleWeight
	{
		[Address(RVA = "0x1AD351C", Offset = "0x1AD351C", Length = "0x8")]
		[Token(Token = "0x6000099")]
		 get { } //Length: 8
		[Address(RVA = "0x1AD3524", Offset = "0x1AD3524", Length = "0x8")]
		[Token(Token = "0x600009A")]
		 set { } //Length: 8
	}

	[Token(Token = "0x1700000D")]
	public internal Font sourceFontFile
	{
		[Address(RVA = "0x1AD2B80", Offset = "0x1AD2B80", Length = "0x8")]
		[Token(Token = "0x600006D")]
		 get { } //Length: 8
		[Address(RVA = "0x1AD2B88", Offset = "0x1AD2B88", Length = "0x8")]
		[Token(Token = "0x600006E")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x17000011")]
	internal int styleNameHashCode
	{
		[Address(RVA = "0x1AD2CA8", Offset = "0x1AD2CA8", Length = "0x30")]
		[Token(Token = "0x6000075")]
		internal get { } //Length: 48
		[Address(RVA = "0x1AD2CD8", Offset = "0x1AD2CD8", Length = "0x8")]
		[Token(Token = "0x6000076")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x1700002A")]
	public byte tabMultiple
	{
		[Address(RVA = "0x1AD356C", Offset = "0x1AD356C", Length = "0x8")]
		[Token(Token = "0x60000A3")]
		 get { } //Length: 8
		[Address(RVA = "0x1AD3574", Offset = "0x1AD3574", Length = "0x8")]
		[Token(Token = "0x60000A4")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000020")]
	internal List<GlyphRect> usedGlyphRects
	{
		[Address(RVA = "0x1AD34CC", Offset = "0x1AD34CC", Length = "0x8")]
		[Token(Token = "0x600008F")]
		internal get { } //Length: 8
		[Address(RVA = "0x1AD34D4", Offset = "0x1AD34D4", Length = "0x8")]
		[Token(Token = "0x6000090")]
		internal set { } //Length: 8
	}

	[Address(RVA = "0x1ADEFF0", Offset = "0x1ADEFF0", Length = "0x4B4")]
	[Token(Token = "0x6000110")]
	private static FontAsset() { }

	[Address(RVA = "0x1ADED2C", Offset = "0x1ADED2C", Length = "0x2C4")]
	[Token(Token = "0x600010F")]
	public FontAsset() { }

	[Address(RVA = "0x1AD74DC", Offset = "0x1AD74DC", Length = "0xB8")]
	[Token(Token = "0x60000C2")]
	internal void AddCharacterToLookupCache(uint unicode, Character character, FontStyles fontStyle, TextFontWeight fontWeight) { }

	[Address(RVA = "0x1AD74D0", Offset = "0x1AD74D0", Length = "0xC")]
	[Token(Token = "0x60000C1")]
	internal void AddCharacterToLookupCache(uint unicode, Character character) { }

	[Address(RVA = "0x1ADD37C", Offset = "0x1ADD37C", Length = "0x464")]
	[Token(Token = "0x60000FA")]
	private void AddLigatureSubstitutionRecords(LigatureSubstitutionRecord[] records) { }

	[Address(RVA = "0x1ADCD48", Offset = "0x1ADCD48", Length = "0x314")]
	[Token(Token = "0x60000FE")]
	private void AddMarkToBaseAdjustmentRecords(MarkToBaseAdjustmentRecord[] records) { }

	[Address(RVA = "0x1ADD05C", Offset = "0x1ADD05C", Length = "0x320")]
	[Token(Token = "0x60000FF")]
	private void AddMarkToMarkAdjustmentRecords(MarkToMarkAdjustmentRecord[] records) { }

	[Address(RVA = "0x1ADCA60", Offset = "0x1ADCA60", Length = "0x2E8")]
	[Token(Token = "0x60000FC")]
	private void AddPairAdjustmentRecords(GlyphPairAdjustmentRecord[] records) { }

	[Address(RVA = "0x1AD6C00", Offset = "0x1AD6C00", Length = "0x874")]
	[Token(Token = "0x60000C0")]
	private void AddSynthesizedCharacter(uint unicode, bool isFontFaceLoaded, bool addImmediately = false) { }

	[Address(RVA = "0x1AD508C", Offset = "0x1AD508C", Length = "0x1D0")]
	[Token(Token = "0x60000BF")]
	internal void AddSynthesizedCharactersAndFaceMetrics() { }

	[Address(RVA = "0x1AD9544", Offset = "0x1AD9544", Length = "0x1E8")]
	[Token(Token = "0x60000DE")]
	internal void ClearAtlasTextures(bool setAtlasSizeToZero = false) { }

	[Address(RVA = "0x1AD9078", Offset = "0x1AD9078", Length = "0x2DC")]
	[Token(Token = "0x60000DC")]
	private void ClearCharacterAndGlyphTables() { }

	[Address(RVA = "0x1AD99E0", Offset = "0x1AD99E0", Length = "0x24")]
	[Token(Token = "0x60000DB")]
	internal void ClearCharacterAndGlyphTablesInternal() { }

	[Address(RVA = "0x1AD6558", Offset = "0x1AD6558", Length = "0x528")]
	[Token(Token = "0x60000BA")]
	internal void ClearFallbackCharacterTable() { }

	[Address(RVA = "0x1AD9748", Offset = "0x1AD9748", Length = "0x298")]
	[Token(Token = "0x60000DA")]
	public void ClearFontAssetData(bool setAtlasSizeToZero = false) { }

	[Address(RVA = "0x1AD9354", Offset = "0x1AD9354", Length = "0x1F0")]
	[Token(Token = "0x60000DD")]
	private void ClearFontFeaturesTables() { }

	[Address(RVA = "0x1AD7700", Offset = "0x1AD7700", Length = "0xB4")]
	[Token(Token = "0x60000C5")]
	internal bool ContainsCharacterInLookupCache(uint unicode, FontStyles fontStyle, TextFontWeight fontWeight) { }

	[Address(RVA = "0x1ADE04C", Offset = "0x1ADE04C", Length = "0x338")]
	[Token(Token = "0x600010C")]
	private static IntPtr Create(FaceInfo faceInfo, Font sourceFontFile, Font sourceFont_EditorRef, string sourceFontFilePath, int fontInstanceID, IntPtr[] fallbacks, IntPtr[] weightFallbacks, IntPtr[] italicFallbacks) { }

	[Address(RVA = "0x1ADEC5C", Offset = "0x1ADEC5C", Length = "0x8C")]
	[Token(Token = "0x6000113")]
	private static IntPtr Create_Injected(in FaceInfo faceInfo, IntPtr sourceFontFile, IntPtr sourceFont_EditorRef, ref ManagedSpanWrapper sourceFontFilePath, int fontInstanceID, ref ManagedSpanWrapper fallbacks, ref ManagedSpanWrapper weightFallbacks, ref ManagedSpanWrapper italicFallbacks) { }

	[Address(RVA = "0x1ADC138", Offset = "0x1ADC138", Length = "0x128")]
	[Token(Token = "0x60000F3")]
	private Character CreateCharacterAndAddToCache(uint unicode, Glyph glyph, FontStyles fontStyle, TextFontWeight fontWeight) { }

	[Address(RVA = "0x1AD7474", Offset = "0x1AD7474", Length = "0x5C")]
	[Token(Token = "0x60000C6")]
	private uint CreateCompositeKey(uint unicode, FontStyles fontStyle = 0, TextFontWeight fontWeight = 400) { }

	[Address(RVA = "0x1AD357C", Offset = "0x1AD357C", Length = "0x1A8")]
	[Token(Token = "0x60000A5")]
	public static FontAsset CreateFontAsset(string familyName, string styleName, int pointSize = 90) { }

	[Address(RVA = "0x1AD39C0", Offset = "0x1AD39C0", Length = "0xF8")]
	[NullableContext(1)]
	[Token(Token = "0x60000A7")]
	internal static FontAsset CreateFontAsset(string familyName, string styleName, int pointSize, int padding, GlyphRenderMode renderMode) { }

	[Address(RVA = "0x1AD45E8", Offset = "0x1AD45E8", Length = "0x7C")]
	[Token(Token = "0x60000AD")]
	public static FontAsset CreateFontAsset(Font font) { }

	[Address(RVA = "0x1AD3FE8", Offset = "0x1AD3FE8", Length = "0xB4")]
	[Token(Token = "0x60000AB")]
	public static FontAsset CreateFontAsset(string fontFilePath, int faceIndex, int samplingPointSize, int atlasPadding, GlyphRenderMode renderMode, int atlasWidth, int atlasHeight) { }

	[Address(RVA = "0x1AD380C", Offset = "0x1AD380C", Length = "0x1B4")]
	[Token(Token = "0x60000AC")]
	private static FontAsset CreateFontAsset(string fontFilePath, int faceIndex, int samplingPointSize, int atlasPadding, GlyphRenderMode renderMode, int atlasWidth, int atlasHeight, AtlasPopulationMode atlasPopulationMode, bool enableMultiAtlasSupport = true) { }

	[Address(RVA = "0x1AD4664", Offset = "0x1AD4664", Length = "0xC0")]
	[Token(Token = "0x60000AE")]
	public static FontAsset CreateFontAsset(Font font, int samplingPointSize, int atlasPadding, GlyphRenderMode renderMode, int atlasWidth, int atlasHeight, AtlasPopulationMode atlasPopulationMode = 1, bool enableMultiAtlasSupport = true) { }

	[Address(RVA = "0x1AD4724", Offset = "0x1AD4724", Length = "0x340")]
	[Token(Token = "0x60000AF")]
	private static FontAsset CreateFontAsset(Font font, int faceIndex, int samplingPointSize, int atlasPadding, GlyphRenderMode renderMode, int atlasWidth, int atlasHeight, AtlasPopulationMode atlasPopulationMode = 1, bool enableMultiAtlasSupport = true) { }

	[Address(RVA = "0x1AD3C18", Offset = "0x1AD3C18", Length = "0x168")]
	[Token(Token = "0x60000AA")]
	private static FontAsset CreateFontAssetFromFamilyName(string familyName, int pointSize = 90) { }

	[Address(RVA = "0x1AD409C", Offset = "0x1AD409C", Length = "0x54C")]
	[Token(Token = "0x60000B0")]
	private static FontAsset CreateFontAssetInstance(Font font, int atlasPadding, GlyphRenderMode renderMode, int atlasWidth, int atlasHeight, AtlasPopulationMode atlasPopulationMode, bool enableMultiAtlasSupport) { }

	[Address(RVA = "0x1AD3724", Offset = "0x1AD3724", Length = "0xE8")]
	[NullableContext(1)]
	[Token(Token = "0x60000A6")]
	internal static FontAsset CreateFontAssetInternal(string familyName, string styleName, int pointSize = 90) { }

	[Address(RVA = "0x1AD3AB8", Offset = "0x1AD3AB8", Length = "0x160")]
	[Token(Token = "0x60000A8")]
	internal static List<FontAsset> CreateFontAssetOSFallbackList(String[] fallbacksFamilyNames, int pointSize = 90) { }

	[Address(RVA = "0x1AD3D80", Offset = "0x1AD3D80", Length = "0x1AC")]
	[Token(Token = "0x60000A9")]
	internal static FontAsset CreateFontAssetWithOSFallbackList(String[] fallbacksFamilyNames, int pointSize = 90) { }

	[Address(RVA = "0x1ADEB9C", Offset = "0x1ADEB9C", Length = "0x28")]
	[Token(Token = "0x6000109")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule"})]
	internal static void CreateHbFaceIfNeeded() { }

	[Address(RVA = "0x1AD4FF8", Offset = "0x1AD4FF8", Length = "0x3C")]
	[FreeFunction("FontAsset::Destroy")]
	[Token(Token = "0x600010E")]
	private static void Destroy(IntPtr ptr) { }

	[Address(RVA = "0x1AD4F18", Offset = "0x1AD4F18", Length = "0xE0")]
	[Token(Token = "0x60000DF")]
	private void DestroyAtlasTextures() { }

	[Address(RVA = "0xF25A34", Offset = "0xF25A34", Length = "0x74")]
	[Token(Token = "0x6000069")]
	private static void EnsureAdditionalCapacity(List<T> container, int additionalCapacity) { }

	[Address(RVA = "0xF25AA8", Offset = "0xF25AA8", Length = "0x58")]
	[Token(Token = "0x600006A")]
	private static void EnsureAdditionalCapacity(Dictionary<TKey, TValue> container, int additionalCapacity) { }

	[Address(RVA = "0x1ADD7F8", Offset = "0x1ADD7F8", Length = "0x13C")]
	[Token(Token = "0x6000101")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule"})]
	internal void EnsureNativeFontAssetIsCreated() { }

	[Address(RVA = "0x1AD349C", Offset = "0x1AD349C", Length = "0x8")]
	[Token(Token = "0x6000089")]
	public int get_atlasHeight() { }

	[Address(RVA = "0x1AD34AC", Offset = "0x1AD34AC", Length = "0x8")]
	[Token(Token = "0x600008B")]
	public int get_atlasPadding() { }

	[Address(RVA = "0x1AD2B90", Offset = "0x1AD2B90", Length = "0x8")]
	[Token(Token = "0x600006F")]
	public AtlasPopulationMode get_atlasPopulationMode() { }

	[Address(RVA = "0x1AD34BC", Offset = "0x1AD34BC", Length = "0x8")]
	[Token(Token = "0x600008D")]
	public GlyphRenderMode get_atlasRenderMode() { }

	[Address(RVA = "0x1AD33B0", Offset = "0x1AD33B0", Length = "0x90")]
	[Token(Token = "0x600007D")]
	public Texture2D get_atlasTexture() { }

	[Address(RVA = "0x1AD3450", Offset = "0x1AD3450", Length = "0xC")]
	[Token(Token = "0x6000080")]
	public int get_atlasTextureCount() { }

	[Address(RVA = "0x1AD3440", Offset = "0x1AD3440", Length = "0x8")]
	[Token(Token = "0x600007E")]
	public Texture2D[] get_atlasTextures() { }

	[Address(RVA = "0x1AD348C", Offset = "0x1AD348C", Length = "0x8")]
	[Token(Token = "0x6000087")]
	public int get_atlasWidth() { }

	[Address(RVA = "0x1AD354C", Offset = "0x1AD354C", Length = "0x8")]
	[Token(Token = "0x600009F")]
	public float get_boldStyleSpacing() { }

	[Address(RVA = "0x1AD353C", Offset = "0x1AD353C", Length = "0x8")]
	[Token(Token = "0x600009D")]
	public float get_boldStyleWeight() { }

	[Address(RVA = "0x1AD338C", Offset = "0x1AD338C", Length = "0x24")]
	[Token(Token = "0x600007C")]
	public Dictionary<UInt32, Character> get_characterLookupTable() { }

	[Address(RVA = "0x1AD337C", Offset = "0x1AD337C", Length = "0x8")]
	[Token(Token = "0x600007A")]
	public List<Character> get_characterTable() { }

	[Address(RVA = "0x1AD347C", Offset = "0x1AD347C", Length = "0x8")]
	[Token(Token = "0x6000085")]
	internal bool get_clearDynamicDataOnBuild() { }

	[Address(RVA = "0x1AD2BA0", Offset = "0x1AD2BA0", Length = "0x10")]
	[Token(Token = "0x6000071")]
	public FaceInfo get_faceInfo() { }

	[Address(RVA = "0x1AD34FC", Offset = "0x1AD34FC", Length = "0x8")]
	[Token(Token = "0x6000095")]
	public List<FontAsset> get_fallbackFontAssetTable() { }

	[Address(RVA = "0x1AD2C70", Offset = "0x1AD2C70", Length = "0x30")]
	[Token(Token = "0x6000073")]
	internal int get_familyNameHashCode() { }

	[Address(RVA = "0x1AD2B64", Offset = "0x1AD2B64", Length = "0x10")]
	[Token(Token = "0x600006B")]
	public FontAssetCreationEditorSettings get_fontAssetCreationEditorSettings() { }

	[Address(RVA = "0x1AD34EC", Offset = "0x1AD34EC", Length = "0x8")]
	[Token(Token = "0x6000093")]
	public FontFeatureTable get_fontFeatureTable() { }

	[Address(RVA = "0x1AD350C", Offset = "0x1AD350C", Length = "0x8")]
	[Token(Token = "0x6000097")]
	public FontWeightPair[] get_fontWeightTable() { }

	[Address(RVA = "0x1AD34DC", Offset = "0x1AD34DC", Length = "0x8")]
	[Token(Token = "0x6000091")]
	internal List<GlyphRect> get_freeGlyphRects() { }

	[Address(RVA = "0x1AD346C", Offset = "0x1AD346C", Length = "0x8")]
	[Token(Token = "0x6000083")]
	public bool get_getFontFeatures() { }

	[Address(RVA = "0x1AD2CF0", Offset = "0x1AD2CF0", Length = "0x24")]
	[Token(Token = "0x6000079")]
	public Dictionary<UInt32, Glyph> get_glyphLookupTable() { }

	[Address(RVA = "0x1AD2CE0", Offset = "0x1AD2CE0", Length = "0x8")]
	[NullableContext(1)]
	[Token(Token = "0x6000077")]
	public List<Glyph> get_glyphTable() { }

	[Address(RVA = "0x1AD345C", Offset = "0x1AD345C", Length = "0x8")]
	[Token(Token = "0x6000081")]
	public bool get_isMultiAtlasTexturesEnabled() { }

	[Address(RVA = "0x1AD355C", Offset = "0x1AD355C", Length = "0x8")]
	[Token(Token = "0x60000A1")]
	public byte get_italicStyleSlant() { }

	[Address(RVA = "0x1ADD7E0", Offset = "0x1ADD7E0", Length = "0x18")]
	[Token(Token = "0x6000100")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule"})]
	internal IntPtr get_nativeFontAsset() { }

	[Address(RVA = "0x1AD352C", Offset = "0x1AD352C", Length = "0x8")]
	[Token(Token = "0x600009B")]
	public float get_regularStyleSpacing() { }

	[Address(RVA = "0x1AD351C", Offset = "0x1AD351C", Length = "0x8")]
	[Token(Token = "0x6000099")]
	public float get_regularStyleWeight() { }

	[Address(RVA = "0x1AD2B80", Offset = "0x1AD2B80", Length = "0x8")]
	[Token(Token = "0x600006D")]
	public Font get_sourceFontFile() { }

	[Address(RVA = "0x1AD2CA8", Offset = "0x1AD2CA8", Length = "0x30")]
	[Token(Token = "0x6000075")]
	internal int get_styleNameHashCode() { }

	[Address(RVA = "0x1AD356C", Offset = "0x1AD356C", Length = "0x8")]
	[Token(Token = "0x60000A3")]
	public byte get_tabMultiple() { }

	[Address(RVA = "0x1AD34CC", Offset = "0x1AD34CC", Length = "0x8")]
	[Token(Token = "0x600008F")]
	internal List<GlyphRect> get_usedGlyphRects() { }

	[Address(RVA = "0x1AD7594", Offset = "0x1AD7594", Length = "0xBC")]
	[Token(Token = "0x60000C3")]
	internal bool GetCharacterInLookupCache(uint unicode, FontStyles fontStyle, TextFontWeight fontWeight, out Character character) { }

	[Address(RVA = "0x1AD8B84", Offset = "0x1AD8B84", Length = "0xFC")]
	[Token(Token = "0x60000D4")]
	public static string GetCharacters(FontAsset fontAsset) { }

	[Address(RVA = "0x1AD8C80", Offset = "0x1AD8C80", Length = "0xF0")]
	[Token(Token = "0x60000D5")]
	public static Int32[] GetCharactersArray(FontAsset fontAsset) { }

	[Address(RVA = "0x1ADD934", Offset = "0x1ADD934", Length = "0x434")]
	[Token(Token = "0x6000105")]
	internal IntPtr[] GetFallbacks() { }

	[Address(RVA = "0x1AD4A64", Offset = "0x1AD4A64", Length = "0x98")]
	[Token(Token = "0x60000B1")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule"})]
	internal static FontAsset GetFontAssetByID(int id) { }

	[Address(RVA = "0x1AD8D88", Offset = "0x1AD8D88", Length = "0x134")]
	[Token(Token = "0x60000D7")]
	internal uint GetGlyphIndex(uint unicode, out bool success) { }

	[Address(RVA = "0x1AD8D70", Offset = "0x1AD8D70", Length = "0x18")]
	[Token(Token = "0x60000D6")]
	internal uint GetGlyphIndex(uint unicode) { }

	[Address(RVA = "0x1AD8EBC", Offset = "0x1AD8EBC", Length = "0x8C")]
	[Token(Token = "0x60000D8")]
	internal uint GetGlyphVariantIndex(uint unicode, uint variantSelectorUnicode) { }

	[Address(RVA = "0x1ADDD68", Offset = "0x1ADDD68", Length = "0x2E4")]
	[Token(Token = "0x6000108")]
	private ValueTuple<IntPtr[], IntPtr[]> GetWeightFallbacks() { }

	[Address(RVA = "0x1AD7AF0", Offset = "0x1AD7AF0", Length = "0x344")]
	[Token(Token = "0x60000CE")]
	public bool HasCharacter(uint character, bool searchFallbacks = false, bool tryAddCharacter = false) { }

	[Address(RVA = "0x1AD7AE8", Offset = "0x1AD7AE8", Length = "0x8")]
	[Token(Token = "0x60000CD")]
	public bool HasCharacter(char character, bool searchFallbacks = false, bool tryAddCharacter = false) { }

	[Address(RVA = "0x1AD7A70", Offset = "0x1AD7A70", Length = "0x78")]
	[Token(Token = "0x60000CC")]
	public bool HasCharacter(int character) { }

	[Address(RVA = "0x1AD8180", Offset = "0x1AD8180", Length = "0x240")]
	[Token(Token = "0x60000D0")]
	private bool HasCharacter_Internal(uint character, FontStyles fontStyle = 0, TextFontWeight fontWeight = 400, bool searchFallbacks = false, bool tryAddCharacter = false) { }

	[Address(RVA = "0x1AD8638", Offset = "0x1AD8638", Length = "0x474")]
	[Token(Token = "0x60000D2")]
	public bool HasCharacters(string text, out UInt32[] missingCharacters, bool searchFallbacks = false, bool tryAddCharacter = false) { }

	[Address(RVA = "0x1AD8AAC", Offset = "0x1AD8AAC", Length = "0xD8")]
	[Token(Token = "0x60000D3")]
	public bool HasCharacters(string text) { }

	[Address(RVA = "0x1AD83C4", Offset = "0x1AD83C4", Length = "0x174")]
	[Token(Token = "0x60000D1")]
	public bool HasCharacters(string text, out List<Char>& missingCharacters) { }

	[Address(RVA = "0x1AD83C0", Offset = "0x1AD83C0", Length = "0x4")]
	[Token(Token = "0x60000CF")]
	private bool HasCharacterWithStyle_Internal(uint character, FontStyles fontStyle, TextFontWeight fontWeight, bool searchFallbacks = false, bool tryAddCharacter = false) { }

	[Address(RVA = "0x1ADE744", Offset = "0x1ADE744", Length = "0x94")]
	[Token(Token = "0x6000106")]
	private bool HasRecursion(FontAsset fontAsset) { }

	[Address(RVA = "0x1ADE7D8", Offset = "0x1ADE7D8", Length = "0x3C4")]
	[Token(Token = "0x6000107")]
	private bool HasRecursionInternal(FontAsset fontAsset) { }

	[Address(RVA = "0x1AD5840", Offset = "0x1AD5840", Length = "0xF0")]
	[Token(Token = "0x60000F7")]
	internal void ImportFontFeatures() { }

	[Address(RVA = "0x1AD5538", Offset = "0x1AD5538", Length = "0x308")]
	[Token(Token = "0x60000B9")]
	internal void InitializeCharacterLookupDictionary() { }

	[Address(RVA = "0x1AD5034", Offset = "0x1AD5034", Length = "0x58")]
	[Token(Token = "0x60000B5")]
	internal void InitializeDictionaryLookupTables() { }

	[Address(RVA = "0x1AD525C", Offset = "0x1AD525C", Length = "0x2DC")]
	[Token(Token = "0x60000B8")]
	internal void InitializeGlyphLookupDictionary() { }

	[Address(RVA = "0x1AD5CFC", Offset = "0x1AD5CFC", Length = "0x304")]
	[Token(Token = "0x60000BC")]
	internal void InitializeGlyphPairAdjustmentRecordsLookupDictionary() { }

	[Address(RVA = "0x1AD5930", Offset = "0x1AD5930", Length = "0x3CC")]
	[Token(Token = "0x60000BB")]
	internal void InitializeLigatureSubstitutionLookupDictionary() { }

	[Address(RVA = "0xF25B00", Offset = "0xF25B00", Length = "0x16C")]
	[Token(Token = "0x60000B7")]
	private static void InitializeList(ICollection source, ref List<T>& list, int defaultCapacity = 16) { }

	[Address(RVA = "0xF25C6C", Offset = "0xF25C6C", Length = "0x128")]
	[Token(Token = "0x60000B6")]
	private static void InitializeLookup(ICollection source, ref Dictionary<UInt32, T>& lookup, int defaultCapacity = 16) { }

	[Address(RVA = "0x1AD6000", Offset = "0x1AD6000", Length = "0x2AC")]
	[Token(Token = "0x60000BD")]
	internal void InitializeMarkToBaseAdjustmentRecordsLookupDictionary() { }

	[Address(RVA = "0x1AD62AC", Offset = "0x1AD62AC", Length = "0x2AC")]
	[Token(Token = "0x60000BE")]
	internal void InitializeMarkToMarkAdjustmentRecordsLookupDictionary() { }

	[Address(RVA = "0x1AD6A80", Offset = "0x1AD6A80", Length = "0x180")]
	[Token(Token = "0x60000C7")]
	internal FontEngineError LoadFontFace() { }

	[Address(RVA = "0x1AD4DC8", Offset = "0x1AD4DC8", Length = "0x150")]
	[Token(Token = "0x60000B3")]
	private void OnDestroy() { }

	[Address(RVA = "0x1AD2D14", Offset = "0x1AD2D14", Length = "0x668")]
	[Token(Token = "0x60000B4")]
	public void ReadFontAssetDefinition() { }

	[Address(RVA = "0x1AD9FD4", Offset = "0x1AD9FD4", Length = "0xEC")]
	[Token(Token = "0x60000E3")]
	internal static void RegisterAtlasTextureForApply(Texture2D texture) { }

	[Address(RVA = "0x1AD4AFC", Offset = "0x1AD4AFC", Length = "0x2CC")]
	[Token(Token = "0x60000B2")]
	private void RegisterCallbackInstance(FontAsset instance) { }

	[Address(RVA = "0x1AD9A04", Offset = "0x1AD9A04", Length = "0xEC")]
	[Token(Token = "0x60000E0")]
	internal static void RegisterFontAssetForFontFeatureUpdate(FontAsset fontAsset) { }

	[Address(RVA = "0x1AD9AF0", Offset = "0x1AD9AF0", Length = "0xEC")]
	[Token(Token = "0x60000E1")]
	internal static void RegisterFontAssetForKerningUpdate(FontAsset fontAsset) { }

	[Address(RVA = "0x1AD7650", Offset = "0x1AD7650", Length = "0xB0")]
	[Token(Token = "0x60000C4")]
	internal void RemoveCharacterInLookupCache(uint unicode, FontStyles fontStyle, TextFontWeight fontWeight) { }

	[Address(RVA = "0x1AD34A4", Offset = "0x1AD34A4", Length = "0x8")]
	[Token(Token = "0x600008A")]
	internal void set_atlasHeight(int value) { }

	[Address(RVA = "0x1AD34B4", Offset = "0x1AD34B4", Length = "0x8")]
	[Token(Token = "0x600008C")]
	internal void set_atlasPadding(int value) { }

	[Address(RVA = "0x1AD2B98", Offset = "0x1AD2B98", Length = "0x8")]
	[Token(Token = "0x6000070")]
	public void set_atlasPopulationMode(AtlasPopulationMode value) { }

	[Address(RVA = "0x1AD34C4", Offset = "0x1AD34C4", Length = "0x8")]
	[Token(Token = "0x600008E")]
	internal void set_atlasRenderMode(GlyphRenderMode value) { }

	[Address(RVA = "0x1AD3448", Offset = "0x1AD3448", Length = "0x8")]
	[Token(Token = "0x600007F")]
	public void set_atlasTextures(Texture2D[] value) { }

	[Address(RVA = "0x1AD3494", Offset = "0x1AD3494", Length = "0x8")]
	[Token(Token = "0x6000088")]
	internal void set_atlasWidth(int value) { }

	[Address(RVA = "0x1AD3554", Offset = "0x1AD3554", Length = "0x8")]
	[Token(Token = "0x60000A0")]
	public void set_boldStyleSpacing(float value) { }

	[Address(RVA = "0x1AD3544", Offset = "0x1AD3544", Length = "0x8")]
	[Token(Token = "0x600009E")]
	public void set_boldStyleWeight(float value) { }

	[Address(RVA = "0x1AD3384", Offset = "0x1AD3384", Length = "0x8")]
	[Token(Token = "0x600007B")]
	internal void set_characterTable(List<Character> value) { }

	[Address(RVA = "0x1AD3484", Offset = "0x1AD3484", Length = "0x8")]
	[Token(Token = "0x6000086")]
	internal void set_clearDynamicDataOnBuild(bool value) { }

	[Address(RVA = "0x1AD2BB0", Offset = "0x1AD2BB0", Length = "0x30")]
	[Token(Token = "0x6000072")]
	public void set_faceInfo(FaceInfo value) { }

	[Address(RVA = "0x1AD3504", Offset = "0x1AD3504", Length = "0x8")]
	[Token(Token = "0x6000096")]
	public void set_fallbackFontAssetTable(List<FontAsset> value) { }

	[Address(RVA = "0x1AD2CA0", Offset = "0x1AD2CA0", Length = "0x8")]
	[Token(Token = "0x6000074")]
	internal void set_familyNameHashCode(int value) { }

	[Address(RVA = "0x1AD2B74", Offset = "0x1AD2B74", Length = "0xC")]
	[Token(Token = "0x600006C")]
	public void set_fontAssetCreationEditorSettings(FontAssetCreationEditorSettings value) { }

	[Address(RVA = "0x1AD34F4", Offset = "0x1AD34F4", Length = "0x8")]
	[Token(Token = "0x6000094")]
	internal void set_fontFeatureTable(FontFeatureTable value) { }

	[Address(RVA = "0x1AD3514", Offset = "0x1AD3514", Length = "0x8")]
	[Token(Token = "0x6000098")]
	internal void set_fontWeightTable(FontWeightPair[] value) { }

	[Address(RVA = "0x1AD34E4", Offset = "0x1AD34E4", Length = "0x8")]
	[Token(Token = "0x6000092")]
	internal void set_freeGlyphRects(List<GlyphRect> value) { }

	[Address(RVA = "0x1AD3474", Offset = "0x1AD3474", Length = "0x8")]
	[Token(Token = "0x6000084")]
	public void set_getFontFeatures(bool value) { }

	[Address(RVA = "0x1AD2CE8", Offset = "0x1AD2CE8", Length = "0x8")]
	[NullableContext(1)]
	[Token(Token = "0x6000078")]
	internal void set_glyphTable(List<Glyph> value) { }

	[Address(RVA = "0x1AD3464", Offset = "0x1AD3464", Length = "0x8")]
	[Token(Token = "0x6000082")]
	public void set_isMultiAtlasTexturesEnabled(bool value) { }

	[Address(RVA = "0x1AD3564", Offset = "0x1AD3564", Length = "0x8")]
	[Token(Token = "0x60000A2")]
	public void set_italicStyleSlant(byte value) { }

	[Address(RVA = "0x1AD3534", Offset = "0x1AD3534", Length = "0x8")]
	[Token(Token = "0x600009C")]
	public void set_regularStyleSpacing(float value) { }

	[Address(RVA = "0x1AD3524", Offset = "0x1AD3524", Length = "0x8")]
	[Token(Token = "0x600009A")]
	public void set_regularStyleWeight(float value) { }

	[Address(RVA = "0x1AD2B88", Offset = "0x1AD2B88", Length = "0x8")]
	[Token(Token = "0x600006E")]
	internal void set_sourceFontFile(Font value) { }

	[Address(RVA = "0x1AD2CD8", Offset = "0x1AD2CD8", Length = "0x8")]
	[Token(Token = "0x6000076")]
	internal void set_styleNameHashCode(int value) { }

	[Address(RVA = "0x1AD3574", Offset = "0x1AD3574", Length = "0x8")]
	[Token(Token = "0x60000A4")]
	public void set_tabMultiple(byte value) { }

	[Address(RVA = "0x1AD34D4", Offset = "0x1AD34D4", Length = "0x8")]
	[Token(Token = "0x6000090")]
	internal void set_usedGlyphRects(List<GlyphRect> value) { }

	[Address(RVA = "0x1ADC4C0", Offset = "0x1ADC4C0", Length = "0x2B4")]
	[Token(Token = "0x60000F2")]
	private void SetupNewAtlasTexture() { }

	[Address(RVA = "0x1AD7A50", Offset = "0x1AD7A50", Length = "0x20")]
	[Token(Token = "0x60000CB")]
	internal void SortAllTables() { }

	[Address(RVA = "0x1AD77B4", Offset = "0x1AD77B4", Length = "0x134")]
	[Token(Token = "0x60000C8")]
	internal void SortCharacterTable() { }

	[Address(RVA = "0x1AD7A1C", Offset = "0x1AD7A1C", Length = "0x34")]
	[Token(Token = "0x60000CA")]
	internal void SortFontFeatureTable() { }

	[Address(RVA = "0x1AD78E8", Offset = "0x1AD78E8", Length = "0x134")]
	[Token(Token = "0x60000C9")]
	internal void SortGlyphTable() { }

	[Address(RVA = "0x1ADC124", Offset = "0x1ADC124", Length = "0x14")]
	[Token(Token = "0x60000ED")]
	internal bool TryAddCharacterInternal(uint unicode, out Character character) { }

	[Address(RVA = "0x1AD7E34", Offset = "0x1AD7E34", Length = "0x34C")]
	[Token(Token = "0x60000EE")]
	internal bool TryAddCharacterInternal(uint unicode, FontStyles fontStyle, TextFontWeight fontWeight, out Character character, bool populateLigatures = true) { }

	[Address(RVA = "0x1ADB8F8", Offset = "0x1ADB8F8", Length = "0x194")]
	[Token(Token = "0x60000E9")]
	public bool TryAddCharacters(string characters, out string missingCharacters, bool includeFontFeatures = false) { }

	[Address(RVA = "0x1ADB8DC", Offset = "0x1ADB8DC", Length = "0x1C")]
	[Token(Token = "0x60000E8")]
	public bool TryAddCharacters(string characters, bool includeFontFeatures = false) { }

	[Address(RVA = "0x1ADA2B0", Offset = "0x1ADA2B0", Length = "0x10A8")]
	[Token(Token = "0x60000E7")]
	public bool TryAddCharacters(UInt32[] unicodes, out UInt32[] missingUnicodes, bool includeFontFeatures = false) { }

	[Address(RVA = "0x1AD972C", Offset = "0x1AD972C", Length = "0x1C")]
	[Token(Token = "0x60000E6")]
	public bool TryAddCharacters(UInt32[] unicodes, bool includeFontFeatures = false) { }

	[Address(RVA = "0x1ADBC18", Offset = "0x1ADBC18", Length = "0x198")]
	[Token(Token = "0x60000EC")]
	internal bool TryAddGlyphInternal(uint glyphIndex, out Glyph glyph) { }

	[Address(RVA = "0x1ADB458", Offset = "0x1ADB458", Length = "0x3D0")]
	[Token(Token = "0x60000F1")]
	private bool TryAddGlyphsToNewAtlasTexture() { }

	[Address(RVA = "0x1ADBDB0", Offset = "0x1ADBDB0", Length = "0x374")]
	[Token(Token = "0x60000EF")]
	private bool TryAddGlyphToAtlas(uint glyphIndex, out Glyph glyph, bool populateLigatures = true) { }

	[Address(RVA = "0x1ADC260", Offset = "0x1ADC260", Length = "0x260")]
	[Token(Token = "0x60000F0")]
	private bool TryAddGlyphToTexture(uint glyphIndex, out Glyph glyph, bool populateLigatures = true) { }

	[Address(RVA = "0x1ADBA8C", Offset = "0x1ADBA8C", Length = "0xC8")]
	[Token(Token = "0x60000EA")]
	internal bool TryAddGlyphVariantIndexInternal(uint unicode, uint nextCharacter, uint variantGlyphIndex) { }

	[Address(RVA = "0x1ADBB54", Offset = "0x1ADBB54", Length = "0xC4")]
	[Token(Token = "0x60000EB")]
	internal bool TryGetGlyphVariantIndexInternal(uint unicode, uint nextCharacter, out uint variantGlyphIndex) { }

	[Address(RVA = "0x1ADA0C0", Offset = "0x1ADA0C0", Length = "0x1A0")]
	[Token(Token = "0x60000E4")]
	internal static void UpdateAtlasTexturesInQueue() { }

	[Address(RVA = "0x1ADC8F0", Offset = "0x1ADC8F0", Length = "0x170")]
	[Token(Token = "0x60000FD")]
	internal void UpdateDiacriticalMarkAdjustmentRecords() { }

	[Address(RVA = "0x1ADE6C0", Offset = "0x1ADE6C0", Length = "0x84")]
	[Token(Token = "0x600010D")]
	private static void UpdateFaceInfo(IntPtr ptr, FaceInfo faceInfo) { }

	[Address(RVA = "0x1AD2BE0", Offset = "0x1AD2BE0", Length = "0x90")]
	[Token(Token = "0x6000104")]
	internal void UpdateFaceInfo() { }

	[Address(RVA = "0x1ADECE8", Offset = "0x1ADECE8", Length = "0x44")]
	[Token(Token = "0x6000114")]
	private static void UpdateFaceInfo_Injected(IntPtr ptr, in FaceInfo faceInfo) { }

	[Address(RVA = "0x1ADE384", Offset = "0x1ADE384", Length = "0x74")]
	[Token(Token = "0x6000102")]
	internal void UpdateFallbacks() { }

	[Address(RVA = "0x1ADE3F8", Offset = "0x1ADE3F8", Length = "0x104")]
	[Token(Token = "0x600010A")]
	private static void UpdateFallbacks(IntPtr ptr, IntPtr[] fallbacks) { }

	[Address(RVA = "0x1ADEBC4", Offset = "0x1ADEBC4", Length = "0x44")]
	[Token(Token = "0x6000111")]
	private static void UpdateFallbacks_Injected(IntPtr ptr, ref ManagedSpanWrapper fallbacks) { }

	[Address(RVA = "0x1AD8F48", Offset = "0x1AD8F48", Length = "0x130")]
	[Token(Token = "0x60000D9")]
	internal void UpdateFontAssetData() { }

	[Address(RVA = "0x1ADA260", Offset = "0x1ADA260", Length = "0x50")]
	[Token(Token = "0x60000E5")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.IMGUIModule", "UnityEngine.UIElementsModule"})]
	internal static void UpdateFontAssetsInUpdateQueue() { }

	[Address(RVA = "0x1AD9BDC", Offset = "0x1AD9BDC", Length = "0x2A8")]
	[Token(Token = "0x60000E2")]
	internal static void UpdateFontFeaturesForFontAssetsInQueue() { }

	[Address(RVA = "0x1ADB828", Offset = "0x1ADB828", Length = "0xB4")]
	[Token(Token = "0x60000F4")]
	private void UpdateFontFeaturesForNewlyAddedGlyphs() { }

	[Address(RVA = "0x1ADC870", Offset = "0x1ADC870", Length = "0x80")]
	[Token(Token = "0x60000FB")]
	internal void UpdateGlyphAdjustmentRecords() { }

	[Address(RVA = "0x1AD9F30", Offset = "0x1AD9F30", Length = "0xA4")]
	[Token(Token = "0x60000F5")]
	private void UpdateGlyphAdjustmentRecordsForNewGlyphs() { }

	[Address(RVA = "0x1AD9E84", Offset = "0x1AD9E84", Length = "0xAC")]
	[Token(Token = "0x60000F6")]
	private void UpdateGPOSFontFeaturesForNewlyAddedGlyphs() { }

	[Address(RVA = "0x1ADC774", Offset = "0x1ADC774", Length = "0x84")]
	[Token(Token = "0x60000F8")]
	private void UpdateGSUBFontFeaturesForNewGlyphIndex(uint glyphIndex) { }

	[Address(RVA = "0x1ADC7F8", Offset = "0x1ADC7F8", Length = "0x78")]
	[Token(Token = "0x60000F9")]
	internal void UpdateLigatureSubstitutionRecords() { }

	[Address(RVA = "0x1ADE4FC", Offset = "0x1ADE4FC", Length = "0x80")]
	[Token(Token = "0x6000103")]
	internal void UpdateWeightFallbacks() { }

	[Address(RVA = "0x1ADE57C", Offset = "0x1ADE57C", Length = "0x144")]
	[Token(Token = "0x600010B")]
	private static void UpdateWeightFallbacks(IntPtr ptr, IntPtr[] regularFallbacks, IntPtr[] italicFallbacks) { }

	[Address(RVA = "0x1ADEC08", Offset = "0x1ADEC08", Length = "0x54")]
	[Token(Token = "0x6000112")]
	private static void UpdateWeightFallbacks_Injected(IntPtr ptr, ref ManagedSpanWrapper regularFallbacks, ref ManagedSpanWrapper italicFallbacks) { }

}

