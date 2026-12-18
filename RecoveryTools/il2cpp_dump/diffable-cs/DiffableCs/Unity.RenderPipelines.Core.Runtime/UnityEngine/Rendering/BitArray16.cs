namespace UnityEngine.Rendering;

[DebuggerDisplay("{this.GetType().Name} {humanizedData}")]
[DefaultMember("Item")]
[Token(Token = "0x20001A5")]
public struct BitArray16 : IBitArray
{
	[FieldOffset(Offset = "0x0")]
	[SerializeField]
	[Token(Token = "0x400082D")]
	private ushort data; //Field offset: 0x0

	[Token(Token = "0x1700018D")]
	public override bool allFalse
	{
		[Address(RVA = "0x194256C", Offset = "0x194256C", Length = "0x10")]
		[Token(Token = "0x6000C15")]
		 get { } //Length: 16
	}

	[Token(Token = "0x1700018E")]
	public override bool allTrue
	{
		[Address(RVA = "0x194257C", Offset = "0x194257C", Length = "0x10")]
		[Token(Token = "0x6000C16")]
		 get { } //Length: 16
	}

	[Token(Token = "0x1700018C")]
	public override uint capacity
	{
		[Address(RVA = "0x1942564", Offset = "0x1942564", Length = "0x8")]
		[Token(Token = "0x6000C14")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700018F")]
	public override string humanizedData
	{
		[Address(RVA = "0x194258C", Offset = "0x194258C", Length = "0x170")]
		[Token(Token = "0x6000C17")]
		 get { } //Length: 368
	}

	[Token(Token = "0x17000190")]
	public override bool Item
	{
		[Address(RVA = "0x19426FC", Offset = "0x19426FC", Length = "0x10")]
		[Token(Token = "0x6000C18")]
		 get { } //Length: 16
		[Address(RVA = "0x194271C", Offset = "0x194271C", Length = "0x24")]
		[Token(Token = "0x6000C19")]
		 set { } //Length: 36
	}

	[Address(RVA = "0x1942764", Offset = "0x1942764", Length = "0x8")]
	[Token(Token = "0x6000C1A")]
	public BitArray16(ushort initValue) { }

	[Address(RVA = "0x194276C", Offset = "0x194276C", Length = "0xC8")]
	[Token(Token = "0x6000C1B")]
	public BitArray16(IEnumerable<UInt32> bitIndexTrue) { }

	[Address(RVA = "0x194284C", Offset = "0x194284C", Length = "0x9C")]
	[Token(Token = "0x6000C1F")]
	public override IBitArray BitAnd(IBitArray other) { }

	[Address(RVA = "0x1942984", Offset = "0x1942984", Length = "0x60")]
	[Token(Token = "0x6000C21")]
	public override IBitArray BitNot() { }

	[Address(RVA = "0x19428E8", Offset = "0x19428E8", Length = "0x9C")]
	[Token(Token = "0x6000C20")]
	public override IBitArray BitOr(IBitArray other) { }

	[Address(RVA = "0x1942A04", Offset = "0x1942A04", Length = "0x78")]
	[Token(Token = "0x6000C24")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0x194256C", Offset = "0x194256C", Length = "0x10")]
	[Token(Token = "0x6000C15")]
	public override bool get_allFalse() { }

	[Address(RVA = "0x194257C", Offset = "0x194257C", Length = "0x10")]
	[Token(Token = "0x6000C16")]
	public override bool get_allTrue() { }

	[Address(RVA = "0x1942564", Offset = "0x1942564", Length = "0x8")]
	[Token(Token = "0x6000C14")]
	public override uint get_capacity() { }

	[Address(RVA = "0x194258C", Offset = "0x194258C", Length = "0x170")]
	[Token(Token = "0x6000C17")]
	public override string get_humanizedData() { }

	[Address(RVA = "0x19426FC", Offset = "0x19426FC", Length = "0x10")]
	[Token(Token = "0x6000C18")]
	public override bool get_Item(uint index) { }

	[Address(RVA = "0x1942A7C", Offset = "0x1942A7C", Length = "0x20")]
	[Token(Token = "0x6000C25")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x1942844", Offset = "0x1942844", Length = "0x8")]
	[Token(Token = "0x6000C1E")]
	public static BitArray16 op_BitwiseAnd(BitArray16 a, BitArray16 b) { }

	[Address(RVA = "0x194283C", Offset = "0x194283C", Length = "0x8")]
	[Token(Token = "0x6000C1D")]
	public static BitArray16 op_BitwiseOr(BitArray16 a, BitArray16 b) { }

	[Address(RVA = "0x19429E4", Offset = "0x19429E4", Length = "0x10")]
	[Token(Token = "0x6000C22")]
	public static bool op_Equality(BitArray16 a, BitArray16 b) { }

	[Address(RVA = "0x19429F4", Offset = "0x19429F4", Length = "0x10")]
	[Token(Token = "0x6000C23")]
	public static bool op_Inequality(BitArray16 a, BitArray16 b) { }

	[Address(RVA = "0x1942834", Offset = "0x1942834", Length = "0x8")]
	[Token(Token = "0x6000C1C")]
	public static BitArray16 op_OnesComplement(BitArray16 a) { }

	[Address(RVA = "0x194271C", Offset = "0x194271C", Length = "0x24")]
	[Token(Token = "0x6000C19")]
	public override void set_Item(uint index, bool value) { }

}

