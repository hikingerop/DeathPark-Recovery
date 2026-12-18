namespace UnityEngine.ProBuilder.KdTree.Math;

[Token(Token = "0x200000E")]
internal abstract class TypeMath : ITypeMath<T>
{

	[Token(Token = "0x17000013")]
	public abstract T MinValue
	{
		[Token(Token = "0x6000048")]
		 get { } //Length: 0
	}

	[Token(Token = "0x17000015")]
	public abstract T NegativeInfinity
	{
		[Token(Token = "0x600004A")]
		 get { } //Length: 0
	}

	[Token(Token = "0x17000016")]
	public abstract T PositiveInfinity
	{
		[Token(Token = "0x600004B")]
		 get { } //Length: 0
	}

	[Token(Token = "0x17000014")]
	public abstract T Zero
	{
		[Token(Token = "0x6000049")]
		 get { } //Length: 0
	}

	[Address(RVA = "0x107B13C", Offset = "0x107B13C", Length = "0x8")]
	[Token(Token = "0x6000050")]
	protected TypeMath`1() { }

	[Token(Token = "0x600004C")]
	public abstract T Add(T a, T b) { }

	[Token(Token = "0x6000046")]
	public abstract bool AreEqual(T a, T b) { }

	[Address(RVA = "0x107AF78", Offset = "0x107AF78", Length = "0x1C4")]
	[Token(Token = "0x6000047")]
	public override bool AreEqual(T[] a, T[] b) { }

	[Token(Token = "0x6000045")]
	public abstract int Compare(T a, T b) { }

	[Token(Token = "0x600004F")]
	public abstract T DistanceSquaredBetweenPoints(T[] a, T[] b) { }

	[Token(Token = "0x6000048")]
	public abstract T get_MinValue() { }

	[Token(Token = "0x600004A")]
	public abstract T get_NegativeInfinity() { }

	[Token(Token = "0x600004B")]
	public abstract T get_PositiveInfinity() { }

	[Token(Token = "0x6000049")]
	public abstract T get_Zero() { }

	[Token(Token = "0x600004E")]
	public abstract T Multiply(T a, T b) { }

	[Token(Token = "0x600004D")]
	public abstract T Subtract(T a, T b) { }

}

