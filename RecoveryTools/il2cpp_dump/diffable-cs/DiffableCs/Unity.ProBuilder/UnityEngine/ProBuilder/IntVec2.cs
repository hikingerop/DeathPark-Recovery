namespace UnityEngine.ProBuilder;

[Token(Token = "0x200002C")]
internal struct IntVec2 : IEquatable<IntVec2>
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000091")]
	public Vector2 value; //Field offset: 0x0

	[Token(Token = "0x17000038")]
	public float x
	{
		[Address(RVA = "0x17FF70C", Offset = "0x17FF70C", Length = "0x8")]
		[Token(Token = "0x6000138")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000039")]
	public float y
	{
		[Address(RVA = "0x17FF714", Offset = "0x17FF714", Length = "0x8")]
		[Token(Token = "0x6000139")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x17FF71C", Offset = "0x17FF71C", Length = "0x8")]
	[Token(Token = "0x600013A")]
	public IntVec2(Vector2 vector) { }

	[Address(RVA = "0x17FF7DC", Offset = "0x17FF7DC", Length = "0x6C")]
	[Token(Token = "0x600013E")]
	public override bool Equals(IntVec2 p) { }

	[Address(RVA = "0x17FF8D8", Offset = "0x17FF8D8", Length = "0x6C")]
	[Token(Token = "0x600013F")]
	public bool Equals(Vector2 p) { }

	[Address(RVA = "0x17FF944", Offset = "0x17FF944", Length = "0xC0")]
	[Token(Token = "0x6000140")]
	public virtual bool Equals(object b) { }

	[Address(RVA = "0x17FF70C", Offset = "0x17FF70C", Length = "0x8")]
	[Token(Token = "0x6000138")]
	public float get_x() { }

	[Address(RVA = "0x17FF714", Offset = "0x17FF714", Length = "0x8")]
	[Token(Token = "0x6000139")]
	public float get_y() { }

	[Address(RVA = "0x17FFA04", Offset = "0x17FFA04", Length = "0x10")]
	[Token(Token = "0x6000141")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x17FF7B8", Offset = "0x17FF7B8", Length = "0x24")]
	[Token(Token = "0x600013C")]
	public static bool op_Equality(IntVec2 a, IntVec2 b) { }

	[Address(RVA = "0x17FFA14", Offset = "0x17FFA14", Length = "0x4")]
	[Token(Token = "0x6000143")]
	public static Vector2 op_Implicit(IntVec2 p) { }

	[Address(RVA = "0x17FFA18", Offset = "0x17FFA18", Length = "0x4")]
	[Token(Token = "0x6000144")]
	public static IntVec2 op_Implicit(Vector2 p) { }

	[Address(RVA = "0x17FF848", Offset = "0x17FF848", Length = "0x28")]
	[Token(Token = "0x600013D")]
	public static bool op_Inequality(IntVec2 a, IntVec2 b) { }

	[Address(RVA = "0x17FF870", Offset = "0x17FF870", Length = "0x68")]
	[Token(Token = "0x6000142")]
	private static int round(float v) { }

	[Address(RVA = "0x17FF724", Offset = "0x17FF724", Length = "0x94")]
	[Token(Token = "0x600013B")]
	public virtual string ToString() { }

}

