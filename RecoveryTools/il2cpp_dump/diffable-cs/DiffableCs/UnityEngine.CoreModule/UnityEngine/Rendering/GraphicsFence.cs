namespace UnityEngine.Rendering;

[NativeHeader("Runtime/Graphics/GPUFence.h")]
[Token(Token = "0x20002F0")]
[UsedByNativeCode]
public struct GraphicsFence
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000888")]
	internal IntPtr m_Ptr; //Field offset: 0x0
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x4000889")]
	internal int m_Version; //Field offset: 0x8
	[FieldOffset(Offset = "0xC")]
	[Token(Token = "0x400088A")]
	internal GraphicsFenceType m_FenceType; //Field offset: 0xC

	[Address(RVA = "0x1A4E108", Offset = "0x1A4E108", Length = "0x8")]
	[Token(Token = "0x6000EFD")]
	private int GetPlatformNotSupportedVersion() { }

	[Address(RVA = "0x1A4E110", Offset = "0x1A4E110", Length = "0x3C")]
	[FreeFunction("GPUFenceInternals::GetVersionNumber")]
	[NativeThrows]
	[Token(Token = "0x6000EFE")]
	private static int GetVersionNumber(IntPtr fencePtr) { }

	[Address(RVA = "0x1A4E048", Offset = "0x1A4E048", Length = "0xC0")]
	[Token(Token = "0x6000EFA")]
	internal void InitPostAllocation() { }

	[Address(RVA = "0x1A4E14C", Offset = "0x1A4E14C", Length = "0x58")]
	[Token(Token = "0x6000EFB")]
	internal bool IsFencePending() { }

	[Address(RVA = "0x1A4E1A4", Offset = "0x1A4E1A4", Length = "0x98")]
	[Token(Token = "0x6000EFC")]
	internal void Validate() { }

}

