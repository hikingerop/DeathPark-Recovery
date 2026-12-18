namespace UnityEngine.ProBuilder.KdTree;

[Token(Token = "0x2000002")]
internal struct HyperRect
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000001")]
	private T[] minPoint; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000002")]
	private T[] maxPoint; //Field offset: 0x0

	[Token(Token = "0x17000002")]
	public T[] MaxPoint
	{
		[Address(RVA = "0xFFA984", Offset = "0xFFA984", Length = "0x8")]
		[Token(Token = "0x6000003")]
		 get { } //Length: 8
		[Address(RVA = "0xFFA98C", Offset = "0xFFA98C", Length = "0x6C")]
		[Token(Token = "0x6000004")]
		 set { } //Length: 108
	}

	[Token(Token = "0x17000001")]
	public T[] MinPoint
	{
		[Address(RVA = "0xFFA910", Offset = "0xFFA910", Length = "0x8")]
		[Token(Token = "0x6000001")]
		 get { } //Length: 8
		[Address(RVA = "0xFFA918", Offset = "0xFFA918", Length = "0x6C")]
		[Token(Token = "0x6000002")]
		 set { } //Length: 108
	}

	[Address(RVA = "0xFFB368", Offset = "0xFFB368", Length = "0xAC")]
	[Token(Token = "0x6000007")]
	public HyperRect<T> Clone() { }

	[Address(RVA = "0xFFA984", Offset = "0xFFA984", Length = "0x8")]
	[Token(Token = "0x6000003")]
	public T[] get_MaxPoint() { }

	[Address(RVA = "0xFFA910", Offset = "0xFFA910", Length = "0x8")]
	[Token(Token = "0x6000001")]
	public T[] get_MinPoint() { }

	[Address(RVA = "0xFFAE2C", Offset = "0xFFAE2C", Length = "0x53C")]
	[Token(Token = "0x6000006")]
	public T[] GetClosestPoint(T[] toPoint, ITypeMath<T> math) { }

	[Address(RVA = "0xFFA9F8", Offset = "0xFFA9F8", Length = "0x434")]
	[Token(Token = "0x6000005")]
	public static HyperRect<T> Infinite(int dimensions, ITypeMath<T> math) { }

	[Address(RVA = "0xFFA98C", Offset = "0xFFA98C", Length = "0x6C")]
	[Token(Token = "0x6000004")]
	public void set_MaxPoint(T[] value) { }

	[Address(RVA = "0xFFA918", Offset = "0xFFA918", Length = "0x6C")]
	[Token(Token = "0x6000002")]
	public void set_MinPoint(T[] value) { }

}

