namespace UnityEngine.UIElements;

[Token(Token = "0x20000ED")]
public abstract class TextInputBaseField : BaseField<TValueType>, IDelayedField
{
	[Token(Token = "0x20000EF")]
	private abstract class TextInputBase : VisualElement
	{
		[Token(Token = "0x40004AE")]
		public static readonly string verticalHorizontalVariantInnerTextElementUssClassName; //Field offset: 0x0
		[Token(Token = "0x40004A9")]
		public static readonly string innerComponentsModifierName; //Field offset: 0x0
		[Token(Token = "0x40004AA")]
		public static readonly string innerTextElementUssClassName; //Field offset: 0x0
		[Token(Token = "0x40004AB")]
		internal static readonly string innerTextElementWithScrollViewUssClassName; //Field offset: 0x0
		[Token(Token = "0x40004AC")]
		public static readonly string horizontalVariantInnerTextElementUssClassName; //Field offset: 0x0
		[Token(Token = "0x40004AD")]
		public static readonly string verticalVariantInnerTextElementUssClassName; //Field offset: 0x0
		[Token(Token = "0x40004AF")]
		public static readonly string innerScrollviewUssClassName; //Field offset: 0x0
		[Token(Token = "0x40004B0")]
		public static readonly string innerViewportUssClassName; //Field offset: 0x0
		[Token(Token = "0x40004B1")]
		public static readonly string innerContentContainerUssClassName; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40004B4")]
		private bool m_ScrollViewWasClamped; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40004B3")]
		internal Vector2 scrollOffset; //Field offset: 0x0
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40004B2")]
		private bool <isDragging>k__BackingField; //Field offset: 0x0
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40004A6")]
		private TextElement <textElement>k__BackingField; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40004A8")]
		internal VisualElement multilineContainer; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40004A7")]
		internal ScrollView scrollView; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40004B5")]
		private Vector2 lastCursorPos; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40004B6")]
		internal ScrollerVisibility verticalScrollerVisibility; //Field offset: 0x0

		[Token(Token = "0x17000131")]
		internal bool isDragging
		{
			[Address(RVA = "0x10644EC", Offset = "0x10644EC", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x6000775")]
			internal set { } //Length: 8
		}

		[Token(Token = "0x17000133")]
		internal string originalText
		{
			[Address(RVA = "0x1064580", Offset = "0x1064580", Length = "0x18")]
			[Token(Token = "0x6000778")]
			internal get { } //Length: 24
		}

		[Token(Token = "0x17000132")]
		public string text
		{
			[Address(RVA = "0x10644F4", Offset = "0x10644F4", Length = "0x20")]
			[Token(Token = "0x6000776")]
			 get { } //Length: 32
			[Address(RVA = "0x1064514", Offset = "0x1064514", Length = "0x6C")]
			[Token(Token = "0x6000777")]
			 set { } //Length: 108
		}

		[Token(Token = "0x17000130")]
		public ITextEdition textEdition
		{
			[Address(RVA = "0x10644D4", Offset = "0x10644D4", Length = "0x18")]
			[Token(Token = "0x6000774")]
			 get { } //Length: 24
		}

		[Token(Token = "0x1700012E")]
		internal TextElement textElement
		{
			[Address(RVA = "0x10638F8", Offset = "0x10638F8", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x6000770")]
			internal get { } //Length: 8
			[Address(RVA = "0x1063900", Offset = "0x1063900", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x6000771")]
			private set { } //Length: 8
		}

		[Token(Token = "0x1700012F")]
		public ITextSelection textSelection
		{
			[Address(RVA = "0x10644BC", Offset = "0x10644BC", Length = "0x18")]
			[Token(Token = "0x6000773")]
			 get { } //Length: 24
		}

		[Address(RVA = "0x1066DAC", Offset = "0x1066DAC", Length = "0x728")]
		[Token(Token = "0x600078D")]
		private static TextInputBase() { }

		[Address(RVA = "0x1063908", Offset = "0x1063908", Length = "0xBB4")]
		[Token(Token = "0x6000772")]
		internal TextInputBase() { }

		[Address(RVA = "0x10656D4", Offset = "0x10656D4", Length = "0xD8")]
		[Token(Token = "0x6000784")]
		internal override bool AcceptCharacter(char c) { }

		[Address(RVA = "0x1064580", Offset = "0x1064580", Length = "0x18")]
		[Token(Token = "0x6000778")]
		internal string get_originalText() { }

		[Address(RVA = "0x10644F4", Offset = "0x10644F4", Length = "0x20")]
		[Token(Token = "0x6000776")]
		public string get_text() { }

		[Address(RVA = "0x10644D4", Offset = "0x10644D4", Length = "0x18")]
		[Token(Token = "0x6000774")]
		public ITextEdition get_textEdition() { }

		[Address(RVA = "0x10638F8", Offset = "0x10638F8", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000770")]
		internal TextElement get_textElement() { }

		[Address(RVA = "0x10644BC", Offset = "0x10644BC", Length = "0x18")]
		[Token(Token = "0x6000773")]
		public ITextSelection get_textSelection() { }

		[Address(RVA = "0x1065544", Offset = "0x1065544", Length = "0x190")]
		[Token(Token = "0x6000783")]
		private string GetDefaultValueType() { }

		[Address(RVA = "0x1065CA0", Offset = "0x1065CA0", Length = "0x4B8")]
		[Token(Token = "0x6000787")]
		private Vector2 GetScrollOffset(float xOffset, float yOffset, float contentViewportWidth, bool isBackspace, bool widthChanged) { }

		[Address(RVA = "0x10648A8", Offset = "0x10648A8", Length = "0x18")]
		[Token(Token = "0x600077D")]
		private void MakeSureScrollViewDoesNotLeakEvents(ChangeEvent<Single> evt) { }

		[Address(RVA = "0x10646DC", Offset = "0x10646DC", Length = "0x1CC")]
		[Token(Token = "0x600077C")]
		internal void MoveFocusToCompositeRoot() { }

		[Address(RVA = "0x1065308", Offset = "0x1065308", Length = "0x23C")]
		[Token(Token = "0x6000782")]
		internal void OnInputCustomStyleResolved(CustomStyleResolvedEvent e) { }

		[Address(RVA = "0x1066804", Offset = "0x1066804", Length = "0x4A8")]
		[Token(Token = "0x600078B")]
		private void RemoveMultilineComponents() { }

		[Address(RVA = "0x1066698", Offset = "0x1066698", Length = "0x16C")]
		[Token(Token = "0x600078A")]
		private void RemoveSingleLineComponents() { }

		[Address(RVA = "0x10651D8", Offset = "0x10651D8", Length = "0x58")]
		[Token(Token = "0x6000780")]
		private void ScrollViewOnGeometryChangedEvent(GeometryChangedEvent e) { }

		[Address(RVA = "0x10644EC", Offset = "0x10644EC", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000775")]
		internal void set_isDragging(bool value) { }

		[Address(RVA = "0x1064514", Offset = "0x1064514", Length = "0x6C")]
		[Token(Token = "0x6000777")]
		public void set_text(string value) { }

		[Address(RVA = "0x1063900", Offset = "0x1063900", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000771")]
		private void set_textElement(TextElement value) { }

		[Address(RVA = "0x1064B20", Offset = "0x1064B20", Length = "0x6B8")]
		[Token(Token = "0x600077F")]
		internal void SetMultiline() { }

		[Address(RVA = "0x10664EC", Offset = "0x10664EC", Length = "0x1AC")]
		[Token(Token = "0x6000789")]
		private void SetMultilineContainerStyle() { }

		[Address(RVA = "0x1066158", Offset = "0x1066158", Length = "0x394")]
		[Token(Token = "0x6000788")]
		internal void SetScrollViewMode() { }

		[Address(RVA = "0x10648C0", Offset = "0x10648C0", Length = "0x260")]
		[Token(Token = "0x600077E")]
		internal void SetSingleLine() { }

		[Address(RVA = "0x1066CAC", Offset = "0x1066CAC", Length = "0x100")]
		[Token(Token = "0x600078C")]
		internal bool SetVerticalScrollerVisibility(ScrollerVisibility sv) { }

		[Address(RVA = "0x1064598", Offset = "0x1064598", Length = "0x34")]
		[Token(Token = "0x6000779")]
		protected override TValueType StringToValue(string str) { }

		[Address(RVA = "0x1065230", Offset = "0x1065230", Length = "0xD8")]
		[Token(Token = "0x6000781")]
		private void TextElementOnGeometryChangedEvent(GeometryChangedEvent e) { }

		[Address(RVA = "0x10657AC", Offset = "0x10657AC", Length = "0x14")]
		[Token(Token = "0x6000785")]
		internal void UpdateScrollOffset(bool isBackspace = false) { }

		[Address(RVA = "0x10657C0", Offset = "0x10657C0", Length = "0x4E0")]
		[Token(Token = "0x6000786")]
		internal void UpdateScrollOffset(bool isBackspace, bool widthChanged) { }

		[Address(RVA = "0x1064654", Offset = "0x1064654", Length = "0x88")]
		[Token(Token = "0x600077B")]
		internal void UpdateTextFromValue() { }

		[Address(RVA = "0x10645CC", Offset = "0x10645CC", Length = "0x88")]
		[Token(Token = "0x600077A")]
		internal void UpdateValueFromText() { }

	}

	[Obsolete("UxmlTraits is deprecated and will be removed. Use UxmlElementAttribute instead.", False)]
	[Token(Token = "0x20000EE")]
	internal class UxmlTraits : BaseFieldTraits<String, UxmlStringAttributeDescription>
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000496")]
		private UxmlIntAttributeDescription m_MaxLength; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000497")]
		private UxmlBoolAttributeDescription m_Password; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000498")]
		private UxmlStringAttributeDescription m_MaskCharacter; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000499")]
		private UxmlStringAttributeDescription m_PlaceholderText; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400049A")]
		private UxmlBoolAttributeDescription m_HidePlaceholderOnFocus; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400049B")]
		private UxmlBoolAttributeDescription m_IsReadOnly; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400049C")]
		private UxmlBoolAttributeDescription m_IsDelayed; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400049D")]
		private UxmlEnumAttributeDescription<ScrollerVisibility> m_VerticalScrollerVisibility; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400049E")]
		private UxmlBoolAttributeDescription m_SelectAllOnMouseUp; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400049F")]
		private UxmlBoolAttributeDescription m_SelectAllOnFocus; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40004A0")]
		private UxmlBoolAttributeDescription m_SelectWordByDoubleClick; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40004A1")]
		private UxmlBoolAttributeDescription m_SelectLineByTripleClick; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40004A2")]
		private UxmlBoolAttributeDescription m_EmojiFallbackSupport; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40004A3")]
		private UxmlBoolAttributeDescription m_HideMobileInput; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40004A4")]
		private UxmlEnumAttributeDescription<TouchScreenKeyboardType> m_KeyboardType; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40004A5")]
		private UxmlBoolAttributeDescription m_AutoCorrection; //Field offset: 0x0

		[Address(RVA = "0x1084D70", Offset = "0x1084D70", Length = "0x63C")]
		[Token(Token = "0x600076F")]
		public UxmlTraits() { }

		[Address(RVA = "0x1084638", Offset = "0x1084638", Length = "0x738")]
		[Token(Token = "0x600076E")]
		public virtual void Init(VisualElement ve, IUxmlAttributes bag, CreationContext cc) { }

	}

	[Token(Token = "0x4000474")]
	internal static readonly BindingId autoCorrectionProperty; //Field offset: 0x0
	[Token(Token = "0x4000493")]
	public static readonly string textInputUssName; //Field offset: 0x0
	[Token(Token = "0x4000492")]
	internal static readonly string multilineInputWithScrollViewUssClassName; //Field offset: 0x0
	[Token(Token = "0x4000491")]
	public static readonly string placeholderUssClassName; //Field offset: 0x0
	[Token(Token = "0x4000490")]
	public static readonly string multilineInputUssClassName; //Field offset: 0x0
	[Token(Token = "0x400048F")]
	public static readonly string singleLineInputUssClassName; //Field offset: 0x0
	[Token(Token = "0x400048E")]
	internal static readonly string multilineContainerClassName; //Field offset: 0x0
	[Token(Token = "0x400048D")]
	public static readonly string inputUssClassName; //Field offset: 0x0
	[Token(Token = "0x400048C")]
	public static readonly string labelUssClassName; //Field offset: 0x0
	[Token(Token = "0x400048B")]
	public static readonly string ussClassName; //Field offset: 0x0
	[Token(Token = "0x400048A")]
	private static CustomStyleProperty<Color> s_CursorColorProperty; //Field offset: 0x0
	[Token(Token = "0x4000489")]
	private static CustomStyleProperty<Color> s_SelectionColorProperty; //Field offset: 0x0
	[Token(Token = "0x4000488")]
	internal static readonly BindingId verticalScrollerVisibilityProperty; //Field offset: 0x0
	[Token(Token = "0x4000487")]
	internal static readonly BindingId maskCharProperty; //Field offset: 0x0
	[Token(Token = "0x4000486")]
	internal static readonly BindingId isDelayedProperty; //Field offset: 0x0
	[Token(Token = "0x4000485")]
	internal static readonly BindingId emojiFallbackSupportProperty; //Field offset: 0x0
	[Token(Token = "0x4000484")]
	internal static readonly BindingId tripleClickSelectsLineProperty; //Field offset: 0x0
	[Token(Token = "0x4000483")]
	internal static readonly BindingId doubleClickSelectsWordProperty; //Field offset: 0x0
	[Token(Token = "0x4000475")]
	internal static readonly BindingId hideMobileInputProperty; //Field offset: 0x0
	[Token(Token = "0x4000476")]
	internal static readonly BindingId hidePlaceholderOnFocusProperty; //Field offset: 0x0
	[Token(Token = "0x4000477")]
	internal static readonly BindingId keyboardTypeProperty; //Field offset: 0x0
	[Token(Token = "0x4000478")]
	internal static readonly BindingId isReadOnlyProperty; //Field offset: 0x0
	[Token(Token = "0x4000479")]
	internal static readonly BindingId isPasswordFieldProperty; //Field offset: 0x0
	[Token(Token = "0x400047A")]
	internal static readonly BindingId textSelectionProperty; //Field offset: 0x0
	[Token(Token = "0x400047B")]
	internal static readonly BindingId textEditionProperty; //Field offset: 0x0
	[Token(Token = "0x400047D")]
	internal static readonly BindingId cursorIndexProperty; //Field offset: 0x0
	[Token(Token = "0x400047E")]
	internal static readonly BindingId cursorPositionProperty; //Field offset: 0x0
	[Token(Token = "0x400047F")]
	internal static readonly BindingId selectIndexProperty; //Field offset: 0x0
	[Token(Token = "0x4000480")]
	internal static readonly BindingId selectAllOnFocusProperty; //Field offset: 0x0
	[Token(Token = "0x4000481")]
	internal static readonly BindingId selectAllOnMouseUpProperty; //Field offset: 0x0
	[Token(Token = "0x4000482")]
	internal static readonly BindingId maxLengthProperty; //Field offset: 0x0
	[Token(Token = "0x400047C")]
	internal static readonly BindingId placeholderTextProperty; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000494")]
	private TextInputBase<TValueType> m_TextInputBase; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000495")]
	internal bool m_UpdateTextFromValue; //Field offset: 0x0

	[CreateProperty]
	[Token(Token = "0x1700011D")]
	public bool autoCorrection
	{
		[Address(RVA = "0x10685CC", Offset = "0x10685CC", Length = "0xBC")]
		[Token(Token = "0x6000743")]
		 get { } //Length: 188
		[Address(RVA = "0x1068688", Offset = "0x1068688", Length = "0x1BC")]
		[Token(Token = "0x6000744")]
		 set { } //Length: 444
	}

	[Token(Token = "0x1700012D")]
	virtual bool canSwitchToMixedValue
	{
		[Address(RVA = "0x106B0AC", Offset = "0x106B0AC", Length = "0x54")]
		[Token(Token = "0x6000766")]
		 get { } //Length: 84
	}

	[CreateProperty]
	[Token(Token = "0x17000123")]
	public int cursorIndex
	{
		[Address(RVA = "0x10695D0", Offset = "0x10695D0", Length = "0xBC")]
		[Token(Token = "0x600074F")]
		 get { } //Length: 188
		[Address(RVA = "0x106968C", Offset = "0x106968C", Length = "0x1B8")]
		[Token(Token = "0x6000750")]
		 set { } //Length: 440
	}

	[CreateProperty(ReadOnly = True)]
	[Token(Token = "0x17000124")]
	public Vector2 cursorPosition
	{
		[Address(RVA = "0x1069844", Offset = "0x1069844", Length = "0xBC")]
		[Token(Token = "0x6000751")]
		 get { } //Length: 188
	}

	[CreateProperty]
	[Token(Token = "0x17000128")]
	public bool doubleClickSelectsWord
	{
		[Address(RVA = "0x106A06C", Offset = "0x106A06C", Length = "0xBC")]
		[Token(Token = "0x6000758")]
		 get { } //Length: 188
		[Address(RVA = "0x106A128", Offset = "0x106A128", Length = "0x1C0")]
		[Token(Token = "0x6000759")]
		 set { } //Length: 448
	}

	[CreateProperty]
	[Token(Token = "0x1700012B")]
	public bool emojiFallbackSupport
	{
		[Address(RVA = "0x106A5E0", Offset = "0x106A5E0", Length = "0x3C")]
		[Token(Token = "0x600075E")]
		 get { } //Length: 60
		[Address(RVA = "0x106A61C", Offset = "0x106A61C", Length = "0x13C")]
		[Token(Token = "0x600075F")]
		 set { } //Length: 316
	}

	[CreateProperty]
	[Token(Token = "0x1700011E")]
	public bool hideMobileInput
	{
		[Address(RVA = "0x1068844", Offset = "0x1068844", Length = "0xBC")]
		[Token(Token = "0x6000745")]
		 get { } //Length: 188
		[Address(RVA = "0x1068900", Offset = "0x1068900", Length = "0x1C0")]
		[Token(Token = "0x6000746")]
		 set { } //Length: 448
	}

	[CreateProperty]
	[Token(Token = "0x17000116")]
	internal bool hidePlaceholderOnFocus
	{
		[Address(RVA = "0x106782C", Offset = "0x106782C", Length = "0xBC")]
		[Token(Token = "0x6000737")]
		internal get { } //Length: 188
		[Address(RVA = "0x10678E8", Offset = "0x10678E8", Length = "0x1C0")]
		[Token(Token = "0x6000738")]
		internal set { } //Length: 448
	}

	[CreateProperty]
	[Token(Token = "0x17000121")]
	public override bool isDelayed
	{
		[Address(RVA = "0x10690DC", Offset = "0x10690DC", Length = "0xBC")]
		[Token(Token = "0x600074B")]
		 get { } //Length: 188
		[Address(RVA = "0x1069198", Offset = "0x1069198", Length = "0x1C0")]
		[Token(Token = "0x600074C")]
		 set { } //Length: 448
	}

	[CreateProperty]
	[Token(Token = "0x1700011C")]
	public bool isPasswordField
	{
		[Address(RVA = "0x1068320", Offset = "0x1068320", Length = "0xBC")]
		[Token(Token = "0x6000741")]
		 get { } //Length: 188
		[Address(RVA = "0x10683DC", Offset = "0x10683DC", Length = "0x1F0")]
		[Token(Token = "0x6000742")]
		 set { } //Length: 496
	}

	[CreateProperty]
	[Token(Token = "0x1700011B")]
	public bool isReadOnly
	{
		[Address(RVA = "0x10680A4", Offset = "0x10680A4", Length = "0xBC")]
		[Token(Token = "0x600073F")]
		 get { } //Length: 188
		[Address(RVA = "0x1068160", Offset = "0x1068160", Length = "0x1C0")]
		[Token(Token = "0x6000740")]
		 set { } //Length: 448
	}

	[CreateProperty]
	[Token(Token = "0x1700011F")]
	public TouchScreenKeyboardType keyboardType
	{
		[Address(RVA = "0x1068AC0", Offset = "0x1068AC0", Length = "0xBC")]
		[Token(Token = "0x6000747")]
		 get { } //Length: 188
		[Address(RVA = "0x1068B7C", Offset = "0x1068B7C", Length = "0x1B8")]
		[Token(Token = "0x6000748")]
		 set { } //Length: 440
	}

	[CreateProperty]
	[Token(Token = "0x17000122")]
	public char maskChar
	{
		[Address(RVA = "0x1069358", Offset = "0x1069358", Length = "0xBC")]
		[Token(Token = "0x600074D")]
		 get { } //Length: 188
		[Address(RVA = "0x1069414", Offset = "0x1069414", Length = "0x1BC")]
		[Token(Token = "0x600074E")]
		 set { } //Length: 444
	}

	[CreateProperty]
	[Token(Token = "0x17000120")]
	public int maxLength
	{
		[Address(RVA = "0x1068D34", Offset = "0x1068D34", Length = "0xBC")]
		[Token(Token = "0x6000749")]
		 get { } //Length: 188
		[Address(RVA = "0x1068DF0", Offset = "0x1068DF0", Length = "0x2EC")]
		[Token(Token = "0x600074A")]
		 set { } //Length: 748
	}

	[Token(Token = "0x1700011A")]
	protected Action<Boolean> onIsReadOnlyChanged
	{
		[Address(RVA = "0x1068028", Offset = "0x1068028", Length = "0x3C")]
		[Token(Token = "0x600073D")]
		 get { } //Length: 60
		[Address(RVA = "0x1068064", Offset = "0x1068064", Length = "0x40")]
		[Token(Token = "0x600073E")]
		 set { } //Length: 64
	}

	[Token(Token = "0x17000113")]
	internal bool password
	{
		[Address(RVA = "0x10674D4", Offset = "0x10674D4", Length = "0xCC")]
		[Token(Token = "0x6000733")]
		internal set { } //Length: 204
	}

	[CreateProperty]
	[Token(Token = "0x17000115")]
	internal string placeholderText
	{
		[Address(RVA = "0x10675B0", Offset = "0x10675B0", Length = "0xBC")]
		[Token(Token = "0x6000735")]
		internal get { } //Length: 188
		[Address(RVA = "0x106766C", Offset = "0x106766C", Length = "0x1C0")]
		[Token(Token = "0x6000736")]
		[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
		internal set { } //Length: 448
	}

	[Token(Token = "0x17000114")]
	internal bool readOnly
	{
		[Address(RVA = "0x10675A0", Offset = "0x10675A0", Length = "0x10")]
		[Token(Token = "0x6000734")]
		internal set { } //Length: 16
	}

	[CreateProperty]
	[Token(Token = "0x17000126")]
	public bool selectAllOnFocus
	{
		[Address(RVA = "0x1069B74", Offset = "0x1069B74", Length = "0xBC")]
		[Token(Token = "0x6000754")]
		 get { } //Length: 188
		[Address(RVA = "0x1069C30", Offset = "0x1069C30", Length = "0x1C0")]
		[Token(Token = "0x6000755")]
		 set { } //Length: 448
	}

	[CreateProperty]
	[Token(Token = "0x17000127")]
	public bool selectAllOnMouseUp
	{
		[Address(RVA = "0x1069DF0", Offset = "0x1069DF0", Length = "0xBC")]
		[Token(Token = "0x6000756")]
		 get { } //Length: 188
		[Address(RVA = "0x1069EAC", Offset = "0x1069EAC", Length = "0x1C0")]
		[Token(Token = "0x6000757")]
		 set { } //Length: 448
	}

	[CreateProperty]
	[Token(Token = "0x17000125")]
	public int selectIndex
	{
		[Address(RVA = "0x1069900", Offset = "0x1069900", Length = "0xBC")]
		[Token(Token = "0x6000752")]
		 get { } //Length: 188
		[Address(RVA = "0x10699BC", Offset = "0x10699BC", Length = "0x1B8")]
		[Token(Token = "0x6000753")]
		 set { } //Length: 440
	}

	[Token(Token = "0x1700012A")]
	public private string text
	{
		[Address(RVA = "0x106A564", Offset = "0x106A564", Length = "0x44")]
		[Token(Token = "0x600075C")]
		 get { } //Length: 68
		[Address(RVA = "0x106A5A8", Offset = "0x106A5A8", Length = "0x38")]
		[Token(Token = "0x600075D")]
		[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
		private set { } //Length: 56
	}

	[CreateProperty(ReadOnly = True)]
	[Token(Token = "0x17000119")]
	public ITextEdition textEdition
	{
		[Address(RVA = "0x1067FEC", Offset = "0x1067FEC", Length = "0x3C")]
		[Token(Token = "0x600073C")]
		 get { } //Length: 60
	}

	[Token(Token = "0x17000117")]
	protected private TextInputBase<TValueType> textInputBase
	{
		[Address(RVA = "0x1067F88", Offset = "0x1067F88", Length = "0x28")]
		[Token(Token = "0x600073A")]
		private get { } //Length: 40
	}

	[CreateProperty(ReadOnly = True)]
	[Token(Token = "0x17000118")]
	public ITextSelection textSelection
	{
		[Address(RVA = "0x1067FB0", Offset = "0x1067FB0", Length = "0x3C")]
		[Token(Token = "0x600073B")]
		 get { } //Length: 60
	}

	[CreateProperty]
	[Token(Token = "0x17000129")]
	public bool tripleClickSelectsLine
	{
		[Address(RVA = "0x106A2E8", Offset = "0x106A2E8", Length = "0xBC")]
		[Token(Token = "0x600075A")]
		 get { } //Length: 188
		[Address(RVA = "0x106A3A4", Offset = "0x106A3A4", Length = "0x1C0")]
		[Token(Token = "0x600075B")]
		 set { } //Length: 448
	}

	[CreateProperty]
	[Token(Token = "0x1700012C")]
	public ScrollerVisibility verticalScrollerVisibility
	{
		[Address(RVA = "0x106A758", Offset = "0x106A758", Length = "0x40")]
		[Token(Token = "0x6000760")]
		 get { } //Length: 64
		[Address(RVA = "0x106A798", Offset = "0x106A798", Length = "0x104")]
		[Token(Token = "0x6000761")]
		 set { } //Length: 260
	}

	[Address(RVA = "0x106B86C", Offset = "0x106B86C", Length = "0x1380")]
	[Token(Token = "0x600076D")]
	private static TextInputBaseField`1() { }

	[Address(RVA = "0x1067AA8", Offset = "0x1067AA8", Length = "0x4E0")]
	[Token(Token = "0x6000739")]
	protected TextInputBaseField`1(string label, int maxLength, char maskChar, TextInputBase<TValueType> textInputBase) { }

	[Address(RVA = "0x10685CC", Offset = "0x10685CC", Length = "0xBC")]
	[Token(Token = "0x6000743")]
	public bool get_autoCorrection() { }

	[Address(RVA = "0x106B0AC", Offset = "0x106B0AC", Length = "0x54")]
	[Token(Token = "0x6000766")]
	virtual bool get_canSwitchToMixedValue() { }

	[Address(RVA = "0x10695D0", Offset = "0x10695D0", Length = "0xBC")]
	[Token(Token = "0x600074F")]
	public int get_cursorIndex() { }

	[Address(RVA = "0x1069844", Offset = "0x1069844", Length = "0xBC")]
	[Token(Token = "0x6000751")]
	public Vector2 get_cursorPosition() { }

	[Address(RVA = "0x106A06C", Offset = "0x106A06C", Length = "0xBC")]
	[Token(Token = "0x6000758")]
	public bool get_doubleClickSelectsWord() { }

	[Address(RVA = "0x106A5E0", Offset = "0x106A5E0", Length = "0x3C")]
	[Token(Token = "0x600075E")]
	public bool get_emojiFallbackSupport() { }

	[Address(RVA = "0x1068844", Offset = "0x1068844", Length = "0xBC")]
	[Token(Token = "0x6000745")]
	public bool get_hideMobileInput() { }

	[Address(RVA = "0x106782C", Offset = "0x106782C", Length = "0xBC")]
	[Token(Token = "0x6000737")]
	internal bool get_hidePlaceholderOnFocus() { }

	[Address(RVA = "0x10690DC", Offset = "0x10690DC", Length = "0xBC")]
	[Token(Token = "0x600074B")]
	public override bool get_isDelayed() { }

	[Address(RVA = "0x1068320", Offset = "0x1068320", Length = "0xBC")]
	[Token(Token = "0x6000741")]
	public bool get_isPasswordField() { }

	[Address(RVA = "0x10680A4", Offset = "0x10680A4", Length = "0xBC")]
	[Token(Token = "0x600073F")]
	public bool get_isReadOnly() { }

	[Address(RVA = "0x1068AC0", Offset = "0x1068AC0", Length = "0xBC")]
	[Token(Token = "0x6000747")]
	public TouchScreenKeyboardType get_keyboardType() { }

	[Address(RVA = "0x1069358", Offset = "0x1069358", Length = "0xBC")]
	[Token(Token = "0x600074D")]
	public char get_maskChar() { }

	[Address(RVA = "0x1068D34", Offset = "0x1068D34", Length = "0xBC")]
	[Token(Token = "0x6000749")]
	public int get_maxLength() { }

	[Address(RVA = "0x1068028", Offset = "0x1068028", Length = "0x3C")]
	[Token(Token = "0x600073D")]
	protected Action<Boolean> get_onIsReadOnlyChanged() { }

	[Address(RVA = "0x10675B0", Offset = "0x10675B0", Length = "0xBC")]
	[Token(Token = "0x6000735")]
	internal string get_placeholderText() { }

	[Address(RVA = "0x1069B74", Offset = "0x1069B74", Length = "0xBC")]
	[Token(Token = "0x6000754")]
	public bool get_selectAllOnFocus() { }

	[Address(RVA = "0x1069DF0", Offset = "0x1069DF0", Length = "0xBC")]
	[Token(Token = "0x6000756")]
	public bool get_selectAllOnMouseUp() { }

	[Address(RVA = "0x1069900", Offset = "0x1069900", Length = "0xBC")]
	[Token(Token = "0x6000752")]
	public int get_selectIndex() { }

	[Address(RVA = "0x106A564", Offset = "0x106A564", Length = "0x44")]
	[Token(Token = "0x600075C")]
	public string get_text() { }

	[Address(RVA = "0x1067FEC", Offset = "0x1067FEC", Length = "0x3C")]
	[Token(Token = "0x600073C")]
	public ITextEdition get_textEdition() { }

	[Address(RVA = "0x1067F88", Offset = "0x1067F88", Length = "0x28")]
	[Token(Token = "0x600073A")]
	protected private TextInputBase<TValueType> get_textInputBase() { }

	[Address(RVA = "0x1067FB0", Offset = "0x1067FB0", Length = "0x3C")]
	[Token(Token = "0x600073B")]
	public ITextSelection get_textSelection() { }

	[Address(RVA = "0x106A2E8", Offset = "0x106A2E8", Length = "0xBC")]
	[Token(Token = "0x600075A")]
	public bool get_tripleClickSelectsLine() { }

	[Address(RVA = "0x106A758", Offset = "0x106A758", Length = "0x40")]
	[Token(Token = "0x6000760")]
	public ScrollerVisibility get_verticalScrollerVisibility() { }

	[Address(RVA = "0x106A89C", Offset = "0x106A89C", Length = "0x5E8")]
	[EventInterest(new IL2CPP_TYPE_IL2CPP_TYPE_INDEX[] {typeof(NavigationSubmitEvent), typeof(FocusInEvent), typeof(FocusEvent), typeof(FocusOutEvent), typeof(BlurEvent)})]
	[Token(Token = "0x6000762")]
	protected virtual void HandleEventBubbleUp(EventBase evt) { }

	[Address(RVA = "0x106B81C", Offset = "0x106B81C", Length = "0x50")]
	[Token(Token = "0x600076C")]
	private void OnFieldCustomStyleResolved(CustomStyleResolvedEvent e) { }

	[Address(RVA = "0x106B450", Offset = "0x106B450", Length = "0x188")]
	[Token(Token = "0x6000768")]
	internal void OnPlaceholderChanged() { }

	[Address(RVA = "0x1068688", Offset = "0x1068688", Length = "0x1BC")]
	[Token(Token = "0x6000744")]
	public void set_autoCorrection(bool value) { }

	[Address(RVA = "0x106968C", Offset = "0x106968C", Length = "0x1B8")]
	[Token(Token = "0x6000750")]
	public void set_cursorIndex(int value) { }

	[Address(RVA = "0x106A128", Offset = "0x106A128", Length = "0x1C0")]
	[Token(Token = "0x6000759")]
	public void set_doubleClickSelectsWord(bool value) { }

	[Address(RVA = "0x106A61C", Offset = "0x106A61C", Length = "0x13C")]
	[Token(Token = "0x600075F")]
	public void set_emojiFallbackSupport(bool value) { }

	[Address(RVA = "0x1068900", Offset = "0x1068900", Length = "0x1C0")]
	[Token(Token = "0x6000746")]
	public void set_hideMobileInput(bool value) { }

	[Address(RVA = "0x10678E8", Offset = "0x10678E8", Length = "0x1C0")]
	[Token(Token = "0x6000738")]
	internal void set_hidePlaceholderOnFocus(bool value) { }

	[Address(RVA = "0x1069198", Offset = "0x1069198", Length = "0x1C0")]
	[Token(Token = "0x600074C")]
	public void set_isDelayed(bool value) { }

	[Address(RVA = "0x10683DC", Offset = "0x10683DC", Length = "0x1F0")]
	[Token(Token = "0x6000742")]
	public void set_isPasswordField(bool value) { }

	[Address(RVA = "0x1068160", Offset = "0x1068160", Length = "0x1C0")]
	[Token(Token = "0x6000740")]
	public void set_isReadOnly(bool value) { }

	[Address(RVA = "0x1068B7C", Offset = "0x1068B7C", Length = "0x1B8")]
	[Token(Token = "0x6000748")]
	public void set_keyboardType(TouchScreenKeyboardType value) { }

	[Address(RVA = "0x1069414", Offset = "0x1069414", Length = "0x1BC")]
	[Token(Token = "0x600074E")]
	public void set_maskChar(char value) { }

	[Address(RVA = "0x1068DF0", Offset = "0x1068DF0", Length = "0x2EC")]
	[Token(Token = "0x600074A")]
	public void set_maxLength(int value) { }

	[Address(RVA = "0x1068064", Offset = "0x1068064", Length = "0x40")]
	[Token(Token = "0x600073E")]
	protected void set_onIsReadOnlyChanged(Action<Boolean> value) { }

	[Address(RVA = "0x10674D4", Offset = "0x10674D4", Length = "0xCC")]
	[Token(Token = "0x6000733")]
	internal void set_password(bool value) { }

	[Address(RVA = "0x106766C", Offset = "0x106766C", Length = "0x1C0")]
	[Token(Token = "0x6000736")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal void set_placeholderText(string value) { }

	[Address(RVA = "0x10675A0", Offset = "0x10675A0", Length = "0x10")]
	[Token(Token = "0x6000734")]
	internal void set_readOnly(bool value) { }

	[Address(RVA = "0x1069C30", Offset = "0x1069C30", Length = "0x1C0")]
	[Token(Token = "0x6000755")]
	public void set_selectAllOnFocus(bool value) { }

	[Address(RVA = "0x1069EAC", Offset = "0x1069EAC", Length = "0x1C0")]
	[Token(Token = "0x6000757")]
	public void set_selectAllOnMouseUp(bool value) { }

	[Address(RVA = "0x10699BC", Offset = "0x10699BC", Length = "0x1B8")]
	[Token(Token = "0x6000753")]
	public void set_selectIndex(int value) { }

	[Address(RVA = "0x106A5A8", Offset = "0x106A5A8", Length = "0x38")]
	[Token(Token = "0x600075D")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	protected private void set_text(string value) { }

	[Address(RVA = "0x106A3A4", Offset = "0x106A3A4", Length = "0x1C0")]
	[Token(Token = "0x600075B")]
	public void set_tripleClickSelectsLine(bool value) { }

	[Address(RVA = "0x106A798", Offset = "0x106A798", Length = "0x104")]
	[Token(Token = "0x6000761")]
	public void set_verticalScrollerVisibility(ScrollerVisibility value) { }

	[Address(RVA = "0x106AE84", Offset = "0x106AE84", Length = "0x228")]
	[Token(Token = "0x6000763")]
	public virtual void SetValueWithoutNotify(TValueType newValue) { }

	[Token(Token = "0x6000765")]
	protected abstract TValueType StringToValue(string str) { }

	[Address(RVA = "0x106B100", Offset = "0x106B100", Length = "0x350")]
	[Token(Token = "0x6000767")]
	protected virtual void UpdateMixedValueContent() { }

	[Address(RVA = "0x106B5D8", Offset = "0x106B5D8", Length = "0x16C")]
	[Token(Token = "0x6000769")]
	internal void UpdatePlaceholderClassList(ChangeEvent<TValueType> evt = null) { }

	[Address(RVA = "0x106B818", Offset = "0x106B818", Length = "0x4")]
	[Token(Token = "0x600076B")]
	internal override void UpdateTextFromValue() { }

	[Address(RVA = "0x106B744", Offset = "0x106B744", Length = "0xD4")]
	[Token(Token = "0x600076A")]
	internal override void UpdateValueFromText() { }

	[Token(Token = "0x6000764")]
	protected abstract string ValueToString(TValueType value) { }

}

