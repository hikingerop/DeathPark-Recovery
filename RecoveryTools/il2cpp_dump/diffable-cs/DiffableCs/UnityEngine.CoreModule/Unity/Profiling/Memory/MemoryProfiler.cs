namespace Unity.Profiling.Memory;

[NativeHeader("Runtime/Profiler/Runtime/MemorySnapshotManager.h")]
[Token(Token = "0x2000032")]
public static class MemoryProfiler
{
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[Token(Token = "0x4000094")]
	private static Action<String, Boolean> m_SnapshotFinished; //Field offset: 0x0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[Token(Token = "0x4000095")]
	private static Action<String, Boolean, DebugScreenCapture> m_SaveScreenshotToDisk; //Field offset: 0x8
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[Token(Token = "0x4000096")]
	private static Action<MemorySnapshotMetadata> CreatingMetadata; //Field offset: 0x10

	[Address(RVA = "0x19EF4FC", Offset = "0x19EF4FC", Length = "0x80")]
	[RequiredByNativeCode]
	[Token(Token = "0x6000090")]
	private static void FinalizeSnapshot(string path, bool result) { }

	[Address(RVA = "0x19EF194", Offset = "0x19EF194", Length = "0x1F0")]
	[RequiredByNativeCode]
	[Token(Token = "0x600008D")]
	private static Byte[] PrepareMetadata() { }

	[Address(RVA = "0x19EF57C", Offset = "0x19EF57C", Length = "0x100")]
	[RequiredByNativeCode]
	[Token(Token = "0x6000091")]
	private static void SaveScreenshotToDisk(string path, bool result, IntPtr pixelsPtr, int pixelsCount, TextureFormat format, int width, int height) { }

	[Address(RVA = "0x19EF384", Offset = "0x19EF384", Length = "0x88")]
	[Token(Token = "0x600008E")]
	internal static int WriteIntToByteArray(Byte[] array, int offset, int value) { }

	[Address(RVA = "0x19EF40C", Offset = "0x19EF40C", Length = "0x9C")]
	[Token(Token = "0x600008F")]
	internal static int WriteStringToByteArray(Byte[] array, int offset, string value) { }

}

