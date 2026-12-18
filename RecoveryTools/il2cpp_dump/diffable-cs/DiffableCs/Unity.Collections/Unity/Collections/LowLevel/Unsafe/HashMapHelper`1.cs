namespace Unity.Collections.LowLevel.Unsafe;

[GenerateTestsForBurstCompatibility(GenericTypeArguments = new IL2CPP_TYPE_IL2CPP_TYPE_INDEX[] {typeof(int)})]
[Token(Token = "0x2000041")]
internal struct HashMapHelper
{
	[FieldOffset(Offset = "0x0")]
	[NativeDisableUnsafePtrRestriction]
	[Token(Token = "0x4000088")]
	internal Byte* Ptr; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[NativeDisableUnsafePtrRestriction]
	[Token(Token = "0x4000089")]
	internal TKey* Keys; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[NativeDisableUnsafePtrRestriction]
	[Token(Token = "0x400008A")]
	internal Int32* Next; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[NativeDisableUnsafePtrRestriction]
	[Token(Token = "0x400008B")]
	internal Int32* Buckets; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400008C")]
	internal int Count; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400008D")]
	internal int Capacity; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400008E")]
	internal int Log2MinGrowth; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400008F")]
	internal int BucketCapacity; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000090")]
	internal int AllocatedIndex; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000091")]
	internal int FirstFreeIdx; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000092")]
	internal int SizeOfTValue; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000093")]
	internal AllocatorHandle Allocator; //Field offset: 0x0

	[Token(Token = "0x17000014")]
	internal bool IsCreated
	{
		[Address(RVA = "0xFF4180", Offset = "0xFF4180", Length = "0x10")]
		[IsReadOnly]
		[Token(Token = "0x600007B")]
		internal get { } //Length: 16
	}

	[Address(RVA = "0xFF4190", Offset = "0xFF4190", Length = "0x60")]
	[Token(Token = "0x600007C")]
	internal void Dispose() { }

	[Address(RVA = "0xFF41F0", Offset = "0xFF41F0", Length = "0xA0")]
	[Token(Token = "0x600007D")]
	internal static void Free(HashMapHelper<TKey>* data) { }

	[Address(RVA = "0xFF4180", Offset = "0xFF4180", Length = "0x10")]
	[IsReadOnly]
	[Token(Token = "0x600007B")]
	internal bool get_IsCreated() { }

}

