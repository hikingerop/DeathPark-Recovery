namespace UnityEngine.ProBuilder.KdTree;

[Token(Token = "0x2000009")]
internal interface ITypeMath
{

	[Token(Token = "0x17000008")]
	public T MinValue
	{
		[Token(Token = "0x6000026")]
		 get { } //Length: 0
	}

	[Token(Token = "0x17000009")]
	public T NegativeInfinity
	{
		[Token(Token = "0x6000029")]
		 get { } //Length: 0
	}

	[Token(Token = "0x1700000A")]
	public T PositiveInfinity
	{
		[Token(Token = "0x600002A")]
		 get { } //Length: 0
	}

	[Token(Token = "0x6000027")]
	public bool AreEqual(T[] a, T[] b) { }

	[Token(Token = "0x6000025")]
	public int Compare(T a, T b) { }

	[Token(Token = "0x600002B")]
	public T DistanceSquaredBetweenPoints(T[] a, T[] b) { }

	[Token(Token = "0x6000026")]
	public T get_MinValue() { }

	[Token(Token = "0x6000029")]
	public T get_NegativeInfinity() { }

	[Token(Token = "0x600002A")]
	public T get_PositiveInfinity() { }

	[Token(Token = "0x6000028")]
	public T Multiply(T a, T b) { }

}

