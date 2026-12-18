namespace UnityEngine;

[NativeHeader("Modules/IMGUI/GUIStyle.bindings.h")]
[NativeHeader("IMGUIScriptingClasses.h")]
[RequiredByNativeCode]
[Token(Token = "0x200001A")]
public sealed class GUIStyle
{
	[Token(Token = "0x200001B")]
	public static class BindingsMarshaller
	{

		[Address(RVA = "0x1A8B684", Offset = "0x1A8B684", Length = "0x14")]
		[Token(Token = "0x6000196")]
		public static IntPtr ConvertToNative(GUIStyle guiStyle) { }

	}

	[Token(Token = "0x40000AD")]
	internal static bool showKeyboardFocus; //Field offset: 0x0
	[Token(Token = "0x40000AE")]
	private static GUIStyle s_None; //Field offset: 0x8
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400009F")]
	internal IntPtr m_Ptr; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40000A0")]
	private GUIStyleState m_Normal; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40000A1")]
	private GUIStyleState m_Hover; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40000A2")]
	private GUIStyleState m_Active; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x40000A3")]
	private GUIStyleState m_Focused; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x40000A4")]
	private GUIStyleState m_OnNormal; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x40000A5")]
	private GUIStyleState m_OnHover; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x40000A6")]
	private GUIStyleState m_OnActive; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x40000A7")]
	private GUIStyleState m_OnFocused; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x40000A8")]
	private RectOffset m_Border; //Field offset: 0x58
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x40000A9")]
	private RectOffset m_Padding; //Field offset: 0x60
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x40000AA")]
	private RectOffset m_Margin; //Field offset: 0x68
	[FieldOffset(Offset = "0x70")]
	[Token(Token = "0x40000AB")]
	private RectOffset m_Overflow; //Field offset: 0x70
	[FieldOffset(Offset = "0x78")]
	[Token(Token = "0x40000AC")]
	private string m_Name; //Field offset: 0x78

	[NativeProperty("m_Alignment", False, TargetType::Field (1))]
	[Token(Token = "0x17000056")]
	public TextAnchor alignment
	{
		[Address(RVA = "0x1A89450", Offset = "0x1A89450", Length = "0x90")]
		[Token(Token = "0x6000144")]
		 get { } //Length: 144
		[Address(RVA = "0x1A8951C", Offset = "0x1A8951C", Length = "0xA0")]
		[Token(Token = "0x6000145")]
		 set { } //Length: 160
	}

	[NativeProperty("m_Clipping", False, TargetType::Field (1))]
	[Token(Token = "0x17000058")]
	public TextClipping clipping
	{
		[Address(RVA = "0x1A896CC", Offset = "0x1A896CC", Length = "0x90")]
		[Token(Token = "0x6000147")]
		 get { } //Length: 144
	}

	[NativeProperty("m_FixedHeight", False, TargetType::Field (1))]
	[Token(Token = "0x1700005A")]
	public float fixedHeight
	{
		[Address(RVA = "0x1A8234C", Offset = "0x1A8234C", Length = "0x90")]
		[Token(Token = "0x6000149")]
		 get { } //Length: 144
	}

	[NativeProperty("m_FixedWidth", False, TargetType::Field (1))]
	[Token(Token = "0x17000059")]
	public float fixedWidth
	{
		[Address(RVA = "0x1A822BC", Offset = "0x1A822BC", Length = "0x90")]
		[Token(Token = "0x6000148")]
		 get { } //Length: 144
	}

	[NativeProperty("Font", False, TargetType::Function (0))]
	[Token(Token = "0x17000054")]
	public Font font
	{
		[Address(RVA = "0x1A8929C", Offset = "0x1A8929C", Length = "0xAC")]
		[Token(Token = "0x6000142")]
		 get { } //Length: 172
	}

	[NativeProperty("m_FontSize", False, TargetType::Field (1))]
	[Token(Token = "0x1700005D")]
	public int fontSize
	{
		[Address(RVA = "0x1A899EC", Offset = "0x1A899EC", Length = "0x90")]
		[Token(Token = "0x600014D")]
		 get { } //Length: 144
	}

	[NativeProperty("m_FontStyle", False, TargetType::Field (1))]
	[Token(Token = "0x1700005E")]
	public FontStyle fontStyle
	{
		[Address(RVA = "0x1A89AB8", Offset = "0x1A89AB8", Length = "0x90")]
		[Token(Token = "0x600014E")]
		 get { } //Length: 144
	}

	[NativeProperty("m_ImagePosition", False, TargetType::Field (1))]
	[Token(Token = "0x17000055")]
	public ImagePosition imagePosition
	{
		[Address(RVA = "0x1A89384", Offset = "0x1A89384", Length = "0x90")]
		[Token(Token = "0x6000143")]
		 get { } //Length: 144
	}

	[NativeProperty("m_ClipOffset", False, TargetType::Field (1))]
	[Token(Token = "0x17000060")]
	internal Vector2 Internal_clipOffset
	{
		[Address(RVA = "0x1A89C50", Offset = "0x1A89C50", Length = "0xA8")]
		[Token(Token = "0x6000150")]
		internal get { } //Length: 168
	}

	[Token(Token = "0x17000067")]
	public bool isHeightDependantOnWidth
	{
		[Address(RVA = "0x1A871B4", Offset = "0x1A871B4", Length = "0x40")]
		[Token(Token = "0x6000171")]
		 get { } //Length: 64
	}

	[Token(Token = "0x17000065")]
	public float lineHeight
	{
		[Address(RVA = "0x1A8A99C", Offset = "0x1A8A99C", Length = "0xD8")]
		[Token(Token = "0x6000167")]
		 get { } //Length: 216
	}

	[Token(Token = "0x17000063")]
	public RectOffset margin
	{
		[Address(RVA = "0x1A82E70", Offset = "0x1A82E70", Length = "0x80")]
		[Token(Token = "0x6000165")]
		 get { } //Length: 128
	}

	[Token(Token = "0x17000061")]
	public string name
	{
		[Address(RVA = "0x1A8189C", Offset = "0x1A8189C", Length = "0x24")]
		[Token(Token = "0x6000162")]
		 get { } //Length: 36
		[Address(RVA = "0x1A87C84", Offset = "0x1A87C84", Length = "0x8")]
		[Token(Token = "0x6000163")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000066")]
	public static GUIStyle none
	{
		[Address(RVA = "0x1A82EF0", Offset = "0x1A82EF0", Length = "0x88")]
		[Token(Token = "0x600016C")]
		 get { } //Length: 136
	}

	[Token(Token = "0x17000062")]
	public GUIStyleState normal
	{
		[Address(RVA = "0x1A88854", Offset = "0x1A88854", Length = "0x34")]
		[Token(Token = "0x6000164")]
		 get { } //Length: 52
	}

	[Token(Token = "0x17000064")]
	public RectOffset padding
	{
		[Address(RVA = "0x1A8A91C", Offset = "0x1A8A91C", Length = "0x80")]
		[Token(Token = "0x6000166")]
		 get { } //Length: 128
	}

	[NativeProperty("Name", False, TargetType::Function (0))]
	[Token(Token = "0x17000053")]
	internal string rawName
	{
		[Address(RVA = "0x1A88F1C", Offset = "0x1A88F1C", Length = "0x144")]
		[Token(Token = "0x6000140")]
		internal get { } //Length: 324
		[Address(RVA = "0x1A890A4", Offset = "0x1A890A4", Length = "0x1B4")]
		[Token(Token = "0x6000141")]
		internal set { } //Length: 436
	}

	[NativeProperty("m_RichText", False, TargetType::Field (1))]
	[Token(Token = "0x1700005F")]
	public bool richText
	{
		[Address(RVA = "0x1A89B84", Offset = "0x1A89B84", Length = "0x90")]
		[Token(Token = "0x600014F")]
		 get { } //Length: 144
	}

	[NativeProperty("m_StretchHeight", False, TargetType::Field (1))]
	[Token(Token = "0x1700005C")]
	public bool stretchHeight
	{
		[Address(RVA = "0x1A898DC", Offset = "0x1A898DC", Length = "0x90")]
		[Token(Token = "0x600014B")]
		 get { } //Length: 144
		[Address(RVA = "0x1A887B4", Offset = "0x1A887B4", Length = "0xA0")]
		[Token(Token = "0x600014C")]
		 set { } //Length: 160
	}

	[NativeProperty("m_StretchWidth", False, TargetType::Field (1))]
	[Token(Token = "0x1700005B")]
	public bool stretchWidth
	{
		[Address(RVA = "0x1A89810", Offset = "0x1A89810", Length = "0x90")]
		[Token(Token = "0x600014A")]
		 get { } //Length: 144
	}

	[NativeProperty("m_WordWrap", False, TargetType::Field (1))]
	[Token(Token = "0x17000057")]
	public bool wordWrap
	{
		[Address(RVA = "0x1A89600", Offset = "0x1A89600", Length = "0x90")]
		[Token(Token = "0x6000146")]
		 get { } //Length: 144
	}

	[Address(RVA = "0x1A8B638", Offset = "0x1A8B638", Length = "0x4C")]
	[Token(Token = "0x6000178")]
	private static GUIStyle() { }

	[Address(RVA = "0x1A87BFC", Offset = "0x1A87BFC", Length = "0x88")]
	[Token(Token = "0x6000160")]
	public GUIStyle() { }

	[Address(RVA = "0x1A8AF48", Offset = "0x1A8AF48", Length = "0x4")]
	[Token(Token = "0x600016F")]
	public float CalcHeight(GUIContent content, float width) { }

	[Address(RVA = "0x1A8B048", Offset = "0x1A8B048", Length = "0x28")]
	[Token(Token = "0x6000172")]
	public void CalcMinMaxWidth(GUIContent content, out float minWidth, out float maxWidth) { }

	[Address(RVA = "0x1A871F4", Offset = "0x1A871F4", Length = "0x40")]
	[Token(Token = "0x600016E")]
	internal Vector2 CalcSizeWithConstraints(GUIContent content, Vector2 constraints) { }

	[Address(RVA = "0x1A80460", Offset = "0x1A80460", Length = "0xD0")]
	[Token(Token = "0x600016A")]
	public void Draw(Rect position, GUIContent content, int controlID, bool on, bool hover) { }

	[Address(RVA = "0x1A811A4", Offset = "0x1A811A4", Length = "0x4")]
	[Token(Token = "0x6000169")]
	public void Draw(Rect position, GUIContent content, bool isHover, bool isActive, bool on, bool hasKeyboardFocus) { }

	[Address(RVA = "0x1A82F78", Offset = "0x1A82F78", Length = "0xC0")]
	[Token(Token = "0x6000168")]
	public void Draw(Rect position, bool isHover, bool isActive, bool on, bool hasKeyboardFocus) { }

	[Address(RVA = "0x1A8AB74", Offset = "0x1A8AB74", Length = "0x24")]
	[Token(Token = "0x600016B")]
	private void Draw(Rect position, GUIContent content, int controlId, bool isHover, bool isActive, bool on, bool hasKeyboardFocus) { }

	[Address(RVA = "0x1A8B548", Offset = "0x1A8B548", Length = "0x4C")]
	[RequiredByNativeCode]
	[Token(Token = "0x6000177")]
	internal static void EmptyManagedCache() { }

	[Address(RVA = "0x1A8A824", Offset = "0x1A8A824", Length = "0xF8")]
	[Token(Token = "0x6000161")]
	protected virtual void Finalize() { }

	[Address(RVA = "0x1A89450", Offset = "0x1A89450", Length = "0x90")]
	[Token(Token = "0x6000144")]
	public TextAnchor get_alignment() { }

	[Address(RVA = "0x1A894E0", Offset = "0x1A894E0", Length = "0x3C")]
	[Token(Token = "0x600017D")]
	private static TextAnchor get_alignment_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x1A896CC", Offset = "0x1A896CC", Length = "0x90")]
	[Token(Token = "0x6000147")]
	public TextClipping get_clipping() { }

	[Address(RVA = "0x1A8975C", Offset = "0x1A8975C", Length = "0x3C")]
	[Token(Token = "0x6000180")]
	private static TextClipping get_clipping_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x1A8234C", Offset = "0x1A8234C", Length = "0x90")]
	[Token(Token = "0x6000149")]
	public float get_fixedHeight() { }

	[Address(RVA = "0x1A897D4", Offset = "0x1A897D4", Length = "0x3C")]
	[Token(Token = "0x6000182")]
	private static float get_fixedHeight_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x1A822BC", Offset = "0x1A822BC", Length = "0x90")]
	[Token(Token = "0x6000148")]
	public float get_fixedWidth() { }

	[Address(RVA = "0x1A89798", Offset = "0x1A89798", Length = "0x3C")]
	[Token(Token = "0x6000181")]
	private static float get_fixedWidth_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x1A8929C", Offset = "0x1A8929C", Length = "0xAC")]
	[Token(Token = "0x6000142")]
	public Font get_font() { }

	[Address(RVA = "0x1A89348", Offset = "0x1A89348", Length = "0x3C")]
	[Token(Token = "0x600017B")]
	private static IntPtr get_font_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x1A899EC", Offset = "0x1A899EC", Length = "0x90")]
	[Token(Token = "0x600014D")]
	public int get_fontSize() { }

	[Address(RVA = "0x1A89A7C", Offset = "0x1A89A7C", Length = "0x3C")]
	[Token(Token = "0x6000186")]
	private static int get_fontSize_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x1A89AB8", Offset = "0x1A89AB8", Length = "0x90")]
	[Token(Token = "0x600014E")]
	public FontStyle get_fontStyle() { }

	[Address(RVA = "0x1A89B48", Offset = "0x1A89B48", Length = "0x3C")]
	[Token(Token = "0x6000187")]
	private static FontStyle get_fontStyle_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x1A89384", Offset = "0x1A89384", Length = "0x90")]
	[Token(Token = "0x6000143")]
	public ImagePosition get_imagePosition() { }

	[Address(RVA = "0x1A89414", Offset = "0x1A89414", Length = "0x3C")]
	[Token(Token = "0x600017C")]
	private static ImagePosition get_imagePosition_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x1A89C50", Offset = "0x1A89C50", Length = "0xA8")]
	[Token(Token = "0x6000150")]
	internal Vector2 get_Internal_clipOffset() { }

	[Address(RVA = "0x1A89CF8", Offset = "0x1A89CF8", Length = "0x44")]
	[Token(Token = "0x6000189")]
	private static void get_Internal_clipOffset_Injected(IntPtr _unity_self, out Vector2 ret) { }

	[Address(RVA = "0x1A871B4", Offset = "0x1A871B4", Length = "0x40")]
	[Token(Token = "0x6000171")]
	public bool get_isHeightDependantOnWidth() { }

	[Address(RVA = "0x1A8A99C", Offset = "0x1A8A99C", Length = "0xD8")]
	[Token(Token = "0x6000167")]
	public float get_lineHeight() { }

	[Address(RVA = "0x1A82E70", Offset = "0x1A82E70", Length = "0x80")]
	[Token(Token = "0x6000165")]
	public RectOffset get_margin() { }

	[Address(RVA = "0x1A8189C", Offset = "0x1A8189C", Length = "0x24")]
	[Token(Token = "0x6000162")]
	public string get_name() { }

	[Address(RVA = "0x1A82EF0", Offset = "0x1A82EF0", Length = "0x88")]
	[Token(Token = "0x600016C")]
	public static GUIStyle get_none() { }

	[Address(RVA = "0x1A88854", Offset = "0x1A88854", Length = "0x34")]
	[Token(Token = "0x6000164")]
	public GUIStyleState get_normal() { }

	[Address(RVA = "0x1A8A91C", Offset = "0x1A8A91C", Length = "0x80")]
	[Token(Token = "0x6000166")]
	public RectOffset get_padding() { }

	[Address(RVA = "0x1A88F1C", Offset = "0x1A88F1C", Length = "0x144")]
	[Token(Token = "0x6000140")]
	internal string get_rawName() { }

	[Address(RVA = "0x1A89060", Offset = "0x1A89060", Length = "0x44")]
	[Token(Token = "0x6000179")]
	private static void get_rawName_Injected(IntPtr _unity_self, out ManagedSpanWrapper ret) { }

	[Address(RVA = "0x1A89B84", Offset = "0x1A89B84", Length = "0x90")]
	[Token(Token = "0x600014F")]
	public bool get_richText() { }

	[Address(RVA = "0x1A89C14", Offset = "0x1A89C14", Length = "0x3C")]
	[Token(Token = "0x6000188")]
	private static bool get_richText_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x1A898DC", Offset = "0x1A898DC", Length = "0x90")]
	[Token(Token = "0x600014B")]
	public bool get_stretchHeight() { }

	[Address(RVA = "0x1A8996C", Offset = "0x1A8996C", Length = "0x3C")]
	[Token(Token = "0x6000184")]
	private static bool get_stretchHeight_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x1A89810", Offset = "0x1A89810", Length = "0x90")]
	[Token(Token = "0x600014A")]
	public bool get_stretchWidth() { }

	[Address(RVA = "0x1A898A0", Offset = "0x1A898A0", Length = "0x3C")]
	[Token(Token = "0x6000183")]
	private static bool get_stretchWidth_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x1A89600", Offset = "0x1A89600", Length = "0x90")]
	[Token(Token = "0x6000146")]
	public bool get_wordWrap() { }

	[Address(RVA = "0x1A89690", Offset = "0x1A89690", Length = "0x3C")]
	[Token(Token = "0x600017F")]
	private static bool get_wordWrap_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x1A8AC6C", Offset = "0x1A8AC6C", Length = "0x1B0")]
	[Token(Token = "0x600016D")]
	public Vector2 GetCursorPixelPosition(Rect position, GUIContent content, int cursorStringIndex) { }

	[Address(RVA = "0x1A8A73C", Offset = "0x1A8A73C", Length = "0x84")]
	[FreeFunction(Name = "GUIStyle::GetDefaultFont")]
	[Token(Token = "0x600015E")]
	internal static Font GetDefaultFont() { }

	[Address(RVA = "0x1A8A7C0", Offset = "0x1A8A7C0", Length = "0x28")]
	[Token(Token = "0x6000195")]
	private static IntPtr GetDefaultFont_Injected() { }

	[Address(RVA = "0x1A8B4F8", Offset = "0x1A8B4F8", Length = "0x30")]
	[RequiredByNativeCode]
	[Token(Token = "0x6000175")]
	internal static void GetDimensions(GUIStyle style, Color color, string content, Rect rect, ref Vector2 dimensions) { }

	[Address(RVA = "0x1A8B528", Offset = "0x1A8B528", Length = "0x20")]
	[RequiredByNativeCode]
	[Token(Token = "0x6000176")]
	internal static void GetLineHeight(GUIStyle style, ref float lineHeight) { }

	[Address(RVA = "0x1A8B134", Offset = "0x1A8B134", Length = "0x29C")]
	[RequiredByNativeCode]
	[Token(Token = "0x6000174")]
	internal static void GetMeshInfo(GUIStyle style, Color color, string content, Rect rect, ref MeshInfoBindings[] meshInfos, ref Vector2 dimensions, ref int generationId) { }

	[Address(RVA = "0x1A8AF4C", Offset = "0x1A8AF4C", Length = "0xF4")]
	[Token(Token = "0x6000170")]
	internal Vector2 GetPreferredSize(string content, Rect rect) { }

	[Address(RVA = "0x1A89E98", Offset = "0x1A89E98", Length = "0xA0")]
	[FreeFunction(Name = "GUIStyle_Bindings::GetRectOffsetPtr", HasExplicitThis = True)]
	[Token(Token = "0x6000154")]
	private IntPtr GetRectOffsetPtr(int idx) { }

	[Address(RVA = "0x1A89F38", Offset = "0x1A89F38", Length = "0x44")]
	[Token(Token = "0x600018B")]
	private static IntPtr GetRectOffsetPtr_Injected(IntPtr _unity_self, int idx) { }

	[Address(RVA = "0x1A89DB4", Offset = "0x1A89DB4", Length = "0xA0")]
	[FreeFunction(Name = "GUIStyle_Bindings::GetStyleStatePtr", IsThreadSafe = True, HasExplicitThis = True)]
	[Token(Token = "0x6000153")]
	private IntPtr GetStyleStatePtr(int idx) { }

	[Address(RVA = "0x1A89E54", Offset = "0x1A89E54", Length = "0x44")]
	[Token(Token = "0x600018A")]
	private static IntPtr GetStyleStatePtr_Injected(IntPtr _unity_self, int idx) { }

	[Address(RVA = "0x1A8A340", Offset = "0x1A8A340", Length = "0xB0")]
	[FreeFunction(Name = "GUIStyle_Bindings::Internal_CalcHeight", HasExplicitThis = True)]
	[Token(Token = "0x6000158")]
	private float Internal_CalcHeight(GUIContent content, float width) { }

	[Address(RVA = "0x1A8A3F0", Offset = "0x1A8A3F0", Length = "0x54")]
	[Token(Token = "0x600018F")]
	private static float Internal_CalcHeight_Injected(IntPtr _unity_self, GUIContent content, float width) { }

	[Address(RVA = "0x1A8A444", Offset = "0x1A8A444", Length = "0xB0")]
	[FreeFunction(Name = "GUIStyle_Bindings::Internal_CalcMinMaxWidth", HasExplicitThis = True)]
	[Token(Token = "0x6000159")]
	private Vector2 Internal_CalcMinMaxWidth(GUIContent content) { }

	[Address(RVA = "0x1A8A4F4", Offset = "0x1A8A4F4", Length = "0x54")]
	[Token(Token = "0x6000190")]
	private static void Internal_CalcMinMaxWidth_Injected(IntPtr _unity_self, GUIContent content, out Vector2 ret) { }

	[Address(RVA = "0x1A8A224", Offset = "0x1A8A224", Length = "0xC0")]
	[FreeFunction(Name = "GUIStyle_Bindings::Internal_CalcSizeWithConstraints", HasExplicitThis = True)]
	[Token(Token = "0x6000157")]
	internal Vector2 Internal_CalcSizeWithConstraints(GUIContent content, Vector2 maxSize) { }

	[Address(RVA = "0x1A8A2E4", Offset = "0x1A8A2E4", Length = "0x5C")]
	[Token(Token = "0x600018E")]
	private static void Internal_CalcSizeWithConstraints_Injected(IntPtr _unity_self, GUIContent content, in Vector2 maxSize, out Vector2 ret) { }

	[Address(RVA = "0x1A89D3C", Offset = "0x1A89D3C", Length = "0x3C")]
	[FreeFunction(Name = "GUIStyle_Bindings::Internal_Create", IsThreadSafe = True)]
	[Token(Token = "0x6000151")]
	private static IntPtr Internal_Create(GUIStyle self) { }

	[Address(RVA = "0x1A89D78", Offset = "0x1A89D78", Length = "0x3C")]
	[FreeFunction(Name = "GUIStyle_Bindings::Internal_Destroy", IsThreadSafe = True)]
	[Token(Token = "0x6000152")]
	private static void Internal_Destroy(IntPtr self) { }

	[Address(RVA = "0x1A8A7E8", Offset = "0x1A8A7E8", Length = "0x3C")]
	[FreeFunction(Name = "GUIStyle_Bindings::Internal_DestroyTextGenerator")]
	[Token(Token = "0x600015F")]
	internal static void Internal_DestroyTextGenerator(int meshInfoId) { }

	[Address(RVA = "0x1A89F7C", Offset = "0x1A89F7C", Length = "0xE8")]
	[FreeFunction(Name = "GUIStyle_Bindings::Internal_Draw", HasExplicitThis = True)]
	[Token(Token = "0x6000155")]
	private void Internal_Draw(Rect screenRect, GUIContent content, bool isHover, bool isActive, bool on, bool hasKeyboardFocus) { }

	[Address(RVA = "0x1A8A064", Offset = "0x1A8A064", Length = "0x84")]
	[Token(Token = "0x600018C")]
	private static void Internal_Draw_Injected(IntPtr _unity_self, in Rect screenRect, GUIContent content, bool isHover, bool isActive, bool on, bool hasKeyboardFocus) { }

	[Address(RVA = "0x1A8A0E8", Offset = "0x1A8A0E8", Length = "0xD0")]
	[FreeFunction(Name = "GUIStyle_Bindings::Internal_Draw2", HasExplicitThis = True)]
	[Token(Token = "0x6000156")]
	private void Internal_Draw2(Rect position, GUIContent content, int controlID, bool on) { }

	[Address(RVA = "0x1A8A1B8", Offset = "0x1A8A1B8", Length = "0x6C")]
	[Token(Token = "0x600018D")]
	private static void Internal_Draw2_Injected(IntPtr _unity_self, in Rect position, GUIContent content, int controlID, bool on) { }

	[Address(RVA = "0x1A8A548", Offset = "0x1A8A548", Length = "0xCC")]
	[FreeFunction(Name = "GUIStyle_Bindings::Internal_GetTextRectOffset", HasExplicitThis = True)]
	[Token(Token = "0x600015A")]
	internal Vector2 Internal_GetTextRectOffset(Rect screenRect, GUIContent content, Vector2 textSize) { }

	[Address(RVA = "0x1A8A614", Offset = "0x1A8A614", Length = "0x6C")]
	[Token(Token = "0x6000191")]
	private static void Internal_GetTextRectOffset_Injected(IntPtr _unity_self, in Rect screenRect, GUIContent content, in Vector2 textSize, out Vector2 ret) { }

	[Address(RVA = "0x1A811F8", Offset = "0x1A811F8", Length = "0x19C")]
	[FreeFunction(Name = "GUIStyle_Bindings::IsTooltipActive")]
	[Token(Token = "0x600015C")]
	internal static bool IsTooltipActive(string tooltip) { }

	[Address(RVA = "0x1A8A6C4", Offset = "0x1A8A6C4", Length = "0x3C")]
	[Token(Token = "0x6000193")]
	private static bool IsTooltipActive_Injected(ref ManagedSpanWrapper tooltip) { }

	[Address(RVA = "0x1A8951C", Offset = "0x1A8951C", Length = "0xA0")]
	[Token(Token = "0x6000145")]
	public void set_alignment(TextAnchor value) { }

	[Address(RVA = "0x1A895BC", Offset = "0x1A895BC", Length = "0x44")]
	[Token(Token = "0x600017E")]
	private static void set_alignment_Injected(IntPtr _unity_self, TextAnchor value) { }

	[Address(RVA = "0x1A87C84", Offset = "0x1A87C84", Length = "0x8")]
	[Token(Token = "0x6000163")]
	public void set_name(string value) { }

	[Address(RVA = "0x1A890A4", Offset = "0x1A890A4", Length = "0x1B4")]
	[Token(Token = "0x6000141")]
	internal void set_rawName(string value) { }

	[Address(RVA = "0x1A89258", Offset = "0x1A89258", Length = "0x44")]
	[Token(Token = "0x600017A")]
	private static void set_rawName_Injected(IntPtr _unity_self, ref ManagedSpanWrapper value) { }

	[Address(RVA = "0x1A887B4", Offset = "0x1A887B4", Length = "0xA0")]
	[Token(Token = "0x600014C")]
	public void set_stretchHeight(bool value) { }

	[Address(RVA = "0x1A899A8", Offset = "0x1A899A8", Length = "0x44")]
	[Token(Token = "0x6000185")]
	private static void set_stretchHeight_Injected(IntPtr _unity_self, bool value) { }

	[Address(RVA = "0x1A87938", Offset = "0x1A87938", Length = "0xA0")]
	[FreeFunction(Name = "GUIStyle::SetDefaultFont")]
	[Token(Token = "0x600015D")]
	internal static void SetDefaultFont(Font font) { }

	[Address(RVA = "0x1A8A700", Offset = "0x1A8A700", Length = "0x3C")]
	[Token(Token = "0x6000194")]
	private static void SetDefaultFont_Injected(IntPtr font) { }

	[Address(RVA = "0x1A81394", Offset = "0x1A81394", Length = "0x198")]
	[FreeFunction(Name = "GUIStyle_Bindings::SetMouseTooltip")]
	[Token(Token = "0x600015B")]
	internal static void SetMouseTooltip(string tooltip, Rect screenRect) { }

	[Address(RVA = "0x1A8A680", Offset = "0x1A8A680", Length = "0x44")]
	[Token(Token = "0x6000192")]
	private static void SetMouseTooltip_Injected(ref ManagedSpanWrapper tooltip, in Rect screenRect) { }

	[Address(RVA = "0x1A8B070", Offset = "0x1A8B070", Length = "0xC4")]
	[Token(Token = "0x6000173")]
	public virtual string ToString() { }

}

