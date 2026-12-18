namespace Unity.Collections;

[GenerateTestsForBurstCompatibility(GenericTypeArguments = new IL2CPP_TYPE_IL2CPP_TYPE_INDEX[] {typeof(int)})]
[Token(Token = "0x200003B")]
public struct UnsafeQueue : IDisposable
{
	[FieldOffset(Offset = "0x0")]
	[NativeDisableUnsafePtrRestriction]
	[Token(Token = "0x400007F")]
	internal UnsafeQueueData* m_Buffer; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[NativeDisableUnsafePtrRestriction]
	[Token(Token = "0x4000080")]
	internal AllocatorHandle m_AllocatorLabel; //Field offset: 0x0

	[Token(Token = "0x17000012")]
	public bool IsCreated
	{
		[Address(RVA = "0x1080094", Offset = "0x1080094", Length = "0x10")]
		[IsReadOnly]
		[Token(Token = "0x6000073")]
		 get { } //Length: 16
	}

	[Address(RVA = "0x10800A4", Offset = "0x10800A4", Length = "0x40")]
	[Token(Token = "0x6000074")]
	public override void Dispose() { }

	[Address(RVA = "0x107FFEC", Offset = "0x107FFEC", Length = "0xA8")]
	[Token(Token = "0x6000072")]
	internal static void Free(UnsafeQueue<T>* data) { }

	[Address(RVA = "0x1080094", Offset = "0x1080094", Length = "0x10")]
	[IsReadOnly]
	[Token(Token = "0x6000073")]
	public bool get_IsCreated() { }

}

