namespace Unity.IntegerTime;

[Token(Token = "0x2000018")]
public struct DiscreteTime : IEquatable<DiscreteTime>, IFormattable, IComparable<DiscreteTime>
{
	[Token(Token = "0x400001E")]
	public static readonly DiscreteTime Zero; //Field offset: 0x0
	[Token(Token = "0x400001F")]
	public static readonly DiscreteTime MinValue; //Field offset: 0x8
	[Token(Token = "0x4000020")]
	public static readonly DiscreteTime MaxValue; //Field offset: 0x10
	[Token(Token = "0x4000021")]
	private static readonly int TicksPerSecondBits; //Field offset: 0x18
	[Token(Token = "0x4000022")]
	private static readonly int NonPow2TpsBits; //Field offset: 0x1C
	[FieldOffset(Offset = "0x0")]
	[SerializeField]
	[Token(Token = "0x400001D")]
	public long Value; //Field offset: 0x0

	[Address(RVA = "0x19ED8A8", Offset = "0x19ED8A8", Length = "0x140")]
	[Token(Token = "0x6000041")]
	private static DiscreteTime() { }

	[Address(RVA = "0x19ED5B8", Offset = "0x19ED5B8", Length = "0x8")]
	[Token(Token = "0x6000032")]
	private DiscreteTime(long v, int _) { }

	[Address(RVA = "0x19ED3DC", Offset = "0x19ED3DC", Length = "0xF0")]
	[Token(Token = "0x6000030")]
	public DiscreteTime(float v) { }

	[Address(RVA = "0x19ED4CC", Offset = "0x19ED4CC", Length = "0xEC")]
	[Token(Token = "0x6000031")]
	public DiscreteTime(double v) { }

	[Address(RVA = "0x19ED8A0", Offset = "0x19ED8A0", Length = "0x8")]
	[IsReadOnly]
	[Token(Token = "0x6000040")]
	public override int CompareTo(DiscreteTime other) { }

	[Address(RVA = "0x19ED6D4", Offset = "0x19ED6D4", Length = "0x10")]
	[IsReadOnly]
	[Token(Token = "0x600003B")]
	public override bool Equals(DiscreteTime rhs) { }

	[Address(RVA = "0x19ED6E4", Offset = "0x19ED6E4", Length = "0x9C")]
	[IsReadOnly]
	[Token(Token = "0x600003C")]
	public virtual bool Equals(object o) { }

	[Address(RVA = "0x19ED5C0", Offset = "0x19ED5C0", Length = "0x4")]
	[Token(Token = "0x6000033")]
	public static DiscreteTime FromTicks(long v) { }

	[Address(RVA = "0x19ED780", Offset = "0x19ED780", Length = "0x8")]
	[IsReadOnly]
	[Token(Token = "0x600003D")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x19ED614", Offset = "0x19ED614", Length = "0x60")]
	[Token(Token = "0x6000039")]
	public static DiscreteTime op_Addition(DiscreteTime lhs, DiscreteTime rhs) { }

	[Address(RVA = "0x19ED5C4", Offset = "0x19ED5C4", Length = "0x18")]
	[Token(Token = "0x6000034")]
	public static float op_Explicit(DiscreteTime d) { }

	[Address(RVA = "0x19ED5DC", Offset = "0x19ED5DC", Length = "0x14")]
	[Token(Token = "0x6000035")]
	public static double op_Explicit(DiscreteTime d) { }

	[Address(RVA = "0x19ED5FC", Offset = "0x19ED5FC", Length = "0xC")]
	[Token(Token = "0x6000037")]
	public static bool op_GreaterThan(DiscreteTime lhs, DiscreteTime rhs) { }

	[Address(RVA = "0x19ED608", Offset = "0x19ED608", Length = "0xC")]
	[Token(Token = "0x6000038")]
	public static bool op_GreaterThanOrEqual(DiscreteTime lhs, DiscreteTime rhs) { }

	[Address(RVA = "0x19ED5F0", Offset = "0x19ED5F0", Length = "0xC")]
	[Token(Token = "0x6000036")]
	public static bool op_Inequality(DiscreteTime lhs, DiscreteTime rhs) { }

	[Address(RVA = "0x19ED674", Offset = "0x19ED674", Length = "0x60")]
	[Token(Token = "0x600003A")]
	public static DiscreteTime op_Subtraction(DiscreteTime lhs, DiscreteTime rhs) { }

	[Address(RVA = "0x19ED788", Offset = "0x19ED788", Length = "0x80")]
	[IsReadOnly]
	[Token(Token = "0x600003E")]
	public virtual string ToString() { }

	[Address(RVA = "0x19ED808", Offset = "0x19ED808", Length = "0x98")]
	[IsReadOnly]
	[Token(Token = "0x600003F")]
	public override string ToString(string format, IFormatProvider formatProvider) { }

}

