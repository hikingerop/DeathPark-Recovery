namespace Unity.Collections;

[GenerateTestsForBurstCompatibility]
[NativeContainer]
[Token(Token = "0x200002F")]
public struct NativeStream : IDisposable
{
	[BurstCompile]
	[Token(Token = "0x2000031")]
	private struct ConstructJob : IJob
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400006C")]
		public NativeStream Container; //Field offset: 0x0
		[FieldOffset(Offset = "0x20")]
		[ReadOnly]
		[Token(Token = "0x400006D")]
		public NativeArray<Int32> Length; //Field offset: 0x20

		[Address(RVA = "0x17A9AE4", Offset = "0x17A9AE4", Length = "0xC")]
		[Token(Token = "0x6000064")]
		public override void Execute() { }

	}

	[BurstCompile]
	[Token(Token = "0x2000030")]
	private struct ConstructJobList : IJob
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400006A")]
		public NativeStream Container; //Field offset: 0x0
		[FieldOffset(Offset = "0x20")]
		[NativeDisableUnsafePtrRestriction]
		[ReadOnly]
		[Token(Token = "0x400006B")]
		public UntypedUnsafeList* List; //Field offset: 0x20

		[Address(RVA = "0x17A9ACC", Offset = "0x17A9ACC", Length = "0x18")]
		[Token(Token = "0x6000063")]
		public override void Execute() { }

	}

	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000069")]
	private UnsafeStream m_Stream; //Field offset: 0x0

	[Token(Token = "0x17000010")]
	public bool IsCreated
	{
		[Address(RVA = "0x17A99BC", Offset = "0x17A99BC", Length = "0x10")]
		[IsReadOnly]
		[Token(Token = "0x6000060")]
		 get { } //Length: 16
	}

	[Address(RVA = "0x17A99EC", Offset = "0x17A99EC", Length = "0x4")]
	[Token(Token = "0x6000062")]
	private void AllocateForEach(int forEachCount) { }

	[Address(RVA = "0x17A99CC", Offset = "0x17A99CC", Length = "0x10")]
	[Token(Token = "0x6000061")]
	public override void Dispose() { }

	[Address(RVA = "0x17A99BC", Offset = "0x17A99BC", Length = "0x10")]
	[IsReadOnly]
	[Token(Token = "0x6000060")]
	public bool get_IsCreated() { }

}

