namespace Unity.Burst.LowLevel;

[NativeHeader("Runtime/Burst/Burst.h")]
[NativeHeader("Runtime/Burst/BurstDelegateCache.h")]
[StaticAccessor("BurstCompilerService::Get()", StaticAccessorType::Arrow (1))]
[Token(Token = "0x2000073")]
internal static class BurstCompilerService
{
	[Token(Token = "0x2000074")]
	internal enum BurstLogType
	{
		Info = 0,
		Warning = 1,
		Error = 2,
	}


	[Address(RVA = "0x19F0694", Offset = "0x19F0694", Length = "0x54")]
	[ThreadSafe]
	[Token(Token = "0x6000137")]
	public static Void* GetOrCreateSharedMemory(ref Hash128 key, uint size_of, uint alignment) { }

	[Address(RVA = "0x19F0DC4", Offset = "0x19F0DC4", Length = "0x6C")]
	[FreeFunction("DefaultBurstLogCallback", True)]
	[Token(Token = "0x6000138")]
	public static void Log(Void* userData, BurstLogType logType, Byte* message, Byte* filename, int lineNumber) { }

	[Address(RVA = "0x19F0E30", Offset = "0x19F0E30", Length = "0x6C")]
	[FreeFunction("DefaultBurstRuntimeLogCallback", True)]
	[Token(Token = "0x6000139")]
	public static void RuntimeLog(Void* userData, BurstLogType logType, Byte* message, Byte* filename, int lineNumber) { }

}

