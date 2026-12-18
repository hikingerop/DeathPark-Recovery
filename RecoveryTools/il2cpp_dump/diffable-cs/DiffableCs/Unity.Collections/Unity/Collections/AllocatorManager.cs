namespace Unity.Collections;

[Extension]
[Token(Token = "0x2000007")]
public static class AllocatorManager
{
	[Token(Token = "0x2000009")]
	internal struct AllocatorHandle : IAllocator, IDisposable, IEquatable<AllocatorHandle>, IComparable<AllocatorHandle>
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400000C")]
		public ushort Index; //Field offset: 0x0
		[FieldOffset(Offset = "0x2")]
		[Token(Token = "0x400000D")]
		public ushort Version; //Field offset: 0x2

		[Token(Token = "0x17000003")]
		public override AllocatorHandle Handle
		{
			[Address(RVA = "0x17A8E1C", Offset = "0x17A8E1C", Length = "0x8")]
			[Token(Token = "0x6000020")]
			 get { } //Length: 8
		}

		[Token(Token = "0x17000001")]
		internal TableEntry TableEntry
		{
			[Address(RVA = "0x17A8C78", Offset = "0x17A8C78", Length = "0x98")]
			[Token(Token = "0x600001B")]
			internal get { } //Length: 152
		}

		[Token(Token = "0x17000004")]
		public override Allocator ToAllocator
		{
			[Address(RVA = "0x17A929C", Offset = "0x17A929C", Length = "0x8")]
			[Token(Token = "0x6000021")]
			 get { } //Length: 8
		}

		[Token(Token = "0x17000002")]
		public int Value
		{
			[Address(RVA = "0x17A922C", Offset = "0x17A922C", Length = "0x8")]
			[Token(Token = "0x600001E")]
			 get { } //Length: 8
		}

		[Address(RVA = "0x17A937C", Offset = "0x17A937C", Length = "0xC")]
		[Token(Token = "0x6000026")]
		public override int CompareTo(AllocatorHandle other) { }

		[Address(RVA = "0x17A92A4", Offset = "0x17A92A4", Length = "0x14")]
		[Token(Token = "0x6000022")]
		public override void Dispose() { }

		[Address(RVA = "0x17A92B8", Offset = "0x17A92B8", Length = "0xAC")]
		[Token(Token = "0x6000023")]
		public virtual bool Equals(object obj) { }

		[Address(RVA = "0x17A9364", Offset = "0x17A9364", Length = "0x10")]
		[Token(Token = "0x6000024")]
		public override bool Equals(AllocatorHandle other) { }

		[Address(RVA = "0x17A8E1C", Offset = "0x17A8E1C", Length = "0x8")]
		[Token(Token = "0x6000020")]
		public override AllocatorHandle get_Handle() { }

		[Address(RVA = "0x17A8C78", Offset = "0x17A8C78", Length = "0x98")]
		[Token(Token = "0x600001B")]
		internal TableEntry get_TableEntry() { }

		[Address(RVA = "0x17A929C", Offset = "0x17A929C", Length = "0x8")]
		[Token(Token = "0x6000021")]
		public override Allocator get_ToAllocator() { }

		[Address(RVA = "0x17A922C", Offset = "0x17A922C", Length = "0x8")]
		[Token(Token = "0x600001E")]
		public int get_Value() { }

		[Address(RVA = "0x17A9374", Offset = "0x17A9374", Length = "0x8")]
		[Token(Token = "0x6000025")]
		public virtual int GetHashCode() { }

		[Address(RVA = "0x17A8FA4", Offset = "0x17A8FA4", Length = "0x8")]
		[Token(Token = "0x600001D")]
		public static AllocatorHandle op_Implicit(Allocator a) { }

		[Address(RVA = "0x17A9228", Offset = "0x17A9228", Length = "0x4")]
		[Token(Token = "0x600001C")]
		internal void Rewind() { }

		[Address(RVA = "0x17A9234", Offset = "0x17A9234", Length = "0x68")]
		[Token(Token = "0x600001F")]
		public override int Try(ref Block block) { }

	}

	[Token(Token = "0x200000E")]
	public struct Array16
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400001A")]
		internal T f0; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400001B")]
		internal T f1; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400001C")]
		internal T f2; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400001D")]
		internal T f3; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400001E")]
		internal T f4; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400001F")]
		internal T f5; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000020")]
		internal T f6; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000021")]
		internal T f7; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000022")]
		internal T f8; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000023")]
		internal T f9; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000024")]
		internal T f10; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000025")]
		internal T f11; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000026")]
		internal T f12; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000027")]
		internal T f13; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000028")]
		internal T f14; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000029")]
		internal T f15; //Field offset: 0x0

	}

	[Token(Token = "0x200000F")]
	public struct Array256
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400002A")]
		internal Array16<T> f0; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400002B")]
		internal Array16<T> f1; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400002C")]
		internal Array16<T> f2; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400002D")]
		internal Array16<T> f3; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400002E")]
		internal Array16<T> f4; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400002F")]
		internal Array16<T> f5; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000030")]
		internal Array16<T> f6; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000031")]
		internal Array16<T> f7; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000032")]
		internal Array16<T> f8; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000033")]
		internal Array16<T> f9; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000034")]
		internal Array16<T> f10; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000035")]
		internal Array16<T> f11; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000036")]
		internal Array16<T> f12; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000037")]
		internal Array16<T> f13; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000038")]
		internal Array16<T> f14; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000039")]
		internal Array16<T> f15; //Field offset: 0x0

	}

	[Token(Token = "0x2000011")]
	public struct Array32768 : IIndexable<T>
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400004A")]
		internal Array4096<T> f0; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400004B")]
		internal Array4096<T> f1; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400004C")]
		internal Array4096<T> f2; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400004D")]
		internal Array4096<T> f3; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400004E")]
		internal Array4096<T> f4; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400004F")]
		internal Array4096<T> f5; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000050")]
		internal Array4096<T> f6; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000051")]
		internal Array4096<T> f7; //Field offset: 0x0

		[Token(Token = "0x17000009")]
		public override int Length
		{
			[Address(RVA = "0xF85B58", Offset = "0xF85B58", Length = "0x8")]
			[Token(Token = "0x6000030")]
			 get { } //Length: 8
		}

		[Address(RVA = "0xF85B60", Offset = "0xF85B60", Length = "0xA4")]
		[Token(Token = "0x6000031")]
		public override T ElementAt(int index) { }

		[Address(RVA = "0xF85B58", Offset = "0xF85B58", Length = "0x8")]
		[Token(Token = "0x6000030")]
		public override int get_Length() { }

	}

	[Token(Token = "0x2000010")]
	public struct Array4096
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400003A")]
		internal Array256<T> f0; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400003B")]
		internal Array256<T> f1; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400003C")]
		internal Array256<T> f2; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400003D")]
		internal Array256<T> f3; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400003E")]
		internal Array256<T> f4; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400003F")]
		internal Array256<T> f5; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000040")]
		internal Array256<T> f6; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000041")]
		internal Array256<T> f7; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000042")]
		internal Array256<T> f8; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000043")]
		internal Array256<T> f9; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000044")]
		internal Array256<T> f10; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000045")]
		internal Array256<T> f11; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000046")]
		internal Array256<T> f12; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000047")]
		internal Array256<T> f13; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000048")]
		internal Array256<T> f14; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000049")]
		internal Array256<T> f15; //Field offset: 0x0

	}

	[Token(Token = "0x200000B")]
	internal struct Block : IDisposable
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000011")]
		public Range Range; //Field offset: 0x0
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000012")]
		public int BytesPerItem; //Field offset: 0x10
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000013")]
		public int AllocatedItems; //Field offset: 0x14
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000014")]
		public byte Log2Alignment; //Field offset: 0x18
		[FieldOffset(Offset = "0x19")]
		[Token(Token = "0x4000015")]
		public byte Padding0; //Field offset: 0x19
		[FieldOffset(Offset = "0x1A")]
		[Token(Token = "0x4000016")]
		public ushort Padding1; //Field offset: 0x1A
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x4000017")]
		public uint Padding2; //Field offset: 0x1C

		[Token(Token = "0x17000007")]
		public int Alignment
		{
			[Address(RVA = "0x17A8F94", Offset = "0x17A8F94", Length = "0x10")]
			[Token(Token = "0x600002A")]
			 get { } //Length: 16
			[Address(RVA = "0x17A93D4", Offset = "0x17A93D4", Length = "0x3C")]
			[Token(Token = "0x600002B")]
			 set { } //Length: 60
		}

		[Token(Token = "0x17000006")]
		public long AllocatedBytes
		{
			[Address(RVA = "0x17A93C8", Offset = "0x17A93C8", Length = "0xC")]
			[Token(Token = "0x6000029")]
			 get { } //Length: 12
		}

		[Token(Token = "0x17000005")]
		public long Bytes
		{
			[Address(RVA = "0x17A8F84", Offset = "0x17A8F84", Length = "0x10")]
			[Token(Token = "0x6000028")]
			 get { } //Length: 16
		}

		[Address(RVA = "0x17A93C4", Offset = "0x17A93C4", Length = "0x4")]
		[Token(Token = "0x600002C")]
		public override void Dispose() { }

		[Address(RVA = "0x17A8F94", Offset = "0x17A8F94", Length = "0x10")]
		[Token(Token = "0x600002A")]
		public int get_Alignment() { }

		[Address(RVA = "0x17A93C8", Offset = "0x17A93C8", Length = "0xC")]
		[Token(Token = "0x6000029")]
		public long get_AllocatedBytes() { }

		[Address(RVA = "0x17A8F84", Offset = "0x17A8F84", Length = "0x10")]
		[Token(Token = "0x6000028")]
		public long get_Bytes() { }

		[Address(RVA = "0x17A93D4", Offset = "0x17A93D4", Length = "0x3C")]
		[Token(Token = "0x600002B")]
		public void set_Alignment(int value) { }

		[Address(RVA = "0x17A9410", Offset = "0x17A9410", Length = "0x58")]
		[Token(Token = "0x600002D")]
		public int TryFree() { }

	}

	[Token(Token = "0x200000C")]
	internal interface IAllocator : IDisposable
	{

		[Token(Token = "0x17000008")]
		public AllocatorHandle Handle
		{
			[Token(Token = "0x600002F")]
			 get { } //Length: 0
		}

		[Token(Token = "0x600002F")]
		public AllocatorHandle get_Handle() { }

		[Token(Token = "0x600002E")]
		public int Try(ref Block block) { }

	}

	[Token(Token = "0x2000014")]
	public static class Managed
	{
		[Token(Token = "0x4000053")]
		internal static TryFunction[] TryFunctionDelegates; //Field offset: 0x0

		[Address(RVA = "0x17A94E4", Offset = "0x17A94E4", Length = "0x68")]
		[Token(Token = "0x6000033")]
		private static Managed() { }

	}

	[Token(Token = "0x200000A")]
	internal struct Range : IDisposable
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400000E")]
		public IntPtr Pointer; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400000F")]
		public int Items; //Field offset: 0x8
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000010")]
		public AllocatorHandle Allocator; //Field offset: 0xC

		[Address(RVA = "0x17A9388", Offset = "0x17A9388", Length = "0x3C")]
		[Token(Token = "0x6000027")]
		public override void Dispose() { }

	}

	[Token(Token = "0x2000012")]
	public sealed class SharedStatics
	{
		[Token(Token = "0x2000013")]
		public sealed class TableEntry
		{
			[Token(Token = "0x4000052")]
			internal static readonly SharedStatic<Array32768`1<TableEntry>> Ref; //Field offset: 0x0

			[Address(RVA = "0x17A9468", Offset = "0x17A9468", Length = "0x7C")]
			[Token(Token = "0x6000032")]
			private static TableEntry() { }

		}


	}

	[Token(Token = "0x200000D")]
	public struct TableEntry
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000018")]
		internal IntPtr function; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000019")]
		internal IntPtr state; //Field offset: 0x8

	}

	[Token(Token = "0x2000008")]
	[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
	internal sealed class TryFunction : MulticastDelegate
	{

		[Address(RVA = "0x17A9188", Offset = "0x17A9188", Length = "0x8C")]
		[Token(Token = "0x6000019")]
		public TryFunction(object object, IntPtr method) { }

		[Address(RVA = "0x17A9214", Offset = "0x17A9214", Length = "0x14")]
		[Token(Token = "0x600001A")]
		public override int Invoke(IntPtr allocatorState, ref Block block) { }

	}

	[Token(Token = "0x4000002")]
	public static readonly AllocatorHandle Invalid; //Field offset: 0x0
	[Token(Token = "0x4000003")]
	public static readonly AllocatorHandle None; //Field offset: 0x4
	[Token(Token = "0x4000004")]
	public static readonly AllocatorHandle Temp; //Field offset: 0x8
	[Token(Token = "0x4000005")]
	public static readonly AllocatorHandle TempJob; //Field offset: 0xC
	[Token(Token = "0x4000006")]
	public static readonly AllocatorHandle Persistent; //Field offset: 0x10
	[Token(Token = "0x4000007")]
	public static readonly AllocatorHandle AudioKernel; //Field offset: 0x14
	[Token(Token = "0x4000008")]
	internal static readonly ushort NumGlobalScratchAllocators; //Field offset: 0x18
	[Token(Token = "0x4000009")]
	internal static readonly ushort MaxNumGlobalAllocators; //Field offset: 0x1A
	[Token(Token = "0x400000A")]
	internal static readonly uint GlobalAllocatorBaseIndex; //Field offset: 0x1C
	[Token(Token = "0x400000B")]
	internal static readonly uint FirstGlobalScratchpadAllocatorIndex; //Field offset: 0x20

	[Address(RVA = "0x17A90C8", Offset = "0x17A90C8", Length = "0xC0")]
	[Token(Token = "0x6000018")]
	private static AllocatorManager() { }

	[Address(RVA = "0xEF0CB8", Offset = "0xEF0CB8", Length = "0x9C")]
	[Extension]
	[Token(Token = "0x600000A")]
	public static Void* Allocate(ref T t, int sizeOf, int alignOf, int items = 1) { }

	[Address(RVA = "0xEF0C04", Offset = "0xEF0C04", Length = "0xB4")]
	[Extension]
	[Token(Token = "0x600000B")]
	internal static U* Allocate(ref T t, U u, int items) { }

	[Address(RVA = "0x17A8BDC", Offset = "0x17A8BDC", Length = "0x9C")]
	[Token(Token = "0x6000013")]
	private static int allocate_block(ref Block block) { }

	[Address(RVA = "0xEF0D54", Offset = "0xEF0D54", Length = "0x1A4")]
	[Extension]
	[Token(Token = "0x6000009")]
	internal static Block AllocateBlock(ref T t, int sizeOf, int alignOf, int items) { }

	[Address(RVA = "0x17A8B80", Offset = "0x17A8B80", Length = "0xC")]
	[BurstDiscard]
	[Token(Token = "0x6000011")]
	private static void CheckDelegate(ref bool useDelegate) { }

	[Address(RVA = "0x17A8D10", Offset = "0x17A8D10", Length = "0x10C")]
	[BurstDiscard]
	[Token(Token = "0x6000014")]
	private static void forward_mono_allocate_block(ref Block block, ref int error) { }

	[Address(RVA = "0xEF103C", Offset = "0xEF103C", Length = "0xCC")]
	[Extension]
	[Token(Token = "0x600000D")]
	internal static void Free(ref T t, Void* pointer, int sizeOf, int alignOf, int items) { }

	[Address(RVA = "0xEF0F78", Offset = "0xEF0F78", Length = "0xC4")]
	[Extension]
	[Token(Token = "0x600000E")]
	internal static void Free(ref T t, U* pointer, int items) { }

	[Address(RVA = "0x17A8AFC", Offset = "0x17A8AFC", Length = "0x84")]
	[Token(Token = "0x600000F")]
	public static void Free(AllocatorHandle handle, Void* pointer) { }

	[Address(RVA = "0xEF0EF8", Offset = "0xEF0EF8", Length = "0x80")]
	[Token(Token = "0x6000010")]
	public static void Free(AllocatorHandle handle, T* pointer, int items = 1) { }

	[Address(RVA = "0xEF1108", Offset = "0xEF1108", Length = "0xDC")]
	[Extension]
	[Token(Token = "0x600000C")]
	internal static void FreeBlock(ref T t, ref Block block) { }

	[Address(RVA = "0x17A8E24", Offset = "0x17A8E24", Length = "0x14")]
	[Token(Token = "0x6000015")]
	internal static Allocator LegacyOf(AllocatorHandle handle) { }

	[Address(RVA = "0x17A8FE8", Offset = "0x17A8FE8", Length = "0xE0")]
	[Token(Token = "0x6000017")]
	public static int Try(ref Block block) { }

	[Address(RVA = "0x17A8E38", Offset = "0x17A8E38", Length = "0x14C")]
	[Token(Token = "0x6000016")]
	private static int TryLegacy(ref Block block) { }

	[Address(RVA = "0x17A8B8C", Offset = "0x17A8B8C", Length = "0x50")]
	[Token(Token = "0x6000012")]
	private static bool UseDelegate() { }

}

