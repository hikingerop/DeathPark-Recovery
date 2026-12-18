namespace UnityEngine.UIElements;

[Token(Token = "0x2000461")]
public class TextElement : BindableElement, INotifyValueChanged<String>, ITextEdition, IExperimentalFeatures, ITextSelection
{
	[Obsolete("UxmlFactory is deprecated and will be removed. Use UxmlElementAttribute instead.", False)]
	[Token(Token = "0x2000462")]
	internal class UxmlFactory : UxmlFactory<TextElement, UxmlTraits>
	{

		[Address(RVA = "0x1BA1DCC", Offset = "0x1BA1DCC", Length = "0x48")]
		[Token(Token = "0x6002125")]
		public UxmlFactory() { }

	}

	[Obsolete("UxmlTraits is deprecated and will be removed. Use UxmlElementAttribute instead.", False)]
	[Token(Token = "0x2000463")]
	internal class UxmlTraits : UxmlTraits
	{
		[FieldOffset(Offset = "0x90")]
		[Token(Token = "0x4000ED4")]
		private UxmlStringAttributeDescription m_Text; //Field offset: 0x90
		[FieldOffset(Offset = "0x98")]
		[Token(Token = "0x4000ED5")]
		private UxmlBoolAttributeDescription m_EnableRichText; //Field offset: 0x98
		[FieldOffset(Offset = "0xA0")]
		[Token(Token = "0x4000ED6")]
		private UxmlBoolAttributeDescription m_EmojiFallbackSupport; //Field offset: 0xA0
		[FieldOffset(Offset = "0xA8")]
		[Token(Token = "0x4000ED7")]
		private UxmlBoolAttributeDescription m_ParseEscapeSequences; //Field offset: 0xA8
		[FieldOffset(Offset = "0xB0")]
		[Token(Token = "0x4000ED8")]
		private UxmlBoolAttributeDescription m_Selectable; //Field offset: 0xB0
		[FieldOffset(Offset = "0xB8")]
		[Token(Token = "0x4000ED9")]
		private UxmlBoolAttributeDescription m_SelectWordByDoubleClick; //Field offset: 0xB8
		[FieldOffset(Offset = "0xC0")]
		[Token(Token = "0x4000EDA")]
		private UxmlBoolAttributeDescription m_SelectLineByTripleClick; //Field offset: 0xC0
		[FieldOffset(Offset = "0xC8")]
		[Token(Token = "0x4000EDB")]
		private UxmlBoolAttributeDescription m_DisplayTooltipWhenElided; //Field offset: 0xC8

		[Address(RVA = "0x1BA21D8", Offset = "0x1BA21D8", Length = "0x254")]
		[Token(Token = "0x6002127")]
		public UxmlTraits() { }

		[Address(RVA = "0x1BA1E14", Offset = "0x1BA1E14", Length = "0x3C4")]
		[Token(Token = "0x6002126")]
		public virtual void Init(VisualElement ve, IUxmlAttributes bag, CreationContext cc) { }

	}

	[Token(Token = "0x4000E8F")]
	internal static readonly BindingId displayTooltipWhenElidedProperty; //Field offset: 0x0
	[Token(Token = "0x4000EBB")]
	private const string ZeroWidthSpace = "​"; //Field offset: 0x0
	[Token(Token = "0x4000E90")]
	internal static readonly BindingId emojiFallbackSupportProperty; //Field offset: 0x98
	[Token(Token = "0x4000E91")]
	internal static readonly BindingId enableRichTextProperty; //Field offset: 0x130
	[Token(Token = "0x4000E92")]
	internal static readonly BindingId isElidedProperty; //Field offset: 0x1C8
	[Token(Token = "0x4000E93")]
	internal static readonly BindingId parseEscapeSequencesProperty; //Field offset: 0x260
	[Token(Token = "0x4000E94")]
	internal static readonly BindingId textProperty; //Field offset: 0x2F8
	[Token(Token = "0x4000E95")]
	internal static readonly BindingId valueProperty; //Field offset: 0x390
	[Token(Token = "0x4000E96")]
	public static readonly string ussClassName; //Field offset: 0x428
	[Token(Token = "0x4000E97")]
	public static readonly string selectableUssClassName; //Field offset: 0x430
	[Token(Token = "0x4000E9F")]
	internal static readonly string k_EllipsisText; //Field offset: 0x438
	[Token(Token = "0x4000EA2")]
	internal static readonly BindingId autoCorrectionProperty; //Field offset: 0x440
	[Token(Token = "0x4000EA3")]
	internal static readonly BindingId hideMobileInputProperty; //Field offset: 0x4D8
	[Token(Token = "0x4000EA4")]
	internal static readonly BindingId keyboardTypeProperty; //Field offset: 0x570
	[Token(Token = "0x4000EA5")]
	internal static readonly BindingId isReadOnlyProperty; //Field offset: 0x608
	[Token(Token = "0x4000EA6")]
	internal static readonly BindingId isPasswordProperty; //Field offset: 0x6A0
	[Token(Token = "0x4000EA7")]
	internal static readonly BindingId maxLengthProperty; //Field offset: 0x738
	[Token(Token = "0x4000EA8")]
	internal static readonly BindingId maskCharProperty; //Field offset: 0x7D0
	[Token(Token = "0x4000EC2")]
	internal static readonly BindingId isSelectableProperty; //Field offset: 0x868
	[Token(Token = "0x4000EC3")]
	internal static readonly BindingId cursorIndexProperty; //Field offset: 0x900
	[Token(Token = "0x4000EC4")]
	internal static readonly BindingId selectIndexProperty; //Field offset: 0x998
	[Token(Token = "0x4000EC5")]
	internal static readonly BindingId doubleClickSelectsWordProperty; //Field offset: 0xA30
	[Token(Token = "0x4000EC6")]
	internal static readonly BindingId tripleClickSelectsLineProperty; //Field offset: 0xAC8
	[Token(Token = "0x4000EC7")]
	internal static readonly BindingId cursorPositionProperty; //Field offset: 0xB60
	[Token(Token = "0x4000EC8")]
	internal static readonly BindingId selectAllOnFocusProperty; //Field offset: 0xBF8
	[Token(Token = "0x4000EC9")]
	internal static readonly BindingId selectAllOnMouseUpProperty; //Field offset: 0xC90
	[Token(Token = "0x4000ECA")]
	internal static readonly BindingId selectionProperty; //Field offset: 0xD28
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x4B8")]
	[Token(Token = "0x4000E98")]
	private UITKTextHandle <uitkTextHandle>k__BackingField; //Field offset: 0x4B8
	[FieldOffset(Offset = "0x4C0")]
	[Token(Token = "0x4000E99")]
	private string m_Text; //Field offset: 0x4C0
	[FieldOffset(Offset = "0x4C8")]
	[Token(Token = "0x4000E9A")]
	private bool m_EnableRichText; //Field offset: 0x4C8
	[FieldOffset(Offset = "0x4C9")]
	[Token(Token = "0x4000E9B")]
	private bool m_EmojiFallbackSupport; //Field offset: 0x4C9
	[FieldOffset(Offset = "0x4CA")]
	[Token(Token = "0x4000E9C")]
	private bool m_ParseEscapeSequences; //Field offset: 0x4CA
	[FieldOffset(Offset = "0x4CB")]
	[Token(Token = "0x4000E9D")]
	private bool m_DisplayTooltipWhenElided; //Field offset: 0x4CB
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x4CC")]
	[Token(Token = "0x4000E9E")]
	private bool <isElided>k__BackingField; //Field offset: 0x4CC
	[FieldOffset(Offset = "0x4D0")]
	[Token(Token = "0x4000EA0")]
	internal string elidedText; //Field offset: 0x4D0
	[FieldOffset(Offset = "0x4D8")]
	[Token(Token = "0x4000EA1")]
	private bool m_WasElided; //Field offset: 0x4D8
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x4E0")]
	[Token(Token = "0x4000EA9")]
	private TextEditingManipulator <editingManipulator>k__BackingField; //Field offset: 0x4E0
	[FieldOffset(Offset = "0x4E8")]
	[Token(Token = "0x4000EAA")]
	internal bool isInputField; //Field offset: 0x4E8
	[FieldOffset(Offset = "0x4E9")]
	[Token(Token = "0x4000EAB")]
	private bool m_Multiline; //Field offset: 0x4E9
	[FieldOffset(Offset = "0x4F0")]
	[Token(Token = "0x4000EAC")]
	internal TouchScreenKeyboard m_TouchScreenKeyboard; //Field offset: 0x4F0
	[FieldOffset(Offset = "0x4F8")]
	[Token(Token = "0x4000EAD")]
	internal Action<Boolean> onIsReadOnlyChanged; //Field offset: 0x4F8
	[FieldOffset(Offset = "0x500")]
	[Token(Token = "0x4000EAE")]
	internal TouchScreenKeyboardType m_KeyboardType; //Field offset: 0x500
	[FieldOffset(Offset = "0x504")]
	[Token(Token = "0x4000EAF")]
	private bool m_HideMobileInput; //Field offset: 0x504
	[FieldOffset(Offset = "0x505")]
	[Token(Token = "0x4000EB0")]
	private bool m_IsReadOnly; //Field offset: 0x505
	[FieldOffset(Offset = "0x508")]
	[Token(Token = "0x4000EB1")]
	private int m_MaxLength; //Field offset: 0x508
	[FieldOffset(Offset = "0x510")]
	[Token(Token = "0x4000EB2")]
	private string m_PlaceholderText; //Field offset: 0x510
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x518")]
	[Token(Token = "0x4000EB3")]
	private bool <UnityEngine.UIElements.ITextEdition.isDelayed>k__BackingField; //Field offset: 0x518
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x520")]
	[Token(Token = "0x4000EB4")]
	private Func<Char, Boolean> <UnityEngine.UIElements.ITextEdition.AcceptCharacter>k__BackingField; //Field offset: 0x520
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x528")]
	[Token(Token = "0x4000EB5")]
	private Action<Boolean> <UnityEngine.UIElements.ITextEdition.UpdateScrollOffset>k__BackingField; //Field offset: 0x528
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x530")]
	[Token(Token = "0x4000EB6")]
	private Action <UnityEngine.UIElements.ITextEdition.UpdateValueFromText>k__BackingField; //Field offset: 0x530
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x538")]
	[Token(Token = "0x4000EB7")]
	private Action <UnityEngine.UIElements.ITextEdition.UpdateTextFromValue>k__BackingField; //Field offset: 0x538
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x540")]
	[Token(Token = "0x4000EB8")]
	private Action <UnityEngine.UIElements.ITextEdition.MoveFocusToCompositeRoot>k__BackingField; //Field offset: 0x540
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x548")]
	[Token(Token = "0x4000EB9")]
	private Action <OnPlaceholderChanged>k__BackingField; //Field offset: 0x548
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x550")]
	[Token(Token = "0x4000EBA")]
	private Func<String> <UnityEngine.UIElements.ITextEdition.GetDefaultValueType>k__BackingField; //Field offset: 0x550
	[FieldOffset(Offset = "0x558")]
	[Token(Token = "0x4000EBC")]
	private string m_RenderedText; //Field offset: 0x558
	[FieldOffset(Offset = "0x560")]
	[Token(Token = "0x4000EBD")]
	private string m_OriginalText; //Field offset: 0x560
	[FieldOffset(Offset = "0x568")]
	[Token(Token = "0x4000EBE")]
	private char m_MaskChar; //Field offset: 0x568
	[FieldOffset(Offset = "0x56A")]
	[Token(Token = "0x4000EBF")]
	private bool m_IsPassword; //Field offset: 0x56A
	[FieldOffset(Offset = "0x56B")]
	[Token(Token = "0x4000EC0")]
	private bool m_HidePlaceholderTextOnFocus; //Field offset: 0x56B
	[FieldOffset(Offset = "0x56C")]
	[Token(Token = "0x4000EC1")]
	private bool m_AutoCorrection; //Field offset: 0x56C
	[FieldOffset(Offset = "0x570")]
	[Token(Token = "0x4000ECB")]
	private TextSelectingManipulator m_SelectingManipulator; //Field offset: 0x570
	[FieldOffset(Offset = "0x578")]
	[Token(Token = "0x4000ECC")]
	private bool m_IsSelectable; //Field offset: 0x578
	[FieldOffset(Offset = "0x579")]
	[Token(Token = "0x4000ECD")]
	private bool m_DoubleClickSelectsWord; //Field offset: 0x579
	[FieldOffset(Offset = "0x57A")]
	[Token(Token = "0x4000ECE")]
	private bool m_TripleClickSelectsLine; //Field offset: 0x57A
	[FieldOffset(Offset = "0x57B")]
	[Token(Token = "0x4000ECF")]
	private bool m_SelectAllOnFocus; //Field offset: 0x57B
	[FieldOffset(Offset = "0x57C")]
	[Token(Token = "0x4000ED0")]
	private bool m_SelectAllOnMouseUp; //Field offset: 0x57C
	[FieldOffset(Offset = "0x580")]
	[Token(Token = "0x4000ED1")]
	private Color m_SelectionColor; //Field offset: 0x580
	[FieldOffset(Offset = "0x590")]
	[Token(Token = "0x4000ED2")]
	private Color m_CursorColor; //Field offset: 0x590
	[FieldOffset(Offset = "0x5A0")]
	[Token(Token = "0x4000ED3")]
	private float m_CursorWidth; //Field offset: 0x5A0

	[CreateProperty]
	[Token(Token = "0x170008CD")]
	private bool autoCorrection
	{
		[Address(RVA = "0x1B9FDF0", Offset = "0x1B9FDF0", Length = "0xA0")]
		[Token(Token = "0x60020F2")]
		private get { } //Length: 160
		[Address(RVA = "0x1B9FE90", Offset = "0x1B9FE90", Length = "0xA8")]
		[Token(Token = "0x60020F3")]
		private set { } //Length: 168
	}

	[Token(Token = "0x170008E3")]
	internal Color cursorColor
	{
		[Address(RVA = "0x1BA15AC", Offset = "0x1BA15AC", Length = "0x14")]
		[Token(Token = "0x600211C")]
		internal get { } //Length: 20
		[Address(RVA = "0x1BA15C0", Offset = "0x1BA15C0", Length = "0x68")]
		[Token(Token = "0x600211D")]
		internal set { } //Length: 104
	}

	[CreateProperty]
	[Token(Token = "0x170008D4")]
	private int cursorIndex
	{
		[Address(RVA = "0x1BA0404", Offset = "0x1BA0404", Length = "0xA0")]
		[Token(Token = "0x60020FE")]
		private get { } //Length: 160
		[Address(RVA = "0x1BA04A4", Offset = "0x1BA04A4", Length = "0xA8")]
		[Token(Token = "0x60020FF")]
		private set { } //Length: 168
	}

	[CreateProperty(ReadOnly = True)]
	[Token(Token = "0x170008E0")]
	private Vector2 cursorPosition
	{
		[Address(RVA = "0x1BA13C8", Offset = "0x1BA13C8", Length = "0xA0")]
		[Token(Token = "0x6002118")]
		private get { } //Length: 160
	}

	[CreateProperty]
	[Token(Token = "0x170008AA")]
	public bool displayTooltipWhenElided
	{
		[Address(RVA = "0x1B9B94C", Offset = "0x1B9B94C", Length = "0x8")]
		[Token(Token = "0x600209B")]
		 get { } //Length: 8
		[Address(RVA = "0x1B9B954", Offset = "0x1B9B954", Length = "0x94")]
		[Token(Token = "0x600209C")]
		 set { } //Length: 148
	}

	[CreateProperty]
	[Token(Token = "0x170008D8")]
	internal bool doubleClickSelectsWord
	{
		[Address(RVA = "0x1BA0C0C", Offset = "0x1BA0C0C", Length = "0xA0")]
		[Token(Token = "0x6002109")]
		internal get { } //Length: 160
		[Address(RVA = "0x1BA0CAC", Offset = "0x1BA0CAC", Length = "0xA8")]
		[Token(Token = "0x600210A")]
		internal set { } //Length: 168
	}

	[Token(Token = "0x170008B0")]
	internal TextEditingManipulator editingManipulator
	{
		[Address(RVA = "0x1B9DF5C", Offset = "0x1B9DF5C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60020AF")]
		internal get { } //Length: 8
		[Address(RVA = "0x1B9DF64", Offset = "0x1B9DF64", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60020B0")]
		private set { } //Length: 8
	}

	[Token(Token = "0x170008AF")]
	internal ITextEdition edition
	{
		[Address(RVA = "0x1B9AF94", Offset = "0x1B9AF94", Length = "0x4")]
		[Token(Token = "0x60020AE")]
		internal get { } //Length: 4
	}

	[Token(Token = "0x170008C6")]
	private char effectiveMaskChar
	{
		[Address(RVA = "0x1B9F9B0", Offset = "0x1B9F9B0", Length = "0xB4")]
		[Token(Token = "0x60020E7")]
		private get { } //Length: 180
	}

	[CreateProperty]
	[Token(Token = "0x170008A8")]
	public bool emojiFallbackSupport
	{
		[Address(RVA = "0x1B9B81C", Offset = "0x1B9B81C", Length = "0x8")]
		[Token(Token = "0x6002097")]
		 get { } //Length: 8
		[Address(RVA = "0x1B9B824", Offset = "0x1B9B824", Length = "0x90")]
		[Token(Token = "0x6002098")]
		 set { } //Length: 144
	}

	[CreateProperty]
	[Token(Token = "0x170008A7")]
	public bool enableRichText
	{
		[Address(RVA = "0x1B9B784", Offset = "0x1B9B784", Length = "0x8")]
		[Token(Token = "0x6002095")]
		 get { } //Length: 8
		[Address(RVA = "0x1B9B78C", Offset = "0x1B9B78C", Length = "0x90")]
		[Token(Token = "0x6002096")]
		 set { } //Length: 144
	}

	[Token(Token = "0x170008AC")]
	internal bool hasFocus
	{
		[Address(RVA = "0x1B9D6B0", Offset = "0x1B9D6B0", Length = "0x3C")]
		[Token(Token = "0x60020A6")]
		internal get { } //Length: 60
	}

	[CreateProperty]
	[Token(Token = "0x170008B6")]
	private bool hideMobileInput
	{
		[Address(RVA = "0x1B9E2F4", Offset = "0x1B9E2F4", Length = "0xA0")]
		[Token(Token = "0x60020BA")]
		private get { } //Length: 160
		[Address(RVA = "0x1B9E394", Offset = "0x1B9E394", Length = "0xA8")]
		[Token(Token = "0x60020BB")]
		private set { } //Length: 168
	}

	[CreateProperty(ReadOnly = True)]
	[Token(Token = "0x170008AB")]
	public private bool isElided
	{
		[Address(RVA = "0x1B9B9E8", Offset = "0x1B9B9E8", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600209D")]
		 get { } //Length: 8
		[Address(RVA = "0x1B9B9F0", Offset = "0x1B9B9F0", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600209E")]
		private set { } //Length: 8
	}

	[CreateProperty]
	[Token(Token = "0x170008C8")]
	private bool isPassword
	{
		[Address(RVA = "0x1B9FB00", Offset = "0x1B9FB00", Length = "0xA0")]
		[Token(Token = "0x60020EA")]
		private get { } //Length: 160
		[Address(RVA = "0x1B9FBA0", Offset = "0x1B9FBA0", Length = "0xA8")]
		[Token(Token = "0x60020EB")]
		private set { } //Length: 168
	}

	[CreateProperty]
	[Token(Token = "0x170008B8")]
	private bool isReadOnly
	{
		[Address(RVA = "0x1B9E55C", Offset = "0x1B9E55C", Length = "0xA0")]
		[Token(Token = "0x60020BE")]
		private get { } //Length: 160
		[Address(RVA = "0x1B9E5FC", Offset = "0x1B9E5FC", Length = "0xA8")]
		[Token(Token = "0x60020BF")]
		private set { } //Length: 168
	}

	[CreateProperty]
	[Token(Token = "0x170008D2")]
	internal bool isSelectable
	{
		[Address(RVA = "0x1B9FF38", Offset = "0x1B9FF38", Length = "0x9C")]
		[Token(Token = "0x60020FA")]
		internal get { } //Length: 156
		[Address(RVA = "0x1BA00C4", Offset = "0x1BA00C4", Length = "0xA8")]
		[Token(Token = "0x60020FB")]
		internal set { } //Length: 168
	}

	[CreateProperty]
	[Token(Token = "0x170008B4")]
	private TouchScreenKeyboardType keyboardType
	{
		[Address(RVA = "0x1B9E0D4", Offset = "0x1B9E0D4", Length = "0xA0")]
		[Token(Token = "0x60020B6")]
		private get { } //Length: 160
		[Address(RVA = "0x1B9E174", Offset = "0x1B9E174", Length = "0xA8")]
		[Token(Token = "0x60020B7")]
		private set { } //Length: 168
	}

	[CreateProperty]
	[Token(Token = "0x170008C5")]
	private char maskChar
	{
		[Address(RVA = "0x1B9F868", Offset = "0x1B9F868", Length = "0xA0")]
		[Token(Token = "0x60020E5")]
		private get { } //Length: 160
		[Address(RVA = "0x1B9F908", Offset = "0x1B9F908", Length = "0xA8")]
		[Token(Token = "0x60020E6")]
		private set { } //Length: 168
	}

	[CreateProperty]
	[Token(Token = "0x170008BA")]
	private int maxLength
	{
		[Address(RVA = "0x1B9F074", Offset = "0x1B9F074", Length = "0xA0")]
		[Token(Token = "0x60020CB")]
		private get { } //Length: 160
		[Address(RVA = "0x1B9F114", Offset = "0x1B9F114", Length = "0xA8")]
		[Token(Token = "0x60020CC")]
		private set { } //Length: 168
	}

	[Token(Token = "0x170008CA")]
	internal bool needsPlaceholderIfTextIsEmpty
	{
		[Address(RVA = "0x1B9FC58", Offset = "0x1B9FC58", Length = "0xD0")]
		[Token(Token = "0x60020EE")]
		internal get { } //Length: 208
	}

	[Token(Token = "0x170008C2")]
	internal Action OnPlaceholderChanged
	{
		[Address(RVA = "0x1B9F3E4", Offset = "0x1B9F3E4", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60020DD")]
		internal get { } //Length: 8
		[Address(RVA = "0x1B9F3EC", Offset = "0x1B9F3EC", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60020DE")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x170008CF")]
	internal string originalText
	{
		[Address(RVA = "0x1B9FFD4", Offset = "0x1B9FFD4", Length = "0x8")]
		[Token(Token = "0x60020F6")]
		internal get { } //Length: 8
	}

	[CreateProperty]
	[Token(Token = "0x170008A9")]
	public bool parseEscapeSequences
	{
		[Address(RVA = "0x1B9B8B4", Offset = "0x1B9B8B4", Length = "0x8")]
		[Token(Token = "0x6002099")]
		 get { } //Length: 8
		[Address(RVA = "0x1B9B8BC", Offset = "0x1B9B8BC", Length = "0x90")]
		[Token(Token = "0x600209A")]
		 set { } //Length: 144
	}

	[Token(Token = "0x170008CE")]
	internal RenderedText renderedText
	{
		[Address(RVA = "0x1B9D754", Offset = "0x1B9D754", Length = "0x1D0")]
		[Token(Token = "0x60020F4")]
		internal get { } //Length: 464
	}

	[CreateProperty]
	[Token(Token = "0x170008DC")]
	private bool selectAllOnFocus
	{
		[Address(RVA = "0x1BA0FB4", Offset = "0x1BA0FB4", Length = "0xA0")]
		[Token(Token = "0x6002111")]
		private get { } //Length: 160
		[Address(RVA = "0x1BA1054", Offset = "0x1BA1054", Length = "0xA8")]
		[Token(Token = "0x6002112")]
		private set { } //Length: 168
	}

	[CreateProperty]
	[Token(Token = "0x170008DE")]
	private bool selectAllOnMouseUp
	{
		[Address(RVA = "0x1BA1188", Offset = "0x1BA1188", Length = "0xA0")]
		[Token(Token = "0x6002115")]
		private get { } //Length: 160
		[Address(RVA = "0x1BA1228", Offset = "0x1BA1228", Length = "0xA8")]
		[Token(Token = "0x6002116")]
		private set { } //Length: 168
	}

	[CreateProperty]
	[Token(Token = "0x170008D6")]
	private int selectIndex
	{
		[Address(RVA = "0x1BA07E4", Offset = "0x1BA07E4", Length = "0xA0")]
		[Token(Token = "0x6002102")]
		private get { } //Length: 160
		[Address(RVA = "0x1BA0884", Offset = "0x1BA0884", Length = "0xA8")]
		[Token(Token = "0x6002103")]
		private set { } //Length: 168
	}

	[Token(Token = "0x170008E5")]
	internal TextSelectingManipulator selectingManipulator
	{
		[Address(RVA = "0x1B9BD3C", Offset = "0x1B9BD3C", Length = "0x68")]
		[Token(Token = "0x600211F")]
		[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
		internal get { } //Length: 104
	}

	[CreateProperty(ReadOnly = True)]
	[Token(Token = "0x170008D0")]
	public ITextSelection selection
	{
		[Address(RVA = "0x1B9BD38", Offset = "0x1B9BD38", Length = "0x4")]
		[Token(Token = "0x60020F7")]
		 get { } //Length: 4
	}

	[Token(Token = "0x170008E2")]
	internal Color selectionColor
	{
		[Address(RVA = "0x1BA1530", Offset = "0x1BA1530", Length = "0x14")]
		[Token(Token = "0x600211A")]
		internal get { } //Length: 20
		[Address(RVA = "0x1BA1544", Offset = "0x1BA1544", Length = "0x68")]
		[Token(Token = "0x600211B")]
		internal set { } //Length: 104
	}

	[Token(Token = "0x170008CB")]
	internal bool showPlaceholderText
	{
		[Address(RVA = "0x1B9FD28", Offset = "0x1B9FD28", Length = "0x3C")]
		[Token(Token = "0x60020EF")]
		internal get { } //Length: 60
	}

	[CreateProperty]
	[Token(Token = "0x170008A6")]
	public override string text
	{
		[Address(RVA = "0x1B9B648", Offset = "0x1B9B648", Length = "0x94")]
		[Token(Token = "0x6002093")]
		 get { } //Length: 148
		[Address(RVA = "0x1B9B6DC", Offset = "0x1B9B6DC", Length = "0xA8")]
		[Token(Token = "0x6002094")]
		 set { } //Length: 168
	}

	[CreateProperty]
	[Token(Token = "0x170008DA")]
	internal bool tripleClickSelectsLine
	{
		[Address(RVA = "0x1BA0DE0", Offset = "0x1BA0DE0", Length = "0xA0")]
		[Token(Token = "0x600210D")]
		internal get { } //Length: 160
		[Address(RVA = "0x1BA0E80", Offset = "0x1BA0E80", Length = "0xA8")]
		[Token(Token = "0x600210E")]
		internal set { } //Length: 168
	}

	[Token(Token = "0x170008A5")]
	internal UITKTextHandle uitkTextHandle
	{
		[Address(RVA = "0x1B9AFB0", Offset = "0x1B9AFB0", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600208E")]
		internal get { } //Length: 8
		[Address(RVA = "0x1B9AFB8", Offset = "0x1B9AFB8", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600208F")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x170008AD")]
	private override string UnityEngine.UIElements.INotifyValueChanged<System.String>.value
	{
		[Address(RVA = "0x1B9D924", Offset = "0x1B9D924", Length = "0x24")]
		[Token(Token = "0x60020A9")]
		private get { } //Length: 36
		[Address(RVA = "0x1B9D948", Offset = "0x1B9D948", Length = "0x2FC")]
		[Token(Token = "0x60020AA")]
		private set { } //Length: 764
	}

	[Token(Token = "0x170008BD")]
	private override Func<Char, Boolean> UnityEngine.UIElements.ITextEdition.AcceptCharacter
	{
		[Address(RVA = "0x1B9F394", Offset = "0x1B9F394", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60020D3")]
		private get { } //Length: 8
		[Address(RVA = "0x1B9F39C", Offset = "0x1B9F39C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60020D4")]
		private set { } //Length: 8
	}

	[Token(Token = "0x170008CC")]
	private override bool UnityEngine.UIElements.ITextEdition.autoCorrection
	{
		[Address(RVA = "0x1B9FD64", Offset = "0x1B9FD64", Length = "0x8")]
		[Token(Token = "0x60020F0")]
		private get { } //Length: 8
		[Address(RVA = "0x1B9FD6C", Offset = "0x1B9FD6C", Length = "0x84")]
		[Token(Token = "0x60020F1")]
		private set { } //Length: 132
	}

	[Token(Token = "0x170008C3")]
	private override Func<String> UnityEngine.UIElements.ITextEdition.GetDefaultValueType
	{
		[Address(RVA = "0x1B9F3F4", Offset = "0x1B9F3F4", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60020DF")]
		private get { } //Length: 8
		[Address(RVA = "0x1B9F3FC", Offset = "0x1B9F3FC", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60020E0")]
		private set { } //Length: 8
	}

	[Token(Token = "0x170008B5")]
	private override bool UnityEngine.UIElements.ITextEdition.hideMobileInput
	{
		[Address(RVA = "0x1B9E21C", Offset = "0x1B9E21C", Length = "0x44")]
		[Token(Token = "0x60020B8")]
		private get { } //Length: 68
		[Address(RVA = "0x1B9E260", Offset = "0x1B9E260", Length = "0x94")]
		[Token(Token = "0x60020B9")]
		private set { } //Length: 148
	}

	[Token(Token = "0x170008C9")]
	private override bool UnityEngine.UIElements.ITextEdition.hidePlaceholderOnFocus
	{
		[Address(RVA = "0x1B9FC48", Offset = "0x1B9FC48", Length = "0x8")]
		[Token(Token = "0x60020EC")]
		private get { } //Length: 8
		[Address(RVA = "0x1B9FC50", Offset = "0x1B9FC50", Length = "0x8")]
		[Token(Token = "0x60020ED")]
		private set { } //Length: 8
	}

	[Token(Token = "0x170008BC")]
	private override bool UnityEngine.UIElements.ITextEdition.isDelayed
	{
		[Address(RVA = "0x1B9F34C", Offset = "0x1B9F34C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60020CF")]
		private get { } //Length: 8
		[Address(RVA = "0x1B9F354", Offset = "0x1B9F354", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60020D0")]
		private set { } //Length: 8
	}

	[Token(Token = "0x170008C7")]
	private override bool UnityEngine.UIElements.ITextEdition.isPassword
	{
		[Address(RVA = "0x1B9FA64", Offset = "0x1B9FA64", Length = "0x8")]
		[Token(Token = "0x60020E8")]
		private get { } //Length: 8
		[Address(RVA = "0x1B9FA6C", Offset = "0x1B9FA6C", Length = "0x94")]
		[Token(Token = "0x60020E9")]
		private set { } //Length: 148
	}

	[Token(Token = "0x170008B7")]
	private override bool UnityEngine.UIElements.ITextEdition.isReadOnly
	{
		[Address(RVA = "0x1B9E43C", Offset = "0x1B9E43C", Length = "0x2C")]
		[Token(Token = "0x60020BC")]
		private get { } //Length: 44
		[Address(RVA = "0x1B9E468", Offset = "0x1B9E468", Length = "0xF4")]
		[Token(Token = "0x60020BD")]
		private set { } //Length: 244
	}

	[Token(Token = "0x170008B3")]
	private override TouchScreenKeyboardType UnityEngine.UIElements.ITextEdition.keyboardType
	{
		[Address(RVA = "0x1B9E048", Offset = "0x1B9E048", Length = "0x8")]
		[Token(Token = "0x60020B4")]
		private get { } //Length: 8
		[Address(RVA = "0x1B9E050", Offset = "0x1B9E050", Length = "0x84")]
		[Token(Token = "0x60020B5")]
		private set { } //Length: 132
	}

	[Token(Token = "0x170008C4")]
	private override char UnityEngine.UIElements.ITextEdition.maskChar
	{
		[Address(RVA = "0x1B9F758", Offset = "0x1B9F758", Length = "0x8")]
		[Token(Token = "0x60020E3")]
		private get { } //Length: 8
		[Address(RVA = "0x1B9F760", Offset = "0x1B9F760", Length = "0x108")]
		[Token(Token = "0x60020E4")]
		private set { } //Length: 264
	}

	[Token(Token = "0x170008B9")]
	private override int UnityEngine.UIElements.ITextEdition.maxLength
	{
		[Address(RVA = "0x1B9EF44", Offset = "0x1B9EF44", Length = "0x8")]
		[Token(Token = "0x60020C9")]
		private get { } //Length: 8
		[Address(RVA = "0x1B9EF4C", Offset = "0x1B9EF4C", Length = "0x128")]
		[Token(Token = "0x60020CA")]
		private set { } //Length: 296
	}

	[Token(Token = "0x170008C1")]
	private override Action UnityEngine.UIElements.ITextEdition.MoveFocusToCompositeRoot
	{
		[Address(RVA = "0x1B9F3D4", Offset = "0x1B9F3D4", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60020DB")]
		private get { } //Length: 8
		[Address(RVA = "0x1B9F3DC", Offset = "0x1B9F3DC", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60020DC")]
		private set { } //Length: 8
	}

	[Token(Token = "0x170008B1")]
	private override bool UnityEngine.UIElements.ITextEdition.multiline
	{
		[Address(RVA = "0x1B9DF6C", Offset = "0x1B9DF6C", Length = "0x8")]
		[Token(Token = "0x60020B1")]
		private get { } //Length: 8
		[Address(RVA = "0x1B9DF74", Offset = "0x1B9DF74", Length = "0xCC")]
		[Token(Token = "0x60020B2")]
		private set { } //Length: 204
	}

	[Token(Token = "0x170008BB")]
	private override string UnityEngine.UIElements.ITextEdition.placeholder
	{
		[Address(RVA = "0x1B9F1BC", Offset = "0x1B9F1BC", Length = "0x8")]
		[Token(Token = "0x60020CD")]
		private get { } //Length: 8
		[Address(RVA = "0x1B9F1C4", Offset = "0x1B9F1C4", Length = "0x188")]
		[Token(Token = "0x60020CE")]
		private set { } //Length: 392
	}

	[Token(Token = "0x170008B2")]
	private override TouchScreenKeyboard UnityEngine.UIElements.ITextEdition.touchScreenKeyboard
	{
		[Address(RVA = "0x1B9E040", Offset = "0x1B9E040", Length = "0x8")]
		[Token(Token = "0x60020B3")]
		private get { } //Length: 8
	}

	[Token(Token = "0x170008BE")]
	private override Action<Boolean> UnityEngine.UIElements.ITextEdition.UpdateScrollOffset
	{
		[Address(RVA = "0x1B9F3A4", Offset = "0x1B9F3A4", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60020D5")]
		private get { } //Length: 8
		[Address(RVA = "0x1B9F3AC", Offset = "0x1B9F3AC", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60020D6")]
		private set { } //Length: 8
	}

	[Token(Token = "0x170008C0")]
	private override Action UnityEngine.UIElements.ITextEdition.UpdateTextFromValue
	{
		[Address(RVA = "0x1B9F3C4", Offset = "0x1B9F3C4", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60020D9")]
		private get { } //Length: 8
		[Address(RVA = "0x1B9F3CC", Offset = "0x1B9F3CC", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60020DA")]
		private set { } //Length: 8
	}

	[Token(Token = "0x170008BF")]
	private override Action UnityEngine.UIElements.ITextEdition.UpdateValueFromText
	{
		[Address(RVA = "0x1B9F3B4", Offset = "0x1B9F3B4", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60020D7")]
		private get { } //Length: 8
		[Address(RVA = "0x1B9F3BC", Offset = "0x1B9F3BC", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60020D8")]
		private set { } //Length: 8
	}

	[Token(Token = "0x170008D3")]
	private override int UnityEngine.UIElements.ITextSelection.cursorIndex
	{
		[Address(RVA = "0x1BA016C", Offset = "0x1BA016C", Length = "0xC4")]
		[Token(Token = "0x60020FC")]
		private get { } //Length: 196
		[Address(RVA = "0x1BA0230", Offset = "0x1BA0230", Length = "0x1D4")]
		[Token(Token = "0x60020FD")]
		private set { } //Length: 468
	}

	[Token(Token = "0x170008DF")]
	private override Vector2 UnityEngine.UIElements.ITextSelection.cursorPosition
	{
		[Address(RVA = "0x1BA12D0", Offset = "0x1BA12D0", Length = "0xF8")]
		[Token(Token = "0x6002117")]
		private get { } //Length: 248
	}

	[Token(Token = "0x170008E4")]
	private override float UnityEngine.UIElements.ITextSelection.cursorWidth
	{
		[Address(RVA = "0x1BA1628", Offset = "0x1BA1628", Length = "0x8")]
		[Token(Token = "0x600211E")]
		private get { } //Length: 8
	}

	[Token(Token = "0x170008D7")]
	private override bool UnityEngine.UIElements.ITextSelection.doubleClickSelectsWord
	{
		[Address(RVA = "0x1BA0B80", Offset = "0x1BA0B80", Length = "0x8")]
		[Token(Token = "0x6002107")]
		private get { } //Length: 8
		[Address(RVA = "0x1BA0B88", Offset = "0x1BA0B88", Length = "0x84")]
		[Token(Token = "0x6002108")]
		private set { } //Length: 132
	}

	[Token(Token = "0x170008D1")]
	private override bool UnityEngine.UIElements.ITextSelection.isSelectable
	{
		[Address(RVA = "0x1B9FFDC", Offset = "0x1B9FFDC", Length = "0x20")]
		[Token(Token = "0x60020F8")]
		private get { } //Length: 32
		[Address(RVA = "0x1B9FFFC", Offset = "0x1B9FFFC", Length = "0xC8")]
		[Token(Token = "0x60020F9")]
		private set { } //Length: 200
	}

	[Token(Token = "0x170008E1")]
	private override float UnityEngine.UIElements.ITextSelection.lineHeightAtCursorPosition
	{
		[Address(RVA = "0x1BA1468", Offset = "0x1BA1468", Length = "0xC8")]
		[Token(Token = "0x6002119")]
		private get { } //Length: 200
	}

	[Token(Token = "0x170008DB")]
	private override bool UnityEngine.UIElements.ITextSelection.selectAllOnFocus
	{
		[Address(RVA = "0x1BA0F28", Offset = "0x1BA0F28", Length = "0x8")]
		[Token(Token = "0x600210F")]
		private get { } //Length: 8
		[Address(RVA = "0x1BA0F30", Offset = "0x1BA0F30", Length = "0x84")]
		[Token(Token = "0x6002110")]
		private set { } //Length: 132
	}

	[Token(Token = "0x170008DD")]
	private override bool UnityEngine.UIElements.ITextSelection.selectAllOnMouseUp
	{
		[Address(RVA = "0x1BA10FC", Offset = "0x1BA10FC", Length = "0x8")]
		[Token(Token = "0x6002113")]
		private get { } //Length: 8
		[Address(RVA = "0x1BA1104", Offset = "0x1BA1104", Length = "0x84")]
		[Token(Token = "0x6002114")]
		private set { } //Length: 132
	}

	[Token(Token = "0x170008D5")]
	private override int UnityEngine.UIElements.ITextSelection.selectIndex
	{
		[Address(RVA = "0x1BA054C", Offset = "0x1BA054C", Length = "0xC4")]
		[Token(Token = "0x6002100")]
		private get { } //Length: 196
		[Address(RVA = "0x1BA0610", Offset = "0x1BA0610", Length = "0x1D4")]
		[Token(Token = "0x6002101")]
		private set { } //Length: 468
	}

	[Token(Token = "0x170008D9")]
	private override bool UnityEngine.UIElements.ITextSelection.tripleClickSelectsLine
	{
		[Address(RVA = "0x1BA0D54", Offset = "0x1BA0D54", Length = "0x8")]
		[Token(Token = "0x600210B")]
		private get { } //Length: 8
		[Address(RVA = "0x1BA0D5C", Offset = "0x1BA0D5C", Length = "0x84")]
		[Token(Token = "0x600210C")]
		private set { } //Length: 132
	}

	[CreateProperty]
	[Token(Token = "0x170008AE")]
	private string value
	{
		[Address(RVA = "0x1B9DC44", Offset = "0x1B9DC44", Length = "0x94")]
		[Token(Token = "0x60020AB")]
		private get { } //Length: 148
		[Address(RVA = "0x1B9DCD8", Offset = "0x1B9DCD8", Length = "0xA8")]
		[Token(Token = "0x60020AC")]
		private set { } //Length: 168
	}

	[Address(RVA = "0x1BA1770", Offset = "0x1BA1770", Length = "0x65C")]
	[Token(Token = "0x6002124")]
	private static TextElement() { }

	[Address(RVA = "0x1B9AD08", Offset = "0x1B9AD08", Length = "0x28C")]
	[Token(Token = "0x600208C")]
	public TextElement() { }

	[Address(RVA = "0x1B9E8EC", Offset = "0x1B9E8EC", Length = "0x380")]
	[Token(Token = "0x60020C4")]
	private void BuildContextualMenu(ContextualMenuPopulateEvent evt) { }

	[Address(RVA = "0x1B9E85C", Offset = "0x1B9E85C", Length = "0x48")]
	[Token(Token = "0x60020C2")]
	private void Copy(DropdownMenuAction a) { }

	[Address(RVA = "0x1B9EDA8", Offset = "0x1B9EDA8", Length = "0x140")]
	[Token(Token = "0x60020C6")]
	private Status CopyActionStatus(DropdownMenuAction a) { }

	[Address(RVA = "0x1B9E814", Offset = "0x1B9E814", Length = "0x48")]
	[Token(Token = "0x60020C1")]
	private void Cut(DropdownMenuAction a) { }

	[Address(RVA = "0x1B9EC6C", Offset = "0x1B9EC6C", Length = "0x13C")]
	[Token(Token = "0x60020C5")]
	private Status CutActionStatus(DropdownMenuAction a) { }

	[Address(RVA = "0x1B9D6EC", Offset = "0x1B9D6EC", Length = "0x68")]
	[Token(Token = "0x60020A8")]
	protected private virtual Vector2 DoMeasure(float desiredWidth, MeasureMode widthMode, float desiredHeight, MeasureMode heightMode) { }

	[Address(RVA = "0x1B9C748", Offset = "0x1B9C748", Length = "0x360")]
	[Token(Token = "0x6002122")]
	internal void DrawCaret(MeshGenerationContext mgc) { }

	[Address(RVA = "0x1B9BDA4", Offset = "0x1B9BDA4", Length = "0x9A4")]
	[Token(Token = "0x6002120")]
	private void DrawHighlighting(MeshGenerationContext mgc) { }

	[Address(RVA = "0x1B9CD60", Offset = "0x1B9CD60", Length = "0x444")]
	[Token(Token = "0x6002121")]
	private void DrawNativeHighlighting(MeshGenerationContext mgc) { }

	[Address(RVA = "0x1B9B0F0", Offset = "0x1B9B0F0", Length = "0x434")]
	[Token(Token = "0x60020C8")]
	private void EditionHandleEvent(EventBase evt) { }

	[Address(RVA = "0x1B9D1A4", Offset = "0x1B9D1A4", Length = "0x494")]
	[Token(Token = "0x60020A2")]
	internal string ElideText(string drawText, string ellipsisText, float width, TextOverflowPosition textOverflowPosition) { }

	[Address(RVA = "0x1B9FDF0", Offset = "0x1B9FDF0", Length = "0xA0")]
	[Token(Token = "0x60020F2")]
	private bool get_autoCorrection() { }

	[Address(RVA = "0x1BA15AC", Offset = "0x1BA15AC", Length = "0x14")]
	[Token(Token = "0x600211C")]
	internal Color get_cursorColor() { }

	[Address(RVA = "0x1BA0404", Offset = "0x1BA0404", Length = "0xA0")]
	[Token(Token = "0x60020FE")]
	private int get_cursorIndex() { }

	[Address(RVA = "0x1BA13C8", Offset = "0x1BA13C8", Length = "0xA0")]
	[Token(Token = "0x6002118")]
	private Vector2 get_cursorPosition() { }

	[Address(RVA = "0x1B9B94C", Offset = "0x1B9B94C", Length = "0x8")]
	[Token(Token = "0x600209B")]
	public bool get_displayTooltipWhenElided() { }

	[Address(RVA = "0x1BA0C0C", Offset = "0x1BA0C0C", Length = "0xA0")]
	[Token(Token = "0x6002109")]
	internal bool get_doubleClickSelectsWord() { }

	[Address(RVA = "0x1B9DF5C", Offset = "0x1B9DF5C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60020AF")]
	internal TextEditingManipulator get_editingManipulator() { }

	[Address(RVA = "0x1B9AF94", Offset = "0x1B9AF94", Length = "0x4")]
	[Token(Token = "0x60020AE")]
	internal ITextEdition get_edition() { }

	[Address(RVA = "0x1B9F9B0", Offset = "0x1B9F9B0", Length = "0xB4")]
	[Token(Token = "0x60020E7")]
	private char get_effectiveMaskChar() { }

	[Address(RVA = "0x1B9B81C", Offset = "0x1B9B81C", Length = "0x8")]
	[Token(Token = "0x6002097")]
	public bool get_emojiFallbackSupport() { }

	[Address(RVA = "0x1B9B784", Offset = "0x1B9B784", Length = "0x8")]
	[Token(Token = "0x6002095")]
	public bool get_enableRichText() { }

	[Address(RVA = "0x1B9D6B0", Offset = "0x1B9D6B0", Length = "0x3C")]
	[Token(Token = "0x60020A6")]
	internal bool get_hasFocus() { }

	[Address(RVA = "0x1B9E2F4", Offset = "0x1B9E2F4", Length = "0xA0")]
	[Token(Token = "0x60020BA")]
	private bool get_hideMobileInput() { }

	[Address(RVA = "0x1B9B9E8", Offset = "0x1B9B9E8", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600209D")]
	public bool get_isElided() { }

	[Address(RVA = "0x1B9FB00", Offset = "0x1B9FB00", Length = "0xA0")]
	[Token(Token = "0x60020EA")]
	private bool get_isPassword() { }

	[Address(RVA = "0x1B9E55C", Offset = "0x1B9E55C", Length = "0xA0")]
	[Token(Token = "0x60020BE")]
	private bool get_isReadOnly() { }

	[Address(RVA = "0x1B9FF38", Offset = "0x1B9FF38", Length = "0x9C")]
	[Token(Token = "0x60020FA")]
	internal bool get_isSelectable() { }

	[Address(RVA = "0x1B9E0D4", Offset = "0x1B9E0D4", Length = "0xA0")]
	[Token(Token = "0x60020B6")]
	private TouchScreenKeyboardType get_keyboardType() { }

	[Address(RVA = "0x1B9F868", Offset = "0x1B9F868", Length = "0xA0")]
	[Token(Token = "0x60020E5")]
	private char get_maskChar() { }

	[Address(RVA = "0x1B9F074", Offset = "0x1B9F074", Length = "0xA0")]
	[Token(Token = "0x60020CB")]
	private int get_maxLength() { }

	[Address(RVA = "0x1B9FC58", Offset = "0x1B9FC58", Length = "0xD0")]
	[Token(Token = "0x60020EE")]
	internal bool get_needsPlaceholderIfTextIsEmpty() { }

	[Address(RVA = "0x1B9F3E4", Offset = "0x1B9F3E4", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60020DD")]
	internal Action get_OnPlaceholderChanged() { }

	[Address(RVA = "0x1B9FFD4", Offset = "0x1B9FFD4", Length = "0x8")]
	[Token(Token = "0x60020F6")]
	internal string get_originalText() { }

	[Address(RVA = "0x1B9B8B4", Offset = "0x1B9B8B4", Length = "0x8")]
	[Token(Token = "0x6002099")]
	public bool get_parseEscapeSequences() { }

	[Address(RVA = "0x1B9D754", Offset = "0x1B9D754", Length = "0x1D0")]
	[Token(Token = "0x60020F4")]
	internal RenderedText get_renderedText() { }

	[Address(RVA = "0x1BA0FB4", Offset = "0x1BA0FB4", Length = "0xA0")]
	[Token(Token = "0x6002111")]
	private bool get_selectAllOnFocus() { }

	[Address(RVA = "0x1BA1188", Offset = "0x1BA1188", Length = "0xA0")]
	[Token(Token = "0x6002115")]
	private bool get_selectAllOnMouseUp() { }

	[Address(RVA = "0x1BA07E4", Offset = "0x1BA07E4", Length = "0xA0")]
	[Token(Token = "0x6002102")]
	private int get_selectIndex() { }

	[Address(RVA = "0x1B9BD3C", Offset = "0x1B9BD3C", Length = "0x68")]
	[Token(Token = "0x600211F")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal TextSelectingManipulator get_selectingManipulator() { }

	[Address(RVA = "0x1B9BD38", Offset = "0x1B9BD38", Length = "0x4")]
	[Token(Token = "0x60020F7")]
	public ITextSelection get_selection() { }

	[Address(RVA = "0x1BA1530", Offset = "0x1BA1530", Length = "0x14")]
	[Token(Token = "0x600211A")]
	internal Color get_selectionColor() { }

	[Address(RVA = "0x1B9FD28", Offset = "0x1B9FD28", Length = "0x3C")]
	[Token(Token = "0x60020EF")]
	internal bool get_showPlaceholderText() { }

	[Address(RVA = "0x1B9B648", Offset = "0x1B9B648", Length = "0x94")]
	[Token(Token = "0x6002093")]
	public override string get_text() { }

	[Address(RVA = "0x1BA0DE0", Offset = "0x1BA0DE0", Length = "0xA0")]
	[Token(Token = "0x600210D")]
	internal bool get_tripleClickSelectsLine() { }

	[Address(RVA = "0x1B9AFB0", Offset = "0x1B9AFB0", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600208E")]
	internal UITKTextHandle get_uitkTextHandle() { }

	[Address(RVA = "0x1B9DC44", Offset = "0x1B9DC44", Length = "0x94")]
	[Token(Token = "0x60020AB")]
	private string get_value() { }

	[Address(RVA = "0x1B9AF98", Offset = "0x1B9AF98", Length = "0x18")]
	[Token(Token = "0x600208D")]
	private string GetDefaultValueType() { }

	[Address(RVA = "0x1BA1630", Offset = "0x1BA1630", Length = "0x140")]
	[Token(Token = "0x6002123")]
	private int GetLastCharacterAt(int lineIndex) { }

	[Address(RVA = "0x1B9AFC0", Offset = "0x1B9AFC0", Length = "0xFC")]
	[EventInterest(new IL2CPP_TYPE_IL2CPP_TYPE_INDEX[] {typeof(ContextualMenuPopulateEvent), typeof(KeyDownEvent), typeof(KeyUpEvent), typeof(ValidateCommandEvent), typeof(ExecuteCommandEvent), typeof(FocusEvent), typeof(BlurEvent), typeof(FocusInEvent), typeof(FocusOutEvent), typeof(PointerDownEvent), typeof(PointerUpEvent), typeof(PointerMoveEvent), typeof(NavigationMoveEvent), typeof(NavigationSubmitEvent), typeof(NavigationCancelEvent), typeof(IMEEvent), typeof(GeometryChangedEvent), typeof(AttachToPanelEvent), typeof(DetachFromPanelEvent)})]
	[Token(Token = "0x6002090")]
	protected virtual void HandleEventBubbleUp(EventBase evt) { }

	[Address(RVA = "0x1B9D638", Offset = "0x1B9D638", Length = "0x78")]
	[Token(Token = "0x60020A7")]
	public Vector2 MeasureTextSize(string textToMeasure, float width, MeasureMode widthMode, float height, MeasureMode heightMode) { }

	[Address(RVA = "0x1B9B0C0", Offset = "0x1B9B0C0", Length = "0x30")]
	[Token(Token = "0x6002092")]
	private void OnDetachFromPanel(DetachFromPanelEvent detachEvent) { }

	[Address(RVA = "0x1B9BB34", Offset = "0x1B9BB34", Length = "0x204")]
	[Token(Token = "0x60020A0")]
	internal void OnGenerateTextOver(MeshGenerationContext mgc) { }

	[Address(RVA = "0x1B9CB60", Offset = "0x1B9CB60", Length = "0x200")]
	[Token(Token = "0x60020A1")]
	internal void OnGenerateTextOverNative(MeshGenerationContext mgc) { }

	[Address(RVA = "0x1B9B9F8", Offset = "0x1B9B9F8", Length = "0x13C")]
	[Token(Token = "0x600209F")]
	internal static void OnGenerateVisualContent(MeshGenerationContext mgc) { }

	[Address(RVA = "0x1B9B0BC", Offset = "0x1B9B0BC", Length = "0x4")]
	[Token(Token = "0x6002091")]
	private void OnGeometryChanged(GeometryChangedEvent e) { }

	[Address(RVA = "0x1B9E8A4", Offset = "0x1B9E8A4", Length = "0x48")]
	[Token(Token = "0x60020C3")]
	private void Paste(DropdownMenuAction a) { }

	[Address(RVA = "0x1B9EEE8", Offset = "0x1B9EEE8", Length = "0x5C")]
	[Token(Token = "0x60020C7")]
	private Status PasteActionStatus(DropdownMenuAction a) { }

	[Address(RVA = "0x1B9E6A4", Offset = "0x1B9E6A4", Length = "0x170")]
	[Token(Token = "0x60020C0")]
	private void ProcessMenuCommand(string command) { }

	[Address(RVA = "0x1B9FE90", Offset = "0x1B9FE90", Length = "0xA8")]
	[Token(Token = "0x60020F3")]
	private void set_autoCorrection(bool value) { }

	[Address(RVA = "0x1BA15C0", Offset = "0x1BA15C0", Length = "0x68")]
	[Token(Token = "0x600211D")]
	internal void set_cursorColor(Color value) { }

	[Address(RVA = "0x1BA04A4", Offset = "0x1BA04A4", Length = "0xA8")]
	[Token(Token = "0x60020FF")]
	private void set_cursorIndex(int value) { }

	[Address(RVA = "0x1B9B954", Offset = "0x1B9B954", Length = "0x94")]
	[Token(Token = "0x600209C")]
	public void set_displayTooltipWhenElided(bool value) { }

	[Address(RVA = "0x1BA0CAC", Offset = "0x1BA0CAC", Length = "0xA8")]
	[Token(Token = "0x600210A")]
	internal void set_doubleClickSelectsWord(bool value) { }

	[Address(RVA = "0x1B9DF64", Offset = "0x1B9DF64", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60020B0")]
	private void set_editingManipulator(TextEditingManipulator value) { }

	[Address(RVA = "0x1B9B824", Offset = "0x1B9B824", Length = "0x90")]
	[Token(Token = "0x6002098")]
	public void set_emojiFallbackSupport(bool value) { }

	[Address(RVA = "0x1B9B78C", Offset = "0x1B9B78C", Length = "0x90")]
	[Token(Token = "0x6002096")]
	public void set_enableRichText(bool value) { }

	[Address(RVA = "0x1B9E394", Offset = "0x1B9E394", Length = "0xA8")]
	[Token(Token = "0x60020BB")]
	private void set_hideMobileInput(bool value) { }

	[Address(RVA = "0x1B9B9F0", Offset = "0x1B9B9F0", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600209E")]
	private void set_isElided(bool value) { }

	[Address(RVA = "0x1B9FBA0", Offset = "0x1B9FBA0", Length = "0xA8")]
	[Token(Token = "0x60020EB")]
	private void set_isPassword(bool value) { }

	[Address(RVA = "0x1B9E5FC", Offset = "0x1B9E5FC", Length = "0xA8")]
	[Token(Token = "0x60020BF")]
	private void set_isReadOnly(bool value) { }

	[Address(RVA = "0x1BA00C4", Offset = "0x1BA00C4", Length = "0xA8")]
	[Token(Token = "0x60020FB")]
	internal void set_isSelectable(bool value) { }

	[Address(RVA = "0x1B9E174", Offset = "0x1B9E174", Length = "0xA8")]
	[Token(Token = "0x60020B7")]
	private void set_keyboardType(TouchScreenKeyboardType value) { }

	[Address(RVA = "0x1B9F908", Offset = "0x1B9F908", Length = "0xA8")]
	[Token(Token = "0x60020E6")]
	private void set_maskChar(char value) { }

	[Address(RVA = "0x1B9F114", Offset = "0x1B9F114", Length = "0xA8")]
	[Token(Token = "0x60020CC")]
	private void set_maxLength(int value) { }

	[Address(RVA = "0x1B9F3EC", Offset = "0x1B9F3EC", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60020DE")]
	internal void set_OnPlaceholderChanged(Action value) { }

	[Address(RVA = "0x1B9B8BC", Offset = "0x1B9B8BC", Length = "0x90")]
	[Token(Token = "0x600209A")]
	public void set_parseEscapeSequences(bool value) { }

	[Address(RVA = "0x1BA1054", Offset = "0x1BA1054", Length = "0xA8")]
	[Token(Token = "0x6002112")]
	private void set_selectAllOnFocus(bool value) { }

	[Address(RVA = "0x1BA1228", Offset = "0x1BA1228", Length = "0xA8")]
	[Token(Token = "0x6002116")]
	private void set_selectAllOnMouseUp(bool value) { }

	[Address(RVA = "0x1BA0884", Offset = "0x1BA0884", Length = "0xA8")]
	[Token(Token = "0x6002103")]
	private void set_selectIndex(int value) { }

	[Address(RVA = "0x1BA1544", Offset = "0x1BA1544", Length = "0x68")]
	[Token(Token = "0x600211B")]
	internal void set_selectionColor(Color value) { }

	[Address(RVA = "0x1B9B6DC", Offset = "0x1B9B6DC", Length = "0xA8")]
	[Token(Token = "0x6002094")]
	public override void set_text(string value) { }

	[Address(RVA = "0x1BA0E80", Offset = "0x1BA0E80", Length = "0xA8")]
	[Token(Token = "0x600210E")]
	internal void set_tripleClickSelectsLine(bool value) { }

	[Address(RVA = "0x1B9AFB8", Offset = "0x1B9AFB8", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600208F")]
	internal void set_uitkTextHandle(UITKTextHandle value) { }

	[Address(RVA = "0x1B9DCD8", Offset = "0x1B9DCD8", Length = "0xA8")]
	[Token(Token = "0x60020AC")]
	private void set_value(string value) { }

	[Address(RVA = "0x1B9DF54", Offset = "0x1B9DF54", Length = "0x8")]
	[Token(Token = "0x60020F5")]
	private void SetRenderedText(string value) { }

	[Address(RVA = "0x1B9CAA8", Offset = "0x1B9CAA8", Length = "0x4C")]
	[Token(Token = "0x60020A5")]
	private bool ShouldElide() { }

	[Address(RVA = "0x1B9D924", Offset = "0x1B9D924", Length = "0x24")]
	[Token(Token = "0x60020A9")]
	private override string UnityEngine.UIElements.INotifyValueChanged<System.String>.get_value() { }

	[Address(RVA = "0x1B9D948", Offset = "0x1B9D948", Length = "0x2FC")]
	[Token(Token = "0x60020AA")]
	private override void UnityEngine.UIElements.INotifyValueChanged<System.String>.set_value(string value) { }

	[Address(RVA = "0x1B9DD80", Offset = "0x1B9DD80", Length = "0x1D4")]
	[Token(Token = "0x60020AD")]
	private override void UnityEngine.UIElements.INotifyValueChanged<System.String>.SetValueWithoutNotify(string newValue) { }

	[Address(RVA = "0x1B9F67C", Offset = "0x1B9F67C", Length = "0xDC")]
	[Token(Token = "0x60020E2")]
	private override string UnityEngine.UIElements.ITextEdition.CullString(string s) { }

	[Address(RVA = "0x1B9F394", Offset = "0x1B9F394", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60020D3")]
	private override Func<Char, Boolean> UnityEngine.UIElements.ITextEdition.get_AcceptCharacter() { }

	[Address(RVA = "0x1B9FD64", Offset = "0x1B9FD64", Length = "0x8")]
	[Token(Token = "0x60020F0")]
	private override bool UnityEngine.UIElements.ITextEdition.get_autoCorrection() { }

	[Address(RVA = "0x1B9F3F4", Offset = "0x1B9F3F4", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60020DF")]
	private override Func<String> UnityEngine.UIElements.ITextEdition.get_GetDefaultValueType() { }

	[Address(RVA = "0x1B9E21C", Offset = "0x1B9E21C", Length = "0x44")]
	[Token(Token = "0x60020B8")]
	private override bool UnityEngine.UIElements.ITextEdition.get_hideMobileInput() { }

	[Address(RVA = "0x1B9FC48", Offset = "0x1B9FC48", Length = "0x8")]
	[Token(Token = "0x60020EC")]
	private override bool UnityEngine.UIElements.ITextEdition.get_hidePlaceholderOnFocus() { }

	[Address(RVA = "0x1B9F34C", Offset = "0x1B9F34C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60020CF")]
	private override bool UnityEngine.UIElements.ITextEdition.get_isDelayed() { }

	[Address(RVA = "0x1B9FA64", Offset = "0x1B9FA64", Length = "0x8")]
	[Token(Token = "0x60020E8")]
	private override bool UnityEngine.UIElements.ITextEdition.get_isPassword() { }

	[Address(RVA = "0x1B9E43C", Offset = "0x1B9E43C", Length = "0x2C")]
	[Token(Token = "0x60020BC")]
	private override bool UnityEngine.UIElements.ITextEdition.get_isReadOnly() { }

	[Address(RVA = "0x1B9E048", Offset = "0x1B9E048", Length = "0x8")]
	[Token(Token = "0x60020B4")]
	private override TouchScreenKeyboardType UnityEngine.UIElements.ITextEdition.get_keyboardType() { }

	[Address(RVA = "0x1B9F758", Offset = "0x1B9F758", Length = "0x8")]
	[Token(Token = "0x60020E3")]
	private override char UnityEngine.UIElements.ITextEdition.get_maskChar() { }

	[Address(RVA = "0x1B9EF44", Offset = "0x1B9EF44", Length = "0x8")]
	[Token(Token = "0x60020C9")]
	private override int UnityEngine.UIElements.ITextEdition.get_maxLength() { }

	[Address(RVA = "0x1B9F3D4", Offset = "0x1B9F3D4", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60020DB")]
	private override Action UnityEngine.UIElements.ITextEdition.get_MoveFocusToCompositeRoot() { }

	[Address(RVA = "0x1B9DF6C", Offset = "0x1B9DF6C", Length = "0x8")]
	[Token(Token = "0x60020B1")]
	private override bool UnityEngine.UIElements.ITextEdition.get_multiline() { }

	[Address(RVA = "0x1B9F1BC", Offset = "0x1B9F1BC", Length = "0x8")]
	[Token(Token = "0x60020CD")]
	private override string UnityEngine.UIElements.ITextEdition.get_placeholder() { }

	[Address(RVA = "0x1B9E040", Offset = "0x1B9E040", Length = "0x8")]
	[Token(Token = "0x60020B3")]
	private override TouchScreenKeyboard UnityEngine.UIElements.ITextEdition.get_touchScreenKeyboard() { }

	[Address(RVA = "0x1B9F3A4", Offset = "0x1B9F3A4", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60020D5")]
	private override Action<Boolean> UnityEngine.UIElements.ITextEdition.get_UpdateScrollOffset() { }

	[Address(RVA = "0x1B9F3C4", Offset = "0x1B9F3C4", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60020D9")]
	private override Action UnityEngine.UIElements.ITextEdition.get_UpdateTextFromValue() { }

	[Address(RVA = "0x1B9F3B4", Offset = "0x1B9F3B4", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60020D7")]
	private override Action UnityEngine.UIElements.ITextEdition.get_UpdateValueFromText() { }

	[Address(RVA = "0x1B9F380", Offset = "0x1B9F380", Length = "0x14")]
	[Token(Token = "0x60020D2")]
	private override void UnityEngine.UIElements.ITextEdition.RestoreValueAndText() { }

	[Address(RVA = "0x1B9F35C", Offset = "0x1B9F35C", Length = "0x24")]
	[Token(Token = "0x60020D1")]
	private override void UnityEngine.UIElements.ITextEdition.SaveValueAndText() { }

	[Address(RVA = "0x1B9F39C", Offset = "0x1B9F39C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60020D4")]
	private override void UnityEngine.UIElements.ITextEdition.set_AcceptCharacter(Func<Char, Boolean> value) { }

	[Address(RVA = "0x1B9FD6C", Offset = "0x1B9FD6C", Length = "0x84")]
	[Token(Token = "0x60020F1")]
	private override void UnityEngine.UIElements.ITextEdition.set_autoCorrection(bool value) { }

	[Address(RVA = "0x1B9F3FC", Offset = "0x1B9F3FC", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60020E0")]
	private override void UnityEngine.UIElements.ITextEdition.set_GetDefaultValueType(Func<String> value) { }

	[Address(RVA = "0x1B9E260", Offset = "0x1B9E260", Length = "0x94")]
	[Token(Token = "0x60020B9")]
	private override void UnityEngine.UIElements.ITextEdition.set_hideMobileInput(bool value) { }

	[Address(RVA = "0x1B9FC50", Offset = "0x1B9FC50", Length = "0x8")]
	[Token(Token = "0x60020ED")]
	private override void UnityEngine.UIElements.ITextEdition.set_hidePlaceholderOnFocus(bool value) { }

	[Address(RVA = "0x1B9F354", Offset = "0x1B9F354", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60020D0")]
	private override void UnityEngine.UIElements.ITextEdition.set_isDelayed(bool value) { }

	[Address(RVA = "0x1B9FA6C", Offset = "0x1B9FA6C", Length = "0x94")]
	[Token(Token = "0x60020E9")]
	private override void UnityEngine.UIElements.ITextEdition.set_isPassword(bool value) { }

	[Address(RVA = "0x1B9E468", Offset = "0x1B9E468", Length = "0xF4")]
	[Token(Token = "0x60020BD")]
	private override void UnityEngine.UIElements.ITextEdition.set_isReadOnly(bool value) { }

	[Address(RVA = "0x1B9E050", Offset = "0x1B9E050", Length = "0x84")]
	[Token(Token = "0x60020B5")]
	private override void UnityEngine.UIElements.ITextEdition.set_keyboardType(TouchScreenKeyboardType value) { }

	[Address(RVA = "0x1B9F760", Offset = "0x1B9F760", Length = "0x108")]
	[Token(Token = "0x60020E4")]
	private override void UnityEngine.UIElements.ITextEdition.set_maskChar(char value) { }

	[Address(RVA = "0x1B9EF4C", Offset = "0x1B9EF4C", Length = "0x128")]
	[Token(Token = "0x60020CA")]
	private override void UnityEngine.UIElements.ITextEdition.set_maxLength(int value) { }

	[Address(RVA = "0x1B9F3DC", Offset = "0x1B9F3DC", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60020DC")]
	private override void UnityEngine.UIElements.ITextEdition.set_MoveFocusToCompositeRoot(Action value) { }

	[Address(RVA = "0x1B9DF74", Offset = "0x1B9DF74", Length = "0xCC")]
	[Token(Token = "0x60020B2")]
	private override void UnityEngine.UIElements.ITextEdition.set_multiline(bool value) { }

	[Address(RVA = "0x1B9F1C4", Offset = "0x1B9F1C4", Length = "0x188")]
	[Token(Token = "0x60020CE")]
	private override void UnityEngine.UIElements.ITextEdition.set_placeholder(string value) { }

	[Address(RVA = "0x1B9F3AC", Offset = "0x1B9F3AC", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60020D6")]
	private override void UnityEngine.UIElements.ITextEdition.set_UpdateScrollOffset(Action<Boolean> value) { }

	[Address(RVA = "0x1B9F3CC", Offset = "0x1B9F3CC", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60020DA")]
	private override void UnityEngine.UIElements.ITextEdition.set_UpdateTextFromValue(Action value) { }

	[Address(RVA = "0x1B9F3BC", Offset = "0x1B9F3BC", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60020D8")]
	private override void UnityEngine.UIElements.ITextEdition.set_UpdateValueFromText(Action value) { }

	[Address(RVA = "0x1B9F404", Offset = "0x1B9F404", Length = "0x278")]
	[Token(Token = "0x60020E1")]
	private override void UnityEngine.UIElements.ITextEdition.UpdateText(string value) { }

	[Address(RVA = "0x1BA016C", Offset = "0x1BA016C", Length = "0xC4")]
	[Token(Token = "0x60020FC")]
	private override int UnityEngine.UIElements.ITextSelection.get_cursorIndex() { }

	[Address(RVA = "0x1BA12D0", Offset = "0x1BA12D0", Length = "0xF8")]
	[Token(Token = "0x6002117")]
	private override Vector2 UnityEngine.UIElements.ITextSelection.get_cursorPosition() { }

	[Address(RVA = "0x1BA1628", Offset = "0x1BA1628", Length = "0x8")]
	[Token(Token = "0x600211E")]
	private override float UnityEngine.UIElements.ITextSelection.get_cursorWidth() { }

	[Address(RVA = "0x1BA0B80", Offset = "0x1BA0B80", Length = "0x8")]
	[Token(Token = "0x6002107")]
	private override bool UnityEngine.UIElements.ITextSelection.get_doubleClickSelectsWord() { }

	[Address(RVA = "0x1B9FFDC", Offset = "0x1B9FFDC", Length = "0x20")]
	[Token(Token = "0x60020F8")]
	private override bool UnityEngine.UIElements.ITextSelection.get_isSelectable() { }

	[Address(RVA = "0x1BA1468", Offset = "0x1BA1468", Length = "0xC8")]
	[Token(Token = "0x6002119")]
	private override float UnityEngine.UIElements.ITextSelection.get_lineHeightAtCursorPosition() { }

	[Address(RVA = "0x1BA0F28", Offset = "0x1BA0F28", Length = "0x8")]
	[Token(Token = "0x600210F")]
	private override bool UnityEngine.UIElements.ITextSelection.get_selectAllOnFocus() { }

	[Address(RVA = "0x1BA10FC", Offset = "0x1BA10FC", Length = "0x8")]
	[Token(Token = "0x6002113")]
	private override bool UnityEngine.UIElements.ITextSelection.get_selectAllOnMouseUp() { }

	[Address(RVA = "0x1BA054C", Offset = "0x1BA054C", Length = "0xC4")]
	[Token(Token = "0x6002100")]
	private override int UnityEngine.UIElements.ITextSelection.get_selectIndex() { }

	[Address(RVA = "0x1BA0D54", Offset = "0x1BA0D54", Length = "0x8")]
	[Token(Token = "0x600210B")]
	private override bool UnityEngine.UIElements.ITextSelection.get_tripleClickSelectsLine() { }

	[Address(RVA = "0x1BA0ABC", Offset = "0x1BA0ABC", Length = "0xC4")]
	[Token(Token = "0x6002106")]
	private override bool UnityEngine.UIElements.ITextSelection.HasSelection() { }

	[Address(RVA = "0x1BA092C", Offset = "0x1BA092C", Length = "0xC8")]
	[Token(Token = "0x6002104")]
	private override void UnityEngine.UIElements.ITextSelection.SelectAll() { }

	[Address(RVA = "0x1BA09F4", Offset = "0x1BA09F4", Length = "0xC8")]
	[Token(Token = "0x6002105")]
	private override void UnityEngine.UIElements.ITextSelection.SelectNone() { }

	[Address(RVA = "0x1BA0230", Offset = "0x1BA0230", Length = "0x1D4")]
	[Token(Token = "0x60020FD")]
	private override void UnityEngine.UIElements.ITextSelection.set_cursorIndex(int value) { }

	[Address(RVA = "0x1BA0B88", Offset = "0x1BA0B88", Length = "0x84")]
	[Token(Token = "0x6002108")]
	private override void UnityEngine.UIElements.ITextSelection.set_doubleClickSelectsWord(bool value) { }

	[Address(RVA = "0x1B9FFFC", Offset = "0x1B9FFFC", Length = "0xC8")]
	[Token(Token = "0x60020F9")]
	private override void UnityEngine.UIElements.ITextSelection.set_isSelectable(bool value) { }

	[Address(RVA = "0x1BA0F30", Offset = "0x1BA0F30", Length = "0x84")]
	[Token(Token = "0x6002110")]
	private override void UnityEngine.UIElements.ITextSelection.set_selectAllOnFocus(bool value) { }

	[Address(RVA = "0x1BA1104", Offset = "0x1BA1104", Length = "0x84")]
	[Token(Token = "0x6002114")]
	private override void UnityEngine.UIElements.ITextSelection.set_selectAllOnMouseUp(bool value) { }

	[Address(RVA = "0x1BA0610", Offset = "0x1BA0610", Length = "0x1D4")]
	[Token(Token = "0x6002101")]
	private override void UnityEngine.UIElements.ITextSelection.set_selectIndex(int value) { }

	[Address(RVA = "0x1BA0D5C", Offset = "0x1BA0D5C", Length = "0x84")]
	[Token(Token = "0x600210C")]
	private override void UnityEngine.UIElements.ITextSelection.set_tripleClickSelectsLine(bool value) { }

	[Address(RVA = "0x1B9CAF4", Offset = "0x1B9CAF4", Length = "0x6C")]
	[Token(Token = "0x60020A3")]
	private void UpdateTooltip() { }

	[Address(RVA = "0x1B9B524", Offset = "0x1B9B524", Length = "0x124")]
	[Token(Token = "0x60020A4")]
	private void UpdateVisibleText() { }

}

