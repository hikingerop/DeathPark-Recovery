namespace UnityEngine.Rendering;

[Extension]
[NativeHeader("Runtime/Export/Graphics/RenderingCommandBufferExtensions.bindings.h")]
[Token(Token = "0x2000302")]
[UsedByNativeCode]
public static class CommandBufferExtensions
{

	[Address(RVA = "0x1A60358", Offset = "0x1A60358", Length = "0xCC")]
	[FreeFunction("RenderingCommandBufferExtensions_Bindings::Internal_SwitchIntoFastMemory")]
	[Token(Token = "0x600113B")]
	private static void Internal_SwitchIntoFastMemory(CommandBuffer cmd, ref RenderTargetIdentifier rt, FastMemoryFlags fastMemoryFlags, float residency, bool copyContents) { }

	[Address(RVA = "0x1A60424", Offset = "0x1A60424", Length = "0x6C")]
	[Token(Token = "0x600113F")]
	private static void Internal_SwitchIntoFastMemory_Injected(IntPtr cmd, ref RenderTargetIdentifier rt, FastMemoryFlags fastMemoryFlags, float residency, bool copyContents) { }

	[Address(RVA = "0x1A60490", Offset = "0x1A60490", Length = "0xB4")]
	[FreeFunction("RenderingCommandBufferExtensions_Bindings::Internal_SwitchOutOfFastMemory")]
	[Token(Token = "0x600113C")]
	private static void Internal_SwitchOutOfFastMemory(CommandBuffer cmd, ref RenderTargetIdentifier rt, bool copyContents) { }

	[Address(RVA = "0x1A60544", Offset = "0x1A60544", Length = "0x54")]
	[Token(Token = "0x6001140")]
	private static void Internal_SwitchOutOfFastMemory_Injected(IntPtr cmd, ref RenderTargetIdentifier rt, bool copyContents) { }

	[Address(RVA = "0x1A60598", Offset = "0x1A60598", Length = "0x4")]
	[Extension]
	[NativeConditional("UNITY_XBOXONE || UNITY_GAMECORE_XBOXONE")]
	[Token(Token = "0x600113D")]
	public static void SwitchIntoFastMemory(CommandBuffer cmd, RenderTargetIdentifier rid, FastMemoryFlags fastMemoryFlags, float residency, bool copyContents) { }

	[Address(RVA = "0x1A6059C", Offset = "0x1A6059C", Length = "0x4")]
	[Extension]
	[NativeConditional("UNITY_XBOXONE || UNITY_GAMECORE_XBOXONE")]
	[Token(Token = "0x600113E")]
	public static void SwitchOutOfFastMemory(CommandBuffer cmd, RenderTargetIdentifier rid, bool copyContents) { }

}

