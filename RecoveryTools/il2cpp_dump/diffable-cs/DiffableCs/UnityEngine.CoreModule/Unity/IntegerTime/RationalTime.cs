namespace Unity.IntegerTime;

[NativeHeader("Runtime/Input/RationalTime.h")]
[Token(Token = "0x2000019")]
public struct RationalTime
{
	[Token(Token = "0x200001A")]
	internal struct TicksPerSecond : IEquatable<TicksPerSecond>
	{
		[Token(Token = "0x4000027")]
		public static readonly TicksPerSecond DefaultTicksPerSecond; //Field offset: 0x0
		[Token(Token = "0x4000028")]
		public static readonly TicksPerSecond TicksPerSecond24; //Field offset: 0x8
		[Token(Token = "0x4000029")]
		public static readonly TicksPerSecond TicksPerSecond25; //Field offset: 0x10
		[Token(Token = "0x400002A")]
		public static readonly TicksPerSecond TicksPerSecond30; //Field offset: 0x18
		[Token(Token = "0x400002B")]
		public static readonly TicksPerSecond TicksPerSecond50; //Field offset: 0x20
		[Token(Token = "0x400002C")]
		public static readonly TicksPerSecond TicksPerSecond60; //Field offset: 0x28
		[Token(Token = "0x400002D")]
		public static readonly TicksPerSecond TicksPerSecond120; //Field offset: 0x30
		[Token(Token = "0x400002E")]
		public static readonly TicksPerSecond TicksPerSecond2397; //Field offset: 0x38
		[Token(Token = "0x400002F")]
		public static readonly TicksPerSecond TicksPerSecond2425; //Field offset: 0x40
		[Token(Token = "0x4000030")]
		public static readonly TicksPerSecond TicksPerSecond2997; //Field offset: 0x48
		[Token(Token = "0x4000031")]
		public static readonly TicksPerSecond TicksPerSecond5994; //Field offset: 0x50
		[Token(Token = "0x4000032")]
		public static readonly TicksPerSecond TicksPerSecond11988; //Field offset: 0x58
		[Token(Token = "0x4000033")]
		internal static readonly TicksPerSecond DiscreteTimeRate; //Field offset: 0x60
		[FieldOffset(Offset = "0x0")]
		[SerializeField]
		[Token(Token = "0x4000025")]
		private uint m_Numerator; //Field offset: 0x0
		[FieldOffset(Offset = "0x4")]
		[SerializeField]
		[Token(Token = "0x4000026")]
		private uint m_Denominator; //Field offset: 0x4

		[Address(RVA = "0x19EDD7C", Offset = "0x19EDD7C", Length = "0x224")]
		[Token(Token = "0x600004A")]
		private static TicksPerSecond() { }

		[Address(RVA = "0x19EDAE8", Offset = "0x19EDAE8", Length = "0x74")]
		[Token(Token = "0x6000044")]
		public TicksPerSecond(uint num, uint den = 1) { }

		[Address(RVA = "0x19EDC04", Offset = "0x19EDC04", Length = "0x28")]
		[IsReadOnly]
		[Token(Token = "0x6000045")]
		public override bool Equals(TicksPerSecond rhs) { }

		[Address(RVA = "0x19EDC2C", Offset = "0x19EDC2C", Length = "0x9C")]
		[IsReadOnly]
		[Token(Token = "0x6000046")]
		public virtual bool Equals(object rhs) { }

		[Address(RVA = "0x19EDD4C", Offset = "0x19EDD4C", Length = "0x30")]
		[Token(Token = "0x6000049")]
		private static uint Gcd(uint a, uint b) { }

		[Address(RVA = "0x19EDCC8", Offset = "0x19EDCC8", Length = "0x84")]
		[IsReadOnly]
		[Token(Token = "0x6000047")]
		public virtual int GetHashCode() { }

		[Address(RVA = "0x19EDB5C", Offset = "0x19EDB5C", Length = "0xA8")]
		[Token(Token = "0x6000048")]
		private static void Simplify(ref uint num, ref uint den) { }

	}

	[FieldOffset(Offset = "0x0")]
	[SerializeField]
	[Token(Token = "0x4000023")]
	private long m_Count; //Field offset: 0x0
	[FieldOffset(Offset = "0x8")]
	[SerializeField]
	[Token(Token = "0x4000024")]
	private TicksPerSecond m_TicksPerSecond; //Field offset: 0x8

	[Token(Token = "0x17000006")]
	public long Count
	{
		[Address(RVA = "0x19ED9E8", Offset = "0x19ED9E8", Length = "0x8")]
		[Token(Token = "0x6000042")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x19ED9E8", Offset = "0x19ED9E8", Length = "0x8")]
	[Token(Token = "0x6000042")]
	public long get_Count() { }

	[Address(RVA = "0x19ED9F0", Offset = "0x19ED9F0", Length = "0xA4")]
	[Token(Token = "0x6000043")]
	public static DiscreteTime op_Explicit(RationalTime t) { }

}

