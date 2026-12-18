namespace UnityEngine.UIElements;

[Token(Token = "0x200040D")]
internal interface IStylePropertyAnimations
{

	[Token(Token = "0x17000866")]
	public int completedAnimationCount
	{
		[Token(Token = "0x6001E82")]
		 get { } //Length: 0
		[Token(Token = "0x6001E83")]
		 set { } //Length: 0
	}

	[Token(Token = "0x17000865")]
	public int runningAnimationCount
	{
		[Token(Token = "0x6001E80")]
		 get { } //Length: 0
		[Token(Token = "0x6001E81")]
		 set { } //Length: 0
	}

	[Token(Token = "0x6001E7F")]
	public void CancelAllAnimations() { }

	[Token(Token = "0x6001E7E")]
	public void CancelAnimation(StylePropertyId id) { }

	[Token(Token = "0x6001E82")]
	public int get_completedAnimationCount() { }

	[Token(Token = "0x6001E80")]
	public int get_runningAnimationCount() { }

	[Token(Token = "0x6001E7D")]
	public void GetAllAnimations(List<StylePropertyId> outPropertyIds) { }

	[Token(Token = "0x6001E83")]
	public void set_completedAnimationCount(int value) { }

	[Token(Token = "0x6001E81")]
	public void set_runningAnimationCount(int value) { }

	[Token(Token = "0x6001E7B")]
	public bool Start(StylePropertyId id, BackgroundSize from, BackgroundSize to, int durationMs, int delayMs, Func<Single, Single> easingCurve) { }

	[Token(Token = "0x6001E7A")]
	public bool Start(StylePropertyId id, BackgroundRepeat from, BackgroundRepeat to, int durationMs, int delayMs, Func<Single, Single> easingCurve) { }

	[Token(Token = "0x6001E79")]
	public bool Start(StylePropertyId id, BackgroundPosition from, BackgroundPosition to, int durationMs, int delayMs, Func<Single, Single> easingCurve) { }

	[Token(Token = "0x6001E78")]
	public bool Start(StylePropertyId id, TransformOrigin from, TransformOrigin to, int durationMs, int delayMs, Func<Single, Single> easingCurve) { }

	[Token(Token = "0x6001E77")]
	public bool Start(StylePropertyId id, Rotate from, Rotate to, int durationMs, int delayMs, Func<Single, Single> easingCurve) { }

	[Token(Token = "0x6001E75")]
	public bool Start(StylePropertyId id, Scale from, Scale to, int durationMs, int delayMs, Func<Single, Single> easingCurve) { }

	[Token(Token = "0x6001E74")]
	public bool Start(StylePropertyId id, TextShadow from, TextShadow to, int durationMs, int delayMs, Func<Single, Single> easingCurve) { }

	[Token(Token = "0x6001E73")]
	public bool Start(StylePropertyId id, Font from, Font to, int durationMs, int delayMs, Func<Single, Single> easingCurve) { }

	[Token(Token = "0x6001E72")]
	public bool Start(StylePropertyId id, FontDefinition from, FontDefinition to, int durationMs, int delayMs, Func<Single, Single> easingCurve) { }

	[Token(Token = "0x6001E71")]
	public bool Start(StylePropertyId id, Background from, Background to, int durationMs, int delayMs, Func<Single, Single> easingCurve) { }

	[Token(Token = "0x6001E6F")]
	public bool Start(StylePropertyId id, Color from, Color to, int durationMs, int delayMs, Func<Single, Single> easingCurve) { }

	[Token(Token = "0x6001E6E")]
	public bool Start(StylePropertyId id, Length from, Length to, int durationMs, int delayMs, Func<Single, Single> easingCurve) { }

	[Token(Token = "0x6001E6D")]
	public bool Start(StylePropertyId id, int from, int to, int durationMs, int delayMs, Func<Single, Single> easingCurve) { }

	[Token(Token = "0x6001E76")]
	public bool Start(StylePropertyId id, Translate from, Translate to, int durationMs, int delayMs, Func<Single, Single> easingCurve) { }

	[Token(Token = "0x6001E6C")]
	public bool Start(StylePropertyId id, float from, float to, int durationMs, int delayMs, Func<Single, Single> easingCurve) { }

	[Token(Token = "0x6001E70")]
	public bool StartEnum(StylePropertyId id, int from, int to, int durationMs, int delayMs, Func<Single, Single> easingCurve) { }

	[Token(Token = "0x6001E7C")]
	public void UpdateAnimation(StylePropertyId id) { }

}

