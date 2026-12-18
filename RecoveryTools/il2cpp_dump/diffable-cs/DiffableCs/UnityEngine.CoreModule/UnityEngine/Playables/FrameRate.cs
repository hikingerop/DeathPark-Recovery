namespace UnityEngine.Playables;

[NativeHeader("Runtime/Director/Core/FrameRate.h")]
[Token(Token = "0x20002A4")]
[UsedByNativeCode("FrameRate")]
[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.DirectorModule"})]
internal struct FrameRate : IEquatable<FrameRate>
{
	[Ignore]
	[Token(Token = "0x4000711")]
	public static readonly FrameRate k_24Fps; //Field offset: 0x0
	[Ignore]
	[Token(Token = "0x4000712")]
	public static readonly FrameRate k_23_976Fps; //Field offset: 0x4
	[Ignore]
	[Token(Token = "0x4000713")]
	public static readonly FrameRate k_25Fps; //Field offset: 0x8
	[Ignore]
	[Token(Token = "0x4000714")]
	public static readonly FrameRate k_30Fps; //Field offset: 0xC
	[Ignore]
	[Token(Token = "0x4000715")]
	public static readonly FrameRate k_29_97Fps; //Field offset: 0x10
	[Ignore]
	[Token(Token = "0x4000716")]
	public static readonly FrameRate k_50Fps; //Field offset: 0x14
	[Ignore]
	[Token(Token = "0x4000717")]
	public static readonly FrameRate k_60Fps; //Field offset: 0x18
	[Ignore]
	[Token(Token = "0x4000718")]
	public static readonly FrameRate k_59_94Fps; //Field offset: 0x1C
	[FieldOffset(Offset = "0x0")]
	[SerializeField]
	[Token(Token = "0x4000719")]
	private int m_Rate; //Field offset: 0x0

	[Token(Token = "0x17000258")]
	public bool dropFrame
	{
		[Address(RVA = "0x1A48FA8", Offset = "0x1A48FA8", Length = "0xC")]
		[Token(Token = "0x6000DD0")]
		 get { } //Length: 12
	}

	[Token(Token = "0x17000259")]
	public double rate
	{
		[Address(RVA = "0x1A48FB4", Offset = "0x1A48FB4", Length = "0x74")]
		[Token(Token = "0x6000DD1")]
		 get { } //Length: 116
	}

	[Address(RVA = "0x1A49468", Offset = "0x1A49468", Length = "0x58")]
	[Token(Token = "0x6000DDB")]
	private static FrameRate() { }

	[Address(RVA = "0x1A49028", Offset = "0x1A49028", Length = "0x10")]
	[Token(Token = "0x6000DD2")]
	public FrameRate(uint frameRate = 0, bool drop = false) { }

	[Address(RVA = "0x1A49380", Offset = "0x1A49380", Length = "0xE8")]
	[Token(Token = "0x6000DDA")]
	internal static FrameRate DoubleToFrameRate(double framerate) { }

	[Address(RVA = "0x1A49048", Offset = "0x1A49048", Length = "0x10")]
	[Token(Token = "0x6000DD4")]
	public override bool Equals(FrameRate other) { }

	[Address(RVA = "0x1A49058", Offset = "0x1A49058", Length = "0xA8")]
	[Token(Token = "0x6000DD5")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0x1A48FA8", Offset = "0x1A48FA8", Length = "0xC")]
	[Token(Token = "0x6000DD0")]
	public bool get_dropFrame() { }

	[Address(RVA = "0x1A48FB4", Offset = "0x1A48FB4", Length = "0x74")]
	[Token(Token = "0x6000DD1")]
	public double get_rate() { }

	[Address(RVA = "0x1A49164", Offset = "0x1A49164", Length = "0x8")]
	[Token(Token = "0x6000DD7")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x1A49038", Offset = "0x1A49038", Length = "0x10")]
	[Token(Token = "0x6000DD3")]
	public bool IsValid() { }

	[Address(RVA = "0x1A49100", Offset = "0x1A49100", Length = "0x64")]
	[Token(Token = "0x6000DD6")]
	public static bool op_Equality(FrameRate a, FrameRate b) { }

	[Address(RVA = "0x1A4916C", Offset = "0x1A4916C", Length = "0x5C")]
	[Token(Token = "0x6000DD8")]
	public virtual string ToString() { }

	[Address(RVA = "0x1A491C8", Offset = "0x1A491C8", Length = "0x1B8")]
	[Token(Token = "0x6000DD9")]
	public string ToString(string format, IFormatProvider formatProvider) { }

}

