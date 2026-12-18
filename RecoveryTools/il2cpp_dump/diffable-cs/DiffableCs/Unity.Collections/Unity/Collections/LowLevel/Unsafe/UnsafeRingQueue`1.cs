namespace Unity.Collections.LowLevel.Unsafe;

[DebuggerDisplay("Length = {Length}, Capacity = {Capacity}, IsCreated = {IsCreated}, IsEmpty = {IsEmpty}")]
[DebuggerTypeProxy(typeof(UnsafeRingQueueDebugView`1))]
[GenerateTestsForBurstCompatibility(GenericTypeArguments = new IL2CPP_TYPE_IL2CPP_TYPE_INDEX[] {typeof(int)})]
[Token(Token = "0x200004C")]
public struct UnsafeRingQueue : IDisposable
{
	[FieldOffset(Offset = "0x0")]
	[NativeDisableUnsafePtrRestriction]
	[Token(Token = "0x40000AD")]
	public T* Ptr; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40000AE")]
	public AllocatorHandle Allocator; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40000AF")]
	internal readonly int m_Capacity; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40000B0")]
	internal int m_Filled; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40000B1")]
	internal int m_Write; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40000B2")]
	internal int m_Read; //Field offset: 0x0

	[Token(Token = "0x1700001A")]
	public bool IsCreated
	{
		[Address(RVA = "0x1080388", Offset = "0x1080388", Length = "0x10")]
		[IsReadOnly]
		[Token(Token = "0x600009A")]
		 get { } //Length: 16
	}

	[Address(RVA = "0x1080398", Offset = "0x1080398", Length = "0xC4")]
	[Token(Token = "0x600009B")]
	public override void Dispose() { }

	[Address(RVA = "0x10802E0", Offset = "0x10802E0", Length = "0xA8")]
	[Token(Token = "0x6000099")]
	internal static void Free(UnsafeRingQueue<T>* data) { }

	[Address(RVA = "0x1080388", Offset = "0x1080388", Length = "0x10")]
	[IsReadOnly]
	[Token(Token = "0x600009A")]
	public bool get_IsCreated() { }

}

