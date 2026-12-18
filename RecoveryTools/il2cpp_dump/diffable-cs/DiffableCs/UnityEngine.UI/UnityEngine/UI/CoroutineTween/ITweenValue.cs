namespace UnityEngine.UI.CoroutineTween;

[Token(Token = "0x200008A")]
internal interface ITweenValue
{

	[Token(Token = "0x1700015D")]
	public float duration
	{
		[Token(Token = "0x6000561")]
		 get { } //Length: 0
	}

	[Token(Token = "0x1700015C")]
	public bool ignoreTimeScale
	{
		[Token(Token = "0x6000560")]
		 get { } //Length: 0
	}

	[Token(Token = "0x6000561")]
	public float get_duration() { }

	[Token(Token = "0x6000560")]
	public bool get_ignoreTimeScale() { }

	[Token(Token = "0x600055F")]
	public void TweenValue(float floatPercentage) { }

	[Token(Token = "0x6000562")]
	public bool ValidTarget() { }

}

