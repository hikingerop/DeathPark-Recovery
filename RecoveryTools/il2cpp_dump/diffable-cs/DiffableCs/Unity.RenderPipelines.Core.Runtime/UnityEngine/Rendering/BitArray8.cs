namespace UnityEngine.Rendering;

[DebuggerDisplay("{this.GetType().Name} {humanizedData}")]
[DefaultMember("Item")]
[Token(Token = "0x20001A4")]
public struct BitArray8 : IBitArray
{
	[FieldOffset(Offset = "0x0")]
	[SerializeField]
	[Token(Token = "0x400082C")]
	private byte data; //Field offset: 0x0

	[Token(Token = "0x17000188")]
	public override bool allFalse
	{
		[Address(RVA = "0x19420AC", Offset = "0x19420AC", Length = "0x10")]
		[Token(Token = "0x6000C03")]
		 get { } //Length: 16
	}

	[Token(Token = "0x17000189")]
	public override bool allTrue
	{
		[Address(RVA = "0x19420BC", Offset = "0x19420BC", Length = "0x10")]
		[Token(Token = "0x6000C04")]
		 get { } //Length: 16
	}

	[Token(Token = "0x17000187")]
	public override uint capacity
	{
		[Address(RVA = "0x19420A4", Offset = "0x19420A4", Length = "0x8")]
		[Token(Token = "0x6000C02")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700018A")]
	public override string humanizedData
	{
		[Address(RVA = "0x19420CC", Offset = "0x19420CC", Length = "0xF8")]
		[Token(Token = "0x6000C05")]
		 get { } //Length: 248
	}

	[Token(Token = "0x1700018B")]
	public override bool Item
	{
		[Address(RVA = "0x19421C4", Offset = "0x19421C4", Length = "0x10")]
		[Token(Token = "0x6000C06")]
		 get { } //Length: 16
		[Address(RVA = "0x19421E4", Offset = "0x19421E4", Length = "0x24")]
		[Token(Token = "0x6000C07")]
		 set { } //Length: 36
	}

	[Address(RVA = "0x194222C", Offset = "0x194222C", Length = "0x8")]
	[Token(Token = "0x6000C08")]
	public BitArray8(byte initValue) { }

	[Address(RVA = "0x1942234", Offset = "0x1942234", Length = "0xC8")]
	[Token(Token = "0x6000C09")]
	public BitArray8(IEnumerable<UInt32> bitIndexTrue) { }

	[Address(RVA = "0x1942314", Offset = "0x1942314", Length = "0x9C")]
	[Token(Token = "0x6000C0D")]
	public override IBitArray BitAnd(IBitArray other) { }

	[Address(RVA = "0x194244C", Offset = "0x194244C", Length = "0x60")]
	[Token(Token = "0x6000C0F")]
	public override IBitArray BitNot() { }

	[Address(RVA = "0x19423B0", Offset = "0x19423B0", Length = "0x9C")]
	[Token(Token = "0x6000C0E")]
	public override IBitArray BitOr(IBitArray other) { }

	[Address(RVA = "0x19424CC", Offset = "0x19424CC", Length = "0x78")]
	[Token(Token = "0x6000C12")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0x19420AC", Offset = "0x19420AC", Length = "0x10")]
	[Token(Token = "0x6000C03")]
	public override bool get_allFalse() { }

	[Address(RVA = "0x19420BC", Offset = "0x19420BC", Length = "0x10")]
	[Token(Token = "0x6000C04")]
	public override bool get_allTrue() { }

	[Address(RVA = "0x19420A4", Offset = "0x19420A4", Length = "0x8")]
	[Token(Token = "0x6000C02")]
	public override uint get_capacity() { }

	[Address(RVA = "0x19420CC", Offset = "0x19420CC", Length = "0xF8")]
	[Token(Token = "0x6000C05")]
	public override string get_humanizedData() { }

	[Address(RVA = "0x19421C4", Offset = "0x19421C4", Length = "0x10")]
	[Token(Token = "0x6000C06")]
	public override bool get_Item(uint index) { }

	[Address(RVA = "0x1942544", Offset = "0x1942544", Length = "0x20")]
	[Token(Token = "0x6000C13")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x194230C", Offset = "0x194230C", Length = "0x8")]
	[Token(Token = "0x6000C0C")]
	public static BitArray8 op_BitwiseAnd(BitArray8 a, BitArray8 b) { }

	[Address(RVA = "0x1942304", Offset = "0x1942304", Length = "0x8")]
	[Token(Token = "0x6000C0B")]
	public static BitArray8 op_BitwiseOr(BitArray8 a, BitArray8 b) { }

	[Address(RVA = "0x19424AC", Offset = "0x19424AC", Length = "0x10")]
	[Token(Token = "0x6000C10")]
	public static bool op_Equality(BitArray8 a, BitArray8 b) { }

	[Address(RVA = "0x19424BC", Offset = "0x19424BC", Length = "0x10")]
	[Token(Token = "0x6000C11")]
	public static bool op_Inequality(BitArray8 a, BitArray8 b) { }

	[Address(RVA = "0x19422FC", Offset = "0x19422FC", Length = "0x8")]
	[Token(Token = "0x6000C0A")]
	public static BitArray8 op_OnesComplement(BitArray8 a) { }

	[Address(RVA = "0x19421E4", Offset = "0x19421E4", Length = "0x24")]
	[Token(Token = "0x6000C07")]
	public override void set_Item(uint index, bool value) { }

}

