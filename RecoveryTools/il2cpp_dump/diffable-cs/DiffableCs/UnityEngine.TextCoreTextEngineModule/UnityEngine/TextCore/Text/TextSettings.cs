namespace UnityEngine.TextCore.Text;

[ExcludeFromObjectFactory]
[ExcludeFromPreset]
[NativeHeader("Modules/TextCoreTextEngine/Native/TextSettings.h")]
[Token(Token = "0x2000039")]
public class TextSettings : ScriptableObject
{
	[CompilerGenerated]
	[Token(Token = "0x200003B")]
	private sealed class <>c__DisplayClass96_0
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400017A")]
		public List<IntPtr> globalFontAssetFallbacks; //Field offset: 0x10

		[Address(RVA = "0x1AF8378", Offset = "0x1AF8378", Length = "0x8")]
		[Token(Token = "0x6000191")]
		public <>c__DisplayClass96_0() { }

		[Address(RVA = "0x1AF8488", Offset = "0x1AF8488", Length = "0x17C")]
		[Token(Token = "0x6000192")]
		internal void <GetGlobalFallbacks>b__0(FontAsset fallback) { }

		[Address(RVA = "0x1AF8604", Offset = "0x1AF8604", Length = "0x17C")]
		[Token(Token = "0x6000193")]
		internal void <GetGlobalFallbacks>b__1(FontAsset fallback) { }

		[Address(RVA = "0x1AF8780", Offset = "0x1AF8780", Length = "0x1BC")]
		[Token(Token = "0x6000194")]
		internal void <GetGlobalFallbacks>b__2(TextAsset fallback) { }

	}

	[Token(Token = "0x200003A")]
	public struct FontReferenceMap
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000178")]
		public Font font; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000179")]
		public FontAsset fontAsset; //Field offset: 0x8

		[Address(RVA = "0x1AF7ED8", Offset = "0x1AF7ED8", Length = "0x8")]
		[Token(Token = "0x6000190")]
		public FontReferenceMap(Font font, FontAsset fontAsset) { }

	}

	[Token(Token = "0x4000164")]
	private static List<FontAsset> s_FallbackOSFontAssetInternal; //Field offset: 0x0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[Token(Token = "0x400016D")]
	private static SpriteAsset <s_GlobalSpriteAsset>k__BackingField; //Field offset: 0x8
	[FieldOffset(Offset = "0x18")]
	[SerializeField]
	[Token(Token = "0x4000160")]
	protected string m_Version; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[FormerlySerializedAs("m_defaultFontAsset")]
	[SerializeField]
	[Token(Token = "0x4000161")]
	protected FontAsset m_DefaultFontAsset; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[FormerlySerializedAs("m_defaultFontAssetPath")]
	[SerializeField]
	[Token(Token = "0x4000162")]
	protected string m_DefaultFontAssetPath; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[FormerlySerializedAs("m_fallbackFontAssets")]
	[SerializeField]
	[Token(Token = "0x4000163")]
	protected List<FontAsset> m_FallbackFontAssets; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[FormerlySerializedAs("m_matchMaterialPreset")]
	[SerializeField]
	[Token(Token = "0x4000165")]
	protected bool m_MatchMaterialPreset; //Field offset: 0x38
	[FieldOffset(Offset = "0x3C")]
	[FormerlySerializedAs("m_missingGlyphCharacter")]
	[SerializeField]
	[Token(Token = "0x4000166")]
	protected int m_MissingCharacterUnicode; //Field offset: 0x3C
	[FieldOffset(Offset = "0x40")]
	[SerializeField]
	[Token(Token = "0x4000167")]
	protected bool m_ClearDynamicDataOnBuild; //Field offset: 0x40
	[FieldOffset(Offset = "0x41")]
	[SerializeField]
	[Token(Token = "0x4000168")]
	private bool m_EnableEmojiSupport; //Field offset: 0x41
	[FieldOffset(Offset = "0x48")]
	[SerializeField]
	[Token(Token = "0x4000169")]
	private List<TextAsset> m_EmojiFallbackTextAssets; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[FormerlySerializedAs("m_defaultSpriteAsset")]
	[SerializeField]
	[Token(Token = "0x400016A")]
	protected SpriteAsset m_DefaultSpriteAsset; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[FormerlySerializedAs("m_defaultSpriteAssetPath")]
	[SerializeField]
	[Token(Token = "0x400016B")]
	protected string m_DefaultSpriteAssetPath; //Field offset: 0x58
	[FieldOffset(Offset = "0x60")]
	[SerializeField]
	[Token(Token = "0x400016C")]
	protected List<SpriteAsset> m_FallbackSpriteAssets; //Field offset: 0x60
	[FieldOffset(Offset = "0x68")]
	[SerializeField]
	[Token(Token = "0x400016E")]
	protected uint m_MissingSpriteCharacterUnicode; //Field offset: 0x68
	[FieldOffset(Offset = "0x70")]
	[FormerlySerializedAs("m_defaultStyleSheet")]
	[SerializeField]
	[Token(Token = "0x400016F")]
	protected TextStyleSheet m_DefaultStyleSheet; //Field offset: 0x70
	[FieldOffset(Offset = "0x78")]
	[SerializeField]
	[Token(Token = "0x4000170")]
	protected string m_StyleSheetsResourcePath; //Field offset: 0x78
	[FieldOffset(Offset = "0x80")]
	[FormerlySerializedAs("m_defaultColorGradientPresetsPath")]
	[SerializeField]
	[Token(Token = "0x4000171")]
	protected string m_DefaultColorGradientPresetsPath; //Field offset: 0x80
	[FieldOffset(Offset = "0x88")]
	[SerializeField]
	[Token(Token = "0x4000172")]
	protected UnicodeLineBreakingRules m_UnicodeLineBreakingRules; //Field offset: 0x88
	[FieldOffset(Offset = "0x90")]
	[FormerlySerializedAs("m_warningsDisabled")]
	[SerializeField]
	[Token(Token = "0x4000173")]
	protected bool m_DisplayWarnings; //Field offset: 0x90
	[FieldOffset(Offset = "0x98")]
	[Token(Token = "0x4000174")]
	internal Dictionary<Int32, FontAsset> m_FontLookup; //Field offset: 0x98
	[FieldOffset(Offset = "0xA0")]
	[Token(Token = "0x4000175")]
	internal List<FontReferenceMap> m_FontReferences; //Field offset: 0xA0
	[FieldOffset(Offset = "0xA8")]
	[Token(Token = "0x4000176")]
	private IntPtr m_NativeTextSettings; //Field offset: 0xA8
	[FieldOffset(Offset = "0xB0")]
	[Token(Token = "0x4000177")]
	private bool m_IsNativeTextSettingsDirty; //Field offset: 0xB0

	[Token(Token = "0x17000040")]
	public bool clearDynamicDataOnBuild
	{
		[Address(RVA = "0x1AF76C4", Offset = "0x1AF76C4", Length = "0x8")]
		[Token(Token = "0x6000168")]
		 get { } //Length: 8
		[Address(RVA = "0x1AF76CC", Offset = "0x1AF76CC", Length = "0x8")]
		[Token(Token = "0x6000169")]
		 set { } //Length: 8
	}

	[Token(Token = "0x1700004A")]
	public string defaultColorGradientPresetsPath
	{
		[Address(RVA = "0x1AF77F0", Offset = "0x1AF77F0", Length = "0x8")]
		[Token(Token = "0x600017C")]
		 get { } //Length: 8
		[Address(RVA = "0x1AF77F8", Offset = "0x1AF77F8", Length = "0x8")]
		[Token(Token = "0x600017D")]
		 set { } //Length: 8
	}

	[Token(Token = "0x1700003A")]
	public FontAsset defaultFontAsset
	{
		[Address(RVA = "0x1AF7524", Offset = "0x1AF7524", Length = "0x8")]
		[Token(Token = "0x600015A")]
		 get { } //Length: 8
		[Address(RVA = "0x1AF752C", Offset = "0x1AF752C", Length = "0x8")]
		[Token(Token = "0x600015B")]
		 set { } //Length: 8
	}

	[Token(Token = "0x1700003B")]
	public string defaultFontAssetPath
	{
		[Address(RVA = "0x1AF7534", Offset = "0x1AF7534", Length = "0x8")]
		[Token(Token = "0x600015C")]
		 get { } //Length: 8
		[Address(RVA = "0x1AF753C", Offset = "0x1AF753C", Length = "0x8")]
		[Token(Token = "0x600015D")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000043")]
	public SpriteAsset defaultSpriteAsset
	{
		[Address(RVA = "0x1AF76FC", Offset = "0x1AF76FC", Length = "0x8")]
		[Token(Token = "0x600016E")]
		 get { } //Length: 8
		[Address(RVA = "0x1AF7704", Offset = "0x1AF7704", Length = "0x8")]
		[Token(Token = "0x600016F")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000044")]
	public string defaultSpriteAssetPath
	{
		[Address(RVA = "0x1AF770C", Offset = "0x1AF770C", Length = "0x8")]
		[Token(Token = "0x6000170")]
		 get { } //Length: 8
		[Address(RVA = "0x1AF7714", Offset = "0x1AF7714", Length = "0x8")]
		[Token(Token = "0x6000171")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000048")]
	public TextStyleSheet defaultStyleSheet
	{
		[Address(RVA = "0x1AF77D0", Offset = "0x1AF77D0", Length = "0x8")]
		[Token(Token = "0x6000178")]
		 get { } //Length: 8
		[Address(RVA = "0x1AF77D8", Offset = "0x1AF77D8", Length = "0x8")]
		[Token(Token = "0x6000179")]
		 set { } //Length: 8
	}

	[Token(Token = "0x1700004C")]
	public bool displayWarnings
	{
		[Address(RVA = "0x1AF7880", Offset = "0x1AF7880", Length = "0x8")]
		[Token(Token = "0x6000180")]
		 get { } //Length: 8
		[Address(RVA = "0x1AF7888", Offset = "0x1AF7888", Length = "0x8")]
		[Token(Token = "0x6000181")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000042")]
	public List<TextAsset> emojiFallbackTextAssets
	{
		[Address(RVA = "0x1AF76E4", Offset = "0x1AF76E4", Length = "0x8")]
		[Token(Token = "0x600016C")]
		 get { } //Length: 8
		[Address(RVA = "0x1AF76EC", Offset = "0x1AF76EC", Length = "0x10")]
		[Token(Token = "0x600016D")]
		 set { } //Length: 16
	}

	[Token(Token = "0x17000041")]
	public bool enableEmojiSupport
	{
		[Address(RVA = "0x1AF76D4", Offset = "0x1AF76D4", Length = "0x8")]
		[Token(Token = "0x600016A")]
		 get { } //Length: 8
		[Address(RVA = "0x1AF76DC", Offset = "0x1AF76DC", Length = "0x8")]
		[Token(Token = "0x600016B")]
		 set { } //Length: 8
	}

	[Token(Token = "0x1700003C")]
	public List<FontAsset> fallbackFontAssets
	{
		[Address(RVA = "0x1AF7544", Offset = "0x1AF7544", Length = "0x8")]
		[Token(Token = "0x600015E")]
		 get { } //Length: 8
		[Address(RVA = "0x1AF754C", Offset = "0x1AF754C", Length = "0x10")]
		[Token(Token = "0x600015F")]
		 set { } //Length: 16
	}

	[Token(Token = "0x1700003D")]
	internal List<FontAsset> fallbackOSFontAssets
	{
		[Address(RVA = "0x1AF755C", Offset = "0x1AF755C", Length = "0x44")]
		[Token(Token = "0x6000160")]
		[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule"})]
		internal get { } //Length: 68
	}

	[Obsolete("The Fallback Sprite Assets list is now obsolete. Use the emojiFallbackTextAssets instead.", True)]
	[Token(Token = "0x17000045")]
	public List<SpriteAsset> fallbackSpriteAssets
	{
		[Address(RVA = "0x1AF771C", Offset = "0x1AF771C", Length = "0x8")]
		[Token(Token = "0x6000172")]
		 get { } //Length: 8
		[Address(RVA = "0x1AF7724", Offset = "0x1AF7724", Length = "0x8")]
		[Token(Token = "0x6000173")]
		 set { } //Length: 8
	}

	[Token(Token = "0x1700004B")]
	public UnicodeLineBreakingRules lineBreakingRules
	{
		[Address(RVA = "0x1AF7800", Offset = "0x1AF7800", Length = "0x78")]
		[Token(Token = "0x600017E")]
		 get { } //Length: 120
		[Address(RVA = "0x1AF7878", Offset = "0x1AF7878", Length = "0x8")]
		[Token(Token = "0x600017F")]
		 set { } //Length: 8
	}

	[Token(Token = "0x1700003E")]
	public bool matchMaterialPreset
	{
		[Address(RVA = "0x1AF76A4", Offset = "0x1AF76A4", Length = "0x8")]
		[Token(Token = "0x6000164")]
		 get { } //Length: 8
		[Address(RVA = "0x1AF76AC", Offset = "0x1AF76AC", Length = "0x8")]
		[Token(Token = "0x6000165")]
		 set { } //Length: 8
	}

	[Token(Token = "0x1700003F")]
	public int missingCharacterUnicode
	{
		[Address(RVA = "0x1AF76B4", Offset = "0x1AF76B4", Length = "0x8")]
		[Token(Token = "0x6000166")]
		 get { } //Length: 8
		[Address(RVA = "0x1AF76BC", Offset = "0x1AF76BC", Length = "0x8")]
		[Token(Token = "0x6000167")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000047")]
	public uint missingSpriteCharacterUnicode
	{
		[Address(RVA = "0x1AF77C0", Offset = "0x1AF77C0", Length = "0x8")]
		[Token(Token = "0x6000176")]
		 get { } //Length: 8
		[Address(RVA = "0x1AF77C8", Offset = "0x1AF77C8", Length = "0x8")]
		[Token(Token = "0x6000177")]
		 set { } //Length: 8
	}

	[Token(Token = "0x1700004D")]
	internal IntPtr nativeTextSettings
	{
		[Address(RVA = "0x1AF8108", Offset = "0x1AF8108", Length = "0x18")]
		[Token(Token = "0x600018A")]
		[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule"})]
		internal get { } //Length: 24
	}

	[Token(Token = "0x17000046")]
	internal static SpriteAsset s_GlobalSpriteAsset
	{
		[Address(RVA = "0x1AF7778", Offset = "0x1AF7778", Length = "0x48")]
		[CompilerGenerated]
		[Token(Token = "0x6000175")]
		internal get { } //Length: 72
		[Address(RVA = "0x1AF772C", Offset = "0x1AF772C", Length = "0x4C")]
		[CompilerGenerated]
		[Token(Token = "0x6000174")]
		private set { } //Length: 76
	}

	[Token(Token = "0x17000049")]
	public string styleSheetsResourcePath
	{
		[Address(RVA = "0x1AF77E0", Offset = "0x1AF77E0", Length = "0x8")]
		[Token(Token = "0x600017A")]
		 get { } //Length: 8
		[Address(RVA = "0x1AF77E8", Offset = "0x1AF77E8", Length = "0x8")]
		[Token(Token = "0x600017B")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000039")]
	public internal string version
	{
		[Address(RVA = "0x1AF7514", Offset = "0x1AF7514", Length = "0x8")]
		[Token(Token = "0x6000158")]
		 get { } //Length: 8
		[Address(RVA = "0x1AF751C", Offset = "0x1AF751C", Length = "0x8")]
		[Token(Token = "0x6000159")]
		internal set { } //Length: 8
	}

	[Address(RVA = "0x1AF8380", Offset = "0x1AF8380", Length = "0x108")]
	[Token(Token = "0x600018D")]
	public TextSettings() { }

	[Address(RVA = "0x1AF7EE0", Offset = "0x1AF7EE0", Length = "0xD0")]
	[NativeMethod(Name = "TextSettings::Create")]
	[Token(Token = "0x6000187")]
	private static IntPtr CreateNativeObject(IntPtr[] fallbacks) { }

	[Address(RVA = "0x1AF7FB0", Offset = "0x1AF7FB0", Length = "0x3C")]
	[Token(Token = "0x600018E")]
	private static IntPtr CreateNativeObject_Injected(ref ManagedSpanWrapper fallbacks) { }

	[Address(RVA = "0x1AF7A04", Offset = "0x1AF7A04", Length = "0x3C")]
	[NativeMethod(Name = "TextSettings::Destroy")]
	[Token(Token = "0x6000188")]
	private static void DestroyNativeObject(IntPtr m_NativeTextSettings) { }

	[Address(RVA = "0x1AF76C4", Offset = "0x1AF76C4", Length = "0x8")]
	[Token(Token = "0x6000168")]
	public bool get_clearDynamicDataOnBuild() { }

	[Address(RVA = "0x1AF77F0", Offset = "0x1AF77F0", Length = "0x8")]
	[Token(Token = "0x600017C")]
	public string get_defaultColorGradientPresetsPath() { }

	[Address(RVA = "0x1AF7524", Offset = "0x1AF7524", Length = "0x8")]
	[Token(Token = "0x600015A")]
	public FontAsset get_defaultFontAsset() { }

	[Address(RVA = "0x1AF7534", Offset = "0x1AF7534", Length = "0x8")]
	[Token(Token = "0x600015C")]
	public string get_defaultFontAssetPath() { }

	[Address(RVA = "0x1AF76FC", Offset = "0x1AF76FC", Length = "0x8")]
	[Token(Token = "0x600016E")]
	public SpriteAsset get_defaultSpriteAsset() { }

	[Address(RVA = "0x1AF770C", Offset = "0x1AF770C", Length = "0x8")]
	[Token(Token = "0x6000170")]
	public string get_defaultSpriteAssetPath() { }

	[Address(RVA = "0x1AF77D0", Offset = "0x1AF77D0", Length = "0x8")]
	[Token(Token = "0x6000178")]
	public TextStyleSheet get_defaultStyleSheet() { }

	[Address(RVA = "0x1AF7880", Offset = "0x1AF7880", Length = "0x8")]
	[Token(Token = "0x6000180")]
	public bool get_displayWarnings() { }

	[Address(RVA = "0x1AF76E4", Offset = "0x1AF76E4", Length = "0x8")]
	[Token(Token = "0x600016C")]
	public List<TextAsset> get_emojiFallbackTextAssets() { }

	[Address(RVA = "0x1AF76D4", Offset = "0x1AF76D4", Length = "0x8")]
	[Token(Token = "0x600016A")]
	public bool get_enableEmojiSupport() { }

	[Address(RVA = "0x1AF7544", Offset = "0x1AF7544", Length = "0x8")]
	[Token(Token = "0x600015E")]
	public List<FontAsset> get_fallbackFontAssets() { }

	[Address(RVA = "0x1AF755C", Offset = "0x1AF755C", Length = "0x44")]
	[Token(Token = "0x6000160")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule"})]
	internal List<FontAsset> get_fallbackOSFontAssets() { }

	[Address(RVA = "0x1AF771C", Offset = "0x1AF771C", Length = "0x8")]
	[Token(Token = "0x6000172")]
	public List<SpriteAsset> get_fallbackSpriteAssets() { }

	[Address(RVA = "0x1AF7800", Offset = "0x1AF7800", Length = "0x78")]
	[Token(Token = "0x600017E")]
	public UnicodeLineBreakingRules get_lineBreakingRules() { }

	[Address(RVA = "0x1AF76A4", Offset = "0x1AF76A4", Length = "0x8")]
	[Token(Token = "0x6000164")]
	public bool get_matchMaterialPreset() { }

	[Address(RVA = "0x1AF76B4", Offset = "0x1AF76B4", Length = "0x8")]
	[Token(Token = "0x6000166")]
	public int get_missingCharacterUnicode() { }

	[Address(RVA = "0x1AF77C0", Offset = "0x1AF77C0", Length = "0x8")]
	[Token(Token = "0x6000176")]
	public uint get_missingSpriteCharacterUnicode() { }

	[Address(RVA = "0x1AF8108", Offset = "0x1AF8108", Length = "0x18")]
	[Token(Token = "0x600018A")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule"})]
	internal IntPtr get_nativeTextSettings() { }

	[Address(RVA = "0x1AF7778", Offset = "0x1AF7778", Length = "0x48")]
	[CompilerGenerated]
	[Token(Token = "0x6000175")]
	internal static SpriteAsset get_s_GlobalSpriteAsset() { }

	[Address(RVA = "0x1AF77E0", Offset = "0x1AF77E0", Length = "0x8")]
	[Token(Token = "0x600017A")]
	public string get_styleSheetsResourcePath() { }

	[Address(RVA = "0x1AF7514", Offset = "0x1AF7514", Length = "0x8")]
	[Token(Token = "0x6000158")]
	public string get_version() { }

	[Address(RVA = "0x1AF7C88", Offset = "0x1AF7C88", Length = "0x250")]
	[Token(Token = "0x6000185")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.IMGUIModule", "UnityEngine.UIElementsModule"})]
	internal FontAsset GetCachedFontAsset(Font font) { }

	[Address(RVA = "0x1AF769C", Offset = "0x1AF769C", Length = "0x8")]
	[Token(Token = "0x6000163")]
	internal override List<FontAsset> GetFallbackFontAssets(int textPixelSize = -1) { }

	[Address(RVA = "0x1AF817C", Offset = "0x1AF817C", Length = "0x1FC")]
	[Token(Token = "0x600018B")]
	private IntPtr[] GetGlobalFallbacks() { }

	[Address(RVA = "0x1AF75A0", Offset = "0x1AF75A0", Length = "0x68")]
	[Token(Token = "0x6000186")]
	private List<FontAsset> GetOSFontAssetList() { }

	[Address(RVA = "0x1AF7608", Offset = "0x1AF7608", Length = "0x48")]
	[Token(Token = "0x6000161")]
	internal override List<FontAsset> GetStaticFallbackOSFontAsset() { }

	[Address(RVA = "0x1AF7A40", Offset = "0x1AF7A40", Length = "0x248")]
	[Token(Token = "0x6000184")]
	protected void InitializeFontReferenceLookup() { }

	[Address(RVA = "0x1AF79B8", Offset = "0x1AF79B8", Length = "0x4C")]
	[Token(Token = "0x6000183")]
	private void OnDestroy() { }

	[Address(RVA = "0x1AF7890", Offset = "0x1AF7890", Length = "0x128")]
	[Token(Token = "0x6000182")]
	private void OnEnable() { }

	[Address(RVA = "0x1AF76CC", Offset = "0x1AF76CC", Length = "0x8")]
	[Token(Token = "0x6000169")]
	public void set_clearDynamicDataOnBuild(bool value) { }

	[Address(RVA = "0x1AF77F8", Offset = "0x1AF77F8", Length = "0x8")]
	[Token(Token = "0x600017D")]
	public void set_defaultColorGradientPresetsPath(string value) { }

	[Address(RVA = "0x1AF752C", Offset = "0x1AF752C", Length = "0x8")]
	[Token(Token = "0x600015B")]
	public void set_defaultFontAsset(FontAsset value) { }

	[Address(RVA = "0x1AF753C", Offset = "0x1AF753C", Length = "0x8")]
	[Token(Token = "0x600015D")]
	public void set_defaultFontAssetPath(string value) { }

	[Address(RVA = "0x1AF7704", Offset = "0x1AF7704", Length = "0x8")]
	[Token(Token = "0x600016F")]
	public void set_defaultSpriteAsset(SpriteAsset value) { }

	[Address(RVA = "0x1AF7714", Offset = "0x1AF7714", Length = "0x8")]
	[Token(Token = "0x6000171")]
	public void set_defaultSpriteAssetPath(string value) { }

	[Address(RVA = "0x1AF77D8", Offset = "0x1AF77D8", Length = "0x8")]
	[Token(Token = "0x6000179")]
	public void set_defaultStyleSheet(TextStyleSheet value) { }

	[Address(RVA = "0x1AF7888", Offset = "0x1AF7888", Length = "0x8")]
	[Token(Token = "0x6000181")]
	public void set_displayWarnings(bool value) { }

	[Address(RVA = "0x1AF76EC", Offset = "0x1AF76EC", Length = "0x10")]
	[Token(Token = "0x600016D")]
	public void set_emojiFallbackTextAssets(List<TextAsset> value) { }

	[Address(RVA = "0x1AF76DC", Offset = "0x1AF76DC", Length = "0x8")]
	[Token(Token = "0x600016B")]
	public void set_enableEmojiSupport(bool value) { }

	[Address(RVA = "0x1AF754C", Offset = "0x1AF754C", Length = "0x10")]
	[Token(Token = "0x600015F")]
	public void set_fallbackFontAssets(List<FontAsset> value) { }

	[Address(RVA = "0x1AF7724", Offset = "0x1AF7724", Length = "0x8")]
	[Token(Token = "0x6000173")]
	public void set_fallbackSpriteAssets(List<SpriteAsset> value) { }

	[Address(RVA = "0x1AF7878", Offset = "0x1AF7878", Length = "0x8")]
	[Token(Token = "0x600017F")]
	public void set_lineBreakingRules(UnicodeLineBreakingRules value) { }

	[Address(RVA = "0x1AF76AC", Offset = "0x1AF76AC", Length = "0x8")]
	[Token(Token = "0x6000165")]
	public void set_matchMaterialPreset(bool value) { }

	[Address(RVA = "0x1AF76BC", Offset = "0x1AF76BC", Length = "0x8")]
	[Token(Token = "0x6000167")]
	public void set_missingCharacterUnicode(int value) { }

	[Address(RVA = "0x1AF77C8", Offset = "0x1AF77C8", Length = "0x8")]
	[Token(Token = "0x6000177")]
	public void set_missingSpriteCharacterUnicode(uint value) { }

	[Address(RVA = "0x1AF772C", Offset = "0x1AF772C", Length = "0x4C")]
	[CompilerGenerated]
	[Token(Token = "0x6000174")]
	private static void set_s_GlobalSpriteAsset(SpriteAsset value) { }

	[Address(RVA = "0x1AF77E8", Offset = "0x1AF77E8", Length = "0x8")]
	[Token(Token = "0x600017B")]
	public void set_styleSheetsResourcePath(string value) { }

	[Address(RVA = "0x1AF751C", Offset = "0x1AF751C", Length = "0x8")]
	[Token(Token = "0x6000159")]
	internal void set_version(string value) { }

	[Address(RVA = "0x1AF7650", Offset = "0x1AF7650", Length = "0x4C")]
	[Token(Token = "0x6000162")]
	internal override void SetStaticFallbackOSFontAsset(List<FontAsset> fontAssets) { }

	[Address(RVA = "0x1AF7FEC", Offset = "0x1AF7FEC", Length = "0xD8")]
	[Token(Token = "0x6000189")]
	private static void UpdateFallbacks(IntPtr ptr, IntPtr[] fallbacks) { }

	[Address(RVA = "0x1AF80C4", Offset = "0x1AF80C4", Length = "0x44")]
	[Token(Token = "0x600018F")]
	private static void UpdateFallbacks_Injected(IntPtr ptr, ref ManagedSpanWrapper fallbacks) { }

	[Address(RVA = "0x1AF8120", Offset = "0x1AF8120", Length = "0x5C")]
	[Token(Token = "0x600018C")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule"})]
	internal void UpdateNativeTextSettings() { }

}

