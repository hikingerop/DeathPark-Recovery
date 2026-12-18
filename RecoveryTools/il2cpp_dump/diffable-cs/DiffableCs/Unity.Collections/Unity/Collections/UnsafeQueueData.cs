namespace Unity.Collections;

[GenerateTestsForBurstCompatibility]
[Token(Token = "0x200003A")]
internal struct UnsafeQueueData
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400007A")]
	public IntPtr m_FirstBlock; //Field offset: 0x0
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x400007B")]
	public IntPtr m_LastBlock; //Field offset: 0x8
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400007C")]
	public int m_MaxItems; //Field offset: 0x10
	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x400007D")]
	public int m_CurrentRead; //Field offset: 0x14
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400007E")]
	public Byte* m_CurrentWriteBlockTLS; //Field offset: 0x18

	[Address(RVA = "0x17A9EEC", Offset = "0x17A9EEC", Length = "0x9C")]
	[Token(Token = "0x6000071")]
	public static void DeallocateQueue(UnsafeQueueData* data, AllocatorHandle allocator) { }

}

