namespace Unity.Collections.LowLevel.Unsafe;

[DebuggerDisplay("Length = {Length}, IsCreated = {IsCreated}")]
[DebuggerTypeProxy(typeof(UnsafeBitArrayDebugView))]
[GenerateTestsForBurstCompatibility]
[Token(Token = "0x200003F")]
public struct UnsafeBitArray : IDisposable
{
	[FieldOffset(Offset = "0x0")]
	[NativeDisableUnsafePtrRestriction]
	[Token(Token = "0x4000084")]
	public UInt64* Ptr; //Field offset: 0x0
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x4000085")]
	public int Length; //Field offset: 0x8
	[FieldOffset(Offset = "0xC")]
	[Token(Token = "0x4000086")]
	public int Capacity; //Field offset: 0xC
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000087")]
	public AllocatorHandle Allocator; //Field offset: 0x10

	[Token(Token = "0x17000013")]
	public bool IsCreated
	{
		[Address(RVA = "0x17AA040", Offset = "0x17AA040", Length = "0x10")]
		[IsReadOnly]
		[Token(Token = "0x6000079")]
		 get { } //Length: 16
	}

	[Address(RVA = "0x17A9FA8", Offset = "0x17A9FA8", Length = "0x98")]
	[Token(Token = "0x600007A")]
	public override void Dispose() { }

	[Address(RVA = "0x17A9788", Offset = "0x17A9788", Length = "0xA4")]
	[Token(Token = "0x6000078")]
	internal static void Free(UnsafeBitArray* data, AllocatorHandle allocator) { }

	[Address(RVA = "0x17AA040", Offset = "0x17AA040", Length = "0x10")]
	[IsReadOnly]
	[Token(Token = "0x6000079")]
	public bool get_IsCreated() { }

}

