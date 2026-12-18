namespace UnityEngine.TextCore.Text;

[DebuggerDisplay("{settings.text}")]
[Token(Token = "0x200005A")]
[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.IMGUIModule", "UnityEngine.UIElementsModule"})]
internal class TextHandle
{
	[CompilerGenerated]
	[Token(Token = "0x200005B")]
	private sealed class <>c
	{
		[Token(Token = "0x4000350")]
		public static readonly <>c <>9; //Field offset: 0x0
		[Token(Token = "0x4000351")]
		public static Func<TextGenerationSettings> <>9__4_0; //Field offset: 0x8
		[Token(Token = "0x4000352")]
		public static Func<TextGenerator> <>9__4_1; //Field offset: 0x10
		[Token(Token = "0x4000353")]
		public static Func<TextInfo> <>9__4_2; //Field offset: 0x18
		[Token(Token = "0x4000354")]
		public static Func<TextGenerationSettings> <>9__7_0; //Field offset: 0x20
		[Token(Token = "0x4000355")]
		public static Func<TextGenerator> <>9__10_0; //Field offset: 0x28
		[Token(Token = "0x4000356")]
		public static Func<TextInfo> <>9__13_0; //Field offset: 0x30

		[Address(RVA = "0x1B0571C", Offset = "0x1B0571C", Length = "0x5C")]
		[Token(Token = "0x60002A2")]
		private static <>c() { }

		[Address(RVA = "0x1B05778", Offset = "0x1B05778", Length = "0x8")]
		[Token(Token = "0x60002A3")]
		public <>c() { }

		[Address(RVA = "0x1B05A68", Offset = "0x1B05A68", Length = "0x54")]
		[Token(Token = "0x60002A8")]
		internal TextGenerator <get_generators>b__10_0() { }

		[Address(RVA = "0x1B05A18", Offset = "0x1B05A18", Length = "0x50")]
		[Token(Token = "0x60002A7")]
		internal TextGenerationSettings <get_settingsArray>b__7_0() { }

		[Address(RVA = "0x1B05ABC", Offset = "0x1B05ABC", Length = "0x50")]
		[Token(Token = "0x60002A9")]
		internal TextInfo <get_textInfosCommon>b__13_0() { }

		[Address(RVA = "0x1B05780", Offset = "0x1B05780", Length = "0x50")]
		[Token(Token = "0x60002A4")]
		internal TextGenerationSettings <InitThreadArrays>b__4_0() { }

		[Address(RVA = "0x1B057D0", Offset = "0x1B057D0", Length = "0x54")]
		[Token(Token = "0x60002A5")]
		internal TextGenerator <InitThreadArrays>b__4_1() { }

		[Address(RVA = "0x1B05824", Offset = "0x1B05824", Length = "0x50")]
		[Token(Token = "0x60002A6")]
		internal TextInfo <InitThreadArrays>b__4_2() { }

	}

	[Token(Token = "0x400033F")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule"})]
	internal static TextHandleTemporaryCache s_TemporaryCache; //Field offset: 0x0
	[Token(Token = "0x4000340")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule"})]
	internal static TextHandlePermanentCache s_PermanentCache; //Field offset: 0x8
	[Token(Token = "0x4000341")]
	private static TextGenerationSettings[] s_Settings; //Field offset: 0x10
	[Token(Token = "0x4000342")]
	private static TextGenerator[] s_Generators; //Field offset: 0x18
	[Token(Token = "0x4000343")]
	private static TextInfo[] s_TextInfosCommon; //Field offset: 0x20
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000344")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule"})]
	internal NativeTextGenerationSettings nativeSettings; //Field offset: 0x10
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x70")]
	[Token(Token = "0x4000345")]
	private Vector2 <preferredSize>k__BackingField; //Field offset: 0x70
	[FieldOffset(Offset = "0x78")]
	[Token(Token = "0x4000346")]
	private Rect m_ScreenRect; //Field offset: 0x78
	[FieldOffset(Offset = "0x88")]
	[Token(Token = "0x4000347")]
	private float m_LineHeightDefault; //Field offset: 0x88
	[FieldOffset(Offset = "0x8C")]
	[Token(Token = "0x4000348")]
	private bool m_IsPlaceholder; //Field offset: 0x8C
	[FieldOffset(Offset = "0x8D")]
	[Token(Token = "0x4000349")]
	protected bool m_IsEllided; //Field offset: 0x8D
	[FieldOffset(Offset = "0x90")]
	[Token(Token = "0x400034A")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.IMGUIModule", "UnityEngine.UIElementsModule"})]
	internal IntPtr textGenerationInfo; //Field offset: 0x90
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x98")]
	[Token(Token = "0x400034B")]
	private LinkedListNode<TextInfo> <TextInfoNode>k__BackingField; //Field offset: 0x98
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0xA0")]
	[Token(Token = "0x400034C")]
	private bool <IsCachedPermanent>k__BackingField; //Field offset: 0xA0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0xA1")]
	[Token(Token = "0x400034D")]
	private bool <IsCachedTemporary>k__BackingField; //Field offset: 0xA1
	[FieldOffset(Offset = "0xA4")]
	[Token(Token = "0x400034E")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule"})]
	internal int m_PreviousGenerationSettingsHash; //Field offset: 0xA4
	[FieldOffset(Offset = "0xA8")]
	[Token(Token = "0x400034F")]
	protected bool isDirty; //Field offset: 0xA8

	[Token(Token = "0x17000071")]
	internal int characterCount
	{
		[Address(RVA = "0x1B02660", Offset = "0x1B02660", Length = "0x48")]
		[Token(Token = "0x6000273")]
		[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.IMGUIModule", "UnityEngine.UIElementsModule"})]
		internal get { } //Length: 72
	}

	[Token(Token = "0x1700006A")]
	private static TextGenerator generator
	{
		[Address(RVA = "0x1B0251C", Offset = "0x1B0251C", Length = "0x7C")]
		[Token(Token = "0x6000268")]
		private get { } //Length: 124
	}

	[Token(Token = "0x17000067")]
	internal static TextGenerator[] generators
	{
		[Address(RVA = "0x1B021D0", Offset = "0x1B021D0", Length = "0x168")]
		[Token(Token = "0x6000264")]
		internal get { } //Length: 360
	}

	[Token(Token = "0x1700006E")]
	internal bool IsCachedPermanent
	{
		[Address(RVA = "0x1B02634", Offset = "0x1B02634", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600026E")]
		internal get { } //Length: 8
		[Address(RVA = "0x1B0263C", Offset = "0x1B0263C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600026F")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x1700006F")]
	internal bool IsCachedTemporary
	{
		[Address(RVA = "0x1B02644", Offset = "0x1B02644", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000270")]
		internal get { } //Length: 8
		[Address(RVA = "0x1B0264C", Offset = "0x1B0264C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000271")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x17000073")]
	public override bool IsPlaceholder
	{
		[Address(RVA = "0x1B02F88", Offset = "0x1B02F88", Length = "0x8")]
		[Token(Token = "0x600027C")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700006C")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.IMGUIModule", "UnityEngine.UIElementsModule"})]
	internal Vector2 preferredSize
	{
		[Address(RVA = "0x1B02614", Offset = "0x1B02614", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600026A")]
		internal get { } //Length: 8
		[Address(RVA = "0x1B0261C", Offset = "0x1B0261C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600026B")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x1700006B")]
	internal static TextGenerationSettings settings
	{
		[Address(RVA = "0x1B02598", Offset = "0x1B02598", Length = "0x7C")]
		[Token(Token = "0x6000269")]
		[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.IMGUIModule", "UnityEngine.UIElementsModule"})]
		internal get { } //Length: 124
	}

	[Token(Token = "0x17000066")]
	internal static TextGenerationSettings[] settingsArray
	{
		[Address(RVA = "0x1B02068", Offset = "0x1B02068", Length = "0x168")]
		[Token(Token = "0x6000263")]
		internal get { } //Length: 360
	}

	[Token(Token = "0x17000072")]
	internal TextInfo textInfo
	{
		[Address(RVA = "0x1B026A8", Offset = "0x1B026A8", Length = "0xAC")]
		[Token(Token = "0x6000279")]
		[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.IMGUIModule", "UnityEngine.UIElementsModule"})]
		internal get { } //Length: 172
	}

	[Token(Token = "0x17000069")]
	internal static TextInfo textInfoCommon
	{
		[Address(RVA = "0x1B024A0", Offset = "0x1B024A0", Length = "0x7C")]
		[Token(Token = "0x6000267")]
		internal get { } //Length: 124
	}

	[Token(Token = "0x1700006D")]
	internal LinkedListNode<TextInfo> TextInfoNode
	{
		[Address(RVA = "0x1B02624", Offset = "0x1B02624", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600026C")]
		internal get { } //Length: 8
		[Address(RVA = "0x1B0262C", Offset = "0x1B0262C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600026D")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x17000068")]
	internal static TextInfo[] textInfosCommon
	{
		[Address(RVA = "0x1B02338", Offset = "0x1B02338", Length = "0x168")]
		[Token(Token = "0x6000265")]
		internal get { } //Length: 360
	}

	[Token(Token = "0x17000070")]
	internal bool useAdvancedText
	{
		[Address(RVA = "0x1B02654", Offset = "0x1B02654", Length = "0xC")]
		[Token(Token = "0x6000272")]
		[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.IMGUIModule", "UnityEngine.UIElementsModule"})]
		internal get { } //Length: 12
	}

	[Address(RVA = "0x1B05528", Offset = "0x1B05528", Length = "0xA4")]
	[Token(Token = "0x60002A1")]
	private static TextHandle() { }

	[Address(RVA = "0x1B01B60", Offset = "0x1B01B60", Length = "0x44")]
	[Token(Token = "0x6000260")]
	public TextHandle() { }

	[Address(RVA = "0x1B02754", Offset = "0x1B02754", Length = "0xCC")]
	[Token(Token = "0x6000274")]
	public override void AddTextInfoToPermanentCache() { }

	[Address(RVA = "0x1B02820", Offset = "0x1B02820", Length = "0x90")]
	[Token(Token = "0x6000275")]
	public void AddTextInfoToTemporaryCache(int hashCode) { }

	[Address(RVA = "0x1B03708", Offset = "0x1B03708", Length = "0x84")]
	[Token(Token = "0x6000282")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule"})]
	internal static float ConvertPixelUnitsToTextCoreRelativeUnits(float fontSize, FontAsset fontAsset) { }

	[Address(RVA = "0x1B01BA4", Offset = "0x1B01BA4", Length = "0x8C")]
	[Token(Token = "0x6000261")]
	protected virtual void Finalize() { }

	[Address(RVA = "0x1B03EE0", Offset = "0x1B03EE0", Length = "0xE4")]
	[Token(Token = "0x600028A")]
	public int FindIntersectingLink(Vector3 position, bool inverseYAxis = true) { }

	[Address(RVA = "0x1B02660", Offset = "0x1B02660", Length = "0x48")]
	[Token(Token = "0x6000273")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.IMGUIModule", "UnityEngine.UIElementsModule"})]
	internal int get_characterCount() { }

	[Address(RVA = "0x1B0251C", Offset = "0x1B0251C", Length = "0x7C")]
	[Token(Token = "0x6000268")]
	private static TextGenerator get_generator() { }

	[Address(RVA = "0x1B021D0", Offset = "0x1B021D0", Length = "0x168")]
	[Token(Token = "0x6000264")]
	internal static TextGenerator[] get_generators() { }

	[Address(RVA = "0x1B02634", Offset = "0x1B02634", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600026E")]
	internal bool get_IsCachedPermanent() { }

	[Address(RVA = "0x1B02644", Offset = "0x1B02644", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000270")]
	internal bool get_IsCachedTemporary() { }

	[Address(RVA = "0x1B02F88", Offset = "0x1B02F88", Length = "0x8")]
	[Token(Token = "0x600027C")]
	public override bool get_IsPlaceholder() { }

	[Address(RVA = "0x1B02614", Offset = "0x1B02614", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600026A")]
	internal Vector2 get_preferredSize() { }

	[Address(RVA = "0x1B02598", Offset = "0x1B02598", Length = "0x7C")]
	[Token(Token = "0x6000269")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.IMGUIModule", "UnityEngine.UIElementsModule"})]
	internal static TextGenerationSettings get_settings() { }

	[Address(RVA = "0x1B02068", Offset = "0x1B02068", Length = "0x168")]
	[Token(Token = "0x6000263")]
	internal static TextGenerationSettings[] get_settingsArray() { }

	[Address(RVA = "0x1B026A8", Offset = "0x1B026A8", Length = "0xAC")]
	[Token(Token = "0x6000279")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.IMGUIModule", "UnityEngine.UIElementsModule"})]
	internal TextInfo get_textInfo() { }

	[Address(RVA = "0x1B024A0", Offset = "0x1B024A0", Length = "0x7C")]
	[Token(Token = "0x6000267")]
	internal static TextInfo get_textInfoCommon() { }

	[Address(RVA = "0x1B02624", Offset = "0x1B02624", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600026C")]
	internal LinkedListNode<TextInfo> get_TextInfoNode() { }

	[Address(RVA = "0x1B02338", Offset = "0x1B02338", Length = "0x168")]
	[Token(Token = "0x6000265")]
	internal static TextInfo[] get_textInfosCommon() { }

	[Address(RVA = "0x1B02654", Offset = "0x1B02654", Length = "0xC")]
	[Token(Token = "0x6000272")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.IMGUIModule", "UnityEngine.UIElementsModule"})]
	internal bool get_useAdvancedText() { }

	[Address(RVA = "0x1B04688", Offset = "0x1B04688", Length = "0x7C")]
	[Token(Token = "0x6000290")]
	public float GetCharacterHeightFromIndex(int index) { }

	[Address(RVA = "0x1B04258", Offset = "0x1B04258", Length = "0x54")]
	[Token(Token = "0x600028B")]
	public int GetCorrespondingStringIndex(int index) { }

	[Address(RVA = "0x1B03A20", Offset = "0x1B03A20", Length = "0xB0")]
	[Token(Token = "0x6000287")]
	public int GetCursorIndexFromPosition(Vector2 position, bool inverseYAxis = true) { }

	[Address(RVA = "0x1B0378C", Offset = "0x1B0378C", Length = "0x84")]
	[Token(Token = "0x6000284")]
	public override Vector2 GetCursorPositionFromStringIndexUsingCharacterHeight(int index, bool inverseYAxis = true) { }

	[Address(RVA = "0x1B03810", Offset = "0x1B03810", Length = "0x90")]
	[Token(Token = "0x6000285")]
	public Vector2 GetCursorPositionFromStringIndexUsingLineHeight(int index, bool useXAdvance = false, bool inverseYAxis = true) { }

	[Address(RVA = "0x1B04B74", Offset = "0x1B04B74", Length = "0xC4")]
	[Token(Token = "0x6000295")]
	public int GetEndOfPreviousWord(int currentIndex) { }

	[Address(RVA = "0x1B04C38", Offset = "0x1B04C38", Length = "0xC4")]
	[Token(Token = "0x6000296")]
	public int GetFirstCharacterIndexOnLine(int currentIndex) { }

	[Address(RVA = "0x1B03954", Offset = "0x1B03954", Length = "0xCC")]
	[Token(Token = "0x6000286")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.IMGUIModule", "UnityEngine.UIElementsModule"})]
	internal Rect[] GetHighlightRectangles(int cursorIndex, int selectIndex) { }

	[Address(RVA = "0x1B04CFC", Offset = "0x1B04CFC", Length = "0xC4")]
	[Token(Token = "0x6000297")]
	public int GetLastCharacterIndexOnLine(int currentIndex) { }

	[Address(RVA = "0x1B044F8", Offset = "0x1B044F8", Length = "0x7C")]
	[Token(Token = "0x600028E")]
	public float GetLineHeight(int lineNumber) { }

	[Address(RVA = "0x1B0326C", Offset = "0x1B0326C", Length = "0x148")]
	[Token(Token = "0x6000283")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.IMGUIModule"})]
	internal static float GetLineHeightDefault(TextGenerationSettings settings) { }

	[Address(RVA = "0x1B045C0", Offset = "0x1B045C0", Length = "0x7C")]
	[Token(Token = "0x600028F")]
	public float GetLineHeightFromCharacterIndex(int index) { }

	[Address(RVA = "0x1B042F8", Offset = "0x1B042F8", Length = "0xEC")]
	[Token(Token = "0x600028C")]
	public LineInfo GetLineInfoFromCharacterIndex(int index) { }

	[Address(RVA = "0x1B04430", Offset = "0x1B04430", Length = "0x7C")]
	[Token(Token = "0x600028D")]
	public int GetLineNumber(int index) { }

	[Address(RVA = "0x1B04AB0", Offset = "0x1B04AB0", Length = "0xC4")]
	[Token(Token = "0x6000294")]
	public int GetStartOfNextWord(int currentIndex) { }

	[Address(RVA = "0x1B04DC0", Offset = "0x1B04DC0", Length = "0xC0")]
	[Token(Token = "0x6000298")]
	public int IndexOf(char value, int startIndex) { }

	[Address(RVA = "0xF56C64", Offset = "0xF56C64", Length = "0x198")]
	[Token(Token = "0x6000266")]
	private static void InitArray(ref T[] array, Func<T> createInstance) { }

	[Address(RVA = "0x1B01D48", Offset = "0x1B01D48", Length = "0x320")]
	[Token(Token = "0x6000262")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.IMGUIModule", "UnityEngine.UIElementsModule"})]
	internal static void InitThreadArrays() { }

	[Address(RVA = "0x1B05520", Offset = "0x1B05520", Length = "0x8")]
	[Token(Token = "0x60002A0")]
	internal override bool IsAdvancedTextEnabledForElement() { }

	[Address(RVA = "0x1B02F4C", Offset = "0x1B02F4C", Length = "0x3C")]
	[Token(Token = "0x600027B")]
	public bool IsDirty(int hashCode) { }

	[Address(RVA = "0x1B04F2C", Offset = "0x1B04F2C", Length = "0xC0")]
	[Token(Token = "0x6000299")]
	public int LastIndexOf(char value, int startIndex) { }

	[Address(RVA = "0x1B03B84", Offset = "0x1B03B84", Length = "0x7C")]
	[Token(Token = "0x6000288")]
	public int LineDownCharacterPosition(int originalLogicalPos) { }

	[Address(RVA = "0x1B03D2C", Offset = "0x1B03D2C", Length = "0x7C")]
	[Token(Token = "0x6000289")]
	public int LineUpCharacterPosition(int originalLogicalPos) { }

	[Address(RVA = "0x1B049EC", Offset = "0x1B049EC", Length = "0xC4")]
	[Token(Token = "0x6000293")]
	public int NextCodePointIndex(int currentIndex) { }

	[Address(RVA = "0x1B033B4", Offset = "0x1B033B4", Length = "0x128")]
	[Token(Token = "0x6000280")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.IMGUIModule", "UnityEngine.UIElementsModule"})]
	internal bool PrepareFontAsset() { }

	[Address(RVA = "0x1B04928", Offset = "0x1B04928", Length = "0xC4")]
	[Token(Token = "0x6000292")]
	public int PreviousCodePointIndex(int currentIndex) { }

	[Address(RVA = "0x1B01CA0", Offset = "0x1B01CA0", Length = "0xA8")]
	[Token(Token = "0x6000277")]
	public void RemoveTextInfoFromPermanentCache() { }

	[Address(RVA = "0x1B01C30", Offset = "0x1B01C30", Length = "0x70")]
	[Token(Token = "0x6000276")]
	public void RemoveTextInfoFromTemporaryCache() { }

	[Address(RVA = "0x1B05160", Offset = "0x1B05160", Length = "0xD0")]
	[Token(Token = "0x600029B")]
	public void SelectCurrentParagraph(ref int cursorIndex, ref int selectIndex) { }

	[Address(RVA = "0x1B05088", Offset = "0x1B05088", Length = "0xD8")]
	[Token(Token = "0x600029A")]
	public void SelectCurrentWord(int index, ref int cursorIndex, ref int selectIndex) { }

	[Address(RVA = "0x1B05464", Offset = "0x1B05464", Length = "0xBC")]
	[Token(Token = "0x600029F")]
	public void SelectToEndOfParagraph(ref int cursorIndex) { }

	[Address(RVA = "0x1B052EC", Offset = "0x1B052EC", Length = "0xBC")]
	[Token(Token = "0x600029D")]
	public void SelectToNextParagraph(ref int cursorIndex) { }

	[Address(RVA = "0x1B05230", Offset = "0x1B05230", Length = "0xBC")]
	[Token(Token = "0x600029C")]
	public void SelectToPreviousParagraph(ref int cursorIndex) { }

	[Address(RVA = "0x1B053A8", Offset = "0x1B053A8", Length = "0xBC")]
	[Token(Token = "0x600029E")]
	public void SelectToStartOfParagraph(ref int cursorIndex) { }

	[Address(RVA = "0x1B0263C", Offset = "0x1B0263C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600026F")]
	internal void set_IsCachedPermanent(bool value) { }

	[Address(RVA = "0x1B0264C", Offset = "0x1B0264C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000271")]
	internal void set_IsCachedTemporary(bool value) { }

	[Address(RVA = "0x1B0261C", Offset = "0x1B0261C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600026B")]
	internal void set_preferredSize(Vector2 value) { }

	[Address(RVA = "0x1B0262C", Offset = "0x1B0262C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600026D")]
	internal void set_TextInfoNode(LinkedListNode<TextInfo> value) { }

	[Address(RVA = "0x1B02F40", Offset = "0x1B02F40", Length = "0xC")]
	[Token(Token = "0x600027A")]
	public void SetDirty() { }

	[Address(RVA = "0x1B04758", Offset = "0x1B04758", Length = "0x64")]
	[Token(Token = "0x6000291")]
	public string Substring(int startIndex, int length) { }

	[Address(RVA = "0x1B03018", Offset = "0x1B03018", Length = "0x70")]
	[Token(Token = "0x600027E")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.IMGUIModule", "UnityEngine.UIElementsModule"})]
	internal TextInfo Update() { }

	[Address(RVA = "0x1B02EB8", Offset = "0x1B02EB8", Length = "0x6C")]
	[Token(Token = "0x6000278")]
	public static void UpdateCurrentFrame() { }

	[Address(RVA = "0x1B034DC", Offset = "0x1B034DC", Length = "0x22C")]
	[Token(Token = "0x6000281")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.IMGUIModule"})]
	internal void UpdatePreferredSize() { }

	[Address(RVA = "0x1B02F90", Offset = "0x1B02F90", Length = "0x88")]
	[Token(Token = "0x600027D")]
	protected void UpdatePreferredValues(TextGenerationSettings tgs) { }

	[Address(RVA = "0x1B03088", Offset = "0x1B03088", Length = "0x1E4")]
	[Token(Token = "0x600027F")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.IMGUIModule", "UnityEngine.UIElementsModule"})]
	internal TextInfo UpdateWithHash(int hashCode) { }

}

