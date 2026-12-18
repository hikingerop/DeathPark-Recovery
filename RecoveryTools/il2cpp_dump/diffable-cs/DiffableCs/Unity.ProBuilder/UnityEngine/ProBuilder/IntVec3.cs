namespace UnityEngine.ProBuilder;

[Token(Token = "0x200002D")]
internal struct IntVec3 : IEquatable<IntVec3>
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000092")]
	public Vector3 value; //Field offset: 0x0

	[Token(Token = "0x1700003A")]
	public float x
	{
		[Address(RVA = "0x17FFA1C", Offset = "0x17FFA1C", Length = "0x8")]
		[Token(Token = "0x6000145")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700003B")]
	public float y
	{
		[Address(RVA = "0x17FFA24", Offset = "0x17FFA24", Length = "0x8")]
		[Token(Token = "0x6000146")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700003C")]
	public float z
	{
		[Address(RVA = "0x17FFA2C", Offset = "0x17FFA2C", Length = "0x8")]
		[Token(Token = "0x6000147")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x17FFA34", Offset = "0x17FFA34", Length = "0xC")]
	[Token(Token = "0x6000148")]
	public IntVec3(Vector3 vector) { }

	[Address(RVA = "0x17FFB2C", Offset = "0x17FFB2C", Length = "0x94")]
	[Token(Token = "0x600014C")]
	public override bool Equals(IntVec3 p) { }

	[Address(RVA = "0x17FFC60", Offset = "0x17FFC60", Length = "0x94")]
	[Token(Token = "0x600014D")]
	public bool Equals(Vector3 p) { }

	[Address(RVA = "0x17FFCF4", Offset = "0x17FFCF4", Length = "0xC8")]
	[Token(Token = "0x600014E")]
	public virtual bool Equals(object b) { }

	[Address(RVA = "0x17FFA1C", Offset = "0x17FFA1C", Length = "0x8")]
	[Token(Token = "0x6000145")]
	public float get_x() { }

	[Address(RVA = "0x17FFA24", Offset = "0x17FFA24", Length = "0x8")]
	[Token(Token = "0x6000146")]
	public float get_y() { }

	[Address(RVA = "0x17FFA2C", Offset = "0x17FFA2C", Length = "0x8")]
	[Token(Token = "0x6000147")]
	public float get_z() { }

	[Address(RVA = "0x17FFDBC", Offset = "0x17FFDBC", Length = "0x14")]
	[Token(Token = "0x600014F")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x17FFAF8", Offset = "0x17FFAF8", Length = "0x34")]
	[Token(Token = "0x600014A")]
	public static bool op_Equality(IntVec3 a, IntVec3 b) { }

	[Address(RVA = "0x17FFDD0", Offset = "0x17FFDD0", Length = "0x4")]
	[Token(Token = "0x6000151")]
	public static Vector3 op_Implicit(IntVec3 p) { }

	[Address(RVA = "0x17FFDD4", Offset = "0x17FFDD4", Length = "0x4")]
	[Token(Token = "0x6000152")]
	public static IntVec3 op_Implicit(Vector3 p) { }

	[Address(RVA = "0x17FFBC0", Offset = "0x17FFBC0", Length = "0x38")]
	[Token(Token = "0x600014B")]
	public static bool op_Inequality(IntVec3 a, IntVec3 b) { }

	[Address(RVA = "0x17FFBF8", Offset = "0x17FFBF8", Length = "0x68")]
	[Token(Token = "0x6000150")]
	private static int round(float v) { }

	[Address(RVA = "0x17FFA40", Offset = "0x17FFA40", Length = "0xB8")]
	[Token(Token = "0x6000149")]
	public virtual string ToString() { }

}

