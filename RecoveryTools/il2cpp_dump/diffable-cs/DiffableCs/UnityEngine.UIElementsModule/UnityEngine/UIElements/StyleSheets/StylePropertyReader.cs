namespace UnityEngine.UIElements.StyleSheets;

[Token(Token = "0x20005C7")]
[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
internal class StylePropertyReader
{
	[Token(Token = "0x20005C8")]
	public sealed class GetCursorIdFunction : MulticastDelegate
	{

		[Address(RVA = "0x1C051E4", Offset = "0x1C051E4", Length = "0x104")]
		[Token(Token = "0x6002884")]
		public GetCursorIdFunction(object object, IntPtr method) { }

		[Address(RVA = "0x1C052E8", Offset = "0x1C052E8", Length = "0x14")]
		[Token(Token = "0x6002885")]
		public override int Invoke(StyleSheet sheet, StyleValueHandle handle) { }

	}

	[Token(Token = "0x4001558")]
	internal static GetCursorIdFunction getCursorIdFunc; //Field offset: 0x0
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4001559")]
	private List<StylePropertyValue> m_Values; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400155A")]
	private List<Int32> m_ValueCount; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400155B")]
	private StyleVariableResolver m_Resolver; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x400155C")]
	private StyleSheet m_Sheet; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x400155D")]
	private StyleProperty[] m_Properties; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x400155E")]
	private StylePropertyId[] m_PropertyIds; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x400155F")]
	private int m_CurrentValueIndex; //Field offset: 0x40
	[FieldOffset(Offset = "0x44")]
	[Token(Token = "0x4001560")]
	private int m_CurrentPropertyIndex; //Field offset: 0x44
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x4001561")]
	private StyleProperty <property>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4001562")]
	private StylePropertyId <propertyId>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x54")]
	[Token(Token = "0x4001563")]
	private int <valueCount>k__BackingField; //Field offset: 0x54
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x4001564")]
	private float <dpiScaling>k__BackingField; //Field offset: 0x58

	[Token(Token = "0x17000A80")]
	public private float dpiScaling
	{
		[Address(RVA = "0x1C00A88", Offset = "0x1C00A88", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6002854")]
		 get { } //Length: 8
		[Address(RVA = "0x1C00A90", Offset = "0x1C00A90", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6002855")]
		private set { } //Length: 8
	}

	[Token(Token = "0x17000A7D")]
	public private StyleProperty property
	{
		[Address(RVA = "0x1C00A58", Offset = "0x1C00A58", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600284E")]
		 get { } //Length: 8
		[Address(RVA = "0x1C00A60", Offset = "0x1C00A60", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600284F")]
		private set { } //Length: 8
	}

	[Token(Token = "0x17000A7E")]
	public private StylePropertyId propertyId
	{
		[Address(RVA = "0x1C00A68", Offset = "0x1C00A68", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6002850")]
		 get { } //Length: 8
		[Address(RVA = "0x1C00A70", Offset = "0x1C00A70", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6002851")]
		private set { } //Length: 8
	}

	[Token(Token = "0x17000A7F")]
	public private int valueCount
	{
		[Address(RVA = "0x1C00A78", Offset = "0x1C00A78", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6002852")]
		 get { } //Length: 8
		[Address(RVA = "0x1C00A80", Offset = "0x1C00A80", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6002853")]
		private set { } //Length: 8
	}

	[Address(RVA = "0x1C050F4", Offset = "0x1C050F4", Length = "0xF0")]
	[Token(Token = "0x6002883")]
	public StylePropertyReader() { }

	[Address(RVA = "0x1C00A88", Offset = "0x1C00A88", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6002854")]
	public float get_dpiScaling() { }

	[Address(RVA = "0x1C00A58", Offset = "0x1C00A58", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600284E")]
	public StyleProperty get_property() { }

	[Address(RVA = "0x1C00A68", Offset = "0x1C00A68", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6002850")]
	public StylePropertyId get_propertyId() { }

	[Address(RVA = "0x1C00A78", Offset = "0x1C00A78", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6002852")]
	public int get_valueCount() { }

	[Address(RVA = "0x1C011F4", Offset = "0x1C011F4", Length = "0x70")]
	[Token(Token = "0x6002859")]
	public StylePropertyValue GetValue(int index) { }

	[Address(RVA = "0x1C01264", Offset = "0x1C01264", Length = "0x88")]
	[Token(Token = "0x600285A")]
	public StyleValueType GetValueType(int index) { }

	[Address(RVA = "0x1C01388", Offset = "0x1C01388", Length = "0xA4")]
	[Token(Token = "0x600285C")]
	public bool IsKeyword(int index, StyleValueKeyword keyword) { }

	[Address(RVA = "0x1C012EC", Offset = "0x1C012EC", Length = "0x9C")]
	[Token(Token = "0x600285B")]
	public bool IsValueType(int index, StyleValueType type) { }

	[Address(RVA = "0x1C00D18", Offset = "0x1C00D18", Length = "0x3E4")]
	[Token(Token = "0x6002875")]
	private void LoadProperties() { }

	[Address(RVA = "0x1C0110C", Offset = "0x1C0110C", Length = "0x30")]
	[Token(Token = "0x6002858")]
	public StylePropertyId MoveNextProperty() { }

	[Address(RVA = "0x1C04FA4", Offset = "0x1C04FA4", Length = "0x78")]
	[Token(Token = "0x600287E")]
	public static Angle ReadAngle(StylePropertyValue value) { }

	[Address(RVA = "0x1C0142C", Offset = "0x1C0142C", Length = "0x74")]
	[Token(Token = "0x600285D")]
	public string ReadAsString(int index) { }

	[Address(RVA = "0x1C032D0", Offset = "0x1C032D0", Length = "0x270")]
	[Token(Token = "0x600286A")]
	public Background ReadBackground(int index) { }

	[Address(RVA = "0x1C041C8", Offset = "0x1C041C8", Length = "0x170")]
	[Token(Token = "0x600287F")]
	public static BackgroundPosition ReadBackgroundPosition(int valCount, StylePropertyValue val1, StylePropertyValue val2, BackgroundPositionKeyword keyword) { }

	[Address(RVA = "0x1C040D8", Offset = "0x1C040D8", Length = "0xD8")]
	[Token(Token = "0x600286F")]
	private BackgroundPosition ReadBackgroundPosition(int index, BackgroundPositionKeyword keyword) { }

	[Address(RVA = "0x1C040C0", Offset = "0x1C040C0", Length = "0x18")]
	[Token(Token = "0x600286D")]
	public BackgroundPosition ReadBackgroundPositionX(int index) { }

	[Address(RVA = "0x1C041B0", Offset = "0x1C041B0", Length = "0x18")]
	[Token(Token = "0x600286E")]
	public BackgroundPosition ReadBackgroundPositionY(int index) { }

	[Address(RVA = "0x1C043FC", Offset = "0x1C043FC", Length = "0xC4")]
	[Token(Token = "0x6002880")]
	public static BackgroundRepeat ReadBackgroundRepeat(int valCount, StylePropertyValue val1, StylePropertyValue val2) { }

	[Address(RVA = "0x1C04338", Offset = "0x1C04338", Length = "0xC4")]
	[Token(Token = "0x6002870")]
	public BackgroundRepeat ReadBackgroundRepeat(int index) { }

	[Address(RVA = "0x1C045AC", Offset = "0x1C045AC", Length = "0x254")]
	[Token(Token = "0x6002881")]
	public static BackgroundSize ReadBackgroundSize(int valCount, StylePropertyValue val1, StylePropertyValue val2) { }

	[Address(RVA = "0x1C044C0", Offset = "0x1C044C0", Length = "0xEC")]
	[Token(Token = "0x6002871")]
	public BackgroundSize ReadBackgroundSize(int index) { }

	[Address(RVA = "0x1C0276C", Offset = "0x1C0276C", Length = "0x110")]
	[Token(Token = "0x6002866")]
	public Color ReadColor(int index) { }

	[Address(RVA = "0x1C03BB8", Offset = "0x1C03BB8", Length = "0x298")]
	[Token(Token = "0x600286B")]
	public Cursor ReadCursor(int index) { }

	[Address(RVA = "0x1C0295C", Offset = "0x1C0295C", Length = "0x110")]
	[Token(Token = "0x6002867")]
	public int ReadEnum(StyleEnumType enumType, int index) { }

	[Address(RVA = "0x1C04EC8", Offset = "0x1C04EC8", Length = "0xDC")]
	[Token(Token = "0x600287D")]
	private static int ReadEnum(StyleEnumType enumType, StylePropertyValue value) { }

	[Address(RVA = "0x1C02654", Offset = "0x1C02654", Length = "0x80")]
	[Token(Token = "0x6002864")]
	public float ReadFloat(int index) { }

	[Address(RVA = "0x1C02F98", Offset = "0x1C02F98", Length = "0x338")]
	[Token(Token = "0x6002869")]
	public Font ReadFont(int index) { }

	[Address(RVA = "0x1C02A6C", Offset = "0x1C02A6C", Length = "0x52C")]
	[Token(Token = "0x6002868")]
	public FontDefinition ReadFontDefinition(int index) { }

	[Address(RVA = "0x1C026D4", Offset = "0x1C026D4", Length = "0x98")]
	[Token(Token = "0x6002865")]
	public int ReadInt(int index) { }

	[Address(RVA = "0x1C017C4", Offset = "0x1C017C4", Length = "0xFC")]
	[Token(Token = "0x600285E")]
	public Length ReadLength(int index) { }

	[Address(RVA = "0x1C04800", Offset = "0x1C04800", Length = "0x200")]
	[Token(Token = "0x6002872")]
	public void ReadListEasingFunction(List<EasingFunction> list, int index) { }

	[Address(RVA = "0x1C04BAC", Offset = "0x1C04BAC", Length = "0x194")]
	[Token(Token = "0x6002874")]
	public void ReadListStylePropertyName(List<StylePropertyName> list, int index) { }

	[Address(RVA = "0x1C04A00", Offset = "0x1C04A00", Length = "0x1AC")]
	[Token(Token = "0x6002873")]
	public void ReadListTimeValue(List<TimeValue> list, int index) { }

	[Address(RVA = "0x1C02004", Offset = "0x1C02004", Length = "0x18C")]
	[Token(Token = "0x6002862")]
	public Rotate ReadRotate(int index) { }

	[Address(RVA = "0x1C02190", Offset = "0x1C02190", Length = "0x1C8")]
	[Token(Token = "0x600287B")]
	public static Rotate ReadRotate(int valCount, StylePropertyValue val1, StylePropertyValue val2, StylePropertyValue val3, StylePropertyValue val4) { }

	[Address(RVA = "0x1C02358", Offset = "0x1C02358", Length = "0x10C")]
	[Token(Token = "0x6002863")]
	public Scale ReadScale(int index) { }

	[Address(RVA = "0x1C02464", Offset = "0x1C02464", Length = "0x1F0")]
	[Token(Token = "0x600287A")]
	public static Scale ReadScale(int valCount, StylePropertyValue val1, StylePropertyValue val2, StylePropertyValue val3) { }

	[Address(RVA = "0x1C03E50", Offset = "0x1C03E50", Length = "0x270")]
	[Token(Token = "0x600286C")]
	public TextShadow ReadTextShadow(int index) { }

	[Address(RVA = "0x1C018C0", Offset = "0x1C018C0", Length = "0xA4")]
	[Token(Token = "0x600285F")]
	public TimeValue ReadTimeValue(int index) { }

	[Address(RVA = "0x1C01E44", Offset = "0x1C01E44", Length = "0x1C0")]
	[Token(Token = "0x6002877")]
	public static TransformOrigin ReadTransformOrigin(int valCount, StylePropertyValue val1, StylePropertyValue val2, StylePropertyValue zVvalue) { }

	[Address(RVA = "0x1C01D10", Offset = "0x1C01D10", Length = "0x134")]
	[Token(Token = "0x6002861")]
	public TransformOrigin ReadTransformOrigin(int index) { }

	[Address(RVA = "0x1C04D68", Offset = "0x1C04D68", Length = "0x160")]
	[Token(Token = "0x6002878")]
	private static Length ReadTransformOriginEnum(StylePropertyValue value, out bool isVertical, out bool isHorizontal) { }

	[Address(RVA = "0x1C01A98", Offset = "0x1C01A98", Length = "0x278")]
	[Token(Token = "0x6002879")]
	public static Translate ReadTranslate(int valCount, StylePropertyValue val1, StylePropertyValue val2, StylePropertyValue val3) { }

	[Address(RVA = "0x1C01964", Offset = "0x1C01964", Length = "0x134")]
	[Token(Token = "0x6002860")]
	public Translate ReadTranslate(int index) { }

	[Address(RVA = "0x1C00A90", Offset = "0x1C00A90", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6002855")]
	private void set_dpiScaling(float value) { }

	[Address(RVA = "0x1C00A60", Offset = "0x1C00A60", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600284F")]
	private void set_property(StyleProperty value) { }

	[Address(RVA = "0x1C00A70", Offset = "0x1C00A70", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6002851")]
	private void set_propertyId(StylePropertyId value) { }

	[Address(RVA = "0x1C00A80", Offset = "0x1C00A80", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6002853")]
	private void set_valueCount(int value) { }

	[Address(RVA = "0x1C00A98", Offset = "0x1C00A98", Length = "0xBC")]
	[Token(Token = "0x6002856")]
	public void SetContext(StyleSheet sheet, StyleComplexSelector selector, StyleVariableContext varContext, float dpiScaling = 1) { }

	[Address(RVA = "0x1C0113C", Offset = "0x1C0113C", Length = "0xB8")]
	[Token(Token = "0x6002876")]
	private void SetCurrentProperty() { }

	[Address(RVA = "0x1C010FC", Offset = "0x1C010FC", Length = "0x10")]
	[Token(Token = "0x6002857")]
	public void SetInlineContext(StyleSheet sheet, StyleProperty[] properties, StylePropertyId[] propertyIds, float dpiScaling = 1) { }

	[Address(RVA = "0x1C03540", Offset = "0x1C03540", Length = "0x678")]
	[Token(Token = "0x6002882")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal static bool TryGetImageSourceFromValue(StylePropertyValue propertyValue, float dpiScaling, out ImageSource source) { }

	[Address(RVA = "0x1C0501C", Offset = "0x1C0501C", Length = "0xD8")]
	[Token(Token = "0x600287C")]
	private static bool TryReadEnum(StyleEnumType enumType, StylePropertyValue value, out int intValue) { }

}

