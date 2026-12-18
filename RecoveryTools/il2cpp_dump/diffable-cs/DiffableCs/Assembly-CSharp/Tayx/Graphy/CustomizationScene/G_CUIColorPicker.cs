namespace Tayx.Graphy.CustomizationScene;

[Token(Token = "0x2000280")]
public class G_CUIColorPicker : MonoBehaviour
{
	[CompilerGenerated]
	[Token(Token = "0x2000281")]
	private sealed class <>c__DisplayClass13_0
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000A4B")]
		public Texture2D satvalTex; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000A4C")]
		public Color[] satvalColors; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000A4D")]
		public float Hue; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000A4E")]
		public Color[] hueColors; //Field offset: 0x28
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x4000A4F")]
		public Action resetSatValTexture; //Field offset: 0x30
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x4000A50")]
		public float Saturation; //Field offset: 0x38
		[FieldOffset(Offset = "0x3C")]
		[Token(Token = "0x4000A51")]
		public float Value; //Field offset: 0x3C
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x4000A52")]
		public GameObject result; //Field offset: 0x40
		[FieldOffset(Offset = "0x48")]
		[Token(Token = "0x4000A53")]
		public G_CUIColorPicker <>4__this; //Field offset: 0x48
		[FieldOffset(Offset = "0x50")]
		[Token(Token = "0x4000A54")]
		public GameObject hueGO; //Field offset: 0x50
		[FieldOffset(Offset = "0x58")]
		[Token(Token = "0x4000A55")]
		public Action dragH; //Field offset: 0x58
		[FieldOffset(Offset = "0x60")]
		[Token(Token = "0x4000A56")]
		public GameObject satvalGO; //Field offset: 0x60
		[FieldOffset(Offset = "0x68")]
		[Token(Token = "0x4000A57")]
		public Action dragSV; //Field offset: 0x68
		[FieldOffset(Offset = "0x70")]
		[Token(Token = "0x4000A58")]
		public Vector2 hueSz; //Field offset: 0x70
		[FieldOffset(Offset = "0x78")]
		[Token(Token = "0x4000A59")]
		public Action applyHue; //Field offset: 0x78
		[FieldOffset(Offset = "0x80")]
		[Token(Token = "0x4000A5A")]
		public Action applySaturationValue; //Field offset: 0x80
		[FieldOffset(Offset = "0x88")]
		[Token(Token = "0x4000A5B")]
		public GameObject hueKnob; //Field offset: 0x88
		[FieldOffset(Offset = "0x90")]
		[Token(Token = "0x4000A5C")]
		public Action idle; //Field offset: 0x90
		[FieldOffset(Offset = "0x98")]
		[Token(Token = "0x4000A5D")]
		public Vector2 satvalSz; //Field offset: 0x98
		[FieldOffset(Offset = "0xA0")]
		[Token(Token = "0x4000A5E")]
		public GameObject satvalKnob; //Field offset: 0xA0

		[Address(RVA = "0xE91644", Offset = "0xE91644", Length = "0x8")]
		[Token(Token = "0x6000DB8")]
		public <>c__DisplayClass13_0() { }

		[Address(RVA = "0xE918BC", Offset = "0xE918BC", Length = "0x98")]
		[Token(Token = "0x6000DB9")]
		internal void <Setup>b__0() { }

		[Address(RVA = "0xE91954", Offset = "0xE91954", Length = "0xCC")]
		[Token(Token = "0x6000DBA")]
		internal void <Setup>b__1() { }

		[Address(RVA = "0xE91A20", Offset = "0xE91A20", Length = "0x214")]
		[Token(Token = "0x6000DBB")]
		internal void <Setup>b__2() { }

		[Address(RVA = "0xE91C34", Offset = "0xE91C34", Length = "0x74")]
		[Token(Token = "0x6000DBC")]
		internal void <Setup>b__3() { }

		[Address(RVA = "0xE91CA8", Offset = "0xE91CA8", Length = "0xF0")]
		[Token(Token = "0x6000DBD")]
		internal void <Setup>b__4() { }

		[Address(RVA = "0xE91D98", Offset = "0xE91D98", Length = "0xA0")]
		[Token(Token = "0x6000DBE")]
		internal void <Setup>b__5() { }

	}

	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	[Token(Token = "0x4000A46")]
	private Slider alphaSlider; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[SerializeField]
	[Token(Token = "0x4000A47")]
	private Image alphaSliderBGImage; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000A48")]
	private Color _color; //Field offset: 0x30
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000A49")]
	private Action<Color> _onValueChange; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x4000A4A")]
	private Action _update; //Field offset: 0x48

	[Token(Token = "0x170002A6")]
	public Color Color
	{
		[Address(RVA = "0xE90BCC", Offset = "0xE90BCC", Length = "0xC")]
		[Token(Token = "0x6000DAA")]
		 get { } //Length: 12
		[Address(RVA = "0xE90BD8", Offset = "0xE90BD8", Length = "0x4")]
		[Token(Token = "0x6000DAB")]
		 set { } //Length: 4
	}

	[Address(RVA = "0xE91840", Offset = "0xE91840", Length = "0x14")]
	[Token(Token = "0x6000DB6")]
	public G_CUIColorPicker() { }

	[Address(RVA = "0xE91854", Offset = "0xE91854", Length = "0x68")]
	[CompilerGenerated]
	[Token(Token = "0x6000DB7")]
	private void <Start>b__16_0(float value) { }

	[Address(RVA = "0xE91768", Offset = "0xE91768", Length = "0x18")]
	[Token(Token = "0x6000DB3")]
	private void Awake() { }

	[Address(RVA = "0xE90BCC", Offset = "0xE90BCC", Length = "0xC")]
	[Token(Token = "0x6000DAA")]
	public Color get_Color() { }

	[Address(RVA = "0xE91448", Offset = "0xE91448", Length = "0x14C")]
	[Token(Token = "0x6000DAE")]
	private static bool GetLocalMouse(GameObject go, out Vector2 result) { }

	[Address(RVA = "0xE91594", Offset = "0xE91594", Length = "0x7C")]
	[Token(Token = "0x6000DAF")]
	private static Vector2 GetWidgetSize(GameObject go) { }

	[Address(RVA = "0xE91610", Offset = "0xE91610", Length = "0x34")]
	[Token(Token = "0x6000DB0")]
	private GameObject GO(string name) { }

	[Address(RVA = "0xE91280", Offset = "0xE91280", Length = "0x1C8")]
	[Token(Token = "0x6000DAD")]
	private static void RGBToHSV(Color color, out float h, out float s, out float v) { }

	[Address(RVA = "0xE90BD8", Offset = "0xE90BD8", Length = "0x4")]
	[Token(Token = "0x6000DAB")]
	public void set_Color(Color value) { }

	[Address(RVA = "0xE91278", Offset = "0xE91278", Length = "0x8")]
	[Token(Token = "0x6000DAC")]
	public void SetOnValueChangeCallback(Action<Color> onValueChange) { }

	[Address(RVA = "0xE9164C", Offset = "0xE9164C", Length = "0x11C")]
	[Token(Token = "0x6000DB2")]
	public void SetRandomColor() { }

	[Address(RVA = "0xE90BDC", Offset = "0xE90BDC", Length = "0x69C")]
	[Token(Token = "0x6000DB1")]
	private void Setup(Color inputColor) { }

	[Address(RVA = "0xE91780", Offset = "0xE91780", Length = "0xA4")]
	[Token(Token = "0x6000DB4")]
	private void Start() { }

	[Address(RVA = "0xE91824", Offset = "0xE91824", Length = "0x1C")]
	[Token(Token = "0x6000DB5")]
	private void Update() { }

}

