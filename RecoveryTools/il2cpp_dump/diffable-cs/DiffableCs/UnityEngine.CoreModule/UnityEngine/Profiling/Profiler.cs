namespace UnityEngine.Profiling;

[MovedFrom("UnityEngine")]
[NativeHeader("Runtime/ScriptingBackend/ScriptingApi.h")]
[NativeHeader("Runtime/Utilities/MemoryUtilities.h")]
[NativeHeader("Runtime/Profiler/ScriptBindings/Profiler.bindings.h")]
[NativeHeader("Runtime/Profiler/Profiler.h")]
[NativeHeader("Runtime/Allocator/MemoryManager.h")]
[NativeHeader("Runtime/Profiler/MemoryProfiler.h")]
[Token(Token = "0x20001C0")]
[UsedByNativeCode]
public sealed class Profiler
{

	[Address(RVA = "0x1A41B44", Offset = "0x1A41B44", Length = "0x28")]
	[NativeMethod(Name = "scripting_gc_get_used_size", IsFreeFunction = True)]
	[Token(Token = "0x6000C8D")]
	public static long GetMonoUsedSizeLong() { }

	[Address(RVA = "0x1A41A74", Offset = "0x1A41A74", Length = "0x94")]
	[NativeMethod(Name = "ProfilerBindings::GetRuntimeMemorySizeLong", IsFreeFunction = True)]
	[Token(Token = "0x6000C8C")]
	public static long GetRuntimeMemorySizeLong(object o) { }

	[Address(RVA = "0x1A41B08", Offset = "0x1A41B08", Length = "0x3C")]
	[Token(Token = "0x6000C90")]
	private static long GetRuntimeMemorySizeLong_Injected(IntPtr o) { }

	[Address(RVA = "0x1A41B6C", Offset = "0x1A41B6C", Length = "0x28")]
	[NativeConditional("ENABLE_MEMORY_MANAGER")]
	[NativeMethod(Name = "GetTotalAllocatedMemory")]
	[StaticAccessor("GetMemoryManager()", StaticAccessorType::Dot (0))]
	[Token(Token = "0x6000C8E")]
	public static long GetTotalAllocatedMemoryLong() { }

	[Address(RVA = "0x1A41B94", Offset = "0x1A41B94", Length = "0x28")]
	[NativeConditional("ENABLE_MEMORY_MANAGER")]
	[NativeMethod(Name = "GetTotalReservedMemory")]
	[StaticAccessor("GetMemoryManager()", StaticAccessorType::Dot (0))]
	[Token(Token = "0x6000C8F")]
	public static long GetTotalReservedMemoryLong() { }

}

