namespace UnityEngine.UI.CoroutineTween;

[Token(Token = "0x200008B")]
internal struct ColorTween : ITweenValue
{
	[Token(Token = "0x200008D")]
	internal class ColorTweenCallback : UnityEvent<Color>
	{

		[Address(RVA = "0x1CFFAF0", Offset = "0x1CFFAF0", Length = "0x48")]
		[Token(Token = "0x6000572")]
		public ColorTweenCallback() { }

	}

	[Token(Token = "0x200008C")]
	internal enum ColorTweenMode
	{
		All = 0,
		RGB = 1,
		Alpha = 2,
	}

	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000277")]
	private ColorTweenCallback m_Target; //Field offset: 0x0
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x4000278")]
	private Color m_StartColor; //Field offset: 0x8
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000279")]
	private Color m_TargetColor; //Field offset: 0x18
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x400027A")]
	private ColorTweenMode m_TweenMode; //Field offset: 0x28
	[FieldOffset(Offset = "0x2C")]
	[Token(Token = "0x400027B")]
	private float m_Duration; //Field offset: 0x2C
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x400027C")]
	private bool m_IgnoreTimeScale; //Field offset: 0x30

	[Token(Token = "0x17000161")]
	public override float duration
	{
		[Address(RVA = "0x1CFF97C", Offset = "0x1CFF97C", Length = "0x8")]
		[Token(Token = "0x6000569")]
		 get { } //Length: 8
		[Address(RVA = "0x1CFF984", Offset = "0x1CFF984", Length = "0x8")]
		[Token(Token = "0x600056A")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000162")]
	public override bool ignoreTimeScale
	{
		[Address(RVA = "0x1CFF98C", Offset = "0x1CFF98C", Length = "0x8")]
		[Token(Token = "0x600056B")]
		 get { } //Length: 8
		[Address(RVA = "0x1CFF994", Offset = "0x1CFF994", Length = "0x8")]
		[Token(Token = "0x600056C")]
		 set { } //Length: 8
	}

	[Token(Token = "0x1700015E")]
	public Color startColor
	{
		[Address(RVA = "0x1CFF93C", Offset = "0x1CFF93C", Length = "0xC")]
		[Token(Token = "0x6000563")]
		 get { } //Length: 12
		[Address(RVA = "0x1CFF948", Offset = "0x1CFF948", Length = "0xC")]
		[Token(Token = "0x6000564")]
		 set { } //Length: 12
	}

	[Token(Token = "0x1700015F")]
	public Color targetColor
	{
		[Address(RVA = "0x1CFF954", Offset = "0x1CFF954", Length = "0xC")]
		[Token(Token = "0x6000565")]
		 get { } //Length: 12
		[Address(RVA = "0x1CFF960", Offset = "0x1CFF960", Length = "0xC")]
		[Token(Token = "0x6000566")]
		 set { } //Length: 12
	}

	[Token(Token = "0x17000160")]
	public ColorTweenMode tweenMode
	{
		[Address(RVA = "0x1CFF96C", Offset = "0x1CFF96C", Length = "0x8")]
		[Token(Token = "0x6000567")]
		 get { } //Length: 8
		[Address(RVA = "0x1CFF974", Offset = "0x1CFF974", Length = "0x8")]
		[Token(Token = "0x6000568")]
		 set { } //Length: 8
	}

	[Address(RVA = "0x1CFFA68", Offset = "0x1CFFA68", Length = "0x88")]
	[Token(Token = "0x600056E")]
	public void AddOnChangedCallback(UnityAction<Color> callback) { }

	[Address(RVA = "0x1CFF97C", Offset = "0x1CFF97C", Length = "0x8")]
	[Token(Token = "0x6000569")]
	public override float get_duration() { }

	[Address(RVA = "0x1CFF98C", Offset = "0x1CFF98C", Length = "0x8")]
	[Token(Token = "0x600056B")]
	public override bool get_ignoreTimeScale() { }

	[Address(RVA = "0x1CFF93C", Offset = "0x1CFF93C", Length = "0xC")]
	[Token(Token = "0x6000563")]
	public Color get_startColor() { }

	[Address(RVA = "0x1CFF954", Offset = "0x1CFF954", Length = "0xC")]
	[Token(Token = "0x6000565")]
	public Color get_targetColor() { }

	[Address(RVA = "0x1CFF96C", Offset = "0x1CFF96C", Length = "0x8")]
	[Token(Token = "0x6000567")]
	public ColorTweenMode get_tweenMode() { }

	[Address(RVA = "0x1CFFB40", Offset = "0x1CFFB40", Length = "0x8")]
	[Token(Token = "0x6000570")]
	public float GetDuration() { }

	[Address(RVA = "0x1CFFB38", Offset = "0x1CFFB38", Length = "0x8")]
	[Token(Token = "0x600056F")]
	public bool GetIgnoreTimescale() { }

	[Address(RVA = "0x1CFF984", Offset = "0x1CFF984", Length = "0x8")]
	[Token(Token = "0x600056A")]
	public void set_duration(float value) { }

	[Address(RVA = "0x1CFF994", Offset = "0x1CFF994", Length = "0x8")]
	[Token(Token = "0x600056C")]
	public void set_ignoreTimeScale(bool value) { }

	[Address(RVA = "0x1CFF948", Offset = "0x1CFF948", Length = "0xC")]
	[Token(Token = "0x6000564")]
	public void set_startColor(Color value) { }

	[Address(RVA = "0x1CFF960", Offset = "0x1CFF960", Length = "0xC")]
	[Token(Token = "0x6000566")]
	public void set_targetColor(Color value) { }

	[Address(RVA = "0x1CFF974", Offset = "0x1CFF974", Length = "0x8")]
	[Token(Token = "0x6000568")]
	public void set_tweenMode(ColorTweenMode value) { }

	[Address(RVA = "0x1CFF99C", Offset = "0x1CFF99C", Length = "0xBC")]
	[Token(Token = "0x600056D")]
	public override void TweenValue(float floatPercentage) { }

	[Address(RVA = "0x1CFFA58", Offset = "0x1CFFA58", Length = "0x10")]
	[Token(Token = "0x6000571")]
	public override bool ValidTarget() { }

}

