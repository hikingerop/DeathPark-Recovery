namespace UnityEngine.ProBuilder.KdTree.Math;

[Token(Token = "0x200000D")]
internal class FloatMath : TypeMath<Single>
{

	[Token(Token = "0x1700000F")]
	public virtual float MinValue
	{
		[Address(RVA = "0x17E9C84", Offset = "0x17E9C84", Length = "0xC")]
		[Token(Token = "0x600003C")]
		 get { } //Length: 12
	}

	[Token(Token = "0x17000011")]
	public virtual float NegativeInfinity
	{
		[Address(RVA = "0x17E9C98", Offset = "0x17E9C98", Length = "0xC")]
		[Token(Token = "0x600003E")]
		 get { } //Length: 12
	}

	[Token(Token = "0x17000012")]
	public virtual float PositiveInfinity
	{
		[Address(RVA = "0x17E9CA4", Offset = "0x17E9CA4", Length = "0xC")]
		[Token(Token = "0x600003F")]
		 get { } //Length: 12
	}

	[Token(Token = "0x17000010")]
	public virtual float Zero
	{
		[Address(RVA = "0x17E9C90", Offset = "0x17E9C90", Length = "0x8")]
		[Token(Token = "0x600003D")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x17E9DC0", Offset = "0x17E9DC0", Length = "0x48")]
	[Token(Token = "0x6000044")]
	public FloatMath() { }

	[Address(RVA = "0x17E9CB0", Offset = "0x17E9CB0", Length = "0x8")]
	[Token(Token = "0x6000040")]
	public virtual float Add(float a, float b) { }

	[Address(RVA = "0x17E9C78", Offset = "0x17E9C78", Length = "0xC")]
	[Token(Token = "0x600003B")]
	public virtual bool AreEqual(float a, float b) { }

	[Address(RVA = "0x17E9C58", Offset = "0x17E9C58", Length = "0x20")]
	[Token(Token = "0x600003A")]
	public virtual int Compare(float a, float b) { }

	[Address(RVA = "0x17E9CC8", Offset = "0x17E9CC8", Length = "0xF8")]
	[Token(Token = "0x6000043")]
	public virtual float DistanceSquaredBetweenPoints(Single[] a, Single[] b) { }

	[Address(RVA = "0x17E9C84", Offset = "0x17E9C84", Length = "0xC")]
	[Token(Token = "0x600003C")]
	public virtual float get_MinValue() { }

	[Address(RVA = "0x17E9C98", Offset = "0x17E9C98", Length = "0xC")]
	[Token(Token = "0x600003E")]
	public virtual float get_NegativeInfinity() { }

	[Address(RVA = "0x17E9CA4", Offset = "0x17E9CA4", Length = "0xC")]
	[Token(Token = "0x600003F")]
	public virtual float get_PositiveInfinity() { }

	[Address(RVA = "0x17E9C90", Offset = "0x17E9C90", Length = "0x8")]
	[Token(Token = "0x600003D")]
	public virtual float get_Zero() { }

	[Address(RVA = "0x17E9CC0", Offset = "0x17E9CC0", Length = "0x8")]
	[Token(Token = "0x6000042")]
	public virtual float Multiply(float a, float b) { }

	[Address(RVA = "0x17E9CB8", Offset = "0x17E9CB8", Length = "0x8")]
	[Token(Token = "0x6000041")]
	public virtual float Subtract(float a, float b) { }

}

