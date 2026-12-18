namespace UnityEngine;

[NativeHeader("Modules/IMGUI/GUI.bindings.h")]
[NativeHeader("Modules/IMGUI/GUISkin.bindings.h")]
[Token(Token = "0x2000008")]
public class GUI
{
	[Token(Token = "0x2000009")]
	internal sealed class WindowFunction : MulticastDelegate
	{

		[Address(RVA = "0x1A84718", Offset = "0x1A84718", Length = "0x8C")]
		[Token(Token = "0x60000A9")]
		public WindowFunction(object object, IntPtr method) { }

		[Address(RVA = "0x1A847A4", Offset = "0x1A847A4", Length = "0x14")]
		[Token(Token = "0x60000AA")]
		public override void Invoke(int id) { }

	}

	[Token(Token = "0x400003D")]
	private static int s_ScrollControlId; //Field offset: 0x0
	[Token(Token = "0x400003E")]
	private static int s_HotTextField; //Field offset: 0x4
	[Token(Token = "0x400003F")]
	private static readonly int s_BoxHash; //Field offset: 0x8
	[Token(Token = "0x4000040")]
	private static readonly int s_ButonHash; //Field offset: 0xC
	[Token(Token = "0x4000041")]
	private static readonly int s_RepeatButtonHash; //Field offset: 0x10
	[Token(Token = "0x4000042")]
	private static readonly int s_ToggleHash; //Field offset: 0x14
	[Token(Token = "0x4000043")]
	private static readonly int s_ButtonGridHash; //Field offset: 0x18
	[Token(Token = "0x4000044")]
	private static readonly int s_SliderHash; //Field offset: 0x1C
	[Token(Token = "0x4000045")]
	private static readonly int s_BeginGroupHash; //Field offset: 0x20
	[Token(Token = "0x4000046")]
	private static readonly int s_ScrollviewHash; //Field offset: 0x24
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[Token(Token = "0x4000047")]
	private static int <scrollTroughSide>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[Token(Token = "0x4000048")]
	private static DateTime <nextScrollStepTime>k__BackingField; //Field offset: 0x30
	[Token(Token = "0x4000049")]
	private static GUISkin s_Skin; //Field offset: 0x38
	[Token(Token = "0x400004A")]
	internal static Rect s_ToolTipRect; //Field offset: 0x40
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[Token(Token = "0x400004B")]
	private static GenericStack <scrollViewStates>k__BackingField; //Field offset: 0x50

	[Token(Token = "0x17000022")]
	public static Color backgroundColor
	{
		[Address(RVA = "0x1A7DCA8", Offset = "0x1A7DCA8", Length = "0x88")]
		[Token(Token = "0x6000063")]
		 get { } //Length: 136
		[Address(RVA = "0x1A7DD6C", Offset = "0x1A7DD6C", Length = "0x84")]
		[Token(Token = "0x6000064")]
		 set { } //Length: 132
	}

	[Token(Token = "0x17000027")]
	internal static Material blendMaterial
	{
		[Address(RVA = "0x1A7E0A0", Offset = "0x1A7E0A0", Length = "0x84")]
		[FreeFunction("GetGUIBlendMaterial")]
		[Token(Token = "0x600006C")]
		internal get { } //Length: 132
	}

	[Token(Token = "0x17000028")]
	internal static Material blitMaterial
	{
		[Address(RVA = "0x1A7E14C", Offset = "0x1A7E14C", Length = "0x84")]
		[FreeFunction("GetGUIBlitMaterial")]
		[Token(Token = "0x600006D")]
		internal get { } //Length: 132
	}

	[Token(Token = "0x17000024")]
	public static bool changed
	{
		[Address(RVA = "0x1A7DFB0", Offset = "0x1A7DFB0", Length = "0x28")]
		[Token(Token = "0x6000067")]
		 get { } //Length: 40
		[Address(RVA = "0x1A7DFD8", Offset = "0x1A7DFD8", Length = "0x3C")]
		[Token(Token = "0x6000068")]
		 set { } //Length: 60
	}

	[Token(Token = "0x17000021")]
	public static Color color
	{
		[Address(RVA = "0x1A7DB24", Offset = "0x1A7DB24", Length = "0x88")]
		[Token(Token = "0x6000061")]
		 get { } //Length: 136
		[Address(RVA = "0x1A7DBE8", Offset = "0x1A7DBE8", Length = "0x84")]
		[Token(Token = "0x6000062")]
		 set { } //Length: 132
	}

	[Token(Token = "0x17000023")]
	public static Color contentColor
	{
		[Address(RVA = "0x1A7DE2C", Offset = "0x1A7DE2C", Length = "0x88")]
		[Token(Token = "0x6000065")]
		 get { } //Length: 136
		[Address(RVA = "0x1A7DEF0", Offset = "0x1A7DEF0", Length = "0x84")]
		[Token(Token = "0x6000066")]
		 set { } //Length: 132
	}

	[Token(Token = "0x17000025")]
	public static bool enabled
	{
		[Address(RVA = "0x1A7E014", Offset = "0x1A7E014", Length = "0x28")]
		[Token(Token = "0x6000069")]
		 get { } //Length: 40
		[Address(RVA = "0x1A7E03C", Offset = "0x1A7E03C", Length = "0x3C")]
		[Token(Token = "0x600006A")]
		 set { } //Length: 60
	}

	[Token(Token = "0x1700002E")]
	public static Matrix4x4 matrix
	{
		[Address(RVA = "0x1A7ED8C", Offset = "0x1A7ED8C", Length = "0x74")]
		[Token(Token = "0x600007D")]
		 get { } //Length: 116
		[Address(RVA = "0x1A7EE64", Offset = "0x1A7EE64", Length = "0x4C")]
		[Token(Token = "0x600007E")]
		 set { } //Length: 76
	}

	[Token(Token = "0x1700002C")]
	internal static DateTime nextScrollStepTime
	{
		[Address(RVA = "0x1A7E900", Offset = "0x1A7E900", Length = "0x58")]
		[CompilerGenerated]
		[Token(Token = "0x6000078")]
		internal get { } //Length: 88
		[Address(RVA = "0x1A7E958", Offset = "0x1A7E958", Length = "0x5C")]
		[CompilerGenerated]
		[Token(Token = "0x6000079")]
		internal set { } //Length: 92
	}

	[Token(Token = "0x17000029")]
	internal static Material roundedRectMaterial
	{
		[Address(RVA = "0x1A7E1F8", Offset = "0x1A7E1F8", Length = "0x84")]
		[FreeFunction("GetGUIRoundedRectMaterial")]
		[Token(Token = "0x600006E")]
		internal get { } //Length: 132
	}

	[Token(Token = "0x1700002A")]
	internal static Material roundedRectWithColorPerBorderMaterial
	{
		[Address(RVA = "0x1A7E2A4", Offset = "0x1A7E2A4", Length = "0x84")]
		[FreeFunction("GetGUIRoundedRectWithColorPerBorderMaterial")]
		[Token(Token = "0x600006F")]
		internal get { } //Length: 132
	}

	[Token(Token = "0x1700002B")]
	internal static int scrollTroughSide
	{
		[Address(RVA = "0x1A7E84C", Offset = "0x1A7E84C", Length = "0x58")]
		[CompilerGenerated]
		[Token(Token = "0x6000076")]
		internal get { } //Length: 88
		[Address(RVA = "0x1A7E8A4", Offset = "0x1A7E8A4", Length = "0x5C")]
		[CompilerGenerated]
		[Token(Token = "0x6000077")]
		internal set { } //Length: 92
	}

	[Token(Token = "0x1700002F")]
	internal static GenericStack scrollViewStates
	{
		[Address(RVA = "0x1A823DC", Offset = "0x1A823DC", Length = "0x58")]
		[CompilerGenerated]
		[Token(Token = "0x6000098")]
		internal get { } //Length: 88
	}

	[Token(Token = "0x1700002D")]
	public static GUISkin skin
	{
		[Address(RVA = "0x1A7EBB4", Offset = "0x1A7EBB4", Length = "0x80")]
		[Token(Token = "0x600007B")]
		 get { } //Length: 128
		[Address(RVA = "0x1A7E9B4", Offset = "0x1A7E9B4", Length = "0x7C")]
		[Token(Token = "0x600007A")]
		 set { } //Length: 124
	}

	[Token(Token = "0x17000026")]
	internal static bool usePageScrollbars
	{
		[Address(RVA = "0x1A7E078", Offset = "0x1A7E078", Length = "0x28")]
		[Token(Token = "0x600006B")]
		internal get { } //Length: 40
	}

	[Address(RVA = "0x1A7E59C", Offset = "0x1A7E59C", Length = "0x2B0")]
	[Token(Token = "0x6000075")]
	private static GUI() { }

	[Address(RVA = "0x1A82434", Offset = "0x1A82434", Length = "0x9D8")]
	[Token(Token = "0x6000099")]
	internal static Vector2 BeginScrollView(Rect position, Vector2 scrollPosition, Rect viewRect, bool alwaysShowHorizontal, bool alwaysShowVertical, GUIStyle horizontalScrollbar, GUIStyle verticalScrollbar, GUIStyle background) { }

	[Address(RVA = "0x1A80228", Offset = "0x1A80228", Length = "0x19C")]
	[Token(Token = "0x600008C")]
	public static void Box(Rect position, GUIContent content, GUIStyle style) { }

	[Address(RVA = "0x1A80150", Offset = "0x1A80150", Length = "0xD0")]
	[Token(Token = "0x600008B")]
	public static void Box(Rect position, string text) { }

	[Address(RVA = "0x1A806BC", Offset = "0x1A806BC", Length = "0xC4")]
	[Token(Token = "0x600008E")]
	internal static bool Button(Rect position, int id, GUIContent content, GUIStyle style) { }

	[Address(RVA = "0x1A80530", Offset = "0x1A80530", Length = "0xE4")]
	[Token(Token = "0x600008D")]
	public static bool Button(Rect position, GUIContent content, GUIStyle style) { }

	[Address(RVA = "0x1A80048", Offset = "0x1A80048", Length = "0x108")]
	[Token(Token = "0x600008A")]
	internal static bool CalculateScaledTextureRects(Rect position, ScaleMode scaleMode, float imageAspect, ref Rect outScreenRect, ref Rect outSourceRect) { }

	[Address(RVA = "0x1A83DA8", Offset = "0x1A83DA8", Length = "0x27C")]
	[RequiredByNativeCode]
	[Token(Token = "0x600009D")]
	internal static void CallWindowDelegate(WindowFunction func, int id, int instanceID, GUISkin _skin, int forceRect, float width, float height, GUIStyle style) { }

	[Address(RVA = "0x1A80780", Offset = "0x1A80780", Length = "0x10C")]
	[Token(Token = "0x6000092")]
	internal static bool DoButton(Rect position, int id, GUIContent content, GUIStyle style) { }

	[Address(RVA = "0x1A80CF8", Offset = "0x1A80CF8", Length = "0x390")]
	[Token(Token = "0x6000090")]
	internal static bool DoControl(Rect position, int id, bool on, bool hover, GUIContent content, GUIStyle style) { }

	[Address(RVA = "0x1A7F118", Offset = "0x1A7F118", Length = "0x28C")]
	[Token(Token = "0x6000091")]
	private static void DoLabel(Rect position, GUIContent content, GUIStyle style) { }

	[Address(RVA = "0x1A8088C", Offset = "0x1A8088C", Length = "0x390")]
	[Token(Token = "0x600008F")]
	private static bool DoRepeatButton(Rect position, GUIContent content, GUIStyle style, FocusType focusType) { }

	[Address(RVA = "0x1A7EAEC", Offset = "0x1A7EAEC", Length = "0xC8")]
	[Token(Token = "0x600007C")]
	internal static void DoSetSkin(GUISkin newSkin) { }

	[Address(RVA = "0x1A83CAC", Offset = "0x1A83CAC", Length = "0xFC")]
	[Token(Token = "0x600009C")]
	private static Rect DoWindow(int id, Rect clientRect, WindowFunction func, GUIContent title, GUIStyle style, GUISkin skin, bool forceRectOnLayout) { }

	[Address(RVA = "0x1A7F74C", Offset = "0x1A7F74C", Length = "0x120")]
	[Token(Token = "0x6000086")]
	public static void DrawTexture(Rect position, Texture image, ScaleMode scaleMode, bool alphaBlend, float imageAspect, Color color, Vector4 borderWidths, float borderRadius) { }

	[Address(RVA = "0x1A7F86C", Offset = "0x1A7F86C", Length = "0x150")]
	[Token(Token = "0x6000087")]
	public static void DrawTexture(Rect position, Texture image, ScaleMode scaleMode, bool alphaBlend, float imageAspect, Color color, Vector4 borderWidths, Vector4 borderRadiuses) { }

	[Address(RVA = "0x1A7F9BC", Offset = "0x1A7F9BC", Length = "0x158")]
	[Token(Token = "0x6000088")]
	internal static void DrawTexture(Rect position, Texture image, ScaleMode scaleMode, bool alphaBlend, float imageAspect, Color color, Vector4 borderWidths, Vector4 borderRadiuses, bool drawSmoothCorners) { }

	[Address(RVA = "0x1A7FB14", Offset = "0x1A7FB14", Length = "0x534")]
	[Token(Token = "0x6000089")]
	internal static void DrawTexture(Rect position, Texture image, ScaleMode scaleMode, bool alphaBlend, float imageAspect, Color leftColor, Color topColor, Color rightColor, Color bottomColor, Vector4 borderWidths, Vector4 borderRadiuses, bool drawSmoothCorners) { }

	[Address(RVA = "0x1A7F4C4", Offset = "0x1A7F4C4", Length = "0xA0")]
	[Token(Token = "0x6000083")]
	public static void DrawTexture(Rect position, Texture image, ScaleMode scaleMode, bool alphaBlend) { }

	[Address(RVA = "0x1A7F634", Offset = "0x1A7F634", Length = "0x118")]
	[Token(Token = "0x6000085")]
	public static void DrawTexture(Rect position, Texture image, ScaleMode scaleMode, bool alphaBlend, float imageAspect, Color color, float borderWidth, float borderRadius) { }

	[Address(RVA = "0x1A7F564", Offset = "0x1A7F564", Length = "0xD0")]
	[Token(Token = "0x6000084")]
	public static void DrawTexture(Rect position, Texture image, ScaleMode scaleMode, bool alphaBlend, float imageAspect) { }

	[Address(RVA = "0x1A7F42C", Offset = "0x1A7F42C", Length = "0x98")]
	[Token(Token = "0x6000082")]
	public static void DrawTexture(Rect position, Texture image, ScaleMode scaleMode) { }

	[Address(RVA = "0x1A7F3A4", Offset = "0x1A7F3A4", Length = "0x88")]
	[Token(Token = "0x6000081")]
	public static void DrawTexture(Rect position, Texture image) { }

	[Address(RVA = "0x1A8303C", Offset = "0x1A8303C", Length = "0xB28")]
	[Token(Token = "0x600009A")]
	public static void EndScrollView(bool handleScrollWheel) { }

	[Address(RVA = "0x1A7DCA8", Offset = "0x1A7DCA8", Length = "0x88")]
	[Token(Token = "0x6000063")]
	public static Color get_backgroundColor() { }

	[Address(RVA = "0x1A7DD30", Offset = "0x1A7DD30", Length = "0x3C")]
	[Token(Token = "0x60000A0")]
	private static void get_backgroundColor_Injected(out Color ret) { }

	[Address(RVA = "0x1A7E0A0", Offset = "0x1A7E0A0", Length = "0x84")]
	[FreeFunction("GetGUIBlendMaterial")]
	[Token(Token = "0x600006C")]
	internal static Material get_blendMaterial() { }

	[Address(RVA = "0x1A7E124", Offset = "0x1A7E124", Length = "0x28")]
	[Token(Token = "0x60000A4")]
	private static IntPtr get_blendMaterial_Injected() { }

	[Address(RVA = "0x1A7E14C", Offset = "0x1A7E14C", Length = "0x84")]
	[FreeFunction("GetGUIBlitMaterial")]
	[Token(Token = "0x600006D")]
	internal static Material get_blitMaterial() { }

	[Address(RVA = "0x1A7E1D0", Offset = "0x1A7E1D0", Length = "0x28")]
	[Token(Token = "0x60000A5")]
	private static IntPtr get_blitMaterial_Injected() { }

	[Address(RVA = "0x1A7DFB0", Offset = "0x1A7DFB0", Length = "0x28")]
	[Token(Token = "0x6000067")]
	public static bool get_changed() { }

	[Address(RVA = "0x1A7DB24", Offset = "0x1A7DB24", Length = "0x88")]
	[Token(Token = "0x6000061")]
	public static Color get_color() { }

	[Address(RVA = "0x1A7DBAC", Offset = "0x1A7DBAC", Length = "0x3C")]
	[Token(Token = "0x600009E")]
	private static void get_color_Injected(out Color ret) { }

	[Address(RVA = "0x1A7DE2C", Offset = "0x1A7DE2C", Length = "0x88")]
	[Token(Token = "0x6000065")]
	public static Color get_contentColor() { }

	[Address(RVA = "0x1A7DEB4", Offset = "0x1A7DEB4", Length = "0x3C")]
	[Token(Token = "0x60000A2")]
	private static void get_contentColor_Injected(out Color ret) { }

	[Address(RVA = "0x1A7E014", Offset = "0x1A7E014", Length = "0x28")]
	[Token(Token = "0x6000069")]
	public static bool get_enabled() { }

	[Address(RVA = "0x1A7ED8C", Offset = "0x1A7ED8C", Length = "0x74")]
	[Token(Token = "0x600007D")]
	public static Matrix4x4 get_matrix() { }

	[Address(RVA = "0x1A7E900", Offset = "0x1A7E900", Length = "0x58")]
	[CompilerGenerated]
	[Token(Token = "0x6000078")]
	internal static DateTime get_nextScrollStepTime() { }

	[Address(RVA = "0x1A7E1F8", Offset = "0x1A7E1F8", Length = "0x84")]
	[FreeFunction("GetGUIRoundedRectMaterial")]
	[Token(Token = "0x600006E")]
	internal static Material get_roundedRectMaterial() { }

	[Address(RVA = "0x1A7E27C", Offset = "0x1A7E27C", Length = "0x28")]
	[Token(Token = "0x60000A6")]
	private static IntPtr get_roundedRectMaterial_Injected() { }

	[Address(RVA = "0x1A7E2A4", Offset = "0x1A7E2A4", Length = "0x84")]
	[FreeFunction("GetGUIRoundedRectWithColorPerBorderMaterial")]
	[Token(Token = "0x600006F")]
	internal static Material get_roundedRectWithColorPerBorderMaterial() { }

	[Address(RVA = "0x1A7E328", Offset = "0x1A7E328", Length = "0x28")]
	[Token(Token = "0x60000A7")]
	private static IntPtr get_roundedRectWithColorPerBorderMaterial_Injected() { }

	[Address(RVA = "0x1A7E84C", Offset = "0x1A7E84C", Length = "0x58")]
	[CompilerGenerated]
	[Token(Token = "0x6000076")]
	internal static int get_scrollTroughSide() { }

	[Address(RVA = "0x1A823DC", Offset = "0x1A823DC", Length = "0x58")]
	[CompilerGenerated]
	[Token(Token = "0x6000098")]
	internal static GenericStack get_scrollViewStates() { }

	[Address(RVA = "0x1A7EBB4", Offset = "0x1A7EBB4", Length = "0x80")]
	[Token(Token = "0x600007B")]
	public static GUISkin get_skin() { }

	[Address(RVA = "0x1A7E078", Offset = "0x1A7E078", Length = "0x28")]
	[Token(Token = "0x600006B")]
	internal static bool get_usePageScrollbars() { }

	[Address(RVA = "0x1A7E350", Offset = "0x1A7E350", Length = "0x3C")]
	[Token(Token = "0x6000070")]
	internal static void GrabMouseControl(int id) { }

	[Address(RVA = "0x1A7E38C", Offset = "0x1A7E38C", Length = "0x3C")]
	[Token(Token = "0x6000071")]
	internal static bool HasMouseControl(int id) { }

	[Address(RVA = "0x1A816CC", Offset = "0x1A816CC", Length = "0x1D0")]
	[Token(Token = "0x6000094")]
	public static float HorizontalScrollbar(Rect position, float value, float size, float leftValue, float rightValue, GUIStyle style) { }

	[Address(RVA = "0x1A7E418", Offset = "0x1A7E418", Length = "0xE8")]
	[Token(Token = "0x6000074")]
	private static Rect Internal_DoWindow(int id, int instanceID, Rect clientRect, WindowFunction func, GUIContent title, GUIStyle style, object skin, bool forceRectOnLayout) { }

	[Address(RVA = "0x1A7E500", Offset = "0x1A7E500", Length = "0x9C")]
	[Token(Token = "0x60000A8")]
	private static void Internal_DoWindow_Injected(int id, int instanceID, in Rect clientRect, WindowFunction func, GUIContent title, GUIStyle style, object skin, bool forceRectOnLayout, out Rect ret) { }

	[Address(RVA = "0x1A7E3F0", Offset = "0x1A7E3F0", Length = "0x28")]
	[Token(Token = "0x6000073")]
	internal static void InternalRepaintEditorWindow() { }

	[Address(RVA = "0x1A7F05C", Offset = "0x1A7F05C", Length = "0xBC")]
	[Token(Token = "0x6000080")]
	public static void Label(Rect position, GUIContent content, GUIStyle style) { }

	[Address(RVA = "0x1A7EEEC", Offset = "0x1A7EEEC", Length = "0xD0")]
	[Token(Token = "0x600007F")]
	public static void Label(Rect position, string text) { }

	[Address(RVA = "0x1A7E3C8", Offset = "0x1A7E3C8", Length = "0x28")]
	[Token(Token = "0x6000072")]
	internal static void ReleaseMouseControl() { }

	[Address(RVA = "0x1A81AAC", Offset = "0x1A81AAC", Length = "0x380")]
	[Token(Token = "0x6000097")]
	internal static float Scroller(Rect position, float value, float size, float leftValue, float rightValue, GUIStyle slider, GUIStyle thumb, GUIStyle leftButton, GUIStyle rightButton, bool horiz) { }

	[Address(RVA = "0x1A81E2C", Offset = "0x1A81E2C", Length = "0x2C0")]
	[Token(Token = "0x6000095")]
	internal static bool ScrollerRepeatButton(int scrollerID, Rect rect, GUIStyle style) { }

	[Address(RVA = "0x1A7DD6C", Offset = "0x1A7DD6C", Length = "0x84")]
	[Token(Token = "0x6000064")]
	public static void set_backgroundColor(Color value) { }

	[Address(RVA = "0x1A7DDF0", Offset = "0x1A7DDF0", Length = "0x3C")]
	[Token(Token = "0x60000A1")]
	private static void set_backgroundColor_Injected(in Color value) { }

	[Address(RVA = "0x1A7DFD8", Offset = "0x1A7DFD8", Length = "0x3C")]
	[Token(Token = "0x6000068")]
	public static void set_changed(bool value) { }

	[Address(RVA = "0x1A7DBE8", Offset = "0x1A7DBE8", Length = "0x84")]
	[Token(Token = "0x6000062")]
	public static void set_color(Color value) { }

	[Address(RVA = "0x1A7DC6C", Offset = "0x1A7DC6C", Length = "0x3C")]
	[Token(Token = "0x600009F")]
	private static void set_color_Injected(in Color value) { }

	[Address(RVA = "0x1A7DEF0", Offset = "0x1A7DEF0", Length = "0x84")]
	[Token(Token = "0x6000066")]
	public static void set_contentColor(Color value) { }

	[Address(RVA = "0x1A7DF74", Offset = "0x1A7DF74", Length = "0x3C")]
	[Token(Token = "0x60000A3")]
	private static void set_contentColor_Injected(in Color value) { }

	[Address(RVA = "0x1A7E03C", Offset = "0x1A7E03C", Length = "0x3C")]
	[Token(Token = "0x600006A")]
	public static void set_enabled(bool value) { }

	[Address(RVA = "0x1A7EE64", Offset = "0x1A7EE64", Length = "0x4C")]
	[Token(Token = "0x600007E")]
	public static void set_matrix(Matrix4x4 value) { }

	[Address(RVA = "0x1A7E958", Offset = "0x1A7E958", Length = "0x5C")]
	[CompilerGenerated]
	[Token(Token = "0x6000079")]
	internal static void set_nextScrollStepTime(DateTime value) { }

	[Address(RVA = "0x1A7E8A4", Offset = "0x1A7E8A4", Length = "0x5C")]
	[CompilerGenerated]
	[Token(Token = "0x6000077")]
	internal static void set_scrollTroughSide(int value) { }

	[Address(RVA = "0x1A7E9B4", Offset = "0x1A7E9B4", Length = "0x7C")]
	[Token(Token = "0x600007A")]
	public static void set_skin(GUISkin value) { }

	[Address(RVA = "0x1A8152C", Offset = "0x1A8152C", Length = "0x1A0")]
	[Token(Token = "0x6000093")]
	public static float Slider(Rect position, float value, float size, float start, float end, GUIStyle slider, GUIStyle thumb, bool horiz, int id, GUIStyle thumbExtent = null) { }

	[Address(RVA = "0x1A820EC", Offset = "0x1A820EC", Length = "0x1D0")]
	[Token(Token = "0x6000096")]
	public static float VerticalScrollbar(Rect position, float value, float size, float topValue, float bottomValue, GUIStyle style) { }

	[Address(RVA = "0x1A83B8C", Offset = "0x1A83B8C", Length = "0x118")]
	[Token(Token = "0x600009B")]
	public static Rect Window(int id, Rect clientRect, WindowFunction func, string text) { }

}

