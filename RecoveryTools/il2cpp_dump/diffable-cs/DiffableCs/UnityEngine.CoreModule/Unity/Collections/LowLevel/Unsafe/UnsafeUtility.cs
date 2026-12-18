namespace Unity.Collections.LowLevel.Unsafe;

[NativeHeader("Runtime/Export/Unsafe/UnsafeUtility.bindings.h")]
[StaticAccessor("UnsafeUtility", StaticAccessorType::DoubleColon (2))]
[Token(Token = "0x200006F")]
public static class UnsafeUtility
{
	[Token(Token = "0x2000070")]
	private struct AlignOfHelper
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400010A")]
		public byte dummy; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400010B")]
		public T data; //Field offset: 0x0

	}


	[Address(RVA = "0xF5DC28", Offset = "0xF5DC28", Length = "0x4")]
	[Token(Token = "0x600012D")]
	public static Void* AddressOf(ref T output) { }

	[Address(RVA = "0xF5DC2C", Offset = "0xF5DC2C", Length = "0x74")]
	[Token(Token = "0x6000128")]
	public static int AlignOf() { }

	[Address(RVA = "0xF5DCA0", Offset = "0xF5DCA0", Length = "0x4")]
	[Token(Token = "0x6000130")]
	internal static T As(object from) { }

	[Address(RVA = "0xF5DCA4", Offset = "0xF5DCA4", Length = "0x4")]
	[Token(Token = "0x600012F")]
	public static T As(ref U from) { }

	[Address(RVA = "0xF5DCA8", Offset = "0xF5DCA8", Length = "0x4")]
	[Token(Token = "0x6000131")]
	public static T AsRef(Void* ptr) { }

	[Address(RVA = "0xF5DCAC", Offset = "0xF5DCAC", Length = "0x124")]
	[Token(Token = "0x6000134")]
	public static bool EnumEquals(T lhs, T rhs) { }

	[Address(RVA = "0xF5DDD0", Offset = "0xF5DDD0", Length = "0x24")]
	[Token(Token = "0x6000132")]
	public static int EnumToInt(T enumValue) { }

	[Address(RVA = "0x19F08FC", Offset = "0x19F08FC", Length = "0x44")]
	[ThreadSafe(ThrowsException = True)]
	[Token(Token = "0x600011A")]
	public static void Free(Void* memory, Allocator allocator) { }

	[Address(RVA = "0x19F0558", Offset = "0x19F0558", Length = "0x44")]
	[ThreadSafe(ThrowsException = True)]
	[Token(Token = "0x6000118")]
	public static void FreeTracked(Void* memory, Allocator allocator) { }

	[Address(RVA = "0x19F0D68", Offset = "0x19F0D68", Length = "0x4C")]
	[Token(Token = "0x6000126")]
	internal static string GetReasonForArrayNonBlittable(Array arr) { }

	[Address(RVA = "0xF5DDF4", Offset = "0xF5DDF4", Length = "0x6C")]
	[Token(Token = "0x6000127")]
	internal static string GetReasonForGenericListNonBlittable() { }

	[Address(RVA = "0x19F0B7C", Offset = "0x19F0B7C", Length = "0x1BC")]
	[Token(Token = "0x6000123")]
	private static string GetReasonForTypeNonBlittableImpl(Type t, string name) { }

	[Address(RVA = "0xF5DE60", Offset = "0xF5DE60", Length = "0xC")]
	[Token(Token = "0x6000133")]
	private static void InternalEnumToInt(ref T enumValue, ref int intValue) { }

	[Address(RVA = "0x19F0D38", Offset = "0x19F0D38", Length = "0x30")]
	[Token(Token = "0x6000124")]
	internal static bool IsArrayBlittable(Array arr) { }

	[Address(RVA = "0xF5DE6C", Offset = "0xF5DE6C", Length = "0x4C")]
	[Token(Token = "0x6000114")]
	public static bool IsBlittable() { }

	[Address(RVA = "0x19F0AE0", Offset = "0x19F0AE0", Length = "0x3C")]
	[ThreadSafe]
	[Token(Token = "0x6000121")]
	public static bool IsBlittable(Type type) { }

	[Address(RVA = "0x19F0B1C", Offset = "0x19F0B1C", Length = "0x60")]
	[Token(Token = "0x6000122")]
	private static bool IsBlittableValueType(Type t) { }

	[Address(RVA = "0xF5DEB8", Offset = "0xF5DEB8", Length = "0x24")]
	[Token(Token = "0x6000125")]
	internal static bool IsGenericListBlittable() { }

	[Address(RVA = "0x19F0808", Offset = "0x19F0808", Length = "0x44")]
	[BurstAuthorizedExternalMethod]
	[ThreadSafe(ThrowsException = False)]
	[Token(Token = "0x6000116")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.AIModule"})]
	internal static int LeakErase(IntPtr handle, LeakCategory category) { }

	[Address(RVA = "0x19F07B4", Offset = "0x19F07B4", Length = "0x54")]
	[BurstAuthorizedExternalMethod]
	[ThreadSafe(ThrowsException = False)]
	[Token(Token = "0x6000115")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.AIModule"})]
	internal static int LeakRecord(IntPtr handle, LeakCategory category, int callstacksToSkip) { }

	[Address(RVA = "0x19F08A8", Offset = "0x19F08A8", Length = "0x54")]
	[ThreadSafe(ThrowsException = True)]
	[Token(Token = "0x6000119")]
	public static Void* Malloc(long size, int alignment, Allocator allocator) { }

	[Address(RVA = "0x19F084C", Offset = "0x19F084C", Length = "0x5C")]
	[ThreadSafe(ThrowsException = True)]
	[Token(Token = "0x6000117")]
	public static Void* MallocTracked(long size, int alignment, Allocator allocator, int callstacksToSkip) { }

	[Address(RVA = "0x19F0A5C", Offset = "0x19F0A5C", Length = "0x48")]
	[Token(Token = "0x600011F")]
	public static void MemClear(Void* destination, long size) { }

	[Address(RVA = "0x19EF4A8", Offset = "0x19EF4A8", Length = "0x54")]
	[ThreadSafe(ThrowsException = True)]
	[Token(Token = "0x600011B")]
	public static void MemCpy(Void* destination, Void* source, long size) { }

	[Address(RVA = "0x19F0940", Offset = "0x19F0940", Length = "0x74")]
	[ThreadSafe(ThrowsException = True)]
	[Token(Token = "0x600011C")]
	public static void MemCpyStride(Void* destination, int destinationStride, Void* source, int sourceStride, int elementSize, int count) { }

	[Address(RVA = "0x19F09B4", Offset = "0x19F09B4", Length = "0x54")]
	[ThreadSafe(ThrowsException = True)]
	[Token(Token = "0x600011D")]
	public static void MemMove(Void* destination, Void* source, long size) { }

	[Address(RVA = "0x19F0A08", Offset = "0x19F0A08", Length = "0x54")]
	[ThreadSafe(ThrowsException = True)]
	[Token(Token = "0x600011E")]
	public static void MemSet(Void* destination, byte value, long size) { }

	[Address(RVA = "0xF5DEDC", Offset = "0xF5DEDC", Length = "0x58")]
	[Token(Token = "0x6000129")]
	public static T ReadArrayElement(Void* source, int index) { }

	[Address(RVA = "0xF5DF34", Offset = "0xF5DF34", Length = "0x58")]
	[Token(Token = "0x600012A")]
	public static T ReadArrayElementWithStride(Void* source, int index, int stride) { }

	[Address(RVA = "0x19F0AA4", Offset = "0x19F0AA4", Length = "0x3C")]
	[ThreadSafe]
	[Token(Token = "0x6000120")]
	public static int SizeOf(Type type) { }

	[Address(RVA = "0xF5DF8C", Offset = "0xF5DF8C", Length = "0x28")]
	[Token(Token = "0x600012E")]
	public static int SizeOf() { }

	[Address(RVA = "0xF5DFB4", Offset = "0xF5DFB4", Length = "0x90")]
	[Token(Token = "0x600012B")]
	public static void WriteArrayElement(Void* destination, int index, T value) { }

	[Address(RVA = "0xF5E044", Offset = "0xF5E044", Length = "0x9C")]
	[Token(Token = "0x600012C")]
	public static void WriteArrayElementWithStride(Void* destination, int index, int stride, T value) { }

}

