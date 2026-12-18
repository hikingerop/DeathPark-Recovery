namespace UnityEngine.Timeline;

[Token(Token = "0x2000038")]
internal struct DiscreteTime : IComparable
{
	[Token(Token = "0x400010B")]
	private const double k_Tick = 1E-12; //Field offset: 0x0
	[Token(Token = "0x400010C")]
	public static readonly DiscreteTime kMaxTime; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400010D")]
	private readonly long m_DiscreteTime; //Field offset: 0x0

	[Token(Token = "0x1700009C")]
	public static double tickValue
	{
		[Address(RVA = "0x19BC89C", Offset = "0x19BC89C", Length = "0xC")]
		[Token(Token = "0x6000212")]
		 get { } //Length: 12
	}

	[Address(RVA = "0x19BCFEC", Offset = "0x19BCFEC", Length = "0x4C")]
	[Token(Token = "0x600023B")]
	private static DiscreteTime() { }

	[Address(RVA = "0x19BC8A8", Offset = "0x19BC8A8", Length = "0x8")]
	[Token(Token = "0x6000213")]
	public DiscreteTime(DiscreteTime time) { }

	[Address(RVA = "0x19BC8B0", Offset = "0x19BC8B0", Length = "0x8")]
	[Token(Token = "0x6000214")]
	private DiscreteTime(long time) { }

	[Address(RVA = "0x19BC8B8", Offset = "0x19BC8B8", Length = "0x68")]
	[Token(Token = "0x6000215")]
	public DiscreteTime(double time) { }

	[Address(RVA = "0x19BC9B8", Offset = "0x19BC9B8", Length = "0x68")]
	[Token(Token = "0x6000216")]
	public DiscreteTime(float time) { }

	[Address(RVA = "0x19AEF1C", Offset = "0x19AEF1C", Length = "0x68")]
	[Token(Token = "0x6000217")]
	public DiscreteTime(int time) { }

	[Address(RVA = "0x19BCB04", Offset = "0x19BCB04", Length = "0x78")]
	[Token(Token = "0x6000218")]
	public DiscreteTime(int frame, double fps) { }

	[Address(RVA = "0x19BCB88", Offset = "0x19BCB88", Length = "0x80")]
	[Token(Token = "0x600021D")]
	public override int CompareTo(object obj) { }

	[Address(RVA = "0x19BC920", Offset = "0x19BC920", Length = "0x98")]
	[Token(Token = "0x6000220")]
	private static long DoubleToDiscreteTime(double time) { }

	[Address(RVA = "0x19BCC18", Offset = "0x19BCC18", Length = "0xA8")]
	[Token(Token = "0x600021F")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0x19BCC08", Offset = "0x19BCC08", Length = "0x10")]
	[Token(Token = "0x600021E")]
	public bool Equals(DiscreteTime other) { }

	[Address(RVA = "0x19BCA20", Offset = "0x19BCA20", Length = "0x90")]
	[Token(Token = "0x6000221")]
	private static long FloatToDiscreteTime(float time) { }

	[Address(RVA = "0x19BCB84", Offset = "0x19BCB84", Length = "0x4")]
	[Token(Token = "0x600021C")]
	public static DiscreteTime FromTicks(long ticks) { }

	[Address(RVA = "0x19BC89C", Offset = "0x19BC89C", Length = "0xC")]
	[Token(Token = "0x6000212")]
	public static double get_tickValue() { }

	[Address(RVA = "0x19BCE50", Offset = "0x19BCE50", Length = "0x8")]
	[Token(Token = "0x6000235")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x19BCF90", Offset = "0x19BCF90", Length = "0x5C")]
	[Token(Token = "0x600023A")]
	public static long GetNearestTick(double time) { }

	[Address(RVA = "0x19BCB7C", Offset = "0x19BCB7C", Length = "0x8")]
	[Token(Token = "0x600021B")]
	public long GetTick() { }

	[Address(RVA = "0x19BCAB0", Offset = "0x19BCAB0", Length = "0x54")]
	[Token(Token = "0x6000222")]
	private static long IntToDiscreteTime(int time) { }

	[Address(RVA = "0x19AEFE4", Offset = "0x19AEFE4", Length = "0x68")]
	[Token(Token = "0x6000237")]
	public static DiscreteTime Max(DiscreteTime lhs, DiscreteTime rhs) { }

	[Address(RVA = "0x19BCE58", Offset = "0x19BCE58", Length = "0x68")]
	[Token(Token = "0x6000236")]
	public static DiscreteTime Min(DiscreteTime lhs, DiscreteTime rhs) { }

	[Address(RVA = "0x19BAD64", Offset = "0x19BAD64", Length = "0xC")]
	[Token(Token = "0x600021A")]
	public DiscreteTime OneTickAfter() { }

	[Address(RVA = "0x19AD228", Offset = "0x19AD228", Length = "0xC")]
	[Token(Token = "0x6000219")]
	public DiscreteTime OneTickBefore() { }

	[Address(RVA = "0x19BCE40", Offset = "0x19BCE40", Length = "0x8")]
	[Token(Token = "0x6000232")]
	public static DiscreteTime op_Addition(DiscreteTime lhs, DiscreteTime rhs) { }

	[Address(RVA = "0x19BCDAC", Offset = "0x19BCDAC", Length = "0xC")]
	[Token(Token = "0x600022C")]
	public static bool op_Equality(DiscreteTime lhs, DiscreteTime rhs) { }

	[Address(RVA = "0x19BCDA8", Offset = "0x19BCDA8", Length = "0x4")]
	[Token(Token = "0x600022B")]
	public static DiscreteTime op_Explicit(long time) { }

	[Address(RVA = "0x19BCD38", Offset = "0x19BCD38", Length = "0x54")]
	[Token(Token = "0x6000226")]
	public static float op_Explicit(DiscreteTime b) { }

	[Address(RVA = "0x19BCD90", Offset = "0x19BCD90", Length = "0x18")]
	[Token(Token = "0x6000229")]
	public static DiscreteTime op_Explicit(float time) { }

	[Address(RVA = "0x19AD348", Offset = "0x19AD348", Length = "0x18")]
	[Token(Token = "0x6000228")]
	public static DiscreteTime op_Explicit(double time) { }

	[Address(RVA = "0x19BCD8C", Offset = "0x19BCD8C", Length = "0x4")]
	[Token(Token = "0x6000227")]
	public static long op_Explicit(DiscreteTime b) { }

	[Address(RVA = "0x19AD234", Offset = "0x19AD234", Length = "0x60")]
	[Token(Token = "0x6000225")]
	public static double op_Explicit(DiscreteTime b) { }

	[Address(RVA = "0x19BCE1C", Offset = "0x19BCE1C", Length = "0xC")]
	[Token(Token = "0x600022E")]
	public static bool op_GreaterThan(DiscreteTime lhs, DiscreteTime rhs) { }

	[Address(RVA = "0x19BCE34", Offset = "0x19BCE34", Length = "0xC")]
	[Token(Token = "0x6000231")]
	public static bool op_GreaterThanOrEqual(DiscreteTime lhs, DiscreteTime rhs) { }

	[Address(RVA = "0x19AD200", Offset = "0x19AD200", Length = "0x1C")]
	[Token(Token = "0x600022A")]
	public static DiscreteTime op_Implicit(int time) { }

	[Address(RVA = "0x19BCDB8", Offset = "0x19BCDB8", Length = "0x64")]
	[Token(Token = "0x600022D")]
	public static bool op_Inequality(DiscreteTime lhs, DiscreteTime rhs) { }

	[Address(RVA = "0x19BCE28", Offset = "0x19BCE28", Length = "0xC")]
	[Token(Token = "0x600022F")]
	public static bool op_LessThan(DiscreteTime lhs, DiscreteTime rhs) { }

	[Address(RVA = "0x19AD21C", Offset = "0x19AD21C", Length = "0xC")]
	[Token(Token = "0x6000230")]
	public static bool op_LessThanOrEqual(DiscreteTime lhs, DiscreteTime rhs) { }

	[Address(RVA = "0x19B1A10", Offset = "0x19B1A10", Length = "0x8")]
	[Token(Token = "0x6000233")]
	public static DiscreteTime op_Subtraction(DiscreteTime lhs, DiscreteTime rhs) { }

	[Address(RVA = "0x19BCEC0", Offset = "0x19BCEC0", Length = "0x70")]
	[Token(Token = "0x6000238")]
	public static double SnapToNearestTick(double time) { }

	[Address(RVA = "0x19BCF30", Offset = "0x19BCF30", Length = "0x60")]
	[Token(Token = "0x6000239")]
	public static float SnapToNearestTick(float time) { }

	[Address(RVA = "0x19BCCC0", Offset = "0x19BCCC0", Length = "0x14")]
	[Token(Token = "0x6000223")]
	private static double ToDouble(long time) { }

	[Address(RVA = "0x19BCCD4", Offset = "0x19BCCD4", Length = "0x64")]
	[Token(Token = "0x6000224")]
	private static float ToFloat(long time) { }

	[Address(RVA = "0x19BCE48", Offset = "0x19BCE48", Length = "0x8")]
	[Token(Token = "0x6000234")]
	public virtual string ToString() { }

}

