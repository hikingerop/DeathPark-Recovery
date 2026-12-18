namespace UnityEngine.UI.CoroutineTween;

[Token(Token = "0x200008E")]
internal struct FloatTween : ITweenValue
{
	[Token(Token = "0x200008F")]
	internal class FloatTweenCallback : UnityEvent<Single>
	{

		[Address(RVA = "0x1CFFCB4", Offset = "0x1CFFCB4", Length = "0x48")]
		[Token(Token = "0x6000580")]
		public FloatTweenCallback() { }

	}

	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000281")]
	private FloatTweenCallback m_Target; //Field offset: 0x0
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x4000282")]
	private float m_StartValue; //Field offset: 0x8
	[FieldOffset(Offset = "0xC")]
	[Token(Token = "0x4000283")]
	private float m_TargetValue; //Field offset: 0xC
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000284")]
	private float m_Duration; //Field offset: 0x10
	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x4000285")]
	private bool m_IgnoreTimeScale; //Field offset: 0x14

	[Token(Token = "0x17000165")]
	public override float duration
	{
		[Address(RVA = "0x1CFFB68", Offset = "0x1CFFB68", Length = "0x8")]
		[Token(Token = "0x6000577")]
		 get { } //Length: 8
		[Address(RVA = "0x1CFFB70", Offset = "0x1CFFB70", Length = "0x8")]
		[Token(Token = "0x6000578")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000166")]
	public override bool ignoreTimeScale
	{
		[Address(RVA = "0x1CFFB78", Offset = "0x1CFFB78", Length = "0x8")]
		[Token(Token = "0x6000579")]
		 get { } //Length: 8
		[Address(RVA = "0x1CFFB80", Offset = "0x1CFFB80", Length = "0x8")]
		[Token(Token = "0x600057A")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000163")]
	public float startValue
	{
		[Address(RVA = "0x1CFFB48", Offset = "0x1CFFB48", Length = "0x8")]
		[Token(Token = "0x6000573")]
		 get { } //Length: 8
		[Address(RVA = "0x1CFFB50", Offset = "0x1CFFB50", Length = "0x8")]
		[Token(Token = "0x6000574")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000164")]
	public float targetValue
	{
		[Address(RVA = "0x1CFFB58", Offset = "0x1CFFB58", Length = "0x8")]
		[Token(Token = "0x6000575")]
		 get { } //Length: 8
		[Address(RVA = "0x1CFFB60", Offset = "0x1CFFB60", Length = "0x8")]
		[Token(Token = "0x6000576")]
		 set { } //Length: 8
	}

	[Address(RVA = "0x1CFFC2C", Offset = "0x1CFFC2C", Length = "0x88")]
	[Token(Token = "0x600057C")]
	public void AddOnChangedCallback(UnityAction<Single> callback) { }

	[Address(RVA = "0x1CFFB68", Offset = "0x1CFFB68", Length = "0x8")]
	[Token(Token = "0x6000577")]
	public override float get_duration() { }

	[Address(RVA = "0x1CFFB78", Offset = "0x1CFFB78", Length = "0x8")]
	[Token(Token = "0x6000579")]
	public override bool get_ignoreTimeScale() { }

	[Address(RVA = "0x1CFFB48", Offset = "0x1CFFB48", Length = "0x8")]
	[Token(Token = "0x6000573")]
	public float get_startValue() { }

	[Address(RVA = "0x1CFFB58", Offset = "0x1CFFB58", Length = "0x8")]
	[Token(Token = "0x6000575")]
	public float get_targetValue() { }

	[Address(RVA = "0x1CFFD04", Offset = "0x1CFFD04", Length = "0x8")]
	[Token(Token = "0x600057E")]
	public float GetDuration() { }

	[Address(RVA = "0x1CFFCFC", Offset = "0x1CFFCFC", Length = "0x8")]
	[Token(Token = "0x600057D")]
	public bool GetIgnoreTimescale() { }

	[Address(RVA = "0x1CFFB70", Offset = "0x1CFFB70", Length = "0x8")]
	[Token(Token = "0x6000578")]
	public void set_duration(float value) { }

	[Address(RVA = "0x1CFFB80", Offset = "0x1CFFB80", Length = "0x8")]
	[Token(Token = "0x600057A")]
	public void set_ignoreTimeScale(bool value) { }

	[Address(RVA = "0x1CFFB50", Offset = "0x1CFFB50", Length = "0x8")]
	[Token(Token = "0x6000574")]
	public void set_startValue(float value) { }

	[Address(RVA = "0x1CFFB60", Offset = "0x1CFFB60", Length = "0x8")]
	[Token(Token = "0x6000576")]
	public void set_targetValue(float value) { }

	[Address(RVA = "0x1CFFB88", Offset = "0x1CFFB88", Length = "0x94")]
	[Token(Token = "0x600057B")]
	public override void TweenValue(float floatPercentage) { }

	[Address(RVA = "0x1CFFC1C", Offset = "0x1CFFC1C", Length = "0x10")]
	[Token(Token = "0x600057F")]
	public override bool ValidTarget() { }

}

