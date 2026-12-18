namespace UnityEngine.UIElements;

[Token(Token = "0x2000177")]
internal struct CountingBloomFilter
{
	[CompilerGenerated]
	[Token(Token = "0x2000178")]
	[UnsafeValueType]
	internal struct <m_Counters>e__FixedBuffer
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000742")]
		public byte FixedElementField; //Field offset: 0x0

	}

	[FieldOffset(Offset = "0x0")]
	[FixedBuffer(typeof(byte), 16384)]
	[Token(Token = "0x4000741")]
	private <m_Counters>e__FixedBuffer m_Counters; //Field offset: 0x0

	[Address(RVA = "0x1C6E5CC", Offset = "0x1C6E5CC", Length = "0x2C")]
	[Token(Token = "0x6000B36")]
	private void AdjustSlot(uint index, bool increment) { }

	[Address(RVA = "0x1C6E680", Offset = "0x1C6E680", Length = "0x28")]
	[Token(Token = "0x6000B3C")]
	public bool ContainsHash(uint hash) { }

	[Address(RVA = "0x1C6E5F8", Offset = "0x1C6E5F8", Length = "0x8")]
	[Token(Token = "0x6000B37")]
	private uint Hash1(uint hash) { }

	[Address(RVA = "0x1C6E600", Offset = "0x1C6E600", Length = "0x8")]
	[Token(Token = "0x6000B38")]
	private uint Hash2(uint hash) { }

	[Address(RVA = "0x1C6E618", Offset = "0x1C6E618", Length = "0x38")]
	[Token(Token = "0x6000B3A")]
	public void InsertHash(uint hash) { }

	[Address(RVA = "0x1C6E608", Offset = "0x1C6E608", Length = "0x10")]
	[Token(Token = "0x6000B39")]
	private bool IsSlotEmpty(uint index) { }

	[Address(RVA = "0x1C6E650", Offset = "0x1C6E650", Length = "0x30")]
	[Token(Token = "0x6000B3B")]
	public void RemoveHash(uint hash) { }

}

