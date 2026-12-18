namespace UnityEngine.Bindings;

[NativeHeader("Runtime/Scripting/Marshalling/BindingsAllocator.h")]
[StaticAccessor("Marshalling::BindingsAllocator", StaticAccessorType::DoubleColon (2))]
[Token(Token = "0x20001E4")]
[VisibleToOtherModules]
internal static class BindingsAllocator
{
	[Token(Token = "0x20001E5")]
	private struct NativeOwnedMemory
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40006A7")]
		public Void* data; //Field offset: 0x0

	}


	[Address(RVA = "0x1A44AF4", Offset = "0x1A44AF4", Length = "0x3C")]
	[ThreadSafe]
	[Token(Token = "0x6000D2C")]
	public static void Free(Void* ptr) { }

	[Address(RVA = "0x1A44B30", Offset = "0x1A44B30", Length = "0x3C")]
	[ThreadSafe]
	[Token(Token = "0x6000D2D")]
	public static void FreeNativeOwnedMemory(Void* ptr) { }

	[Address(RVA = "0x1A44B6C", Offset = "0x1A44B6C", Length = "0x14")]
	[Token(Token = "0x6000D2E")]
	public static Void* GetNativeOwnedDataPointer(Void* ptr) { }

}

