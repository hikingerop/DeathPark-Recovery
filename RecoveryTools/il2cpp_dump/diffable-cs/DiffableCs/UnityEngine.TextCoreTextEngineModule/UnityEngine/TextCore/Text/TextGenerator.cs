namespace UnityEngine.TextCore.Text;

[Token(Token = "0x2000044")]
[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule"})]
internal class TextGenerator
{
	[Token(Token = "0x2000045")]
	internal sealed class MissingCharacterEventCallback : MulticastDelegate
	{

		[Address(RVA = "0x1AFA8BC", Offset = "0x1AFA8BC", Length = "0x8C")]
		[Token(Token = "0x60001D4")]
		public MissingCharacterEventCallback(object object, IntPtr method) { }

		[Address(RVA = "0x1AFA948", Offset = "0x1AFA948", Length = "0x14")]
		[Token(Token = "0x60001D5")]
		public override void Invoke(uint unicode, int stringIndex, TextInfo text, FontAsset fontAsset) { }

	}

	[Token(Token = "0x2000046")]
	internal struct SpecialCharacter
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000270")]
		public Character character; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000271")]
		public FontAsset fontAsset; //Field offset: 0x8
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000272")]
		public Material material; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000273")]
		public int materialIndex; //Field offset: 0x18

		[Address(RVA = "0x1AFA95C", Offset = "0x1AFA95C", Length = "0x100")]
		[Token(Token = "0x60001D6")]
		public SpecialCharacter(Character character, int materialIndex) { }

	}

	[Token(Token = "0x40001CD")]
	private const int k_Tab = 9; //Field offset: 0x0
	[Token(Token = "0x40001E7")]
	private const int k_ParagraphSeparator = 8233; //Field offset: 0x0
	[Token(Token = "0x40001E8")]
	private const int k_RightSingleQuote = 8217; //Field offset: 0x0
	[Token(Token = "0x40001E9")]
	private const int k_Square = 9633; //Field offset: 0x0
	[Token(Token = "0x40001EA")]
	private const int k_HangulJamoStart = 4352; //Field offset: 0x0
	[Token(Token = "0x40001EB")]
	private const int k_HangulJamoEnd = 4607; //Field offset: 0x0
	[Token(Token = "0x40001EC")]
	private const int k_CjkStart = 11904; //Field offset: 0x0
	[Token(Token = "0x40001ED")]
	private const int k_CjkEnd = 40959; //Field offset: 0x0
	[Token(Token = "0x40001EE")]
	private const int k_HangulJameExtendedStart = 43360; //Field offset: 0x0
	[Token(Token = "0x40001EF")]
	private const int k_HangulJameExtendedEnd = 43391; //Field offset: 0x0
	[Token(Token = "0x40001E6")]
	private const int k_LineSeparator = 8232; //Field offset: 0x0
	[Token(Token = "0x40001F0")]
	private const int k_HangulSyllablesStart = 44032; //Field offset: 0x0
	[Token(Token = "0x40001F2")]
	private const int k_CjkIdeographsStart = 63744; //Field offset: 0x0
	[Token(Token = "0x40001F3")]
	private const int k_CjkIdeographsEnd = 64255; //Field offset: 0x0
	[Token(Token = "0x40001F4")]
	private const int k_CjkFormsStart = 65072; //Field offset: 0x0
	[Token(Token = "0x40001F6")]
	private const int k_CjkHalfwidthStart = 65280; //Field offset: 0x0
	[Token(Token = "0x40001F7")]
	private const int k_CjkHalfwidthEnd = 65519; //Field offset: 0x0
	[Token(Token = "0x40001F8")]
	private const int k_EndOfText = 3; //Field offset: 0x0
	[Token(Token = "0x40001F9")]
	private const float k_FloatUnset = -32767; //Field offset: 0x0
	[Token(Token = "0x40001FA")]
	private const int k_MaxCharacters = 8; //Field offset: 0x0
	[Token(Token = "0x40001FB")]
	private static TextGenerator s_TextGenerator; //Field offset: 0x0
	[Token(Token = "0x40001F1")]
	private const int k_HangulSyllablesEnd = 55295; //Field offset: 0x0
	[Token(Token = "0x40001E5")]
	private const int k_HorizontalEllipsis = 8230; //Field offset: 0x0
	[Token(Token = "0x40001F5")]
	private const int k_CjkFormsEnd = 65103; //Field offset: 0x0
	[Token(Token = "0x40001E3")]
	private const int k_NarrowNoBreakSpace = 8239; //Field offset: 0x0
	[Token(Token = "0x40001CE")]
	private const int k_LineFeed = 10; //Field offset: 0x0
	[Token(Token = "0x40001CF")]
	private const int k_VerticalTab = 11; //Field offset: 0x0
	[Token(Token = "0x40001D0")]
	private const int k_CarriageReturn = 13; //Field offset: 0x0
	[Token(Token = "0x40001D1")]
	private const int k_Space = 32; //Field offset: 0x0
	[Token(Token = "0x40001D2")]
	private const int k_DoubleQuotes = 34; //Field offset: 0x0
	[Token(Token = "0x40001D3")]
	private const int k_NumberSign = 35; //Field offset: 0x0
	[Token(Token = "0x40001D4")]
	private const int k_PercentSign = 37; //Field offset: 0x0
	[Token(Token = "0x40001D6")]
	private const int k_Plus = 43; //Field offset: 0x0
	[Token(Token = "0x40001D7")]
	private const int k_Period = 46; //Field offset: 0x0
	[Token(Token = "0x40001D8")]
	private const int k_LesserThan = 60; //Field offset: 0x0
	[Token(Token = "0x40001D5")]
	private const int k_SingleQuote = 39; //Field offset: 0x0
	[Token(Token = "0x40001DA")]
	private const int k_GreaterThan = 62; //Field offset: 0x0
	[Token(Token = "0x40001E2")]
	private const int k_ZeroWidthSpace = 8203; //Field offset: 0x0
	[Token(Token = "0x40001E1")]
	private const int k_NonBreakingHyphen = 8209; //Field offset: 0x0
	[Token(Token = "0x40001D9")]
	private const int k_Equal = 61; //Field offset: 0x0
	[Token(Token = "0x40001DF")]
	private const int k_FigureSpace = 8199; //Field offset: 0x0
	[Token(Token = "0x40001DE")]
	private const int k_HyphenMinus = 45; //Field offset: 0x0
	[Token(Token = "0x40001E0")]
	private const int k_Hyphen = 8208; //Field offset: 0x0
	[Token(Token = "0x40001DC")]
	private const int k_NoBreakSpace = 160; //Field offset: 0x0
	[Token(Token = "0x40001DB")]
	private const int k_Underline = 95; //Field offset: 0x0
	[Token(Token = "0x40001DD")]
	private const int k_SoftHyphen = 173; //Field offset: 0x0
	[Token(Token = "0x40001E4")]
	private const int k_WordJoiner = 8288; //Field offset: 0x0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[Token(Token = "0x40001FC")]
	private static bool <IsExecutingJob>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[Token(Token = "0x4000205")]
	private static MissingCharacterEventCallback OnMissingCharacter; //Field offset: 0x10
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40001FD")]
	private TextBackingContainer m_TextBackingArray; //Field offset: 0x10
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40001FE")]
	internal TextProcessingElement[] m_TextProcessingArray; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40001FF")]
	internal int m_InternalTextProcessingArraySize; //Field offset: 0x28
	[FieldOffset(Offset = "0x2C")]
	[SerializeField]
	[Token(Token = "0x4000200")]
	protected bool m_VertexBufferAutoSizeReduction; //Field offset: 0x2C
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000201")]
	private Char[] m_HtmlTag; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000202")]
	internal HighlightState m_HighlightState; //Field offset: 0x38
	[FieldOffset(Offset = "0x4C")]
	[Token(Token = "0x4000203")]
	protected bool m_IsIgnoringAlignment; //Field offset: 0x4C
	[FieldOffset(Offset = "0x4D")]
	[Token(Token = "0x4000204")]
	protected bool m_IsTextTruncated; //Field offset: 0x4D
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4000206")]
	private Vector3[] m_RectTransformCorners; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x4000207")]
	private float m_MarginWidth; //Field offset: 0x58
	[FieldOffset(Offset = "0x5C")]
	[Token(Token = "0x4000208")]
	private float m_MarginHeight; //Field offset: 0x5C
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x4000209")]
	private float m_PreferredWidth; //Field offset: 0x60
	[FieldOffset(Offset = "0x64")]
	[Token(Token = "0x400020A")]
	private float m_PreferredHeight; //Field offset: 0x64
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x400020B")]
	private FontAsset m_CurrentFontAsset; //Field offset: 0x68
	[FieldOffset(Offset = "0x70")]
	[Token(Token = "0x400020C")]
	private Material m_CurrentMaterial; //Field offset: 0x70
	[FieldOffset(Offset = "0x78")]
	[Token(Token = "0x400020D")]
	private int m_CurrentMaterialIndex; //Field offset: 0x78
	[FieldOffset(Offset = "0x80")]
	[Token(Token = "0x400020E")]
	private TextProcessingStack<MaterialReference> m_MaterialReferenceStack; //Field offset: 0x80
	[FieldOffset(Offset = "0xD8")]
	[Token(Token = "0x400020F")]
	private float m_Padding; //Field offset: 0xD8
	[FieldOffset(Offset = "0xE0")]
	[Token(Token = "0x4000210")]
	private SpriteAsset m_CurrentSpriteAsset; //Field offset: 0xE0
	[FieldOffset(Offset = "0xE8")]
	[Token(Token = "0x4000211")]
	private int m_TotalCharacterCount; //Field offset: 0xE8
	[FieldOffset(Offset = "0xEC")]
	[Token(Token = "0x4000212")]
	private float m_FontSize; //Field offset: 0xEC
	[FieldOffset(Offset = "0xF0")]
	[Token(Token = "0x4000213")]
	private float m_FontScaleMultiplier; //Field offset: 0xF0
	[FieldOffset(Offset = "0xF4")]
	[Token(Token = "0x4000214")]
	private float m_CurrentFontSize; //Field offset: 0xF4
	[FieldOffset(Offset = "0xF8")]
	[Token(Token = "0x4000215")]
	private TextProcessingStack<Single> m_SizeStack; //Field offset: 0xF8
	[FieldOffset(Offset = "0x118")]
	[Token(Token = "0x4000216")]
	protected TextProcessingStack<Int32>[] m_TextStyleStacks; //Field offset: 0x118
	[FieldOffset(Offset = "0x120")]
	[Token(Token = "0x4000217")]
	protected int m_TextStyleStackDepth; //Field offset: 0x120
	[FieldOffset(Offset = "0x124")]
	[Token(Token = "0x4000218")]
	private FontStyles m_FontStyleInternal; //Field offset: 0x124
	[FieldOffset(Offset = "0x128")]
	[Token(Token = "0x4000219")]
	private FontStyleStack m_FontStyleStack; //Field offset: 0x128
	[FieldOffset(Offset = "0x134")]
	[Token(Token = "0x400021A")]
	private TextFontWeight m_FontWeightInternal; //Field offset: 0x134
	[FieldOffset(Offset = "0x138")]
	[Token(Token = "0x400021B")]
	private TextProcessingStack<TextFontWeight> m_FontWeightStack; //Field offset: 0x138
	[FieldOffset(Offset = "0x158")]
	[Token(Token = "0x400021C")]
	private TextAlignment m_LineJustification; //Field offset: 0x158
	[FieldOffset(Offset = "0x160")]
	[Token(Token = "0x400021D")]
	private TextProcessingStack<TextAlignment> m_LineJustificationStack; //Field offset: 0x160
	[FieldOffset(Offset = "0x180")]
	[Token(Token = "0x400021E")]
	private float m_BaselineOffset; //Field offset: 0x180
	[FieldOffset(Offset = "0x188")]
	[Token(Token = "0x400021F")]
	private TextProcessingStack<Single> m_BaselineOffsetStack; //Field offset: 0x188
	[FieldOffset(Offset = "0x1A8")]
	[Token(Token = "0x4000220")]
	private Color32 m_FontColor32; //Field offset: 0x1A8
	[FieldOffset(Offset = "0x1AC")]
	[Token(Token = "0x4000221")]
	private Color32 m_HtmlColor; //Field offset: 0x1AC
	[FieldOffset(Offset = "0x1B0")]
	[Token(Token = "0x4000222")]
	private Color32 m_UnderlineColor; //Field offset: 0x1B0
	[FieldOffset(Offset = "0x1B4")]
	[Token(Token = "0x4000223")]
	private Color32 m_StrikethroughColor; //Field offset: 0x1B4
	[FieldOffset(Offset = "0x1B8")]
	[Token(Token = "0x4000224")]
	private TextProcessingStack<Color32> m_ColorStack; //Field offset: 0x1B8
	[FieldOffset(Offset = "0x1D8")]
	[Token(Token = "0x4000225")]
	private TextProcessingStack<Color32> m_UnderlineColorStack; //Field offset: 0x1D8
	[FieldOffset(Offset = "0x1F8")]
	[Token(Token = "0x4000226")]
	private TextProcessingStack<Color32> m_StrikethroughColorStack; //Field offset: 0x1F8
	[FieldOffset(Offset = "0x218")]
	[Token(Token = "0x4000227")]
	private TextProcessingStack<Color32> m_HighlightColorStack; //Field offset: 0x218
	[FieldOffset(Offset = "0x238")]
	[Token(Token = "0x4000228")]
	private TextProcessingStack<HighlightState> m_HighlightStateStack; //Field offset: 0x238
	[FieldOffset(Offset = "0x268")]
	[Token(Token = "0x4000229")]
	private TextProcessingStack<Int32> m_ItalicAngleStack; //Field offset: 0x268
	[FieldOffset(Offset = "0x288")]
	[Token(Token = "0x400022A")]
	private TextColorGradient m_ColorGradientPreset; //Field offset: 0x288
	[FieldOffset(Offset = "0x290")]
	[Token(Token = "0x400022B")]
	private TextProcessingStack<TextColorGradient> m_ColorGradientStack; //Field offset: 0x290
	[FieldOffset(Offset = "0x2B8")]
	[Token(Token = "0x400022C")]
	private bool m_ColorGradientPresetIsTinted; //Field offset: 0x2B8
	[FieldOffset(Offset = "0x2C0")]
	[Token(Token = "0x400022D")]
	private TextProcessingStack<Int32> m_ActionStack; //Field offset: 0x2C0
	[FieldOffset(Offset = "0x2E0")]
	[Token(Token = "0x400022E")]
	private float m_LineOffset; //Field offset: 0x2E0
	[FieldOffset(Offset = "0x2E4")]
	[Token(Token = "0x400022F")]
	private float m_LineHeight; //Field offset: 0x2E4
	[FieldOffset(Offset = "0x2E8")]
	[Token(Token = "0x4000230")]
	private bool m_IsDrivenLineSpacing; //Field offset: 0x2E8
	[FieldOffset(Offset = "0x2EC")]
	[Token(Token = "0x4000231")]
	private float m_CSpacing; //Field offset: 0x2EC
	[FieldOffset(Offset = "0x2F0")]
	[Token(Token = "0x4000232")]
	private float m_MonoSpacing; //Field offset: 0x2F0
	[FieldOffset(Offset = "0x2F4")]
	[Token(Token = "0x4000233")]
	private bool m_DuoSpace; //Field offset: 0x2F4
	[FieldOffset(Offset = "0x2F8")]
	[Token(Token = "0x4000234")]
	private float m_XAdvance; //Field offset: 0x2F8
	[FieldOffset(Offset = "0x2FC")]
	[Token(Token = "0x4000235")]
	private float m_TagLineIndent; //Field offset: 0x2FC
	[FieldOffset(Offset = "0x300")]
	[Token(Token = "0x4000236")]
	private float m_TagIndent; //Field offset: 0x300
	[FieldOffset(Offset = "0x308")]
	[Token(Token = "0x4000237")]
	private TextProcessingStack<Single> m_IndentStack; //Field offset: 0x308
	[FieldOffset(Offset = "0x328")]
	[Token(Token = "0x4000238")]
	private bool m_TagNoParsing; //Field offset: 0x328
	[FieldOffset(Offset = "0x32C")]
	[Token(Token = "0x4000239")]
	private int m_CharacterCount; //Field offset: 0x32C
	[FieldOffset(Offset = "0x330")]
	[Token(Token = "0x400023A")]
	private int m_FirstCharacterOfLine; //Field offset: 0x330
	[FieldOffset(Offset = "0x334")]
	[Token(Token = "0x400023B")]
	private int m_LastCharacterOfLine; //Field offset: 0x334
	[FieldOffset(Offset = "0x338")]
	[Token(Token = "0x400023C")]
	private int m_FirstVisibleCharacterOfLine; //Field offset: 0x338
	[FieldOffset(Offset = "0x33C")]
	[Token(Token = "0x400023D")]
	private int m_LastVisibleCharacterOfLine; //Field offset: 0x33C
	[FieldOffset(Offset = "0x340")]
	[Token(Token = "0x400023E")]
	private float m_MaxLineAscender; //Field offset: 0x340
	[FieldOffset(Offset = "0x344")]
	[Token(Token = "0x400023F")]
	private float m_MaxLineDescender; //Field offset: 0x344
	[FieldOffset(Offset = "0x348")]
	[Token(Token = "0x4000240")]
	private int m_LineNumber; //Field offset: 0x348
	[FieldOffset(Offset = "0x34C")]
	[Token(Token = "0x4000241")]
	private int m_LineVisibleCharacterCount; //Field offset: 0x34C
	[FieldOffset(Offset = "0x350")]
	[Token(Token = "0x4000242")]
	private int m_LineVisibleSpaceCount; //Field offset: 0x350
	[FieldOffset(Offset = "0x354")]
	[Token(Token = "0x4000243")]
	private int m_FirstOverflowCharacterIndex; //Field offset: 0x354
	[FieldOffset(Offset = "0x358")]
	[Token(Token = "0x4000244")]
	private float m_MarginLeft; //Field offset: 0x358
	[FieldOffset(Offset = "0x35C")]
	[Token(Token = "0x4000245")]
	private float m_MarginRight; //Field offset: 0x35C
	[FieldOffset(Offset = "0x360")]
	[Token(Token = "0x4000246")]
	private float m_Width; //Field offset: 0x360
	[FieldOffset(Offset = "0x364")]
	[Token(Token = "0x4000247")]
	private Extents m_MeshExtents; //Field offset: 0x364
	[FieldOffset(Offset = "0x374")]
	[Token(Token = "0x4000248")]
	private float m_MaxCapHeight; //Field offset: 0x374
	[FieldOffset(Offset = "0x378")]
	[Token(Token = "0x4000249")]
	private float m_MaxAscender; //Field offset: 0x378
	[FieldOffset(Offset = "0x37C")]
	[Token(Token = "0x400024A")]
	private float m_MaxDescender; //Field offset: 0x37C
	[FieldOffset(Offset = "0x380")]
	[Token(Token = "0x400024B")]
	private bool m_IsNonBreakingSpace; //Field offset: 0x380
	[FieldOffset(Offset = "0x388")]
	[Token(Token = "0x400024C")]
	private WordWrapState m_SavedWordWrapState; //Field offset: 0x388
	[FieldOffset(Offset = "0x720")]
	[Token(Token = "0x400024D")]
	private WordWrapState m_SavedLineState; //Field offset: 0x720
	[FieldOffset(Offset = "0xAB8")]
	[Token(Token = "0x400024E")]
	private WordWrapState m_SavedEllipsisState; //Field offset: 0xAB8
	[FieldOffset(Offset = "0xE50")]
	[Token(Token = "0x400024F")]
	private WordWrapState m_SavedLastValidState; //Field offset: 0xE50
	[FieldOffset(Offset = "0x11E8")]
	[Token(Token = "0x4000250")]
	private WordWrapState m_SavedSoftLineBreakState; //Field offset: 0x11E8
	[FieldOffset(Offset = "0x1580")]
	[Token(Token = "0x4000251")]
	private TextElementType m_TextElementType; //Field offset: 0x1580
	[FieldOffset(Offset = "0x1581")]
	[Token(Token = "0x4000252")]
	private bool m_isTextLayoutPhase; //Field offset: 0x1581
	[FieldOffset(Offset = "0x1584")]
	[Token(Token = "0x4000253")]
	private int m_SpriteIndex; //Field offset: 0x1584
	[FieldOffset(Offset = "0x1588")]
	[Token(Token = "0x4000254")]
	private Color32 m_SpriteColor; //Field offset: 0x1588
	[FieldOffset(Offset = "0x1590")]
	[Token(Token = "0x4000255")]
	private TextElement m_CachedTextElement; //Field offset: 0x1590
	[FieldOffset(Offset = "0x1598")]
	[Token(Token = "0x4000256")]
	private Color32 m_HighlightColor; //Field offset: 0x1598
	[FieldOffset(Offset = "0x159C")]
	[Token(Token = "0x4000257")]
	private float m_CharWidthAdjDelta; //Field offset: 0x159C
	[FieldOffset(Offset = "0x15A0")]
	[Token(Token = "0x4000258")]
	private float m_MaxFontSize; //Field offset: 0x15A0
	[FieldOffset(Offset = "0x15A4")]
	[Token(Token = "0x4000259")]
	private float m_MinFontSize; //Field offset: 0x15A4
	[FieldOffset(Offset = "0x15A8")]
	[Token(Token = "0x400025A")]
	private int m_AutoSizeIterationCount; //Field offset: 0x15A8
	[FieldOffset(Offset = "0x15AC")]
	[Token(Token = "0x400025B")]
	private int m_AutoSizeMaxIterationCount; //Field offset: 0x15AC
	[FieldOffset(Offset = "0x15B0")]
	[Token(Token = "0x400025C")]
	private float m_StartOfLineAscender; //Field offset: 0x15B0
	[FieldOffset(Offset = "0x15B4")]
	[Token(Token = "0x400025D")]
	private float m_LineSpacingDelta; //Field offset: 0x15B4
	[FieldOffset(Offset = "0x15B8")]
	[Token(Token = "0x400025E")]
	internal MaterialReference[] m_MaterialReferences; //Field offset: 0x15B8
	[FieldOffset(Offset = "0x15C0")]
	[Token(Token = "0x400025F")]
	private int m_SpriteCount; //Field offset: 0x15C0
	[FieldOffset(Offset = "0x15C8")]
	[Token(Token = "0x4000260")]
	private TextProcessingStack<Int32> m_StyleStack; //Field offset: 0x15C8
	[FieldOffset(Offset = "0x15E8")]
	[Token(Token = "0x4000261")]
	private TextProcessingStack<WordWrapState> m_EllipsisInsertionCandidateStack; //Field offset: 0x15E8
	[FieldOffset(Offset = "0x19A0")]
	[Token(Token = "0x4000262")]
	private int m_SpriteAnimationId; //Field offset: 0x19A0
	[FieldOffset(Offset = "0x19A4")]
	[Token(Token = "0x4000263")]
	private int m_ItalicAngle; //Field offset: 0x19A4
	[FieldOffset(Offset = "0x19A8")]
	[Token(Token = "0x4000264")]
	private Vector3 m_FXScale; //Field offset: 0x19A8
	[FieldOffset(Offset = "0x19B4")]
	[Token(Token = "0x4000265")]
	private Quaternion m_FXRotation; //Field offset: 0x19B4
	[FieldOffset(Offset = "0x19C4")]
	[Token(Token = "0x4000266")]
	private int m_LastBaseGlyphIndex; //Field offset: 0x19C4
	[FieldOffset(Offset = "0x19C8")]
	[Token(Token = "0x4000267")]
	private float m_PageAscender; //Field offset: 0x19C8
	[FieldOffset(Offset = "0x19D0")]
	[Token(Token = "0x4000268")]
	private RichTextTagAttribute[] m_XmlAttribute; //Field offset: 0x19D0
	[FieldOffset(Offset = "0x19D8")]
	[Token(Token = "0x4000269")]
	private Single[] m_AttributeParameterValues; //Field offset: 0x19D8
	[FieldOffset(Offset = "0x19E0")]
	[Token(Token = "0x400026A")]
	private Dictionary<Int32, Int32> m_MaterialReferenceIndexLookup; //Field offset: 0x19E0
	[FieldOffset(Offset = "0x19E8")]
	[Token(Token = "0x400026B")]
	private bool m_IsCalculatingPreferredValues; //Field offset: 0x19E8
	[FieldOffset(Offset = "0x19E9")]
	[Token(Token = "0x400026C")]
	private bool m_TintSprite; //Field offset: 0x19E9
	[FieldOffset(Offset = "0x19F0")]
	[Token(Token = "0x400026D")]
	protected SpecialCharacter m_Ellipsis; //Field offset: 0x19F0
	[FieldOffset(Offset = "0x1A10")]
	[Token(Token = "0x400026E")]
	protected SpecialCharacter m_Underline; //Field offset: 0x1A10
	[FieldOffset(Offset = "0x1A30")]
	[Token(Token = "0x400026F")]
	private TextElementInfo[] m_InternalTextElementInfo; //Field offset: 0x1A30

	[Token(Token = "0x17000058")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule"})]
	internal static bool IsExecutingJob
	{
		[Address(RVA = "0x1AE0944", Offset = "0x1AE0944", Length = "0x48")]
		[CompilerGenerated]
		[Token(Token = "0x60001B0")]
		internal get { } //Length: 72
		[Address(RVA = "0x1AE098C", Offset = "0x1AE098C", Length = "0x50")]
		[CompilerGenerated]
		[Token(Token = "0x60001B1")]
		internal set { } //Length: 80
	}

	[Token(Token = "0x17000059")]
	public bool isTextTruncated
	{
		[Address(RVA = "0x1AE0F4C", Offset = "0x1AE0F4C", Length = "0x8")]
		[Token(Token = "0x60001B3")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x1AF55B4", Offset = "0x1AF55B4", Length = "0x760")]
	[Token(Token = "0x60001D3")]
	public TextGenerator() { }

	[Address(RVA = "0x1AEE9E4", Offset = "0x1AEE9E4", Length = "0x2BBC")]
	[Token(Token = "0x60001C6")]
	protected override Vector2 CalculatePreferredValues(ref float fontSize, Vector2 marginSize, bool isTextAutoSizingEnabled, TextGenerationSettings generationSettings, TextInfo textInfo) { }

	[Address(RVA = "0x1AEBC14", Offset = "0x1AEBC14", Length = "0x64")]
	[Token(Token = "0x60001B9")]
	private void ClearMarkupTagAttributes() { }

	[Address(RVA = "0x1AE0F54", Offset = "0x1AE0F54", Length = "0x20")]
	[Token(Token = "0x60001C0")]
	private static void ClearMesh(bool updateMesh, TextInfo textInfo) { }

	[Address(RVA = "0x1AEBD10", Offset = "0x1AEBD10", Length = "0x4C")]
	[Token(Token = "0x60001B7")]
	internal void CloseAllLinkTags(TextInfo textInfo) { }

	[Address(RVA = "0x1AEBC78", Offset = "0x1AEBC78", Length = "0x38")]
	[Token(Token = "0x60001B6")]
	internal void CloseLastLinkTag(TextInfo textInfo) { }

	[Address(RVA = "0x1AEBCB0", Offset = "0x1AEBCB0", Length = "0x60")]
	[Token(Token = "0x60001B8")]
	private void CloseLinkTag(TextInfo textInfo, int index) { }

	[Address(RVA = "0x1AF15E8", Offset = "0x1AF15E8", Length = "0x68")]
	[Token(Token = "0x60001CE")]
	private void ComputeMarginSize(Rect rect, Vector4 margins) { }

	[Address(RVA = "0x1AF5518", Offset = "0x1AF5518", Length = "0x9C")]
	[Token(Token = "0x60001D2")]
	protected void DoMissingGlyphCallback(uint unicode, int stringIndex, FontAsset fontAsset, TextInfo textInfo) { }

	[Address(RVA = "0x1AEDDE8", Offset = "0x1AEDDE8", Length = "0x494")]
	[Token(Token = "0x60001BF")]
	private void DrawTextHighlight(Vector3 start, Vector3 end, Color32 highlightColor, TextGenerationSettings generationSettings, TextInfo textInfo) { }

	[Address(RVA = "0x1AED080", Offset = "0x1AED080", Length = "0x918")]
	[Token(Token = "0x60001BE")]
	private void DrawUnderlineMesh(Vector3 start, Vector3 end, float startScale, float endScale, float maxScale, float sdfScale, Color32 underlineColor, TextGenerationSettings generationSettings, TextInfo textInfo) { }

	[Address(RVA = "0x1AE09DC", Offset = "0x1AE09DC", Length = "0x1B4")]
	[Token(Token = "0x60001B2")]
	public void GenerateText(TextGenerationSettings settings, TextInfo textInfo) { }

	[Address(RVA = "0x1AE0CBC", Offset = "0x1AE0CBC", Length = "0x290")]
	[Token(Token = "0x60001B4")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule"})]
	internal void GenerateTextMesh(TextGenerationSettings generationSettings, TextInfo textInfo) { }

	[Address(RVA = "0x1AE0944", Offset = "0x1AE0944", Length = "0x48")]
	[CompilerGenerated]
	[Token(Token = "0x60001B0")]
	internal static bool get_IsExecutingJob() { }

	[Address(RVA = "0x1AE0F4C", Offset = "0x1AE0F4C", Length = "0x8")]
	[Token(Token = "0x60001B3")]
	public bool get_isTextTruncated() { }

	[Address(RVA = "0x1AF4E28", Offset = "0x1AF4E28", Length = "0x2D4")]
	[Token(Token = "0x60001D0")]
	protected bool GetEllipsisSpecialCharacter(TextGenerationSettings generationSettings) { }

	[Address(RVA = "0x1AEE790", Offset = "0x1AEE790", Length = "0x144")]
	[Token(Token = "0x60001C4")]
	public Vector2 GetPreferredValues(TextGenerationSettings settings, TextInfo textInfo) { }

	[Address(RVA = "0x1AEE8D4", Offset = "0x1AEE8D4", Length = "0x110")]
	[Token(Token = "0x60001C5")]
	private Vector2 GetPreferredValuesInternal(TextGenerationSettings generationSettings, TextInfo textInfo) { }

	[Address(RVA = "0x1AF15A0", Offset = "0x1AF15A0", Length = "0x48")]
	[Token(Token = "0x60001CF")]
	protected bool GetSpecialCharacters(TextGenerationSettings generationSettings) { }

	[Address(RVA = "0x1AF50FC", Offset = "0x1AF50FC", Length = "0x41C")]
	[Token(Token = "0x60001CA")]
	private TextElement GetTextElement(TextGenerationSettings generationSettings, uint unicode, FontAsset fontAsset, FontStyles fontStyle, TextFontWeight fontWeight, out bool isUsingAlternativeTypeface, bool populateLigatures) { }

	[Address(RVA = "0x1AED998", Offset = "0x1AED998", Length = "0x450")]
	[Token(Token = "0x60001D1")]
	protected bool GetUnderlineSpecialCharacter(TextGenerationSettings generationSettings) { }

	[Address(RVA = "0x1AEE27C", Offset = "0x1AEE27C", Length = "0x514")]
	[Token(Token = "0x60001C3")]
	private void InsertNewLine(int i, float baseScale, float currentElementScale, float currentEmScale, float boldSpacingAdjustment, float characterSpacingAdjustment, float width, float lineGap, ref bool isMaxVisibleDescenderSet, ref float maxVisibleDescender, TextGenerationSettings generationSettings, TextInfo textInfo) { }

	[Address(RVA = "0x1AE53C4", Offset = "0x1AE53C4", Length = "0x2208")]
	[Token(Token = "0x60001C1")]
	public void LayoutPhase(TextInfo textInfo, TextGenerationSettings generationSettings, float maxVisibleDescender) { }

	[Address(RVA = "0x1AE0F74", Offset = "0x1AE0F74", Length = "0x4450")]
	[Token(Token = "0x60001C2")]
	public void ParsingPhase(TextInfo textInfo, TextGenerationSettings generationSettings, out uint charCode, out float maxVisibleDescender) { }

	[Address(RVA = "0x1AF3CB8", Offset = "0x1AF3CB8", Length = "0x1170")]
	[Token(Token = "0x60001CD")]
	private bool PopulateFontAsset(TextGenerationSettings generationSettings, TextProcessingElement[] textProcessingArray) { }

	[Address(RVA = "0x1AF1650", Offset = "0x1AF1650", Length = "0xD4")]
	[Token(Token = "0x60001CB")]
	private void PopulateTextBackingArray(in RenderedText sourceText) { }

	[Address(RVA = "0x1AF1724", Offset = "0x1AF1724", Length = "0xD58")]
	[Token(Token = "0x60001CC")]
	private void PopulateTextProcessingArray(TextGenerationSettings generationSettings) { }

	[Address(RVA = "0x1AE0B90", Offset = "0x1AE0B90", Length = "0x12C")]
	[Token(Token = "0x60001C7")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule"})]
	internal void Prepare(TextGenerationSettings generationSettings, TextInfo textInfo) { }

	[Address(RVA = "0x1AF3C14", Offset = "0x1AF3C14", Length = "0xA4")]
	[Token(Token = "0x60001C8")]
	internal bool PrepareFontAsset(TextGenerationSettings generationSettings) { }

	[Address(RVA = "0x1AEBFFC", Offset = "0x1AEBFFC", Length = "0x2A4")]
	[Token(Token = "0x60001BB")]
	private int RestoreWordWrappingState(ref WordWrapState state, TextInfo textInfo) { }

	[Address(RVA = "0x1AEC2A0", Offset = "0x1AEC2A0", Length = "0x854")]
	[Token(Token = "0x60001BC")]
	private void SaveGlyphVertexInfo(float padding, float stylePadding, Color32 vertexColor, TextGenerationSettings generationSettings, TextInfo textInfo) { }

	[Address(RVA = "0x1AECAF4", Offset = "0x1AECAF4", Length = "0x58C")]
	[Token(Token = "0x60001BD")]
	private void SaveSpriteVertexInfo(Color32 vertexColor, TextGenerationSettings generationSettings, TextInfo textInfo) { }

	[Address(RVA = "0x1AEBD5C", Offset = "0x1AEBD5C", Length = "0x2A0")]
	[Token(Token = "0x60001BA")]
	private void SaveWordWrappingState(ref WordWrapState state, int index, int count, TextInfo textInfo) { }

	[Address(RVA = "0x1AE098C", Offset = "0x1AE098C", Length = "0x50")]
	[CompilerGenerated]
	[Token(Token = "0x60001B1")]
	internal static void set_IsExecutingJob(bool value) { }

	[Address(RVA = "0x1AF247C", Offset = "0x1AF247C", Length = "0x1798")]
	[Token(Token = "0x60001C9")]
	private int SetArraySizes(TextProcessingElement[] textProcessingArray, TextGenerationSettings generationSettings, TextInfo textInfo) { }

	[Address(RVA = "0x1AE75CC", Offset = "0x1AE75CC", Length = "0x4648")]
	[Token(Token = "0x60001B5")]
	private bool ValidateHtmlTag(TextProcessingElement[] chars, int startIndex, out int endIndex, TextGenerationSettings generationSettings, TextInfo textInfo, out bool isThreadSuccess) { }

}

