namespace UnityEngine.Rendering;

[DebuggerDisplay("{this.GetType().Name} {humanizedData}")]
[DefaultMember("Item")]
[Token(Token = "0x20001A7")]
public struct BitArray64 : IBitArray
{
	[FieldOffset(Offset = "0x0")]
	[SerializeField]
	[Token(Token = "0x400082F")]
	private ulong data; //Field offset: 0x0

	[Token(Token = "0x17000198")]
	public override bool allFalse
	{
		[Address(RVA = "0x1943030", Offset = "0x1943030", Length = "0x10")]
		[Token(Token = "0x6000C3A")]
		 get { } //Length: 16
	}

	[Token(Token = "0x17000199")]
	public override bool allTrue
	{
		[Address(RVA = "0x1943040", Offset = "0x1943040", Length = "0x10")]
		[Token(Token = "0x6000C3B")]
		 get { } //Length: 16
	}

	[Token(Token = "0x17000197")]
	public override uint capacity
	{
		[Address(RVA = "0x1943028", Offset = "0x1943028", Length = "0x8")]
		[Token(Token = "0x6000C39")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700019A")]
	public override string humanizedData
	{
		[Address(RVA = "0x1943050", Offset = "0x1943050", Length = "0x170")]
		[Token(Token = "0x6000C3C")]
		 get { } //Length: 368
	}

	[Token(Token = "0x1700019B")]
	public override bool Item
	{
		[Address(RVA = "0x19431C0", Offset = "0x19431C0", Length = "0x10")]
		[Token(Token = "0x6000C3D")]
		 get { } //Length: 16
		[Address(RVA = "0x19431DC", Offset = "0x19431DC", Length = "0x24")]
		[Token(Token = "0x6000C3E")]
		 set { } //Length: 36
	}

	[Address(RVA = "0x1943224", Offset = "0x1943224", Length = "0x8")]
	[Token(Token = "0x6000C3F")]
	public BitArray64(ulong initValue) { }

	[Address(RVA = "0x194322C", Offset = "0x194322C", Length = "0xC8")]
	[Token(Token = "0x6000C40")]
	public BitArray64(IEnumerable<UInt32> bitIndexTrue) { }

	[Address(RVA = "0x194330C", Offset = "0x194330C", Length = "0x9C")]
	[Token(Token = "0x6000C44")]
	public override IBitArray BitAnd(IBitArray other) { }

	[Address(RVA = "0x1943444", Offset = "0x1943444", Length = "0x60")]
	[Token(Token = "0x6000C46")]
	public override IBitArray BitNot() { }

	[Address(RVA = "0x19433A8", Offset = "0x19433A8", Length = "0x9C")]
	[Token(Token = "0x6000C45")]
	public override IBitArray BitOr(IBitArray other) { }

	[Address(RVA = "0x19434BC", Offset = "0x19434BC", Length = "0x78")]
	[Token(Token = "0x6000C49")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0x1943030", Offset = "0x1943030", Length = "0x10")]
	[Token(Token = "0x6000C3A")]
	public override bool get_allFalse() { }

	[Address(RVA = "0x1943040", Offset = "0x1943040", Length = "0x10")]
	[Token(Token = "0x6000C3B")]
	public override bool get_allTrue() { }

	[Address(RVA = "0x1943028", Offset = "0x1943028", Length = "0x8")]
	[Token(Token = "0x6000C39")]
	public override uint get_capacity() { }

	[Address(RVA = "0x1943050", Offset = "0x1943050", Length = "0x170")]
	[Token(Token = "0x6000C3C")]
	public override string get_humanizedData() { }

	[Address(RVA = "0x19431C0", Offset = "0x19431C0", Length = "0x10")]
	[Token(Token = "0x6000C3D")]
	public override bool get_Item(uint index) { }

	[Address(RVA = "0x1943534", Offset = "0x1943534", Length = "0x20")]
	[Token(Token = "0x6000C4A")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x1943304", Offset = "0x1943304", Length = "0x8")]
	[Token(Token = "0x6000C43")]
	public static BitArray64 op_BitwiseAnd(BitArray64 a, BitArray64 b) { }

	[Address(RVA = "0x19432FC", Offset = "0x19432FC", Length = "0x8")]
	[Token(Token = "0x6000C42")]
	public static BitArray64 op_BitwiseOr(BitArray64 a, BitArray64 b) { }

	[Address(RVA = "0x19434A4", Offset = "0x19434A4", Length = "0xC")]
	[Token(Token = "0x6000C47")]
	public static bool op_Equality(BitArray64 a, BitArray64 b) { }

	[Address(RVA = "0x19434B0", Offset = "0x19434B0", Length = "0xC")]
	[Token(Token = "0x6000C48")]
	public static bool op_Inequality(BitArray64 a, BitArray64 b) { }

	[Address(RVA = "0x19432F4", Offset = "0x19432F4", Length = "0x8")]
	[Token(Token = "0x6000C41")]
	public static BitArray64 op_OnesComplement(BitArray64 a) { }

	[Address(RVA = "0x19431DC", Offset = "0x19431DC", Length = "0x24")]
	[Token(Token = "0x6000C3E")]
	public override void set_Item(uint index, bool value) { }

}

