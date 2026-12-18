namespace Unity.Profiling.LowLevel.Unsafe;

[IgnoredByDeepProfiler]
[NativeHeader("Runtime/Profiler/ScriptBindings/ProfilerUnsafeUtility.bindings.h")]
[Token(Token = "0x2000030")]
[UsedByNativeCode]
public static class ProfilerUnsafeUtility
{

	[Address(RVA = "0x19EE484", Offset = "0x19EE484", Length = "0x3C")]
	[ThreadSafe]
	[Token(Token = "0x6000083")]
	public static void BeginSample(IntPtr markerPtr) { }

	[Address(RVA = "0x19EEF04", Offset = "0x19EEF04", Length = "0x54")]
	[ThreadSafe]
	[Token(Token = "0x600007E")]
	internal static ushort CreateCategory__Unmanaged(Byte* name, int nameLen, ProfilerCategoryColor colorIndex) { }

	[Address(RVA = "0x19EF0D8", Offset = "0x19EF0D8", Length = "0x9C")]
	[ThreadSafe]
	[Token(Token = "0x6000085")]
	internal static Void* CreateCounterValue__Unmanaged(out IntPtr counterPtr, Byte* name, int nameLen, ushort categoryId, MarkerFlags flags, byte dataType, byte dataUnit, int dataSize, ProfilerCounterOptions counterOptions) { }

	[Address(RVA = "0x19EE240", Offset = "0x19EE240", Length = "0x190")]
	[ThreadSafe]
	[Token(Token = "0x6000080")]
	public static IntPtr CreateMarker(string name, ushort categoryId, MarkerFlags flags, int metadataCount) { }

	[Address(RVA = "0x19EEFF8", Offset = "0x19EEFF8", Length = "0x6C")]
	[ThreadSafe]
	[Token(Token = "0x6000081")]
	internal static IntPtr CreateMarker__Unmanaged(Byte* name, int nameLen, ushort categoryId, MarkerFlags flags, int metadataCount) { }

	[Address(RVA = "0x19EEF9C", Offset = "0x19EEF9C", Length = "0x5C")]
	[Token(Token = "0x6000088")]
	private static IntPtr CreateMarker_Injected(ref ManagedSpanWrapper name, ushort categoryId, MarkerFlags flags, int metadataCount) { }

	[Address(RVA = "0x19EE50C", Offset = "0x19EE50C", Length = "0x3C")]
	[ThreadSafe]
	[Token(Token = "0x6000084")]
	public static void EndSample(IntPtr markerPtr) { }

	[Address(RVA = "0x19EE08C", Offset = "0x19EE08C", Length = "0x90")]
	[ThreadSafe]
	[Token(Token = "0x600007F")]
	public static ProfilerCategoryDescription GetCategoryDescription(ushort categoryId) { }

	[Address(RVA = "0x19EEF58", Offset = "0x19EEF58", Length = "0x44")]
	[Token(Token = "0x6000087")]
	private static void GetCategoryDescription_Injected(ushort categoryId, out ProfilerCategoryDescription ret) { }

	[Address(RVA = "0x19EF064", Offset = "0x19EF064", Length = "0x74")]
	[ThreadSafe]
	[Token(Token = "0x6000082")]
	internal static void SetMarkerMetadata__Unmanaged(IntPtr markerPtr, int index, Byte* name, int nameLen, byte type, byte unit) { }

	[Address(RVA = "0x19EE11C", Offset = "0x19EE11C", Length = "0xEC")]
	[Token(Token = "0x6000086")]
	internal static string Utf8ToString(Byte* chars, int charsLen) { }

}

