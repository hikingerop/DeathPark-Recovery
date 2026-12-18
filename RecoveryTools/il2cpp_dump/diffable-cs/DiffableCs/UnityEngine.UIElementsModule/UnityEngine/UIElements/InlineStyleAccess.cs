namespace UnityEngine.UIElements;

[Token(Token = "0x20002DC")]
internal class InlineStyleAccess : StyleValueCollection, IStyle
{
	[Token(Token = "0x20002DD")]
	public struct InlineRule
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000B8D")]
		public StyleSheet sheet; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000B8E")]
		public StyleRule rule; //Field offset: 0x8
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000B8F")]
		public StylePropertyId[] propertyIds; //Field offset: 0x10

	}

	[Token(Token = "0x4000B7B")]
	private static StylePropertyReader s_StylePropertyReader; //Field offset: 0x0
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000B7C")]
	private List<StyleValueManaged> m_ValuesManaged; //Field offset: 0x18
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000B7D")]
	private VisualElement <ve>k__BackingField; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000B7E")]
	private bool m_HasInlineCursor; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000B7F")]
	private StyleCursor m_InlineCursor; //Field offset: 0x30
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4000B80")]
	private bool m_HasInlineTextShadow; //Field offset: 0x50
	[FieldOffset(Offset = "0x54")]
	[Token(Token = "0x4000B81")]
	private StyleTextShadow m_InlineTextShadow; //Field offset: 0x54
	[FieldOffset(Offset = "0x74")]
	[Token(Token = "0x4000B82")]
	private bool m_HasInlineTransformOrigin; //Field offset: 0x74
	[FieldOffset(Offset = "0x78")]
	[Token(Token = "0x4000B83")]
	private StyleTransformOrigin m_InlineTransformOrigin; //Field offset: 0x78
	[FieldOffset(Offset = "0x90")]
	[Token(Token = "0x4000B84")]
	private bool m_HasInlineTranslate; //Field offset: 0x90
	[FieldOffset(Offset = "0x94")]
	[Token(Token = "0x4000B85")]
	private StyleTranslate m_InlineTranslateOperation; //Field offset: 0x94
	[FieldOffset(Offset = "0xB0")]
	[Token(Token = "0x4000B86")]
	private bool m_HasInlineRotate; //Field offset: 0xB0
	[FieldOffset(Offset = "0xB4")]
	[Token(Token = "0x4000B87")]
	private StyleRotate m_InlineRotateOperation; //Field offset: 0xB4
	[FieldOffset(Offset = "0xD0")]
	[Token(Token = "0x4000B88")]
	private bool m_HasInlineScale; //Field offset: 0xD0
	[FieldOffset(Offset = "0xD4")]
	[Token(Token = "0x4000B89")]
	private StyleScale m_InlineScale; //Field offset: 0xD4
	[FieldOffset(Offset = "0xE8")]
	[Token(Token = "0x4000B8A")]
	private bool m_HasInlineBackgroundSize; //Field offset: 0xE8
	[FieldOffset(Offset = "0xEC")]
	[Token(Token = "0x4000B8B")]
	public StyleBackgroundSize m_InlineBackgroundSize; //Field offset: 0xEC
	[FieldOffset(Offset = "0x108")]
	[Token(Token = "0x4000B8C")]
	private InlineRule m_InlineRule; //Field offset: 0x108

	[Token(Token = "0x170004BE")]
	private override StyleEnum<Align> UnityEngine.UIElements.IStyle.alignContent
	{
		[Address(RVA = "0x1CCCD2C", Offset = "0x1CCCD2C", Length = "0x9C")]
		[Token(Token = "0x6001551")]
		private get { } //Length: 156
		[Address(RVA = "0x1CCCDC8", Offset = "0x1CCCDC8", Length = "0xC0")]
		[Token(Token = "0x6001552")]
		private set { } //Length: 192
	}

	[Token(Token = "0x170004BF")]
	private override StyleEnum<Align> UnityEngine.UIElements.IStyle.alignItems
	{
		[Address(RVA = "0x1CCCE88", Offset = "0x1CCCE88", Length = "0xA0")]
		[Token(Token = "0x6001553")]
		private get { } //Length: 160
		[Address(RVA = "0x1CCCF28", Offset = "0x1CCCF28", Length = "0xC4")]
		[Token(Token = "0x6001554")]
		private set { } //Length: 196
	}

	[Token(Token = "0x170004C0")]
	private override StyleEnum<Align> UnityEngine.UIElements.IStyle.alignSelf
	{
		[Address(RVA = "0x1CCCFEC", Offset = "0x1CCCFEC", Length = "0x9C")]
		[Token(Token = "0x6001555")]
		private get { } //Length: 156
		[Address(RVA = "0x1CCD088", Offset = "0x1CCD088", Length = "0xC0")]
		[Token(Token = "0x6001556")]
		private set { } //Length: 192
	}

	[Token(Token = "0x170004C1")]
	private override StyleColor UnityEngine.UIElements.IStyle.backgroundColor
	{
		[Address(RVA = "0x1CCD148", Offset = "0x1CCD148", Length = "0x38")]
		[Token(Token = "0x6001557")]
		private get { } //Length: 56
		[Address(RVA = "0x1CCD180", Offset = "0x1CCD180", Length = "0x50")]
		[Token(Token = "0x6001558")]
		private set { } //Length: 80
	}

	[Token(Token = "0x170004C2")]
	private override StyleBackground UnityEngine.UIElements.IStyle.backgroundImage
	{
		[Address(RVA = "0x1CCD35C", Offset = "0x1CCD35C", Length = "0x40")]
		[Token(Token = "0x6001559")]
		private get { } //Length: 64
		[Address(RVA = "0x1CCD39C", Offset = "0x1CCD39C", Length = "0x54")]
		[Token(Token = "0x600155A")]
		private set { } //Length: 84
	}

	[Token(Token = "0x170004C3")]
	private override StyleBackgroundPosition UnityEngine.UIElements.IStyle.backgroundPositionX
	{
		[Address(RVA = "0x1CCD908", Offset = "0x1CCD908", Length = "0x10")]
		[Token(Token = "0x600155B")]
		private get { } //Length: 16
		[Address(RVA = "0x1CCD918", Offset = "0x1CCD918", Length = "0x44")]
		[Token(Token = "0x600155C")]
		private set { } //Length: 68
	}

	[Token(Token = "0x170004C4")]
	private override StyleBackgroundPosition UnityEngine.UIElements.IStyle.backgroundPositionY
	{
		[Address(RVA = "0x1CCDAB8", Offset = "0x1CCDAB8", Length = "0x10")]
		[Token(Token = "0x600155D")]
		private get { } //Length: 16
		[Address(RVA = "0x1CCDAC8", Offset = "0x1CCDAC8", Length = "0x44")]
		[Token(Token = "0x600155E")]
		private set { } //Length: 68
	}

	[Token(Token = "0x170004C5")]
	private override StyleBackgroundRepeat UnityEngine.UIElements.IStyle.backgroundRepeat
	{
		[Address(RVA = "0x1CCDB0C", Offset = "0x1CCDB0C", Length = "0x20")]
		[Token(Token = "0x600155F")]
		private get { } //Length: 32
		[Address(RVA = "0x1CCDB2C", Offset = "0x1CCDB2C", Length = "0x48")]
		[Token(Token = "0x6001560")]
		private set { } //Length: 72
	}

	[Token(Token = "0x1700050E")]
	private override StyleBackgroundSize UnityEngine.UIElements.IStyle.backgroundSize
	{
		[Address(RVA = "0x1CD2F38", Offset = "0x1CD2F38", Length = "0x5C")]
		[Token(Token = "0x60015F6")]
		private get { } //Length: 92
		[Address(RVA = "0x1CD2FB8", Offset = "0x1CD2FB8", Length = "0x4C")]
		[Token(Token = "0x60015F7")]
		private set { } //Length: 76
	}

	[Token(Token = "0x170004C6")]
	private override StyleColor UnityEngine.UIElements.IStyle.borderBottomColor
	{
		[Address(RVA = "0x1CCDCC4", Offset = "0x1CCDCC4", Length = "0x3C")]
		[Token(Token = "0x6001561")]
		private get { } //Length: 60
		[Address(RVA = "0x1CCDD00", Offset = "0x1CCDD00", Length = "0x54")]
		[Token(Token = "0x6001562")]
		private set { } //Length: 84
	}

	[Token(Token = "0x170004C7")]
	private override StyleLength UnityEngine.UIElements.IStyle.borderBottomLeftRadius
	{
		[Address(RVA = "0x1CCDD54", Offset = "0x1CCDD54", Length = "0x1C")]
		[Token(Token = "0x6001563")]
		private get { } //Length: 28
		[Address(RVA = "0x1CCDD70", Offset = "0x1CCDD70", Length = "0x44")]
		[Token(Token = "0x6001564")]
		private set { } //Length: 68
	}

	[Token(Token = "0x170004C8")]
	private override StyleLength UnityEngine.UIElements.IStyle.borderBottomRightRadius
	{
		[Address(RVA = "0x1CCDF20", Offset = "0x1CCDF20", Length = "0x20")]
		[Token(Token = "0x6001565")]
		private get { } //Length: 32
		[Address(RVA = "0x1CCDF40", Offset = "0x1CCDF40", Length = "0x48")]
		[Token(Token = "0x6001566")]
		private set { } //Length: 72
	}

	[Token(Token = "0x170004C9")]
	private override StyleFloat UnityEngine.UIElements.IStyle.borderBottomWidth
	{
		[Address(RVA = "0x1CCDF88", Offset = "0x1CCDF88", Length = "0x10")]
		[Token(Token = "0x6001567")]
		private get { } //Length: 16
		[Address(RVA = "0x1CCDF98", Offset = "0x1CCDF98", Length = "0x7C")]
		[Token(Token = "0x6001568")]
		private set { } //Length: 124
	}

	[Token(Token = "0x170004CA")]
	private override StyleColor UnityEngine.UIElements.IStyle.borderLeftColor
	{
		[Address(RVA = "0x1CCE15C", Offset = "0x1CCE15C", Length = "0x3C")]
		[Token(Token = "0x6001569")]
		private get { } //Length: 60
		[Address(RVA = "0x1CCE198", Offset = "0x1CCE198", Length = "0x54")]
		[Token(Token = "0x600156A")]
		private set { } //Length: 84
	}

	[Token(Token = "0x170004CB")]
	private override StyleFloat UnityEngine.UIElements.IStyle.borderLeftWidth
	{
		[Address(RVA = "0x1CCE1EC", Offset = "0x1CCE1EC", Length = "0x10")]
		[Token(Token = "0x600156B")]
		private get { } //Length: 16
		[Address(RVA = "0x1CCE1FC", Offset = "0x1CCE1FC", Length = "0x7C")]
		[Token(Token = "0x600156C")]
		private set { } //Length: 124
	}

	[Token(Token = "0x170004CC")]
	private override StyleColor UnityEngine.UIElements.IStyle.borderRightColor
	{
		[Address(RVA = "0x1CCE278", Offset = "0x1CCE278", Length = "0x3C")]
		[Token(Token = "0x600156D")]
		private get { } //Length: 60
		[Address(RVA = "0x1CCE2B4", Offset = "0x1CCE2B4", Length = "0x54")]
		[Token(Token = "0x600156E")]
		private set { } //Length: 84
	}

	[Token(Token = "0x170004CD")]
	private override StyleFloat UnityEngine.UIElements.IStyle.borderRightWidth
	{
		[Address(RVA = "0x1CCE308", Offset = "0x1CCE308", Length = "0x10")]
		[Token(Token = "0x600156F")]
		private get { } //Length: 16
		[Address(RVA = "0x1CCE318", Offset = "0x1CCE318", Length = "0x7C")]
		[Token(Token = "0x6001570")]
		private set { } //Length: 124
	}

	[Token(Token = "0x170004CE")]
	private override StyleColor UnityEngine.UIElements.IStyle.borderTopColor
	{
		[Address(RVA = "0x1CCE394", Offset = "0x1CCE394", Length = "0x3C")]
		[Token(Token = "0x6001571")]
		private get { } //Length: 60
		[Address(RVA = "0x1CCE3D0", Offset = "0x1CCE3D0", Length = "0x54")]
		[Token(Token = "0x6001572")]
		private set { } //Length: 84
	}

	[Token(Token = "0x170004CF")]
	private override StyleLength UnityEngine.UIElements.IStyle.borderTopLeftRadius
	{
		[Address(RVA = "0x1CCE424", Offset = "0x1CCE424", Length = "0x20")]
		[Token(Token = "0x6001573")]
		private get { } //Length: 32
		[Address(RVA = "0x1CCE444", Offset = "0x1CCE444", Length = "0x48")]
		[Token(Token = "0x6001574")]
		private set { } //Length: 72
	}

	[Token(Token = "0x170004D0")]
	private override StyleLength UnityEngine.UIElements.IStyle.borderTopRightRadius
	{
		[Address(RVA = "0x1CCE48C", Offset = "0x1CCE48C", Length = "0x20")]
		[Token(Token = "0x6001575")]
		private get { } //Length: 32
		[Address(RVA = "0x1CCE4AC", Offset = "0x1CCE4AC", Length = "0x48")]
		[Token(Token = "0x6001576")]
		private set { } //Length: 72
	}

	[Token(Token = "0x170004D1")]
	private override StyleFloat UnityEngine.UIElements.IStyle.borderTopWidth
	{
		[Address(RVA = "0x1CCE4F4", Offset = "0x1CCE4F4", Length = "0x10")]
		[Token(Token = "0x6001577")]
		private get { } //Length: 16
		[Address(RVA = "0x1CCE504", Offset = "0x1CCE504", Length = "0x7C")]
		[Token(Token = "0x6001578")]
		private set { } //Length: 124
	}

	[Token(Token = "0x170004D2")]
	private override StyleLength UnityEngine.UIElements.IStyle.bottom
	{
		[Address(RVA = "0x1CCE580", Offset = "0x1CCE580", Length = "0x20")]
		[Token(Token = "0x6001579")]
		private get { } //Length: 32
		[Address(RVA = "0x1CCE5A0", Offset = "0x1CCE5A0", Length = "0x90")]
		[Token(Token = "0x600157A")]
		private set { } //Length: 144
	}

	[Token(Token = "0x170004D3")]
	private override StyleColor UnityEngine.UIElements.IStyle.color
	{
		[Address(RVA = "0x1CCE630", Offset = "0x1CCE630", Length = "0x38")]
		[Token(Token = "0x600157B")]
		private get { } //Length: 56
		[Address(RVA = "0x1CCE668", Offset = "0x1CCE668", Length = "0x50")]
		[Token(Token = "0x600157C")]
		private set { } //Length: 80
	}

	[Token(Token = "0x1700050C")]
	private override StyleCursor UnityEngine.UIElements.IStyle.cursor
	{
		[Address(RVA = "0x1CD2ADC", Offset = "0x1CD2ADC", Length = "0x4C")]
		[Token(Token = "0x60015F2")]
		private get { } //Length: 76
		[Address(RVA = "0x1CD2B44", Offset = "0x1CD2B44", Length = "0x44")]
		[Token(Token = "0x60015F3")]
		private set { } //Length: 68
	}

	[Token(Token = "0x170004D4")]
	private override StyleEnum<DisplayStyle> UnityEngine.UIElements.IStyle.display
	{
		[Address(RVA = "0x1CCE6B8", Offset = "0x1CCE6B8", Length = "0xA0")]
		[Token(Token = "0x600157D")]
		private get { } //Length: 160
		[Address(RVA = "0x1CCE758", Offset = "0x1CCE758", Length = "0xC4")]
		[Token(Token = "0x600157E")]
		private set { } //Length: 196
	}

	[Token(Token = "0x170004D5")]
	private override StyleLength UnityEngine.UIElements.IStyle.flexBasis
	{
		[Address(RVA = "0x1CCE81C", Offset = "0x1CCE81C", Length = "0x20")]
		[Token(Token = "0x600157F")]
		private get { } //Length: 32
		[Address(RVA = "0x1CCE83C", Offset = "0x1CCE83C", Length = "0x90")]
		[Token(Token = "0x6001580")]
		private set { } //Length: 144
	}

	[Token(Token = "0x170004D6")]
	private override StyleEnum<FlexDirection> UnityEngine.UIElements.IStyle.flexDirection
	{
		[Address(RVA = "0x1CCE8CC", Offset = "0x1CCE8CC", Length = "0xA0")]
		[Token(Token = "0x6001581")]
		private get { } //Length: 160
		[Address(RVA = "0x1CCE96C", Offset = "0x1CCE96C", Length = "0xC4")]
		[Token(Token = "0x6001582")]
		private set { } //Length: 196
	}

	[Token(Token = "0x170004D7")]
	private override StyleFloat UnityEngine.UIElements.IStyle.flexGrow
	{
		[Address(RVA = "0x1CCEA30", Offset = "0x1CCEA30", Length = "0x10")]
		[Token(Token = "0x6001583")]
		private get { } //Length: 16
		[Address(RVA = "0x1CCEA40", Offset = "0x1CCEA40", Length = "0x7C")]
		[Token(Token = "0x6001584")]
		private set { } //Length: 124
	}

	[Token(Token = "0x170004D8")]
	private override StyleFloat UnityEngine.UIElements.IStyle.flexShrink
	{
		[Address(RVA = "0x1CCEABC", Offset = "0x1CCEABC", Length = "0x10")]
		[Token(Token = "0x6001585")]
		private get { } //Length: 16
		[Address(RVA = "0x1CCEACC", Offset = "0x1CCEACC", Length = "0x7C")]
		[Token(Token = "0x6001586")]
		private set { } //Length: 124
	}

	[Token(Token = "0x170004D9")]
	private override StyleEnum<Wrap> UnityEngine.UIElements.IStyle.flexWrap
	{
		[Address(RVA = "0x1CCEB48", Offset = "0x1CCEB48", Length = "0xA0")]
		[Token(Token = "0x6001587")]
		private get { } //Length: 160
		[Address(RVA = "0x1CCEBE8", Offset = "0x1CCEBE8", Length = "0xC4")]
		[Token(Token = "0x6001588")]
		private set { } //Length: 196
	}

	[Token(Token = "0x170004DA")]
	private override StyleLength UnityEngine.UIElements.IStyle.fontSize
	{
		[Address(RVA = "0x1CCECAC", Offset = "0x1CCECAC", Length = "0x1C")]
		[Token(Token = "0x6001589")]
		private get { } //Length: 28
		[Address(RVA = "0x1CCECC8", Offset = "0x1CCECC8", Length = "0x44")]
		[Token(Token = "0x600158A")]
		private set { } //Length: 68
	}

	[Token(Token = "0x170004DB")]
	private override StyleLength UnityEngine.UIElements.IStyle.height
	{
		[Address(RVA = "0x1CCED0C", Offset = "0x1CCED0C", Length = "0x20")]
		[Token(Token = "0x600158B")]
		private get { } //Length: 32
		[Address(RVA = "0x1CCED2C", Offset = "0x1CCED2C", Length = "0x90")]
		[Token(Token = "0x600158C")]
		private set { } //Length: 144
	}

	[Token(Token = "0x170004DC")]
	private override StyleEnum<Justify> UnityEngine.UIElements.IStyle.justifyContent
	{
		[Address(RVA = "0x1CCEDBC", Offset = "0x1CCEDBC", Length = "0xA0")]
		[Token(Token = "0x600158D")]
		private get { } //Length: 160
		[Address(RVA = "0x1CCEE5C", Offset = "0x1CCEE5C", Length = "0xC4")]
		[Token(Token = "0x600158E")]
		private set { } //Length: 196
	}

	[Token(Token = "0x170004DD")]
	private override StyleLength UnityEngine.UIElements.IStyle.left
	{
		[Address(RVA = "0x1CCEF20", Offset = "0x1CCEF20", Length = "0x20")]
		[Token(Token = "0x600158F")]
		private get { } //Length: 32
		[Address(RVA = "0x1CCEF40", Offset = "0x1CCEF40", Length = "0x90")]
		[Token(Token = "0x6001590")]
		private set { } //Length: 144
	}

	[Token(Token = "0x170004DE")]
	private override StyleLength UnityEngine.UIElements.IStyle.letterSpacing
	{
		[Address(RVA = "0x1CCEFD0", Offset = "0x1CCEFD0", Length = "0x20")]
		[Token(Token = "0x6001591")]
		private get { } //Length: 32
		[Address(RVA = "0x1CCEFF0", Offset = "0x1CCEFF0", Length = "0x48")]
		[Token(Token = "0x6001592")]
		private set { } //Length: 72
	}

	[Token(Token = "0x170004DF")]
	private override StyleLength UnityEngine.UIElements.IStyle.marginBottom
	{
		[Address(RVA = "0x1CCF038", Offset = "0x1CCF038", Length = "0x20")]
		[Token(Token = "0x6001593")]
		private get { } //Length: 32
		[Address(RVA = "0x1CCF058", Offset = "0x1CCF058", Length = "0x90")]
		[Token(Token = "0x6001594")]
		private set { } //Length: 144
	}

	[Token(Token = "0x170004E0")]
	private override StyleLength UnityEngine.UIElements.IStyle.marginLeft
	{
		[Address(RVA = "0x1CCF0E8", Offset = "0x1CCF0E8", Length = "0x20")]
		[Token(Token = "0x6001595")]
		private get { } //Length: 32
		[Address(RVA = "0x1CCF108", Offset = "0x1CCF108", Length = "0x90")]
		[Token(Token = "0x6001596")]
		private set { } //Length: 144
	}

	[Token(Token = "0x170004E1")]
	private override StyleLength UnityEngine.UIElements.IStyle.marginRight
	{
		[Address(RVA = "0x1CCF198", Offset = "0x1CCF198", Length = "0x20")]
		[Token(Token = "0x6001597")]
		private get { } //Length: 32
		[Address(RVA = "0x1CCF1B8", Offset = "0x1CCF1B8", Length = "0x90")]
		[Token(Token = "0x6001598")]
		private set { } //Length: 144
	}

	[Token(Token = "0x170004E2")]
	private override StyleLength UnityEngine.UIElements.IStyle.marginTop
	{
		[Address(RVA = "0x1CCF248", Offset = "0x1CCF248", Length = "0x20")]
		[Token(Token = "0x6001599")]
		private get { } //Length: 32
		[Address(RVA = "0x1CCF268", Offset = "0x1CCF268", Length = "0x90")]
		[Token(Token = "0x600159A")]
		private set { } //Length: 144
	}

	[Token(Token = "0x170004E3")]
	private override StyleLength UnityEngine.UIElements.IStyle.maxHeight
	{
		[Address(RVA = "0x1CCF2F8", Offset = "0x1CCF2F8", Length = "0x20")]
		[Token(Token = "0x600159B")]
		private get { } //Length: 32
		[Address(RVA = "0x1CCF318", Offset = "0x1CCF318", Length = "0x90")]
		[Token(Token = "0x600159C")]
		private set { } //Length: 144
	}

	[Token(Token = "0x170004E4")]
	private override StyleLength UnityEngine.UIElements.IStyle.maxWidth
	{
		[Address(RVA = "0x1CCF3A8", Offset = "0x1CCF3A8", Length = "0x20")]
		[Token(Token = "0x600159D")]
		private get { } //Length: 32
		[Address(RVA = "0x1CCF3C8", Offset = "0x1CCF3C8", Length = "0x90")]
		[Token(Token = "0x600159E")]
		private set { } //Length: 144
	}

	[Token(Token = "0x170004E5")]
	private override StyleLength UnityEngine.UIElements.IStyle.minHeight
	{
		[Address(RVA = "0x1CCF458", Offset = "0x1CCF458", Length = "0x20")]
		[Token(Token = "0x600159F")]
		private get { } //Length: 32
		[Address(RVA = "0x1CCF478", Offset = "0x1CCF478", Length = "0x90")]
		[Token(Token = "0x60015A0")]
		private set { } //Length: 144
	}

	[Token(Token = "0x170004E6")]
	private override StyleLength UnityEngine.UIElements.IStyle.minWidth
	{
		[Address(RVA = "0x1CCF508", Offset = "0x1CCF508", Length = "0x20")]
		[Token(Token = "0x60015A1")]
		private get { } //Length: 32
		[Address(RVA = "0x1CCF528", Offset = "0x1CCF528", Length = "0x90")]
		[Token(Token = "0x60015A2")]
		private set { } //Length: 144
	}

	[Token(Token = "0x170004E7")]
	private override StyleFloat UnityEngine.UIElements.IStyle.opacity
	{
		[Address(RVA = "0x1CCF5B8", Offset = "0x1CCF5B8", Length = "0x10")]
		[Token(Token = "0x60015A3")]
		private get { } //Length: 16
		[Address(RVA = "0x1CCF5C8", Offset = "0x1CCF5C8", Length = "0x40")]
		[Token(Token = "0x60015A4")]
		private set { } //Length: 64
	}

	[Token(Token = "0x170004E8")]
	private override StyleEnum<Overflow> UnityEngine.UIElements.IStyle.overflow
	{
		[Address(RVA = "0x1CCF608", Offset = "0x1CCF608", Length = "0xA0")]
		[Token(Token = "0x60015A5")]
		private get { } //Length: 160
		[Address(RVA = "0x1CCF6A8", Offset = "0x1CCF6A8", Length = "0x150")]
		[Token(Token = "0x60015A6")]
		private set { } //Length: 336
	}

	[Token(Token = "0x170004E9")]
	private override StyleLength UnityEngine.UIElements.IStyle.paddingBottom
	{
		[Address(RVA = "0x1CCF7F8", Offset = "0x1CCF7F8", Length = "0x20")]
		[Token(Token = "0x60015A7")]
		private get { } //Length: 32
		[Address(RVA = "0x1CCF818", Offset = "0x1CCF818", Length = "0x90")]
		[Token(Token = "0x60015A8")]
		private set { } //Length: 144
	}

	[Token(Token = "0x170004EA")]
	private override StyleLength UnityEngine.UIElements.IStyle.paddingLeft
	{
		[Address(RVA = "0x1CCF8A8", Offset = "0x1CCF8A8", Length = "0x20")]
		[Token(Token = "0x60015A9")]
		private get { } //Length: 32
		[Address(RVA = "0x1CCF8C8", Offset = "0x1CCF8C8", Length = "0x90")]
		[Token(Token = "0x60015AA")]
		private set { } //Length: 144
	}

	[Token(Token = "0x170004EB")]
	private override StyleLength UnityEngine.UIElements.IStyle.paddingRight
	{
		[Address(RVA = "0x1CCF958", Offset = "0x1CCF958", Length = "0x20")]
		[Token(Token = "0x60015AB")]
		private get { } //Length: 32
		[Address(RVA = "0x1CCF978", Offset = "0x1CCF978", Length = "0x90")]
		[Token(Token = "0x60015AC")]
		private set { } //Length: 144
	}

	[Token(Token = "0x170004EC")]
	private override StyleLength UnityEngine.UIElements.IStyle.paddingTop
	{
		[Address(RVA = "0x1CCFA08", Offset = "0x1CCFA08", Length = "0x20")]
		[Token(Token = "0x60015AD")]
		private get { } //Length: 32
		[Address(RVA = "0x1CCFA28", Offset = "0x1CCFA28", Length = "0x90")]
		[Token(Token = "0x60015AE")]
		private set { } //Length: 144
	}

	[Token(Token = "0x170004ED")]
	private override StyleEnum<Position> UnityEngine.UIElements.IStyle.position
	{
		[Address(RVA = "0x1CCFAB8", Offset = "0x1CCFAB8", Length = "0xA0")]
		[Token(Token = "0x60015AF")]
		private get { } //Length: 160
		[Address(RVA = "0x1CCFB58", Offset = "0x1CCFB58", Length = "0xC4")]
		[Token(Token = "0x60015B0")]
		private set { } //Length: 196
	}

	[Token(Token = "0x170004EE")]
	private override StyleLength UnityEngine.UIElements.IStyle.right
	{
		[Address(RVA = "0x1CCFC1C", Offset = "0x1CCFC1C", Length = "0x20")]
		[Token(Token = "0x60015B1")]
		private get { } //Length: 32
		[Address(RVA = "0x1CCFC3C", Offset = "0x1CCFC3C", Length = "0x90")]
		[Token(Token = "0x60015B2")]
		private set { } //Length: 144
	}

	[Token(Token = "0x17000511")]
	private override StyleRotate UnityEngine.UIElements.IStyle.rotate
	{
		[Address(RVA = "0x1CD38D0", Offset = "0x1CD38D0", Length = "0x60")]
		[Token(Token = "0x60015FF")]
		private get { } //Length: 96
		[Address(RVA = "0x1CD395C", Offset = "0x1CD395C", Length = "0x4C")]
		[Token(Token = "0x6001600")]
		private set { } //Length: 76
	}

	[Token(Token = "0x17000512")]
	private override StyleScale UnityEngine.UIElements.IStyle.scale
	{
		[Address(RVA = "0x1CD3AF0", Offset = "0x1CD3AF0", Length = "0x5C")]
		[Token(Token = "0x6001601")]
		private get { } //Length: 92
		[Address(RVA = "0x1CD3B70", Offset = "0x1CD3B70", Length = "0x4C")]
		[Token(Token = "0x6001602")]
		private set { } //Length: 76
	}

	[Token(Token = "0x170004EF")]
	private override StyleEnum<TextOverflow> UnityEngine.UIElements.IStyle.textOverflow
	{
		[Address(RVA = "0x1CCFCCC", Offset = "0x1CCFCCC", Length = "0xA0")]
		[Token(Token = "0x60015B3")]
		private get { } //Length: 160
		[Address(RVA = "0x1CCFD6C", Offset = "0x1CCFD6C", Length = "0x84")]
		[Token(Token = "0x60015B4")]
		private set { } //Length: 132
	}

	[Token(Token = "0x1700050D")]
	private override StyleTextShadow UnityEngine.UIElements.IStyle.textShadow
	{
		[Address(RVA = "0x1CD2D00", Offset = "0x1CD2D00", Length = "0x50")]
		[Token(Token = "0x60015F4")]
		private get { } //Length: 80
		[Address(RVA = "0x1CD2D70", Offset = "0x1CD2D70", Length = "0x44")]
		[Token(Token = "0x60015F5")]
		private set { } //Length: 68
	}

	[Token(Token = "0x170004F0")]
	private override StyleLength UnityEngine.UIElements.IStyle.top
	{
		[Address(RVA = "0x1CCFDF0", Offset = "0x1CCFDF0", Length = "0x20")]
		[Token(Token = "0x60015B5")]
		private get { } //Length: 32
		[Address(RVA = "0x1CCFE10", Offset = "0x1CCFE10", Length = "0x90")]
		[Token(Token = "0x60015B6")]
		private set { } //Length: 144
	}

	[Token(Token = "0x1700050F")]
	private override StyleTransformOrigin UnityEngine.UIElements.IStyle.transformOrigin
	{
		[Address(RVA = "0x1CD34A0", Offset = "0x1CD34A0", Length = "0x5C")]
		[Token(Token = "0x60015FB")]
		private get { } //Length: 92
		[Address(RVA = "0x1CD3520", Offset = "0x1CD3520", Length = "0x4C")]
		[Token(Token = "0x60015FC")]
		private set { } //Length: 76
	}

	[Token(Token = "0x170004F1")]
	private override StyleList<TimeValue> UnityEngine.UIElements.IStyle.transitionDelay
	{
		[Address(RVA = "0x1CCFEA0", Offset = "0x1CCFEA0", Length = "0x4C")]
		[Token(Token = "0x60015B7")]
		private get { } //Length: 76
		[Address(RVA = "0x1CCFEEC", Offset = "0x1CCFEEC", Length = "0x90")]
		[Token(Token = "0x60015B8")]
		private set { } //Length: 144
	}

	[Token(Token = "0x170004F2")]
	private override StyleList<TimeValue> UnityEngine.UIElements.IStyle.transitionDuration
	{
		[Address(RVA = "0x1CCFF7C", Offset = "0x1CCFF7C", Length = "0x50")]
		[Token(Token = "0x60015B9")]
		private get { } //Length: 80
		[Address(RVA = "0x1CCFFCC", Offset = "0x1CCFFCC", Length = "0x94")]
		[Token(Token = "0x60015BA")]
		private set { } //Length: 148
	}

	[Token(Token = "0x170004F3")]
	private override StyleList<StylePropertyName> UnityEngine.UIElements.IStyle.transitionProperty
	{
		[Address(RVA = "0x1CD0060", Offset = "0x1CD0060", Length = "0x50")]
		[Token(Token = "0x60015BB")]
		private get { } //Length: 80
		[Address(RVA = "0x1CD00B0", Offset = "0x1CD00B0", Length = "0x94")]
		[Token(Token = "0x60015BC")]
		private set { } //Length: 148
	}

	[Token(Token = "0x170004F4")]
	private override StyleList<EasingFunction> UnityEngine.UIElements.IStyle.transitionTimingFunction
	{
		[Address(RVA = "0x1CD0144", Offset = "0x1CD0144", Length = "0x50")]
		[Token(Token = "0x60015BD")]
		private get { } //Length: 80
		[Address(RVA = "0x1CD0194", Offset = "0x1CD0194", Length = "0x94")]
		[Token(Token = "0x60015BE")]
		private set { } //Length: 148
	}

	[Token(Token = "0x17000510")]
	private override StyleTranslate UnityEngine.UIElements.IStyle.translate
	{
		[Address(RVA = "0x1CD36AC", Offset = "0x1CD36AC", Length = "0x60")]
		[Token(Token = "0x60015FD")]
		private get { } //Length: 96
		[Address(RVA = "0x1CD3738", Offset = "0x1CD3738", Length = "0x4C")]
		[Token(Token = "0x60015FE")]
		private set { } //Length: 76
	}

	[Token(Token = "0x170004F5")]
	private override StyleColor UnityEngine.UIElements.IStyle.unityBackgroundImageTintColor
	{
		[Address(RVA = "0x1CD0228", Offset = "0x1CD0228", Length = "0x3C")]
		[Token(Token = "0x60015BF")]
		private get { } //Length: 60
		[Address(RVA = "0x1CD0264", Offset = "0x1CD0264", Length = "0x54")]
		[Token(Token = "0x60015C0")]
		private set { } //Length: 84
	}

	[Token(Token = "0x170004F6")]
	private override StyleEnum<EditorTextRenderingMode> UnityEngine.UIElements.IStyle.unityEditorTextRenderingMode
	{
		[Address(RVA = "0x1CD02B8", Offset = "0x1CD02B8", Length = "0xA0")]
		[Token(Token = "0x60015C1")]
		private get { } //Length: 160
		[Address(RVA = "0x1CD0358", Offset = "0x1CD0358", Length = "0x84")]
		[Token(Token = "0x60015C2")]
		private set { } //Length: 132
	}

	[Token(Token = "0x170004F7")]
	private override StyleFont UnityEngine.UIElements.IStyle.unityFont
	{
		[Address(RVA = "0x1CD03DC", Offset = "0x1CD03DC", Length = "0x10")]
		[Token(Token = "0x60015C3")]
		private get { } //Length: 16
		[Address(RVA = "0x1CD03EC", Offset = "0x1CD03EC", Length = "0x44")]
		[Token(Token = "0x60015C4")]
		private set { } //Length: 68
	}

	[Token(Token = "0x170004F8")]
	private override StyleFontDefinition UnityEngine.UIElements.IStyle.unityFontDefinition
	{
		[Address(RVA = "0x1CD069C", Offset = "0x1CD069C", Length = "0x3C")]
		[Token(Token = "0x60015C5")]
		private get { } //Length: 60
		[Address(RVA = "0x1CD06D8", Offset = "0x1CD06D8", Length = "0x54")]
		[Token(Token = "0x60015C6")]
		private set { } //Length: 84
	}

	[Token(Token = "0x170004F9")]
	private override StyleEnum<FontStyle> UnityEngine.UIElements.IStyle.unityFontStyleAndWeight
	{
		[Address(RVA = "0x1CD0A68", Offset = "0x1CD0A68", Length = "0xA0")]
		[Token(Token = "0x60015C7")]
		private get { } //Length: 160
		[Address(RVA = "0x1CD0B08", Offset = "0x1CD0B08", Length = "0x84")]
		[Token(Token = "0x60015C8")]
		private set { } //Length: 132
	}

	[Token(Token = "0x170004FA")]
	private override StyleEnum<OverflowClipBox> UnityEngine.UIElements.IStyle.unityOverflowClipBox
	{
		[Address(RVA = "0x1CD0B8C", Offset = "0x1CD0B8C", Length = "0x9C")]
		[Token(Token = "0x60015C9")]
		private get { } //Length: 156
		[Address(RVA = "0x1CD0C28", Offset = "0x1CD0C28", Length = "0x80")]
		[Token(Token = "0x60015CA")]
		private set { } //Length: 128
	}

	[Token(Token = "0x170004FB")]
	private override StyleLength UnityEngine.UIElements.IStyle.unityParagraphSpacing
	{
		[Address(RVA = "0x1CD0CA8", Offset = "0x1CD0CA8", Length = "0x20")]
		[Token(Token = "0x60015CB")]
		private get { } //Length: 32
		[Address(RVA = "0x1CD0CC8", Offset = "0x1CD0CC8", Length = "0x48")]
		[Token(Token = "0x60015CC")]
		private set { } //Length: 72
	}

	[Token(Token = "0x170004FC")]
	private override StyleInt UnityEngine.UIElements.IStyle.unitySliceBottom
	{
		[Address(RVA = "0x1CD0D10", Offset = "0x1CD0D10", Length = "0x10")]
		[Token(Token = "0x60015CD")]
		private get { } //Length: 16
		[Address(RVA = "0x1CD0D20", Offset = "0x1CD0D20", Length = "0x40")]
		[Token(Token = "0x60015CE")]
		private set { } //Length: 64
	}

	[Token(Token = "0x170004FD")]
	private override StyleInt UnityEngine.UIElements.IStyle.unitySliceLeft
	{
		[Address(RVA = "0x1CD0EB0", Offset = "0x1CD0EB0", Length = "0x10")]
		[Token(Token = "0x60015CF")]
		private get { } //Length: 16
		[Address(RVA = "0x1CD0EC0", Offset = "0x1CD0EC0", Length = "0x40")]
		[Token(Token = "0x60015D0")]
		private set { } //Length: 64
	}

	[Token(Token = "0x170004FE")]
	private override StyleInt UnityEngine.UIElements.IStyle.unitySliceRight
	{
		[Address(RVA = "0x1CD0F00", Offset = "0x1CD0F00", Length = "0x10")]
		[Token(Token = "0x60015D1")]
		private get { } //Length: 16
		[Address(RVA = "0x1CD0F10", Offset = "0x1CD0F10", Length = "0x40")]
		[Token(Token = "0x60015D2")]
		private set { } //Length: 64
	}

	[Token(Token = "0x170004FF")]
	private override StyleFloat UnityEngine.UIElements.IStyle.unitySliceScale
	{
		[Address(RVA = "0x1CD0F50", Offset = "0x1CD0F50", Length = "0x10")]
		[Token(Token = "0x60015D3")]
		private get { } //Length: 16
		[Address(RVA = "0x1CD0F60", Offset = "0x1CD0F60", Length = "0x40")]
		[Token(Token = "0x60015D4")]
		private set { } //Length: 64
	}

	[Token(Token = "0x17000500")]
	private override StyleInt UnityEngine.UIElements.IStyle.unitySliceTop
	{
		[Address(RVA = "0x1CD0FA0", Offset = "0x1CD0FA0", Length = "0x10")]
		[Token(Token = "0x60015D5")]
		private get { } //Length: 16
		[Address(RVA = "0x1CD0FB0", Offset = "0x1CD0FB0", Length = "0x40")]
		[Token(Token = "0x60015D6")]
		private set { } //Length: 64
	}

	[Token(Token = "0x17000501")]
	private override StyleEnum<SliceType> UnityEngine.UIElements.IStyle.unitySliceType
	{
		[Address(RVA = "0x1CD0FF0", Offset = "0x1CD0FF0", Length = "0xA0")]
		[Token(Token = "0x60015D7")]
		private get { } //Length: 160
		[Address(RVA = "0x1CD1090", Offset = "0x1CD1090", Length = "0x84")]
		[Token(Token = "0x60015D8")]
		private set { } //Length: 132
	}

	[Token(Token = "0x17000502")]
	private override StyleEnum<TextAnchor> UnityEngine.UIElements.IStyle.unityTextAlign
	{
		[Address(RVA = "0x1CD1114", Offset = "0x1CD1114", Length = "0xA0")]
		[Token(Token = "0x60015D9")]
		private get { } //Length: 160
		[Address(RVA = "0x1CD11B4", Offset = "0x1CD11B4", Length = "0x84")]
		[Token(Token = "0x60015DA")]
		private set { } //Length: 132
	}

	[Token(Token = "0x17000503")]
	private override StyleEnum<TextGeneratorType> UnityEngine.UIElements.IStyle.unityTextGenerator
	{
		[Address(RVA = "0x1CD1238", Offset = "0x1CD1238", Length = "0xA0")]
		[Token(Token = "0x60015DB")]
		private get { } //Length: 160
		[Address(RVA = "0x1CD12D8", Offset = "0x1CD12D8", Length = "0x84")]
		[Token(Token = "0x60015DC")]
		private set { } //Length: 132
	}

	[Token(Token = "0x17000504")]
	private override StyleColor UnityEngine.UIElements.IStyle.unityTextOutlineColor
	{
		[Address(RVA = "0x1CD135C", Offset = "0x1CD135C", Length = "0x3C")]
		[Token(Token = "0x60015DD")]
		private get { } //Length: 60
		[Address(RVA = "0x1CD1398", Offset = "0x1CD1398", Length = "0x54")]
		[Token(Token = "0x60015DE")]
		private set { } //Length: 84
	}

	[Token(Token = "0x17000505")]
	private override StyleFloat UnityEngine.UIElements.IStyle.unityTextOutlineWidth
	{
		[Address(RVA = "0x1CD13EC", Offset = "0x1CD13EC", Length = "0x10")]
		[Token(Token = "0x60015DF")]
		private get { } //Length: 16
		[Address(RVA = "0x1CD13FC", Offset = "0x1CD13FC", Length = "0x40")]
		[Token(Token = "0x60015E0")]
		private set { } //Length: 64
	}

	[Token(Token = "0x17000506")]
	private override StyleEnum<TextOverflowPosition> UnityEngine.UIElements.IStyle.unityTextOverflowPosition
	{
		[Address(RVA = "0x1CD143C", Offset = "0x1CD143C", Length = "0xA0")]
		[Token(Token = "0x60015E1")]
		private get { } //Length: 160
		[Address(RVA = "0x1CD14DC", Offset = "0x1CD14DC", Length = "0x84")]
		[Token(Token = "0x60015E2")]
		private set { } //Length: 132
	}

	[Token(Token = "0x17000507")]
	private override StyleEnum<Visibility> UnityEngine.UIElements.IStyle.visibility
	{
		[Address(RVA = "0x1CD1560", Offset = "0x1CD1560", Length = "0xA0")]
		[Token(Token = "0x60015E3")]
		private get { } //Length: 160
		[Address(RVA = "0x1CD1600", Offset = "0x1CD1600", Length = "0x88")]
		[Token(Token = "0x60015E4")]
		private set { } //Length: 136
	}

	[Token(Token = "0x17000508")]
	private override StyleEnum<WhiteSpace> UnityEngine.UIElements.IStyle.whiteSpace
	{
		[Address(RVA = "0x1CD1688", Offset = "0x1CD1688", Length = "0xA0")]
		[Token(Token = "0x60015E5")]
		private get { } //Length: 160
		[Address(RVA = "0x1CD1728", Offset = "0x1CD1728", Length = "0x84")]
		[Token(Token = "0x60015E6")]
		private set { } //Length: 132
	}

	[Token(Token = "0x17000509")]
	private override StyleLength UnityEngine.UIElements.IStyle.width
	{
		[Address(RVA = "0x1CD17AC", Offset = "0x1CD17AC", Length = "0x20")]
		[Token(Token = "0x60015E7")]
		private get { } //Length: 32
		[Address(RVA = "0x1CD17CC", Offset = "0x1CD17CC", Length = "0x90")]
		[Token(Token = "0x60015E8")]
		private set { } //Length: 144
	}

	[Token(Token = "0x1700050A")]
	private override StyleLength UnityEngine.UIElements.IStyle.wordSpacing
	{
		[Address(RVA = "0x1CD185C", Offset = "0x1CD185C", Length = "0x20")]
		[Token(Token = "0x60015E9")]
		private get { } //Length: 32
		[Address(RVA = "0x1CD187C", Offset = "0x1CD187C", Length = "0x48")]
		[Token(Token = "0x60015EA")]
		private set { } //Length: 72
	}

	[Token(Token = "0x1700050B")]
	private VisualElement ve
	{
		[Address(RVA = "0x1CD18C4", Offset = "0x1CD18C4", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60015EB")]
		private get { } //Length: 8
		[Address(RVA = "0x1CD18CC", Offset = "0x1CD18CC", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60015EC")]
		private set { } //Length: 8
	}

	[Address(RVA = "0x1CD526C", Offset = "0x1CD526C", Length = "0x70")]
	[Token(Token = "0x6001627")]
	private static InlineStyleAccess() { }

	[Address(RVA = "0x1CD18D4", Offset = "0x1CD18D4", Length = "0x28")]
	[Token(Token = "0x60015ED")]
	public InlineStyleAccess(VisualElement ve) { }

	[Address(RVA = "0x1CD5044", Offset = "0x1CD5044", Length = "0x228")]
	[Token(Token = "0x600161F")]
	private void ApplyFromComputedStyle(StylePropertyId id, ref ComputedStyle newStyle) { }

	[Address(RVA = "0x1CD1ACC", Offset = "0x1CD1ACC", Length = "0xBBC")]
	[Token(Token = "0x60015F1")]
	public void ApplyInlineStyles(ref ComputedStyle computedStyle) { }

	[Address(RVA = "0x1CD4D54", Offset = "0x1CD4D54", Length = "0x21C")]
	[Token(Token = "0x600161B")]
	private void ApplyStyleBackgroundSize(StyleBackgroundSize backgroundSize) { }

	[Address(RVA = "0x1CD40C4", Offset = "0x1CD40C4", Length = "0x1B0")]
	[Token(Token = "0x600160F")]
	private void ApplyStyleCursor(StyleCursor cursor) { }

	[Address(RVA = "0x1CD4AD4", Offset = "0x1CD4AD4", Length = "0x280")]
	[Token(Token = "0x6001619")]
	private void ApplyStyleRotate(StyleRotate rotate) { }

	[Address(RVA = "0x1CD48C0", Offset = "0x1CD48C0", Length = "0x214")]
	[Token(Token = "0x6001617")]
	private void ApplyStyleScale(StyleScale scale) { }

	[Address(RVA = "0x1CD4274", Offset = "0x1CD4274", Length = "0x214")]
	[Token(Token = "0x6001611")]
	private void ApplyStyleTextShadow(StyleTextShadow textShadow) { }

	[Address(RVA = "0x1CD4488", Offset = "0x1CD4488", Length = "0x21C")]
	[Token(Token = "0x6001613")]
	private void ApplyStyleTransformOrigin(StyleTransformOrigin transformOrigin) { }

	[Address(RVA = "0x1CD46A4", Offset = "0x1CD46A4", Length = "0x21C")]
	[Token(Token = "0x6001615")]
	private void ApplyStyleTranslate(StyleTranslate translate) { }

	[Address(RVA = "0x1CD4F70", Offset = "0x1CD4F70", Length = "0xD4")]
	[Token(Token = "0x600161D")]
	private void ApplyStyleValue(StyleValueManaged value) { }

	[Address(RVA = "0x1CD3DD8", Offset = "0x1CD3DD8", Length = "0x2EC")]
	[Token(Token = "0x600161C")]
	private void ApplyStyleValue(StyleValue value) { }

	[Address(RVA = "0x1CD18FC", Offset = "0x1CD18FC", Length = "0x13C")]
	[Token(Token = "0x60015EE")]
	protected virtual void Finalize() { }

	[Address(RVA = "0x1CD18C4", Offset = "0x1CD18C4", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60015EB")]
	private VisualElement get_ve() { }

	[Address(RVA = "0xF2AB78", Offset = "0xF2AB78", Length = "0xD8")]
	[Token(Token = "0x60015F8")]
	private StyleList<T> GetStyleList(StylePropertyId id) { }

	[Address(RVA = "0x1CD2688", Offset = "0x1CD2688", Length = "0x454")]
	[Token(Token = "0x60015F0")]
	public bool IsValueSet(StylePropertyId id) { }

	[Address(RVA = "0x1CD3CEC", Offset = "0x1CD3CEC", Length = "0xEC")]
	[Token(Token = "0x600161E")]
	private bool RemoveInlineStyle(StylePropertyId id) { }

	[Address(RVA = "0x1CD18CC", Offset = "0x1CD18CC", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60015EC")]
	private void set_ve(VisualElement value) { }

	[Address(RVA = "0x1CD3004", Offset = "0x1CD3004", Length = "0x140")]
	[Token(Token = "0x600161A")]
	private bool SetInlineBackgroundSize(StyleBackgroundSize inlineValue) { }

	[Address(RVA = "0x1CD2B88", Offset = "0x1CD2B88", Length = "0x178")]
	[Token(Token = "0x600160E")]
	private bool SetInlineCursor(StyleCursor inlineValue) { }

	[Address(RVA = "0x1CD39A8", Offset = "0x1CD39A8", Length = "0x148")]
	[Token(Token = "0x6001618")]
	private bool SetInlineRotate(StyleRotate inlineValue) { }

	[Address(RVA = "0x1CD1A38", Offset = "0x1CD1A38", Length = "0x94")]
	[Token(Token = "0x60015EF")]
	public void SetInlineRule(StyleSheet sheet, StyleRule rule) { }

	[Address(RVA = "0x1CD3BBC", Offset = "0x1CD3BBC", Length = "0x130")]
	[Token(Token = "0x6001616")]
	private bool SetInlineScale(StyleScale inlineValue) { }

	[Address(RVA = "0x1CD2DB4", Offset = "0x1CD2DB4", Length = "0x184")]
	[Token(Token = "0x6001610")]
	private bool SetInlineTextShadow(StyleTextShadow inlineValue) { }

	[Address(RVA = "0x1CD356C", Offset = "0x1CD356C", Length = "0x140")]
	[Token(Token = "0x6001612")]
	private bool SetInlineTransformOrigin(StyleTransformOrigin inlineValue) { }

	[Address(RVA = "0x1CD3784", Offset = "0x1CD3784", Length = "0x14C")]
	[Token(Token = "0x6001614")]
	private bool SetInlineTranslate(StyleTranslate inlineValue) { }

	[Address(RVA = "0xF2AE50", Offset = "0xF2AE50", Length = "0x2F0")]
	[Token(Token = "0x600160D")]
	private bool SetStyleValue(StylePropertyId id, StyleList<T> inlineValue) { }

	[Address(RVA = "0x1CD072C", Offset = "0x1CD072C", Length = "0x33C")]
	[Token(Token = "0x600160B")]
	private bool SetStyleValue(StylePropertyId id, StyleFontDefinition inlineValue) { }

	[Address(RVA = "0x1CCD3F0", Offset = "0x1CCD3F0", Length = "0x518")]
	[Token(Token = "0x600160A")]
	private bool SetStyleValue(StylePropertyId id, StyleBackground inlineValue) { }

	[Address(RVA = "0xF2AC50", Offset = "0xF2AC50", Length = "0x200")]
	[Token(Token = "0x6001609")]
	private bool SetStyleValue(StylePropertyId id, StyleEnum<T> inlineValue) { }

	[Address(RVA = "0x1CCD1D0", Offset = "0x1CCD1D0", Length = "0x18C")]
	[Token(Token = "0x6001608")]
	private bool SetStyleValue(StylePropertyId id, StyleColor inlineValue) { }

	[Address(RVA = "0x1CD0D60", Offset = "0x1CD0D60", Length = "0x150")]
	[Token(Token = "0x6001607")]
	private bool SetStyleValue(StylePropertyId id, StyleInt inlineValue) { }

	[Address(RVA = "0x1CCE014", Offset = "0x1CCE014", Length = "0x148")]
	[Token(Token = "0x6001606")]
	private bool SetStyleValue(StylePropertyId id, StyleFloat inlineValue) { }

	[Address(RVA = "0x1CCDDB4", Offset = "0x1CCDDB4", Length = "0x16C")]
	[Token(Token = "0x6001605")]
	private bool SetStyleValue(StylePropertyId id, StyleLength inlineValue) { }

	[Address(RVA = "0x1CCDB74", Offset = "0x1CCDB74", Length = "0x150")]
	[Token(Token = "0x6001604")]
	private bool SetStyleValue(StylePropertyId id, StyleBackgroundRepeat inlineValue) { }

	[Address(RVA = "0x1CCD95C", Offset = "0x1CCD95C", Length = "0x15C")]
	[Token(Token = "0x6001603")]
	private bool SetStyleValue(StylePropertyId id, StyleBackgroundPosition inlineValue) { }

	[Address(RVA = "0x1CD0430", Offset = "0x1CD0430", Length = "0x26C")]
	[Token(Token = "0x600160C")]
	private bool SetStyleValue(StylePropertyId id, StyleFont inlineValue) { }

	[Address(RVA = "0x1CD3144", Offset = "0x1CD3144", Length = "0x188")]
	[Token(Token = "0x60015F9")]
	private void SetStyleValueManaged(StyleValueManaged value) { }

	[Address(RVA = "0x1CD2F94", Offset = "0x1CD2F94", Length = "0x24")]
	[Token(Token = "0x6001626")]
	public bool TryGetInlineBackgroundSize(ref StyleBackgroundSize value) { }

	[Address(RVA = "0x1CD2B28", Offset = "0x1CD2B28", Length = "0x1C")]
	[Token(Token = "0x6001620")]
	public bool TryGetInlineCursor(ref StyleCursor value) { }

	[Address(RVA = "0x1CD3930", Offset = "0x1CD3930", Length = "0x2C")]
	[Token(Token = "0x6001624")]
	public bool TryGetInlineRotate(ref StyleRotate value) { }

	[Address(RVA = "0x1CD3B4C", Offset = "0x1CD3B4C", Length = "0x24")]
	[Token(Token = "0x6001625")]
	public bool TryGetInlineScale(ref StyleScale value) { }

	[Address(RVA = "0x1CD2D50", Offset = "0x1CD2D50", Length = "0x20")]
	[Token(Token = "0x6001621")]
	public bool TryGetInlineTextShadow(ref StyleTextShadow value) { }

	[Address(RVA = "0x1CD34FC", Offset = "0x1CD34FC", Length = "0x24")]
	[Token(Token = "0x6001622")]
	public bool TryGetInlineTransformOrigin(ref StyleTransformOrigin value) { }

	[Address(RVA = "0x1CD370C", Offset = "0x1CD370C", Length = "0x2C")]
	[Token(Token = "0x6001623")]
	public bool TryGetInlineTranslate(ref StyleTranslate value) { }

	[Address(RVA = "0x1CD32CC", Offset = "0x1CD32CC", Length = "0x1D4")]
	[Token(Token = "0x60015FA")]
	private bool TryGetStyleValueManaged(StylePropertyId id, ref StyleValueManaged value) { }

	[Address(RVA = "0x1CCCD2C", Offset = "0x1CCCD2C", Length = "0x9C")]
	[Token(Token = "0x6001551")]
	private override StyleEnum<Align> UnityEngine.UIElements.IStyle.get_alignContent() { }

	[Address(RVA = "0x1CCCE88", Offset = "0x1CCCE88", Length = "0xA0")]
	[Token(Token = "0x6001553")]
	private override StyleEnum<Align> UnityEngine.UIElements.IStyle.get_alignItems() { }

	[Address(RVA = "0x1CCCFEC", Offset = "0x1CCCFEC", Length = "0x9C")]
	[Token(Token = "0x6001555")]
	private override StyleEnum<Align> UnityEngine.UIElements.IStyle.get_alignSelf() { }

	[Address(RVA = "0x1CCD148", Offset = "0x1CCD148", Length = "0x38")]
	[Token(Token = "0x6001557")]
	private override StyleColor UnityEngine.UIElements.IStyle.get_backgroundColor() { }

	[Address(RVA = "0x1CCD35C", Offset = "0x1CCD35C", Length = "0x40")]
	[Token(Token = "0x6001559")]
	private override StyleBackground UnityEngine.UIElements.IStyle.get_backgroundImage() { }

	[Address(RVA = "0x1CCD908", Offset = "0x1CCD908", Length = "0x10")]
	[Token(Token = "0x600155B")]
	private override StyleBackgroundPosition UnityEngine.UIElements.IStyle.get_backgroundPositionX() { }

	[Address(RVA = "0x1CCDAB8", Offset = "0x1CCDAB8", Length = "0x10")]
	[Token(Token = "0x600155D")]
	private override StyleBackgroundPosition UnityEngine.UIElements.IStyle.get_backgroundPositionY() { }

	[Address(RVA = "0x1CCDB0C", Offset = "0x1CCDB0C", Length = "0x20")]
	[Token(Token = "0x600155F")]
	private override StyleBackgroundRepeat UnityEngine.UIElements.IStyle.get_backgroundRepeat() { }

	[Address(RVA = "0x1CD2F38", Offset = "0x1CD2F38", Length = "0x5C")]
	[Token(Token = "0x60015F6")]
	private override StyleBackgroundSize UnityEngine.UIElements.IStyle.get_backgroundSize() { }

	[Address(RVA = "0x1CCDCC4", Offset = "0x1CCDCC4", Length = "0x3C")]
	[Token(Token = "0x6001561")]
	private override StyleColor UnityEngine.UIElements.IStyle.get_borderBottomColor() { }

	[Address(RVA = "0x1CCDD54", Offset = "0x1CCDD54", Length = "0x1C")]
	[Token(Token = "0x6001563")]
	private override StyleLength UnityEngine.UIElements.IStyle.get_borderBottomLeftRadius() { }

	[Address(RVA = "0x1CCDF20", Offset = "0x1CCDF20", Length = "0x20")]
	[Token(Token = "0x6001565")]
	private override StyleLength UnityEngine.UIElements.IStyle.get_borderBottomRightRadius() { }

	[Address(RVA = "0x1CCDF88", Offset = "0x1CCDF88", Length = "0x10")]
	[Token(Token = "0x6001567")]
	private override StyleFloat UnityEngine.UIElements.IStyle.get_borderBottomWidth() { }

	[Address(RVA = "0x1CCE15C", Offset = "0x1CCE15C", Length = "0x3C")]
	[Token(Token = "0x6001569")]
	private override StyleColor UnityEngine.UIElements.IStyle.get_borderLeftColor() { }

	[Address(RVA = "0x1CCE1EC", Offset = "0x1CCE1EC", Length = "0x10")]
	[Token(Token = "0x600156B")]
	private override StyleFloat UnityEngine.UIElements.IStyle.get_borderLeftWidth() { }

	[Address(RVA = "0x1CCE278", Offset = "0x1CCE278", Length = "0x3C")]
	[Token(Token = "0x600156D")]
	private override StyleColor UnityEngine.UIElements.IStyle.get_borderRightColor() { }

	[Address(RVA = "0x1CCE308", Offset = "0x1CCE308", Length = "0x10")]
	[Token(Token = "0x600156F")]
	private override StyleFloat UnityEngine.UIElements.IStyle.get_borderRightWidth() { }

	[Address(RVA = "0x1CCE394", Offset = "0x1CCE394", Length = "0x3C")]
	[Token(Token = "0x6001571")]
	private override StyleColor UnityEngine.UIElements.IStyle.get_borderTopColor() { }

	[Address(RVA = "0x1CCE424", Offset = "0x1CCE424", Length = "0x20")]
	[Token(Token = "0x6001573")]
	private override StyleLength UnityEngine.UIElements.IStyle.get_borderTopLeftRadius() { }

	[Address(RVA = "0x1CCE48C", Offset = "0x1CCE48C", Length = "0x20")]
	[Token(Token = "0x6001575")]
	private override StyleLength UnityEngine.UIElements.IStyle.get_borderTopRightRadius() { }

	[Address(RVA = "0x1CCE4F4", Offset = "0x1CCE4F4", Length = "0x10")]
	[Token(Token = "0x6001577")]
	private override StyleFloat UnityEngine.UIElements.IStyle.get_borderTopWidth() { }

	[Address(RVA = "0x1CCE580", Offset = "0x1CCE580", Length = "0x20")]
	[Token(Token = "0x6001579")]
	private override StyleLength UnityEngine.UIElements.IStyle.get_bottom() { }

	[Address(RVA = "0x1CCE630", Offset = "0x1CCE630", Length = "0x38")]
	[Token(Token = "0x600157B")]
	private override StyleColor UnityEngine.UIElements.IStyle.get_color() { }

	[Address(RVA = "0x1CD2ADC", Offset = "0x1CD2ADC", Length = "0x4C")]
	[Token(Token = "0x60015F2")]
	private override StyleCursor UnityEngine.UIElements.IStyle.get_cursor() { }

	[Address(RVA = "0x1CCE6B8", Offset = "0x1CCE6B8", Length = "0xA0")]
	[Token(Token = "0x600157D")]
	private override StyleEnum<DisplayStyle> UnityEngine.UIElements.IStyle.get_display() { }

	[Address(RVA = "0x1CCE81C", Offset = "0x1CCE81C", Length = "0x20")]
	[Token(Token = "0x600157F")]
	private override StyleLength UnityEngine.UIElements.IStyle.get_flexBasis() { }

	[Address(RVA = "0x1CCE8CC", Offset = "0x1CCE8CC", Length = "0xA0")]
	[Token(Token = "0x6001581")]
	private override StyleEnum<FlexDirection> UnityEngine.UIElements.IStyle.get_flexDirection() { }

	[Address(RVA = "0x1CCEA30", Offset = "0x1CCEA30", Length = "0x10")]
	[Token(Token = "0x6001583")]
	private override StyleFloat UnityEngine.UIElements.IStyle.get_flexGrow() { }

	[Address(RVA = "0x1CCEABC", Offset = "0x1CCEABC", Length = "0x10")]
	[Token(Token = "0x6001585")]
	private override StyleFloat UnityEngine.UIElements.IStyle.get_flexShrink() { }

	[Address(RVA = "0x1CCEB48", Offset = "0x1CCEB48", Length = "0xA0")]
	[Token(Token = "0x6001587")]
	private override StyleEnum<Wrap> UnityEngine.UIElements.IStyle.get_flexWrap() { }

	[Address(RVA = "0x1CCECAC", Offset = "0x1CCECAC", Length = "0x1C")]
	[Token(Token = "0x6001589")]
	private override StyleLength UnityEngine.UIElements.IStyle.get_fontSize() { }

	[Address(RVA = "0x1CCED0C", Offset = "0x1CCED0C", Length = "0x20")]
	[Token(Token = "0x600158B")]
	private override StyleLength UnityEngine.UIElements.IStyle.get_height() { }

	[Address(RVA = "0x1CCEDBC", Offset = "0x1CCEDBC", Length = "0xA0")]
	[Token(Token = "0x600158D")]
	private override StyleEnum<Justify> UnityEngine.UIElements.IStyle.get_justifyContent() { }

	[Address(RVA = "0x1CCEF20", Offset = "0x1CCEF20", Length = "0x20")]
	[Token(Token = "0x600158F")]
	private override StyleLength UnityEngine.UIElements.IStyle.get_left() { }

	[Address(RVA = "0x1CCEFD0", Offset = "0x1CCEFD0", Length = "0x20")]
	[Token(Token = "0x6001591")]
	private override StyleLength UnityEngine.UIElements.IStyle.get_letterSpacing() { }

	[Address(RVA = "0x1CCF038", Offset = "0x1CCF038", Length = "0x20")]
	[Token(Token = "0x6001593")]
	private override StyleLength UnityEngine.UIElements.IStyle.get_marginBottom() { }

	[Address(RVA = "0x1CCF0E8", Offset = "0x1CCF0E8", Length = "0x20")]
	[Token(Token = "0x6001595")]
	private override StyleLength UnityEngine.UIElements.IStyle.get_marginLeft() { }

	[Address(RVA = "0x1CCF198", Offset = "0x1CCF198", Length = "0x20")]
	[Token(Token = "0x6001597")]
	private override StyleLength UnityEngine.UIElements.IStyle.get_marginRight() { }

	[Address(RVA = "0x1CCF248", Offset = "0x1CCF248", Length = "0x20")]
	[Token(Token = "0x6001599")]
	private override StyleLength UnityEngine.UIElements.IStyle.get_marginTop() { }

	[Address(RVA = "0x1CCF2F8", Offset = "0x1CCF2F8", Length = "0x20")]
	[Token(Token = "0x600159B")]
	private override StyleLength UnityEngine.UIElements.IStyle.get_maxHeight() { }

	[Address(RVA = "0x1CCF3A8", Offset = "0x1CCF3A8", Length = "0x20")]
	[Token(Token = "0x600159D")]
	private override StyleLength UnityEngine.UIElements.IStyle.get_maxWidth() { }

	[Address(RVA = "0x1CCF458", Offset = "0x1CCF458", Length = "0x20")]
	[Token(Token = "0x600159F")]
	private override StyleLength UnityEngine.UIElements.IStyle.get_minHeight() { }

	[Address(RVA = "0x1CCF508", Offset = "0x1CCF508", Length = "0x20")]
	[Token(Token = "0x60015A1")]
	private override StyleLength UnityEngine.UIElements.IStyle.get_minWidth() { }

	[Address(RVA = "0x1CCF5B8", Offset = "0x1CCF5B8", Length = "0x10")]
	[Token(Token = "0x60015A3")]
	private override StyleFloat UnityEngine.UIElements.IStyle.get_opacity() { }

	[Address(RVA = "0x1CCF608", Offset = "0x1CCF608", Length = "0xA0")]
	[Token(Token = "0x60015A5")]
	private override StyleEnum<Overflow> UnityEngine.UIElements.IStyle.get_overflow() { }

	[Address(RVA = "0x1CCF7F8", Offset = "0x1CCF7F8", Length = "0x20")]
	[Token(Token = "0x60015A7")]
	private override StyleLength UnityEngine.UIElements.IStyle.get_paddingBottom() { }

	[Address(RVA = "0x1CCF8A8", Offset = "0x1CCF8A8", Length = "0x20")]
	[Token(Token = "0x60015A9")]
	private override StyleLength UnityEngine.UIElements.IStyle.get_paddingLeft() { }

	[Address(RVA = "0x1CCF958", Offset = "0x1CCF958", Length = "0x20")]
	[Token(Token = "0x60015AB")]
	private override StyleLength UnityEngine.UIElements.IStyle.get_paddingRight() { }

	[Address(RVA = "0x1CCFA08", Offset = "0x1CCFA08", Length = "0x20")]
	[Token(Token = "0x60015AD")]
	private override StyleLength UnityEngine.UIElements.IStyle.get_paddingTop() { }

	[Address(RVA = "0x1CCFAB8", Offset = "0x1CCFAB8", Length = "0xA0")]
	[Token(Token = "0x60015AF")]
	private override StyleEnum<Position> UnityEngine.UIElements.IStyle.get_position() { }

	[Address(RVA = "0x1CCFC1C", Offset = "0x1CCFC1C", Length = "0x20")]
	[Token(Token = "0x60015B1")]
	private override StyleLength UnityEngine.UIElements.IStyle.get_right() { }

	[Address(RVA = "0x1CD38D0", Offset = "0x1CD38D0", Length = "0x60")]
	[Token(Token = "0x60015FF")]
	private override StyleRotate UnityEngine.UIElements.IStyle.get_rotate() { }

	[Address(RVA = "0x1CD3AF0", Offset = "0x1CD3AF0", Length = "0x5C")]
	[Token(Token = "0x6001601")]
	private override StyleScale UnityEngine.UIElements.IStyle.get_scale() { }

	[Address(RVA = "0x1CCFCCC", Offset = "0x1CCFCCC", Length = "0xA0")]
	[Token(Token = "0x60015B3")]
	private override StyleEnum<TextOverflow> UnityEngine.UIElements.IStyle.get_textOverflow() { }

	[Address(RVA = "0x1CD2D00", Offset = "0x1CD2D00", Length = "0x50")]
	[Token(Token = "0x60015F4")]
	private override StyleTextShadow UnityEngine.UIElements.IStyle.get_textShadow() { }

	[Address(RVA = "0x1CCFDF0", Offset = "0x1CCFDF0", Length = "0x20")]
	[Token(Token = "0x60015B5")]
	private override StyleLength UnityEngine.UIElements.IStyle.get_top() { }

	[Address(RVA = "0x1CD34A0", Offset = "0x1CD34A0", Length = "0x5C")]
	[Token(Token = "0x60015FB")]
	private override StyleTransformOrigin UnityEngine.UIElements.IStyle.get_transformOrigin() { }

	[Address(RVA = "0x1CCFEA0", Offset = "0x1CCFEA0", Length = "0x4C")]
	[Token(Token = "0x60015B7")]
	private override StyleList<TimeValue> UnityEngine.UIElements.IStyle.get_transitionDelay() { }

	[Address(RVA = "0x1CCFF7C", Offset = "0x1CCFF7C", Length = "0x50")]
	[Token(Token = "0x60015B9")]
	private override StyleList<TimeValue> UnityEngine.UIElements.IStyle.get_transitionDuration() { }

	[Address(RVA = "0x1CD0060", Offset = "0x1CD0060", Length = "0x50")]
	[Token(Token = "0x60015BB")]
	private override StyleList<StylePropertyName> UnityEngine.UIElements.IStyle.get_transitionProperty() { }

	[Address(RVA = "0x1CD0144", Offset = "0x1CD0144", Length = "0x50")]
	[Token(Token = "0x60015BD")]
	private override StyleList<EasingFunction> UnityEngine.UIElements.IStyle.get_transitionTimingFunction() { }

	[Address(RVA = "0x1CD36AC", Offset = "0x1CD36AC", Length = "0x60")]
	[Token(Token = "0x60015FD")]
	private override StyleTranslate UnityEngine.UIElements.IStyle.get_translate() { }

	[Address(RVA = "0x1CD0228", Offset = "0x1CD0228", Length = "0x3C")]
	[Token(Token = "0x60015BF")]
	private override StyleColor UnityEngine.UIElements.IStyle.get_unityBackgroundImageTintColor() { }

	[Address(RVA = "0x1CD02B8", Offset = "0x1CD02B8", Length = "0xA0")]
	[Token(Token = "0x60015C1")]
	private override StyleEnum<EditorTextRenderingMode> UnityEngine.UIElements.IStyle.get_unityEditorTextRenderingMode() { }

	[Address(RVA = "0x1CD03DC", Offset = "0x1CD03DC", Length = "0x10")]
	[Token(Token = "0x60015C3")]
	private override StyleFont UnityEngine.UIElements.IStyle.get_unityFont() { }

	[Address(RVA = "0x1CD069C", Offset = "0x1CD069C", Length = "0x3C")]
	[Token(Token = "0x60015C5")]
	private override StyleFontDefinition UnityEngine.UIElements.IStyle.get_unityFontDefinition() { }

	[Address(RVA = "0x1CD0A68", Offset = "0x1CD0A68", Length = "0xA0")]
	[Token(Token = "0x60015C7")]
	private override StyleEnum<FontStyle> UnityEngine.UIElements.IStyle.get_unityFontStyleAndWeight() { }

	[Address(RVA = "0x1CD0B8C", Offset = "0x1CD0B8C", Length = "0x9C")]
	[Token(Token = "0x60015C9")]
	private override StyleEnum<OverflowClipBox> UnityEngine.UIElements.IStyle.get_unityOverflowClipBox() { }

	[Address(RVA = "0x1CD0CA8", Offset = "0x1CD0CA8", Length = "0x20")]
	[Token(Token = "0x60015CB")]
	private override StyleLength UnityEngine.UIElements.IStyle.get_unityParagraphSpacing() { }

	[Address(RVA = "0x1CD0D10", Offset = "0x1CD0D10", Length = "0x10")]
	[Token(Token = "0x60015CD")]
	private override StyleInt UnityEngine.UIElements.IStyle.get_unitySliceBottom() { }

	[Address(RVA = "0x1CD0EB0", Offset = "0x1CD0EB0", Length = "0x10")]
	[Token(Token = "0x60015CF")]
	private override StyleInt UnityEngine.UIElements.IStyle.get_unitySliceLeft() { }

	[Address(RVA = "0x1CD0F00", Offset = "0x1CD0F00", Length = "0x10")]
	[Token(Token = "0x60015D1")]
	private override StyleInt UnityEngine.UIElements.IStyle.get_unitySliceRight() { }

	[Address(RVA = "0x1CD0F50", Offset = "0x1CD0F50", Length = "0x10")]
	[Token(Token = "0x60015D3")]
	private override StyleFloat UnityEngine.UIElements.IStyle.get_unitySliceScale() { }

	[Address(RVA = "0x1CD0FA0", Offset = "0x1CD0FA0", Length = "0x10")]
	[Token(Token = "0x60015D5")]
	private override StyleInt UnityEngine.UIElements.IStyle.get_unitySliceTop() { }

	[Address(RVA = "0x1CD0FF0", Offset = "0x1CD0FF0", Length = "0xA0")]
	[Token(Token = "0x60015D7")]
	private override StyleEnum<SliceType> UnityEngine.UIElements.IStyle.get_unitySliceType() { }

	[Address(RVA = "0x1CD1114", Offset = "0x1CD1114", Length = "0xA0")]
	[Token(Token = "0x60015D9")]
	private override StyleEnum<TextAnchor> UnityEngine.UIElements.IStyle.get_unityTextAlign() { }

	[Address(RVA = "0x1CD1238", Offset = "0x1CD1238", Length = "0xA0")]
	[Token(Token = "0x60015DB")]
	private override StyleEnum<TextGeneratorType> UnityEngine.UIElements.IStyle.get_unityTextGenerator() { }

	[Address(RVA = "0x1CD135C", Offset = "0x1CD135C", Length = "0x3C")]
	[Token(Token = "0x60015DD")]
	private override StyleColor UnityEngine.UIElements.IStyle.get_unityTextOutlineColor() { }

	[Address(RVA = "0x1CD13EC", Offset = "0x1CD13EC", Length = "0x10")]
	[Token(Token = "0x60015DF")]
	private override StyleFloat UnityEngine.UIElements.IStyle.get_unityTextOutlineWidth() { }

	[Address(RVA = "0x1CD143C", Offset = "0x1CD143C", Length = "0xA0")]
	[Token(Token = "0x60015E1")]
	private override StyleEnum<TextOverflowPosition> UnityEngine.UIElements.IStyle.get_unityTextOverflowPosition() { }

	[Address(RVA = "0x1CD1560", Offset = "0x1CD1560", Length = "0xA0")]
	[Token(Token = "0x60015E3")]
	private override StyleEnum<Visibility> UnityEngine.UIElements.IStyle.get_visibility() { }

	[Address(RVA = "0x1CD1688", Offset = "0x1CD1688", Length = "0xA0")]
	[Token(Token = "0x60015E5")]
	private override StyleEnum<WhiteSpace> UnityEngine.UIElements.IStyle.get_whiteSpace() { }

	[Address(RVA = "0x1CD17AC", Offset = "0x1CD17AC", Length = "0x20")]
	[Token(Token = "0x60015E7")]
	private override StyleLength UnityEngine.UIElements.IStyle.get_width() { }

	[Address(RVA = "0x1CD185C", Offset = "0x1CD185C", Length = "0x20")]
	[Token(Token = "0x60015E9")]
	private override StyleLength UnityEngine.UIElements.IStyle.get_wordSpacing() { }

	[Address(RVA = "0x1CCCDC8", Offset = "0x1CCCDC8", Length = "0xC0")]
	[Token(Token = "0x6001552")]
	private override void UnityEngine.UIElements.IStyle.set_alignContent(StyleEnum<Align> value) { }

	[Address(RVA = "0x1CCCF28", Offset = "0x1CCCF28", Length = "0xC4")]
	[Token(Token = "0x6001554")]
	private override void UnityEngine.UIElements.IStyle.set_alignItems(StyleEnum<Align> value) { }

	[Address(RVA = "0x1CCD088", Offset = "0x1CCD088", Length = "0xC0")]
	[Token(Token = "0x6001556")]
	private override void UnityEngine.UIElements.IStyle.set_alignSelf(StyleEnum<Align> value) { }

	[Address(RVA = "0x1CCD180", Offset = "0x1CCD180", Length = "0x50")]
	[Token(Token = "0x6001558")]
	private override void UnityEngine.UIElements.IStyle.set_backgroundColor(StyleColor value) { }

	[Address(RVA = "0x1CCD39C", Offset = "0x1CCD39C", Length = "0x54")]
	[Token(Token = "0x600155A")]
	private override void UnityEngine.UIElements.IStyle.set_backgroundImage(StyleBackground value) { }

	[Address(RVA = "0x1CCD918", Offset = "0x1CCD918", Length = "0x44")]
	[Token(Token = "0x600155C")]
	private override void UnityEngine.UIElements.IStyle.set_backgroundPositionX(StyleBackgroundPosition value) { }

	[Address(RVA = "0x1CCDAC8", Offset = "0x1CCDAC8", Length = "0x44")]
	[Token(Token = "0x600155E")]
	private override void UnityEngine.UIElements.IStyle.set_backgroundPositionY(StyleBackgroundPosition value) { }

	[Address(RVA = "0x1CCDB2C", Offset = "0x1CCDB2C", Length = "0x48")]
	[Token(Token = "0x6001560")]
	private override void UnityEngine.UIElements.IStyle.set_backgroundRepeat(StyleBackgroundRepeat value) { }

	[Address(RVA = "0x1CD2FB8", Offset = "0x1CD2FB8", Length = "0x4C")]
	[Token(Token = "0x60015F7")]
	private override void UnityEngine.UIElements.IStyle.set_backgroundSize(StyleBackgroundSize value) { }

	[Address(RVA = "0x1CCDD00", Offset = "0x1CCDD00", Length = "0x54")]
	[Token(Token = "0x6001562")]
	private override void UnityEngine.UIElements.IStyle.set_borderBottomColor(StyleColor value) { }

	[Address(RVA = "0x1CCDD70", Offset = "0x1CCDD70", Length = "0x44")]
	[Token(Token = "0x6001564")]
	private override void UnityEngine.UIElements.IStyle.set_borderBottomLeftRadius(StyleLength value) { }

	[Address(RVA = "0x1CCDF40", Offset = "0x1CCDF40", Length = "0x48")]
	[Token(Token = "0x6001566")]
	private override void UnityEngine.UIElements.IStyle.set_borderBottomRightRadius(StyleLength value) { }

	[Address(RVA = "0x1CCDF98", Offset = "0x1CCDF98", Length = "0x7C")]
	[Token(Token = "0x6001568")]
	private override void UnityEngine.UIElements.IStyle.set_borderBottomWidth(StyleFloat value) { }

	[Address(RVA = "0x1CCE198", Offset = "0x1CCE198", Length = "0x54")]
	[Token(Token = "0x600156A")]
	private override void UnityEngine.UIElements.IStyle.set_borderLeftColor(StyleColor value) { }

	[Address(RVA = "0x1CCE1FC", Offset = "0x1CCE1FC", Length = "0x7C")]
	[Token(Token = "0x600156C")]
	private override void UnityEngine.UIElements.IStyle.set_borderLeftWidth(StyleFloat value) { }

	[Address(RVA = "0x1CCE2B4", Offset = "0x1CCE2B4", Length = "0x54")]
	[Token(Token = "0x600156E")]
	private override void UnityEngine.UIElements.IStyle.set_borderRightColor(StyleColor value) { }

	[Address(RVA = "0x1CCE318", Offset = "0x1CCE318", Length = "0x7C")]
	[Token(Token = "0x6001570")]
	private override void UnityEngine.UIElements.IStyle.set_borderRightWidth(StyleFloat value) { }

	[Address(RVA = "0x1CCE3D0", Offset = "0x1CCE3D0", Length = "0x54")]
	[Token(Token = "0x6001572")]
	private override void UnityEngine.UIElements.IStyle.set_borderTopColor(StyleColor value) { }

	[Address(RVA = "0x1CCE444", Offset = "0x1CCE444", Length = "0x48")]
	[Token(Token = "0x6001574")]
	private override void UnityEngine.UIElements.IStyle.set_borderTopLeftRadius(StyleLength value) { }

	[Address(RVA = "0x1CCE4AC", Offset = "0x1CCE4AC", Length = "0x48")]
	[Token(Token = "0x6001576")]
	private override void UnityEngine.UIElements.IStyle.set_borderTopRightRadius(StyleLength value) { }

	[Address(RVA = "0x1CCE504", Offset = "0x1CCE504", Length = "0x7C")]
	[Token(Token = "0x6001578")]
	private override void UnityEngine.UIElements.IStyle.set_borderTopWidth(StyleFloat value) { }

	[Address(RVA = "0x1CCE5A0", Offset = "0x1CCE5A0", Length = "0x90")]
	[Token(Token = "0x600157A")]
	private override void UnityEngine.UIElements.IStyle.set_bottom(StyleLength value) { }

	[Address(RVA = "0x1CCE668", Offset = "0x1CCE668", Length = "0x50")]
	[Token(Token = "0x600157C")]
	private override void UnityEngine.UIElements.IStyle.set_color(StyleColor value) { }

	[Address(RVA = "0x1CD2B44", Offset = "0x1CD2B44", Length = "0x44")]
	[Token(Token = "0x60015F3")]
	private override void UnityEngine.UIElements.IStyle.set_cursor(StyleCursor value) { }

	[Address(RVA = "0x1CCE758", Offset = "0x1CCE758", Length = "0xC4")]
	[Token(Token = "0x600157E")]
	private override void UnityEngine.UIElements.IStyle.set_display(StyleEnum<DisplayStyle> value) { }

	[Address(RVA = "0x1CCE83C", Offset = "0x1CCE83C", Length = "0x90")]
	[Token(Token = "0x6001580")]
	private override void UnityEngine.UIElements.IStyle.set_flexBasis(StyleLength value) { }

	[Address(RVA = "0x1CCE96C", Offset = "0x1CCE96C", Length = "0xC4")]
	[Token(Token = "0x6001582")]
	private override void UnityEngine.UIElements.IStyle.set_flexDirection(StyleEnum<FlexDirection> value) { }

	[Address(RVA = "0x1CCEA40", Offset = "0x1CCEA40", Length = "0x7C")]
	[Token(Token = "0x6001584")]
	private override void UnityEngine.UIElements.IStyle.set_flexGrow(StyleFloat value) { }

	[Address(RVA = "0x1CCEACC", Offset = "0x1CCEACC", Length = "0x7C")]
	[Token(Token = "0x6001586")]
	private override void UnityEngine.UIElements.IStyle.set_flexShrink(StyleFloat value) { }

	[Address(RVA = "0x1CCEBE8", Offset = "0x1CCEBE8", Length = "0xC4")]
	[Token(Token = "0x6001588")]
	private override void UnityEngine.UIElements.IStyle.set_flexWrap(StyleEnum<Wrap> value) { }

	[Address(RVA = "0x1CCECC8", Offset = "0x1CCECC8", Length = "0x44")]
	[Token(Token = "0x600158A")]
	private override void UnityEngine.UIElements.IStyle.set_fontSize(StyleLength value) { }

	[Address(RVA = "0x1CCED2C", Offset = "0x1CCED2C", Length = "0x90")]
	[Token(Token = "0x600158C")]
	private override void UnityEngine.UIElements.IStyle.set_height(StyleLength value) { }

	[Address(RVA = "0x1CCEE5C", Offset = "0x1CCEE5C", Length = "0xC4")]
	[Token(Token = "0x600158E")]
	private override void UnityEngine.UIElements.IStyle.set_justifyContent(StyleEnum<Justify> value) { }

	[Address(RVA = "0x1CCEF40", Offset = "0x1CCEF40", Length = "0x90")]
	[Token(Token = "0x6001590")]
	private override void UnityEngine.UIElements.IStyle.set_left(StyleLength value) { }

	[Address(RVA = "0x1CCEFF0", Offset = "0x1CCEFF0", Length = "0x48")]
	[Token(Token = "0x6001592")]
	private override void UnityEngine.UIElements.IStyle.set_letterSpacing(StyleLength value) { }

	[Address(RVA = "0x1CCF058", Offset = "0x1CCF058", Length = "0x90")]
	[Token(Token = "0x6001594")]
	private override void UnityEngine.UIElements.IStyle.set_marginBottom(StyleLength value) { }

	[Address(RVA = "0x1CCF108", Offset = "0x1CCF108", Length = "0x90")]
	[Token(Token = "0x6001596")]
	private override void UnityEngine.UIElements.IStyle.set_marginLeft(StyleLength value) { }

	[Address(RVA = "0x1CCF1B8", Offset = "0x1CCF1B8", Length = "0x90")]
	[Token(Token = "0x6001598")]
	private override void UnityEngine.UIElements.IStyle.set_marginRight(StyleLength value) { }

	[Address(RVA = "0x1CCF268", Offset = "0x1CCF268", Length = "0x90")]
	[Token(Token = "0x600159A")]
	private override void UnityEngine.UIElements.IStyle.set_marginTop(StyleLength value) { }

	[Address(RVA = "0x1CCF318", Offset = "0x1CCF318", Length = "0x90")]
	[Token(Token = "0x600159C")]
	private override void UnityEngine.UIElements.IStyle.set_maxHeight(StyleLength value) { }

	[Address(RVA = "0x1CCF3C8", Offset = "0x1CCF3C8", Length = "0x90")]
	[Token(Token = "0x600159E")]
	private override void UnityEngine.UIElements.IStyle.set_maxWidth(StyleLength value) { }

	[Address(RVA = "0x1CCF478", Offset = "0x1CCF478", Length = "0x90")]
	[Token(Token = "0x60015A0")]
	private override void UnityEngine.UIElements.IStyle.set_minHeight(StyleLength value) { }

	[Address(RVA = "0x1CCF528", Offset = "0x1CCF528", Length = "0x90")]
	[Token(Token = "0x60015A2")]
	private override void UnityEngine.UIElements.IStyle.set_minWidth(StyleLength value) { }

	[Address(RVA = "0x1CCF5C8", Offset = "0x1CCF5C8", Length = "0x40")]
	[Token(Token = "0x60015A4")]
	private override void UnityEngine.UIElements.IStyle.set_opacity(StyleFloat value) { }

	[Address(RVA = "0x1CCF6A8", Offset = "0x1CCF6A8", Length = "0x150")]
	[Token(Token = "0x60015A6")]
	private override void UnityEngine.UIElements.IStyle.set_overflow(StyleEnum<Overflow> value) { }

	[Address(RVA = "0x1CCF818", Offset = "0x1CCF818", Length = "0x90")]
	[Token(Token = "0x60015A8")]
	private override void UnityEngine.UIElements.IStyle.set_paddingBottom(StyleLength value) { }

	[Address(RVA = "0x1CCF8C8", Offset = "0x1CCF8C8", Length = "0x90")]
	[Token(Token = "0x60015AA")]
	private override void UnityEngine.UIElements.IStyle.set_paddingLeft(StyleLength value) { }

	[Address(RVA = "0x1CCF978", Offset = "0x1CCF978", Length = "0x90")]
	[Token(Token = "0x60015AC")]
	private override void UnityEngine.UIElements.IStyle.set_paddingRight(StyleLength value) { }

	[Address(RVA = "0x1CCFA28", Offset = "0x1CCFA28", Length = "0x90")]
	[Token(Token = "0x60015AE")]
	private override void UnityEngine.UIElements.IStyle.set_paddingTop(StyleLength value) { }

	[Address(RVA = "0x1CCFB58", Offset = "0x1CCFB58", Length = "0xC4")]
	[Token(Token = "0x60015B0")]
	private override void UnityEngine.UIElements.IStyle.set_position(StyleEnum<Position> value) { }

	[Address(RVA = "0x1CCFC3C", Offset = "0x1CCFC3C", Length = "0x90")]
	[Token(Token = "0x60015B2")]
	private override void UnityEngine.UIElements.IStyle.set_right(StyleLength value) { }

	[Address(RVA = "0x1CD395C", Offset = "0x1CD395C", Length = "0x4C")]
	[Token(Token = "0x6001600")]
	private override void UnityEngine.UIElements.IStyle.set_rotate(StyleRotate value) { }

	[Address(RVA = "0x1CD3B70", Offset = "0x1CD3B70", Length = "0x4C")]
	[Token(Token = "0x6001602")]
	private override void UnityEngine.UIElements.IStyle.set_scale(StyleScale value) { }

	[Address(RVA = "0x1CCFD6C", Offset = "0x1CCFD6C", Length = "0x84")]
	[Token(Token = "0x60015B4")]
	private override void UnityEngine.UIElements.IStyle.set_textOverflow(StyleEnum<TextOverflow> value) { }

	[Address(RVA = "0x1CD2D70", Offset = "0x1CD2D70", Length = "0x44")]
	[Token(Token = "0x60015F5")]
	private override void UnityEngine.UIElements.IStyle.set_textShadow(StyleTextShadow value) { }

	[Address(RVA = "0x1CCFE10", Offset = "0x1CCFE10", Length = "0x90")]
	[Token(Token = "0x60015B6")]
	private override void UnityEngine.UIElements.IStyle.set_top(StyleLength value) { }

	[Address(RVA = "0x1CD3520", Offset = "0x1CD3520", Length = "0x4C")]
	[Token(Token = "0x60015FC")]
	private override void UnityEngine.UIElements.IStyle.set_transformOrigin(StyleTransformOrigin value) { }

	[Address(RVA = "0x1CCFEEC", Offset = "0x1CCFEEC", Length = "0x90")]
	[Token(Token = "0x60015B8")]
	private override void UnityEngine.UIElements.IStyle.set_transitionDelay(StyleList<TimeValue> value) { }

	[Address(RVA = "0x1CCFFCC", Offset = "0x1CCFFCC", Length = "0x94")]
	[Token(Token = "0x60015BA")]
	private override void UnityEngine.UIElements.IStyle.set_transitionDuration(StyleList<TimeValue> value) { }

	[Address(RVA = "0x1CD00B0", Offset = "0x1CD00B0", Length = "0x94")]
	[Token(Token = "0x60015BC")]
	private override void UnityEngine.UIElements.IStyle.set_transitionProperty(StyleList<StylePropertyName> value) { }

	[Address(RVA = "0x1CD0194", Offset = "0x1CD0194", Length = "0x94")]
	[Token(Token = "0x60015BE")]
	private override void UnityEngine.UIElements.IStyle.set_transitionTimingFunction(StyleList<EasingFunction> value) { }

	[Address(RVA = "0x1CD3738", Offset = "0x1CD3738", Length = "0x4C")]
	[Token(Token = "0x60015FE")]
	private override void UnityEngine.UIElements.IStyle.set_translate(StyleTranslate value) { }

	[Address(RVA = "0x1CD0264", Offset = "0x1CD0264", Length = "0x54")]
	[Token(Token = "0x60015C0")]
	private override void UnityEngine.UIElements.IStyle.set_unityBackgroundImageTintColor(StyleColor value) { }

	[Address(RVA = "0x1CD0358", Offset = "0x1CD0358", Length = "0x84")]
	[Token(Token = "0x60015C2")]
	private override void UnityEngine.UIElements.IStyle.set_unityEditorTextRenderingMode(StyleEnum<EditorTextRenderingMode> value) { }

	[Address(RVA = "0x1CD03EC", Offset = "0x1CD03EC", Length = "0x44")]
	[Token(Token = "0x60015C4")]
	private override void UnityEngine.UIElements.IStyle.set_unityFont(StyleFont value) { }

	[Address(RVA = "0x1CD06D8", Offset = "0x1CD06D8", Length = "0x54")]
	[Token(Token = "0x60015C6")]
	private override void UnityEngine.UIElements.IStyle.set_unityFontDefinition(StyleFontDefinition value) { }

	[Address(RVA = "0x1CD0B08", Offset = "0x1CD0B08", Length = "0x84")]
	[Token(Token = "0x60015C8")]
	private override void UnityEngine.UIElements.IStyle.set_unityFontStyleAndWeight(StyleEnum<FontStyle> value) { }

	[Address(RVA = "0x1CD0C28", Offset = "0x1CD0C28", Length = "0x80")]
	[Token(Token = "0x60015CA")]
	private override void UnityEngine.UIElements.IStyle.set_unityOverflowClipBox(StyleEnum<OverflowClipBox> value) { }

	[Address(RVA = "0x1CD0CC8", Offset = "0x1CD0CC8", Length = "0x48")]
	[Token(Token = "0x60015CC")]
	private override void UnityEngine.UIElements.IStyle.set_unityParagraphSpacing(StyleLength value) { }

	[Address(RVA = "0x1CD0D20", Offset = "0x1CD0D20", Length = "0x40")]
	[Token(Token = "0x60015CE")]
	private override void UnityEngine.UIElements.IStyle.set_unitySliceBottom(StyleInt value) { }

	[Address(RVA = "0x1CD0EC0", Offset = "0x1CD0EC0", Length = "0x40")]
	[Token(Token = "0x60015D0")]
	private override void UnityEngine.UIElements.IStyle.set_unitySliceLeft(StyleInt value) { }

	[Address(RVA = "0x1CD0F10", Offset = "0x1CD0F10", Length = "0x40")]
	[Token(Token = "0x60015D2")]
	private override void UnityEngine.UIElements.IStyle.set_unitySliceRight(StyleInt value) { }

	[Address(RVA = "0x1CD0F60", Offset = "0x1CD0F60", Length = "0x40")]
	[Token(Token = "0x60015D4")]
	private override void UnityEngine.UIElements.IStyle.set_unitySliceScale(StyleFloat value) { }

	[Address(RVA = "0x1CD0FB0", Offset = "0x1CD0FB0", Length = "0x40")]
	[Token(Token = "0x60015D6")]
	private override void UnityEngine.UIElements.IStyle.set_unitySliceTop(StyleInt value) { }

	[Address(RVA = "0x1CD1090", Offset = "0x1CD1090", Length = "0x84")]
	[Token(Token = "0x60015D8")]
	private override void UnityEngine.UIElements.IStyle.set_unitySliceType(StyleEnum<SliceType> value) { }

	[Address(RVA = "0x1CD11B4", Offset = "0x1CD11B4", Length = "0x84")]
	[Token(Token = "0x60015DA")]
	private override void UnityEngine.UIElements.IStyle.set_unityTextAlign(StyleEnum<TextAnchor> value) { }

	[Address(RVA = "0x1CD12D8", Offset = "0x1CD12D8", Length = "0x84")]
	[Token(Token = "0x60015DC")]
	private override void UnityEngine.UIElements.IStyle.set_unityTextGenerator(StyleEnum<TextGeneratorType> value) { }

	[Address(RVA = "0x1CD1398", Offset = "0x1CD1398", Length = "0x54")]
	[Token(Token = "0x60015DE")]
	private override void UnityEngine.UIElements.IStyle.set_unityTextOutlineColor(StyleColor value) { }

	[Address(RVA = "0x1CD13FC", Offset = "0x1CD13FC", Length = "0x40")]
	[Token(Token = "0x60015E0")]
	private override void UnityEngine.UIElements.IStyle.set_unityTextOutlineWidth(StyleFloat value) { }

	[Address(RVA = "0x1CD14DC", Offset = "0x1CD14DC", Length = "0x84")]
	[Token(Token = "0x60015E2")]
	private override void UnityEngine.UIElements.IStyle.set_unityTextOverflowPosition(StyleEnum<TextOverflowPosition> value) { }

	[Address(RVA = "0x1CD1600", Offset = "0x1CD1600", Length = "0x88")]
	[Token(Token = "0x60015E4")]
	private override void UnityEngine.UIElements.IStyle.set_visibility(StyleEnum<Visibility> value) { }

	[Address(RVA = "0x1CD1728", Offset = "0x1CD1728", Length = "0x84")]
	[Token(Token = "0x60015E6")]
	private override void UnityEngine.UIElements.IStyle.set_whiteSpace(StyleEnum<WhiteSpace> value) { }

	[Address(RVA = "0x1CD17CC", Offset = "0x1CD17CC", Length = "0x90")]
	[Token(Token = "0x60015E8")]
	private override void UnityEngine.UIElements.IStyle.set_width(StyleLength value) { }

	[Address(RVA = "0x1CD187C", Offset = "0x1CD187C", Length = "0x48")]
	[Token(Token = "0x60015EA")]
	private override void UnityEngine.UIElements.IStyle.set_wordSpacing(StyleLength value) { }

}

