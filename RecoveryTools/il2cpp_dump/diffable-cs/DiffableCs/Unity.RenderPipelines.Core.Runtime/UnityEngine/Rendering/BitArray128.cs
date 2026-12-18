namespace UnityEngine.Rendering;

[DebuggerDisplay("{this.GetType().Name} {humanizedData}")]
[DefaultMember("Item")]
[Token(Token = "0x20001A8")]
public struct BitArray128 : IBitArray
{
	[FieldOffset(Offset = "0x0")]
	[SerializeField]
	[Token(Token = "0x4000830")]
	private ulong data1; //Field offset: 0x0
	[FieldOffset(Offset = "0x8")]
	[SerializeField]
	[Token(Token = "0x4000831")]
	private ulong data2; //Field offset: 0x8

	[Token(Token = "0x1700019D")]
	public override bool allFalse
	{
		[Address(RVA = "0x194355C", Offset = "0x194355C", Length = "0x20")]
		[Token(Token = "0x6000C4C")]
		 get { } //Length: 32
	}

	[Token(Token = "0x1700019E")]
	public override bool allTrue
	{
		[Address(RVA = "0x194357C", Offset = "0x194357C", Length = "0x24")]
		[Token(Token = "0x6000C4D")]
		 get { } //Length: 36
	}

	[Token(Token = "0x1700019C")]
	public override uint capacity
	{
		[Address(RVA = "0x1943554", Offset = "0x1943554", Length = "0x8")]
		[Token(Token = "0x6000C4B")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700019F")]
	public override string humanizedData
	{
		[Address(RVA = "0x19435A0", Offset = "0x19435A0", Length = "0x1FC")]
		[Token(Token = "0x6000C4E")]
		 get { } //Length: 508
	}

	[Token(Token = "0x170001A0")]
	public override bool Item
	{
		[Address(RVA = "0x194379C", Offset = "0x194379C", Length = "0x18")]
		[Token(Token = "0x6000C4F")]
		 get { } //Length: 24
		[Address(RVA = "0x19437B4", Offset = "0x19437B4", Length = "0x4C")]
		[Token(Token = "0x6000C50")]
		 set { } //Length: 76
	}

	[Address(RVA = "0x1943800", Offset = "0x1943800", Length = "0x8")]
	[Token(Token = "0x6000C51")]
	public BitArray128(ulong initValue1, ulong initValue2) { }

	[Address(RVA = "0x1943808", Offset = "0x1943808", Length = "0xE4")]
	[Token(Token = "0x6000C52")]
	public BitArray128(IEnumerable<UInt32> bitIndexTrue) { }

	[Address(RVA = "0x1943910", Offset = "0x1943910", Length = "0xA0")]
	[Token(Token = "0x6000C56")]
	public override IBitArray BitAnd(IBitArray other) { }

	[Address(RVA = "0x1943A50", Offset = "0x1943A50", Length = "0x60")]
	[Token(Token = "0x6000C58")]
	public override IBitArray BitNot() { }

	[Address(RVA = "0x19439B0", Offset = "0x19439B0", Length = "0xA0")]
	[Token(Token = "0x6000C57")]
	public override IBitArray BitOr(IBitArray other) { }

	[Address(RVA = "0x1943AD0", Offset = "0x1943AD0", Length = "0x90")]
	[Token(Token = "0x6000C5B")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0x194355C", Offset = "0x194355C", Length = "0x20")]
	[Token(Token = "0x6000C4C")]
	public override bool get_allFalse() { }

	[Address(RVA = "0x194357C", Offset = "0x194357C", Length = "0x24")]
	[Token(Token = "0x6000C4D")]
	public override bool get_allTrue() { }

	[Address(RVA = "0x1943554", Offset = "0x1943554", Length = "0x8")]
	[Token(Token = "0x6000C4B")]
	public override uint get_capacity() { }

	[Address(RVA = "0x19435A0", Offset = "0x19435A0", Length = "0x1FC")]
	[Token(Token = "0x6000C4E")]
	public override string get_humanizedData() { }

	[Address(RVA = "0x194379C", Offset = "0x194379C", Length = "0x18")]
	[Token(Token = "0x6000C4F")]
	public override bool get_Item(uint index) { }

	[Address(RVA = "0x1943B60", Offset = "0x1943B60", Length = "0x48")]
	[Token(Token = "0x6000C5C")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x1943904", Offset = "0x1943904", Length = "0xC")]
	[Token(Token = "0x6000C55")]
	public static BitArray128 op_BitwiseAnd(BitArray128 a, BitArray128 b) { }

	[Address(RVA = "0x19438F8", Offset = "0x19438F8", Length = "0xC")]
	[Token(Token = "0x6000C54")]
	public static BitArray128 op_BitwiseOr(BitArray128 a, BitArray128 b) { }

	[Address(RVA = "0x1943AB0", Offset = "0x1943AB0", Length = "0x10")]
	[Token(Token = "0x6000C59")]
	public static bool op_Equality(BitArray128 a, BitArray128 b) { }

	[Address(RVA = "0x1943AC0", Offset = "0x1943AC0", Length = "0x10")]
	[Token(Token = "0x6000C5A")]
	public static bool op_Inequality(BitArray128 a, BitArray128 b) { }

	[Address(RVA = "0x19438EC", Offset = "0x19438EC", Length = "0xC")]
	[Token(Token = "0x6000C53")]
	public static BitArray128 op_OnesComplement(BitArray128 a) { }

	[Address(RVA = "0x19437B4", Offset = "0x19437B4", Length = "0x4C")]
	[Token(Token = "0x6000C50")]
	public override void set_Item(uint index, bool value) { }

}

