namespace UnityEngine.Rendering;

[DebuggerDisplay("{this.GetType().Name} {humanizedData}")]
[DefaultMember("Item")]
[Token(Token = "0x20001A9")]
public struct BitArray256 : IBitArray
{
	[FieldOffset(Offset = "0x0")]
	[SerializeField]
	[Token(Token = "0x4000832")]
	private ulong data1; //Field offset: 0x0
	[FieldOffset(Offset = "0x8")]
	[SerializeField]
	[Token(Token = "0x4000833")]
	private ulong data2; //Field offset: 0x8
	[FieldOffset(Offset = "0x10")]
	[SerializeField]
	[Token(Token = "0x4000834")]
	private ulong data3; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[SerializeField]
	[Token(Token = "0x4000835")]
	private ulong data4; //Field offset: 0x18

	[Token(Token = "0x170001A2")]
	public override bool allFalse
	{
		[Address(RVA = "0x1943BB0", Offset = "0x1943BB0", Length = "0x30")]
		[Token(Token = "0x6000C5E")]
		 get { } //Length: 48
	}

	[Token(Token = "0x170001A3")]
	public override bool allTrue
	{
		[Address(RVA = "0x1943BE0", Offset = "0x1943BE0", Length = "0x3C")]
		[Token(Token = "0x6000C5F")]
		 get { } //Length: 60
	}

	[Token(Token = "0x170001A1")]
	public override uint capacity
	{
		[Address(RVA = "0x1943BA8", Offset = "0x1943BA8", Length = "0x8")]
		[Token(Token = "0x6000C5D")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170001A4")]
	public override string humanizedData
	{
		[Address(RVA = "0x1943C1C", Offset = "0x1943C1C", Length = "0x300")]
		[Token(Token = "0x6000C60")]
		 get { } //Length: 768
	}

	[Token(Token = "0x170001A5")]
	public override bool Item
	{
		[Address(RVA = "0x1943F1C", Offset = "0x1943F1C", Length = "0x44")]
		[Token(Token = "0x6000C61")]
		 get { } //Length: 68
		[Address(RVA = "0x1943F9C", Offset = "0x1943F9C", Length = "0x20")]
		[Token(Token = "0x6000C62")]
		 set { } //Length: 32
	}

	[Address(RVA = "0x1944064", Offset = "0x1944064", Length = "0xC")]
	[Token(Token = "0x6000C63")]
	public BitArray256(ulong initValue1, ulong initValue2, ulong initValue3, ulong initValue4) { }

	[Address(RVA = "0x1944070", Offset = "0x1944070", Length = "0x120")]
	[Token(Token = "0x6000C64")]
	public BitArray256(IEnumerable<UInt32> bitIndexTrue) { }

	[Address(RVA = "0x19441D4", Offset = "0x19441D4", Length = "0xA8")]
	[Token(Token = "0x6000C68")]
	public override IBitArray BitAnd(IBitArray other) { }

	[Address(RVA = "0x1944324", Offset = "0x1944324", Length = "0x64")]
	[Token(Token = "0x6000C6A")]
	public override IBitArray BitNot() { }

	[Address(RVA = "0x194427C", Offset = "0x194427C", Length = "0xA8")]
	[Token(Token = "0x6000C69")]
	public override IBitArray BitOr(IBitArray other) { }

	[Address(RVA = "0x1944420", Offset = "0x1944420", Length = "0xC8")]
	[Token(Token = "0x6000C6D")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0x1943BB0", Offset = "0x1943BB0", Length = "0x30")]
	[Token(Token = "0x6000C5E")]
	public override bool get_allFalse() { }

	[Address(RVA = "0x1943BE0", Offset = "0x1943BE0", Length = "0x3C")]
	[Token(Token = "0x6000C5F")]
	public override bool get_allTrue() { }

	[Address(RVA = "0x1943BA8", Offset = "0x1943BA8", Length = "0x8")]
	[Token(Token = "0x6000C5D")]
	public override uint get_capacity() { }

	[Address(RVA = "0x1943C1C", Offset = "0x1943C1C", Length = "0x300")]
	[Token(Token = "0x6000C60")]
	public override string get_humanizedData() { }

	[Address(RVA = "0x1943F1C", Offset = "0x1943F1C", Length = "0x44")]
	[Token(Token = "0x6000C61")]
	public override bool get_Item(uint index) { }

	[Address(RVA = "0x19444E8", Offset = "0x19444E8", Length = "0x7C")]
	[Token(Token = "0x6000C6E")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x19441BC", Offset = "0x19441BC", Length = "0x18")]
	[Token(Token = "0x6000C67")]
	public static BitArray256 op_BitwiseAnd(BitArray256 a, BitArray256 b) { }

	[Address(RVA = "0x19441A4", Offset = "0x19441A4", Length = "0x18")]
	[Token(Token = "0x6000C66")]
	public static BitArray256 op_BitwiseOr(BitArray256 a, BitArray256 b) { }

	[Address(RVA = "0x1944388", Offset = "0x1944388", Length = "0x4C")]
	[Token(Token = "0x6000C6B")]
	public static bool op_Equality(BitArray256 a, BitArray256 b) { }

	[Address(RVA = "0x19443D4", Offset = "0x19443D4", Length = "0x4C")]
	[Token(Token = "0x6000C6C")]
	public static bool op_Inequality(BitArray256 a, BitArray256 b) { }

	[Address(RVA = "0x1944190", Offset = "0x1944190", Length = "0x14")]
	[Token(Token = "0x6000C65")]
	public static BitArray256 op_OnesComplement(BitArray256 a) { }

	[Address(RVA = "0x1943F9C", Offset = "0x1943F9C", Length = "0x20")]
	[Token(Token = "0x6000C62")]
	public override void set_Item(uint index, bool value) { }

}

