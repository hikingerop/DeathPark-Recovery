namespace UnityEngine;

[AssetFileNameExtension("guiskin", new IL2CPP_TYPE_STRING[] {})]
[ExecuteInEditMode]
[RequiredByNativeCode]
[Token(Token = "0x2000015")]
public sealed class GUISkin : ScriptableObject
{
	[Token(Token = "0x2000016")]
	public sealed class SkinChangedDelegate : MulticastDelegate
	{

		[Address(RVA = "0x1A88A38", Offset = "0x1A88A38", Length = "0x88")]
		[Token(Token = "0x6000132")]
		public SkinChangedDelegate(object object, IntPtr method) { }

		[Address(RVA = "0x1A88AC0", Offset = "0x1A88AC0", Length = "0x14")]
		[Token(Token = "0x6000133")]
		public override void Invoke() { }

	}

	[Token(Token = "0x4000098")]
	internal static GUIStyle ms_Error; //Field offset: 0x0
	[Token(Token = "0x400009A")]
	internal static SkinChangedDelegate m_SkinChanged; //Field offset: 0x8
	[Token(Token = "0x400009B")]
	internal static GUISkin current; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[SerializeField]
	[Token(Token = "0x400007E")]
	private Font m_Font; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	[Token(Token = "0x400007F")]
	private GUIStyle m_box; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[SerializeField]
	[Token(Token = "0x4000080")]
	private GUIStyle m_button; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[SerializeField]
	[Token(Token = "0x4000081")]
	private GUIStyle m_toggle; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[SerializeField]
	[Token(Token = "0x4000082")]
	private GUIStyle m_label; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[SerializeField]
	[Token(Token = "0x4000083")]
	private GUIStyle m_textField; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[SerializeField]
	[Token(Token = "0x4000084")]
	private GUIStyle m_textArea; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[SerializeField]
	[Token(Token = "0x4000085")]
	private GUIStyle m_window; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[SerializeField]
	[Token(Token = "0x4000086")]
	private GUIStyle m_horizontalSlider; //Field offset: 0x58
	[FieldOffset(Offset = "0x60")]
	[SerializeField]
	[Token(Token = "0x4000087")]
	private GUIStyle m_horizontalSliderThumb; //Field offset: 0x60
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x4000088")]
	private GUIStyle m_horizontalSliderThumbExtent; //Field offset: 0x68
	[FieldOffset(Offset = "0x70")]
	[SerializeField]
	[Token(Token = "0x4000089")]
	private GUIStyle m_verticalSlider; //Field offset: 0x70
	[FieldOffset(Offset = "0x78")]
	[SerializeField]
	[Token(Token = "0x400008A")]
	private GUIStyle m_verticalSliderThumb; //Field offset: 0x78
	[FieldOffset(Offset = "0x80")]
	[Token(Token = "0x400008B")]
	private GUIStyle m_verticalSliderThumbExtent; //Field offset: 0x80
	[FieldOffset(Offset = "0x88")]
	[Token(Token = "0x400008C")]
	private GUIStyle m_SliderMixed; //Field offset: 0x88
	[FieldOffset(Offset = "0x90")]
	[SerializeField]
	[Token(Token = "0x400008D")]
	private GUIStyle m_horizontalScrollbar; //Field offset: 0x90
	[FieldOffset(Offset = "0x98")]
	[SerializeField]
	[Token(Token = "0x400008E")]
	private GUIStyle m_horizontalScrollbarThumb; //Field offset: 0x98
	[FieldOffset(Offset = "0xA0")]
	[SerializeField]
	[Token(Token = "0x400008F")]
	private GUIStyle m_horizontalScrollbarLeftButton; //Field offset: 0xA0
	[FieldOffset(Offset = "0xA8")]
	[SerializeField]
	[Token(Token = "0x4000090")]
	private GUIStyle m_horizontalScrollbarRightButton; //Field offset: 0xA8
	[FieldOffset(Offset = "0xB0")]
	[SerializeField]
	[Token(Token = "0x4000091")]
	private GUIStyle m_verticalScrollbar; //Field offset: 0xB0
	[FieldOffset(Offset = "0xB8")]
	[SerializeField]
	[Token(Token = "0x4000092")]
	private GUIStyle m_verticalScrollbarThumb; //Field offset: 0xB8
	[FieldOffset(Offset = "0xC0")]
	[SerializeField]
	[Token(Token = "0x4000093")]
	private GUIStyle m_verticalScrollbarUpButton; //Field offset: 0xC0
	[FieldOffset(Offset = "0xC8")]
	[SerializeField]
	[Token(Token = "0x4000094")]
	private GUIStyle m_verticalScrollbarDownButton; //Field offset: 0xC8
	[FieldOffset(Offset = "0xD0")]
	[SerializeField]
	[Token(Token = "0x4000095")]
	private GUIStyle m_ScrollView; //Field offset: 0xD0
	[FieldOffset(Offset = "0xD8")]
	[SerializeField]
	[Token(Token = "0x4000096")]
	internal GUIStyle[] m_CustomStyles; //Field offset: 0xD8
	[FieldOffset(Offset = "0xE0")]
	[SerializeField]
	[Token(Token = "0x4000097")]
	private GUISettings m_Settings; //Field offset: 0xE0
	[FieldOffset(Offset = "0xE8")]
	[Token(Token = "0x4000099")]
	private Dictionary<String, GUIStyle> m_Styles; //Field offset: 0xE8

	[Token(Token = "0x17000038")]
	public GUIStyle box
	{
		[Address(RVA = "0x1A80220", Offset = "0x1A80220", Length = "0x8")]
		[Token(Token = "0x60000FA")]
		 get { } //Length: 8
		[Address(RVA = "0x1A879D8", Offset = "0x1A879D8", Length = "0x8")]
		[Token(Token = "0x60000FB")]
		 set { } //Length: 8
	}

	[Token(Token = "0x1700003C")]
	public GUIStyle button
	{
		[Address(RVA = "0x1A853A0", Offset = "0x1A853A0", Length = "0x8")]
		[Token(Token = "0x6000102")]
		 get { } //Length: 8
		[Address(RVA = "0x1A87A08", Offset = "0x1A87A08", Length = "0x8")]
		[Token(Token = "0x6000103")]
		 set { } //Length: 8
	}

	[Token(Token = "0x1700004F")]
	public GUIStyle[] customStyles
	{
		[Address(RVA = "0x1A87B28", Offset = "0x1A87B28", Length = "0x8")]
		[Token(Token = "0x6000128")]
		 get { } //Length: 8
		[Address(RVA = "0x1A87B30", Offset = "0x1A87B30", Length = "0x8")]
		[Token(Token = "0x6000129")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000051")]
	internal static GUIStyle error
	{
		[Address(RVA = "0x1A87B40", Offset = "0x1A87B40", Length = "0xBC")]
		[Token(Token = "0x600012B")]
		internal get { } //Length: 188
	}

	[Token(Token = "0x17000037")]
	public Font font
	{
		[Address(RVA = "0x1A87868", Offset = "0x1A87868", Length = "0x8")]
		[Token(Token = "0x60000F8")]
		 get { } //Length: 8
		[Address(RVA = "0x1A87870", Offset = "0x1A87870", Length = "0xC8")]
		[Token(Token = "0x60000F9")]
		 set { } //Length: 200
	}

	[Token(Token = "0x17000046")]
	public GUIStyle horizontalScrollbar
	{
		[Address(RVA = "0x1A87A98", Offset = "0x1A87A98", Length = "0x8")]
		[Token(Token = "0x6000116")]
		 get { } //Length: 8
		[Address(RVA = "0x1A87AA0", Offset = "0x1A87AA0", Length = "0x8")]
		[Token(Token = "0x6000117")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000048")]
	public GUIStyle horizontalScrollbarLeftButton
	{
		[Address(RVA = "0x1A87AB8", Offset = "0x1A87AB8", Length = "0x8")]
		[Token(Token = "0x600011A")]
		 get { } //Length: 8
		[Address(RVA = "0x1A87AC0", Offset = "0x1A87AC0", Length = "0x8")]
		[Token(Token = "0x600011B")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000049")]
	public GUIStyle horizontalScrollbarRightButton
	{
		[Address(RVA = "0x1A87AC8", Offset = "0x1A87AC8", Length = "0x8")]
		[Token(Token = "0x600011C")]
		 get { } //Length: 8
		[Address(RVA = "0x1A87AD0", Offset = "0x1A87AD0", Length = "0x8")]
		[Token(Token = "0x600011D")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000047")]
	public GUIStyle horizontalScrollbarThumb
	{
		[Address(RVA = "0x1A87AA8", Offset = "0x1A87AA8", Length = "0x8")]
		[Token(Token = "0x6000118")]
		 get { } //Length: 8
		[Address(RVA = "0x1A87AB0", Offset = "0x1A87AB0", Length = "0x8")]
		[Token(Token = "0x6000119")]
		 set { } //Length: 8
	}

	[Token(Token = "0x1700003F")]
	public GUIStyle horizontalSlider
	{
		[Address(RVA = "0x1A87A28", Offset = "0x1A87A28", Length = "0x8")]
		[Token(Token = "0x6000108")]
		 get { } //Length: 8
		[Address(RVA = "0x1A87A30", Offset = "0x1A87A30", Length = "0x8")]
		[Token(Token = "0x6000109")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000040")]
	public GUIStyle horizontalSliderThumb
	{
		[Address(RVA = "0x1A87A38", Offset = "0x1A87A38", Length = "0x8")]
		[Token(Token = "0x600010A")]
		 get { } //Length: 8
		[Address(RVA = "0x1A87A40", Offset = "0x1A87A40", Length = "0x8")]
		[Token(Token = "0x600010B")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000041")]
	internal GUIStyle horizontalSliderThumbExtent
	{
		[Address(RVA = "0x1A87A48", Offset = "0x1A87A48", Length = "0x8")]
		[Token(Token = "0x600010C")]
		internal get { } //Length: 8
		[Address(RVA = "0x1A87A50", Offset = "0x1A87A50", Length = "0x8")]
		[Token(Token = "0x600010D")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x17000039")]
	public GUIStyle label
	{
		[Address(RVA = "0x1A7F054", Offset = "0x1A7F054", Length = "0x8")]
		[Token(Token = "0x60000FC")]
		 get { } //Length: 8
		[Address(RVA = "0x1A879E0", Offset = "0x1A879E0", Length = "0x8")]
		[Token(Token = "0x60000FD")]
		 set { } //Length: 8
	}

	[Token(Token = "0x1700004E")]
	public GUIStyle scrollView
	{
		[Address(RVA = "0x1A87B18", Offset = "0x1A87B18", Length = "0x8")]
		[Token(Token = "0x6000126")]
		 get { } //Length: 8
		[Address(RVA = "0x1A87B20", Offset = "0x1A87B20", Length = "0x8")]
		[Token(Token = "0x6000127")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000050")]
	public GUISettings settings
	{
		[Address(RVA = "0x1A87B38", Offset = "0x1A87B38", Length = "0x8")]
		[Token(Token = "0x600012A")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000042")]
	internal GUIStyle sliderMixed
	{
		[Address(RVA = "0x1A87A58", Offset = "0x1A87A58", Length = "0x8")]
		[Token(Token = "0x600010E")]
		internal get { } //Length: 8
		[Address(RVA = "0x1A87A60", Offset = "0x1A87A60", Length = "0x8")]
		[Token(Token = "0x600010F")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x1700003B")]
	public GUIStyle textArea
	{
		[Address(RVA = "0x1A879F8", Offset = "0x1A879F8", Length = "0x8")]
		[Token(Token = "0x6000100")]
		 get { } //Length: 8
		[Address(RVA = "0x1A87A00", Offset = "0x1A87A00", Length = "0x8")]
		[Token(Token = "0x6000101")]
		 set { } //Length: 8
	}

	[Token(Token = "0x1700003A")]
	public GUIStyle textField
	{
		[Address(RVA = "0x1A879E8", Offset = "0x1A879E8", Length = "0x8")]
		[Token(Token = "0x60000FE")]
		 get { } //Length: 8
		[Address(RVA = "0x1A879F0", Offset = "0x1A879F0", Length = "0x8")]
		[Token(Token = "0x60000FF")]
		 set { } //Length: 8
	}

	[Token(Token = "0x1700003D")]
	public GUIStyle toggle
	{
		[Address(RVA = "0x1A87A10", Offset = "0x1A87A10", Length = "0x8")]
		[Token(Token = "0x6000104")]
		 get { } //Length: 8
		[Address(RVA = "0x1A87A18", Offset = "0x1A87A18", Length = "0x8")]
		[Token(Token = "0x6000105")]
		 set { } //Length: 8
	}

	[Token(Token = "0x1700004A")]
	public GUIStyle verticalScrollbar
	{
		[Address(RVA = "0x1A87AD8", Offset = "0x1A87AD8", Length = "0x8")]
		[Token(Token = "0x600011E")]
		 get { } //Length: 8
		[Address(RVA = "0x1A87AE0", Offset = "0x1A87AE0", Length = "0x8")]
		[Token(Token = "0x600011F")]
		 set { } //Length: 8
	}

	[Token(Token = "0x1700004D")]
	public GUIStyle verticalScrollbarDownButton
	{
		[Address(RVA = "0x1A87B08", Offset = "0x1A87B08", Length = "0x8")]
		[Token(Token = "0x6000124")]
		 get { } //Length: 8
		[Address(RVA = "0x1A87B10", Offset = "0x1A87B10", Length = "0x8")]
		[Token(Token = "0x6000125")]
		 set { } //Length: 8
	}

	[Token(Token = "0x1700004B")]
	public GUIStyle verticalScrollbarThumb
	{
		[Address(RVA = "0x1A87AE8", Offset = "0x1A87AE8", Length = "0x8")]
		[Token(Token = "0x6000120")]
		 get { } //Length: 8
		[Address(RVA = "0x1A87AF0", Offset = "0x1A87AF0", Length = "0x8")]
		[Token(Token = "0x6000121")]
		 set { } //Length: 8
	}

	[Token(Token = "0x1700004C")]
	public GUIStyle verticalScrollbarUpButton
	{
		[Address(RVA = "0x1A87AF8", Offset = "0x1A87AF8", Length = "0x8")]
		[Token(Token = "0x6000122")]
		 get { } //Length: 8
		[Address(RVA = "0x1A87B00", Offset = "0x1A87B00", Length = "0x8")]
		[Token(Token = "0x6000123")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000043")]
	public GUIStyle verticalSlider
	{
		[Address(RVA = "0x1A87A68", Offset = "0x1A87A68", Length = "0x8")]
		[Token(Token = "0x6000110")]
		 get { } //Length: 8
		[Address(RVA = "0x1A87A70", Offset = "0x1A87A70", Length = "0x8")]
		[Token(Token = "0x6000111")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000044")]
	public GUIStyle verticalSliderThumb
	{
		[Address(RVA = "0x1A87A78", Offset = "0x1A87A78", Length = "0x8")]
		[Token(Token = "0x6000112")]
		 get { } //Length: 8
		[Address(RVA = "0x1A87A80", Offset = "0x1A87A80", Length = "0x8")]
		[Token(Token = "0x6000113")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000045")]
	internal GUIStyle verticalSliderThumbExtent
	{
		[Address(RVA = "0x1A87A88", Offset = "0x1A87A88", Length = "0x8")]
		[Token(Token = "0x6000114")]
		internal get { } //Length: 8
		[Address(RVA = "0x1A87A90", Offset = "0x1A87A90", Length = "0x8")]
		[Token(Token = "0x6000115")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x1700003E")]
	public GUIStyle window
	{
		[Address(RVA = "0x1A83CA4", Offset = "0x1A83CA4", Length = "0x8")]
		[Token(Token = "0x6000106")]
		 get { } //Length: 8
		[Address(RVA = "0x1A87A20", Offset = "0x1A87A20", Length = "0x8")]
		[Token(Token = "0x6000107")]
		 set { } //Length: 8
	}

	[Address(RVA = "0x1A876E8", Offset = "0x1A876E8", Length = "0xB4")]
	[Token(Token = "0x60000F5")]
	public GUISkin() { }

	[Address(RVA = "0x1A877A0", Offset = "0x1A877A0", Length = "0x7C")]
	[Token(Token = "0x600012C")]
	internal void Apply() { }

	[Address(RVA = "0x1A87C8C", Offset = "0x1A87C8C", Length = "0xB28")]
	[Token(Token = "0x600012D")]
	private void BuildStyleCache() { }

	[Address(RVA = "0x1A8781C", Offset = "0x1A8781C", Length = "0x4C")]
	[Token(Token = "0x60000F7")]
	internal static void CleanupRoots() { }

	[Address(RVA = "0x1A888F0", Offset = "0x1A888F0", Length = "0x88")]
	[Token(Token = "0x600012F")]
	public GUIStyle FindStyle(string styleName) { }

	[Address(RVA = "0x1A80220", Offset = "0x1A80220", Length = "0x8")]
	[Token(Token = "0x60000FA")]
	public GUIStyle get_box() { }

	[Address(RVA = "0x1A853A0", Offset = "0x1A853A0", Length = "0x8")]
	[Token(Token = "0x6000102")]
	public GUIStyle get_button() { }

	[Address(RVA = "0x1A87B28", Offset = "0x1A87B28", Length = "0x8")]
	[Token(Token = "0x6000128")]
	public GUIStyle[] get_customStyles() { }

	[Address(RVA = "0x1A87B40", Offset = "0x1A87B40", Length = "0xBC")]
	[Token(Token = "0x600012B")]
	internal static GUIStyle get_error() { }

	[Address(RVA = "0x1A87868", Offset = "0x1A87868", Length = "0x8")]
	[Token(Token = "0x60000F8")]
	public Font get_font() { }

	[Address(RVA = "0x1A87A98", Offset = "0x1A87A98", Length = "0x8")]
	[Token(Token = "0x6000116")]
	public GUIStyle get_horizontalScrollbar() { }

	[Address(RVA = "0x1A87AB8", Offset = "0x1A87AB8", Length = "0x8")]
	[Token(Token = "0x600011A")]
	public GUIStyle get_horizontalScrollbarLeftButton() { }

	[Address(RVA = "0x1A87AC8", Offset = "0x1A87AC8", Length = "0x8")]
	[Token(Token = "0x600011C")]
	public GUIStyle get_horizontalScrollbarRightButton() { }

	[Address(RVA = "0x1A87AA8", Offset = "0x1A87AA8", Length = "0x8")]
	[Token(Token = "0x6000118")]
	public GUIStyle get_horizontalScrollbarThumb() { }

	[Address(RVA = "0x1A87A28", Offset = "0x1A87A28", Length = "0x8")]
	[Token(Token = "0x6000108")]
	public GUIStyle get_horizontalSlider() { }

	[Address(RVA = "0x1A87A38", Offset = "0x1A87A38", Length = "0x8")]
	[Token(Token = "0x600010A")]
	public GUIStyle get_horizontalSliderThumb() { }

	[Address(RVA = "0x1A87A48", Offset = "0x1A87A48", Length = "0x8")]
	[Token(Token = "0x600010C")]
	internal GUIStyle get_horizontalSliderThumbExtent() { }

	[Address(RVA = "0x1A7F054", Offset = "0x1A7F054", Length = "0x8")]
	[Token(Token = "0x60000FC")]
	public GUIStyle get_label() { }

	[Address(RVA = "0x1A87B18", Offset = "0x1A87B18", Length = "0x8")]
	[Token(Token = "0x6000126")]
	public GUIStyle get_scrollView() { }

	[Address(RVA = "0x1A87B38", Offset = "0x1A87B38", Length = "0x8")]
	[Token(Token = "0x600012A")]
	public GUISettings get_settings() { }

	[Address(RVA = "0x1A87A58", Offset = "0x1A87A58", Length = "0x8")]
	[Token(Token = "0x600010E")]
	internal GUIStyle get_sliderMixed() { }

	[Address(RVA = "0x1A879F8", Offset = "0x1A879F8", Length = "0x8")]
	[Token(Token = "0x6000100")]
	public GUIStyle get_textArea() { }

	[Address(RVA = "0x1A879E8", Offset = "0x1A879E8", Length = "0x8")]
	[Token(Token = "0x60000FE")]
	public GUIStyle get_textField() { }

	[Address(RVA = "0x1A87A10", Offset = "0x1A87A10", Length = "0x8")]
	[Token(Token = "0x6000104")]
	public GUIStyle get_toggle() { }

	[Address(RVA = "0x1A87AD8", Offset = "0x1A87AD8", Length = "0x8")]
	[Token(Token = "0x600011E")]
	public GUIStyle get_verticalScrollbar() { }

	[Address(RVA = "0x1A87B08", Offset = "0x1A87B08", Length = "0x8")]
	[Token(Token = "0x6000124")]
	public GUIStyle get_verticalScrollbarDownButton() { }

	[Address(RVA = "0x1A87AE8", Offset = "0x1A87AE8", Length = "0x8")]
	[Token(Token = "0x6000120")]
	public GUIStyle get_verticalScrollbarThumb() { }

	[Address(RVA = "0x1A87AF8", Offset = "0x1A87AF8", Length = "0x8")]
	[Token(Token = "0x6000122")]
	public GUIStyle get_verticalScrollbarUpButton() { }

	[Address(RVA = "0x1A87A68", Offset = "0x1A87A68", Length = "0x8")]
	[Token(Token = "0x6000110")]
	public GUIStyle get_verticalSlider() { }

	[Address(RVA = "0x1A87A78", Offset = "0x1A87A78", Length = "0x8")]
	[Token(Token = "0x6000112")]
	public GUIStyle get_verticalSliderThumb() { }

	[Address(RVA = "0x1A87A88", Offset = "0x1A87A88", Length = "0x8")]
	[Token(Token = "0x6000114")]
	internal GUIStyle get_verticalSliderThumbExtent() { }

	[Address(RVA = "0x1A83CA4", Offset = "0x1A83CA4", Length = "0x8")]
	[Token(Token = "0x6000106")]
	public GUIStyle get_window() { }

	[Address(RVA = "0x1A88978", Offset = "0x1A88978", Length = "0xC0")]
	[Token(Token = "0x6000131")]
	public IEnumerator GetEnumerator() { }

	[Address(RVA = "0x1A818C0", Offset = "0x1A818C0", Length = "0x1EC")]
	[Token(Token = "0x600012E")]
	public GUIStyle GetStyle(string styleName) { }

	[Address(RVA = "0x1A7ECDC", Offset = "0x1A7ECDC", Length = "0xB0")]
	[Token(Token = "0x6000130")]
	internal void MakeCurrent() { }

	[Address(RVA = "0x1A8779C", Offset = "0x1A8779C", Length = "0x4")]
	[Token(Token = "0x60000F6")]
	internal void OnEnable() { }

	[Address(RVA = "0x1A879D8", Offset = "0x1A879D8", Length = "0x8")]
	[Token(Token = "0x60000FB")]
	public void set_box(GUIStyle value) { }

	[Address(RVA = "0x1A87A08", Offset = "0x1A87A08", Length = "0x8")]
	[Token(Token = "0x6000103")]
	public void set_button(GUIStyle value) { }

	[Address(RVA = "0x1A87B30", Offset = "0x1A87B30", Length = "0x8")]
	[Token(Token = "0x6000129")]
	public void set_customStyles(GUIStyle[] value) { }

	[Address(RVA = "0x1A87870", Offset = "0x1A87870", Length = "0xC8")]
	[Token(Token = "0x60000F9")]
	public void set_font(Font value) { }

	[Address(RVA = "0x1A87AA0", Offset = "0x1A87AA0", Length = "0x8")]
	[Token(Token = "0x6000117")]
	public void set_horizontalScrollbar(GUIStyle value) { }

	[Address(RVA = "0x1A87AC0", Offset = "0x1A87AC0", Length = "0x8")]
	[Token(Token = "0x600011B")]
	public void set_horizontalScrollbarLeftButton(GUIStyle value) { }

	[Address(RVA = "0x1A87AD0", Offset = "0x1A87AD0", Length = "0x8")]
	[Token(Token = "0x600011D")]
	public void set_horizontalScrollbarRightButton(GUIStyle value) { }

	[Address(RVA = "0x1A87AB0", Offset = "0x1A87AB0", Length = "0x8")]
	[Token(Token = "0x6000119")]
	public void set_horizontalScrollbarThumb(GUIStyle value) { }

	[Address(RVA = "0x1A87A30", Offset = "0x1A87A30", Length = "0x8")]
	[Token(Token = "0x6000109")]
	public void set_horizontalSlider(GUIStyle value) { }

	[Address(RVA = "0x1A87A40", Offset = "0x1A87A40", Length = "0x8")]
	[Token(Token = "0x600010B")]
	public void set_horizontalSliderThumb(GUIStyle value) { }

	[Address(RVA = "0x1A87A50", Offset = "0x1A87A50", Length = "0x8")]
	[Token(Token = "0x600010D")]
	internal void set_horizontalSliderThumbExtent(GUIStyle value) { }

	[Address(RVA = "0x1A879E0", Offset = "0x1A879E0", Length = "0x8")]
	[Token(Token = "0x60000FD")]
	public void set_label(GUIStyle value) { }

	[Address(RVA = "0x1A87B20", Offset = "0x1A87B20", Length = "0x8")]
	[Token(Token = "0x6000127")]
	public void set_scrollView(GUIStyle value) { }

	[Address(RVA = "0x1A87A60", Offset = "0x1A87A60", Length = "0x8")]
	[Token(Token = "0x600010F")]
	internal void set_sliderMixed(GUIStyle value) { }

	[Address(RVA = "0x1A87A00", Offset = "0x1A87A00", Length = "0x8")]
	[Token(Token = "0x6000101")]
	public void set_textArea(GUIStyle value) { }

	[Address(RVA = "0x1A879F0", Offset = "0x1A879F0", Length = "0x8")]
	[Token(Token = "0x60000FF")]
	public void set_textField(GUIStyle value) { }

	[Address(RVA = "0x1A87A18", Offset = "0x1A87A18", Length = "0x8")]
	[Token(Token = "0x6000105")]
	public void set_toggle(GUIStyle value) { }

	[Address(RVA = "0x1A87AE0", Offset = "0x1A87AE0", Length = "0x8")]
	[Token(Token = "0x600011F")]
	public void set_verticalScrollbar(GUIStyle value) { }

	[Address(RVA = "0x1A87B10", Offset = "0x1A87B10", Length = "0x8")]
	[Token(Token = "0x6000125")]
	public void set_verticalScrollbarDownButton(GUIStyle value) { }

	[Address(RVA = "0x1A87AF0", Offset = "0x1A87AF0", Length = "0x8")]
	[Token(Token = "0x6000121")]
	public void set_verticalScrollbarThumb(GUIStyle value) { }

	[Address(RVA = "0x1A87B00", Offset = "0x1A87B00", Length = "0x8")]
	[Token(Token = "0x6000123")]
	public void set_verticalScrollbarUpButton(GUIStyle value) { }

	[Address(RVA = "0x1A87A70", Offset = "0x1A87A70", Length = "0x8")]
	[Token(Token = "0x6000111")]
	public void set_verticalSlider(GUIStyle value) { }

	[Address(RVA = "0x1A87A80", Offset = "0x1A87A80", Length = "0x8")]
	[Token(Token = "0x6000113")]
	public void set_verticalSliderThumb(GUIStyle value) { }

	[Address(RVA = "0x1A87A90", Offset = "0x1A87A90", Length = "0x8")]
	[Token(Token = "0x6000115")]
	internal void set_verticalSliderThumbExtent(GUIStyle value) { }

	[Address(RVA = "0x1A87A20", Offset = "0x1A87A20", Length = "0x8")]
	[Token(Token = "0x6000107")]
	public void set_window(GUIStyle value) { }

}

