namespace UnityEngine.Rendering;

[DebuggerDisplay("{this.GetType().Name} {humanizedData}")]
[DefaultMember("Item")]
[Token(Token = "0x20001A6")]
public struct BitArray32 : IBitArray
{
	[FieldOffset(Offset = "0x0")]
	[SerializeField]
	[Token(Token = "0x400082E")]
	private uint data; //Field offset: 0x0

	[Token(Token = "0x17000192")]
	public override bool allFalse
	{
		[Address(RVA = "0x1942AA4", Offset = "0x1942AA4", Length = "0x10")]
		[Token(Token = "0x6000C27")]
		 get { } //Length: 16
	}

	[Token(Token = "0x17000193")]
	public override bool allTrue
	{
		[Address(RVA = "0x1942AB4", Offset = "0x1942AB4", Length = "0x10")]
		[Token(Token = "0x6000C28")]
		 get { } //Length: 16
	}

	[Token(Token = "0x17000191")]
	public override uint capacity
	{
		[Address(RVA = "0x1942A9C", Offset = "0x1942A9C", Length = "0x8")]
		[Token(Token = "0x6000C26")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000195")]
	public override string humanizedData
	{
		[Address(RVA = "0x1942B24", Offset = "0x1942B24", Length = "0x170")]
		[Token(Token = "0x6000C2A")]
		 get { } //Length: 368
	}

	[Token(Token = "0x17000194")]
	private string humanizedVersion
	{
		[Address(RVA = "0x1942AC4", Offset = "0x1942AC4", Length = "0x60")]
		[Token(Token = "0x6000C29")]
		private get { } //Length: 96
	}

	[Token(Token = "0x17000196")]
	public override bool Item
	{
		[Address(RVA = "0x1942C94", Offset = "0x1942C94", Length = "0x10")]
		[Token(Token = "0x6000C2B")]
		 get { } //Length: 16
		[Address(RVA = "0x1942CB0", Offset = "0x1942CB0", Length = "0x24")]
		[Token(Token = "0x6000C2C")]
		 set { } //Length: 36
	}

	[Address(RVA = "0x1942D00", Offset = "0x1942D00", Length = "0xC8")]
	[Token(Token = "0x6000C2E")]
	public BitArray32(IEnumerable<UInt32> bitIndexTrue) { }

	[Address(RVA = "0x1942CF8", Offset = "0x1942CF8", Length = "0x8")]
	[Token(Token = "0x6000C2D")]
	public BitArray32(uint initValue) { }

	[Address(RVA = "0x1942DC8", Offset = "0x1942DC8", Length = "0x9C")]
	[Token(Token = "0x6000C2F")]
	public override IBitArray BitAnd(IBitArray other) { }

	[Address(RVA = "0x1942F10", Offset = "0x1942F10", Length = "0x60")]
	[Token(Token = "0x6000C31")]
	public override IBitArray BitNot() { }

	[Address(RVA = "0x1942E6C", Offset = "0x1942E6C", Length = "0x9C")]
	[Token(Token = "0x6000C30")]
	public override IBitArray BitOr(IBitArray other) { }

	[Address(RVA = "0x1942F90", Offset = "0x1942F90", Length = "0x78")]
	[Token(Token = "0x6000C37")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0x1942AA4", Offset = "0x1942AA4", Length = "0x10")]
	[Token(Token = "0x6000C27")]
	public override bool get_allFalse() { }

	[Address(RVA = "0x1942AB4", Offset = "0x1942AB4", Length = "0x10")]
	[Token(Token = "0x6000C28")]
	public override bool get_allTrue() { }

	[Address(RVA = "0x1942A9C", Offset = "0x1942A9C", Length = "0x8")]
	[Token(Token = "0x6000C26")]
	public override uint get_capacity() { }

	[Address(RVA = "0x1942B24", Offset = "0x1942B24", Length = "0x170")]
	[Token(Token = "0x6000C2A")]
	public override string get_humanizedData() { }

	[Address(RVA = "0x1942AC4", Offset = "0x1942AC4", Length = "0x60")]
	[Token(Token = "0x6000C29")]
	private string get_humanizedVersion() { }

	[Address(RVA = "0x1942C94", Offset = "0x1942C94", Length = "0x10")]
	[Token(Token = "0x6000C2B")]
	public override bool get_Item(uint index) { }

	[Address(RVA = "0x1943008", Offset = "0x1943008", Length = "0x20")]
	[Token(Token = "0x6000C38")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x1942E64", Offset = "0x1942E64", Length = "0x8")]
	[Token(Token = "0x6000C34")]
	public static BitArray32 op_BitwiseAnd(BitArray32 a, BitArray32 b) { }

	[Address(RVA = "0x1942F08", Offset = "0x1942F08", Length = "0x8")]
	[Token(Token = "0x6000C33")]
	public static BitArray32 op_BitwiseOr(BitArray32 a, BitArray32 b) { }

	[Address(RVA = "0x1942F78", Offset = "0x1942F78", Length = "0xC")]
	[Token(Token = "0x6000C35")]
	public static bool op_Equality(BitArray32 a, BitArray32 b) { }

	[Address(RVA = "0x1942F84", Offset = "0x1942F84", Length = "0xC")]
	[Token(Token = "0x6000C36")]
	public static bool op_Inequality(BitArray32 a, BitArray32 b) { }

	[Address(RVA = "0x1942F70", Offset = "0x1942F70", Length = "0x8")]
	[Token(Token = "0x6000C32")]
	public static BitArray32 op_OnesComplement(BitArray32 a) { }

	[Address(RVA = "0x1942CB0", Offset = "0x1942CB0", Length = "0x24")]
	[Token(Token = "0x6000C2C")]
	public override void set_Item(uint index, bool value) { }

}

