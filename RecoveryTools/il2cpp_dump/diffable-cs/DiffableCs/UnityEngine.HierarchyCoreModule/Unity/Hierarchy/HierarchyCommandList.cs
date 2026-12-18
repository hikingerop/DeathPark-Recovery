namespace Unity.Hierarchy;

[NativeHeader("Modules/HierarchyCore/HierarchyCommandListBindings.h")]
[NativeHeader("Modules/HierarchyCore/Public/HierarchyCommandList.h")]
[RequiredByNativeCode(GenerateProxy = True)]
[Token(Token = "0x2000018")]
public sealed class HierarchyCommandList : IDisposable
{
	[Token(Token = "0x2000019")]
	public static class BindingsMarshaller
	{

		[Address(RVA = "0x1A76990", Offset = "0x1A76990", Length = "0x14")]
		[Token(Token = "0x6000085")]
		public static IntPtr ConvertToNative(HierarchyCommandList cmdList) { }

	}

	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000033")]
	private IntPtr m_Ptr; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000034")]
	private readonly bool m_IsOwner; //Field offset: 0x18

	[Address(RVA = "0x1A766A4", Offset = "0x1A766A4", Length = "0x2C")]
	[Token(Token = "0x600007E")]
	private HierarchyCommandList(IntPtr nativePtr) { }

	[Address(RVA = "0x1A76924", Offset = "0x1A76924", Length = "0x6C")]
	[RequiredByNativeCode]
	[Token(Token = "0x6000084")]
	private static IntPtr CreateCommandList(IntPtr nativePtr) { }

	[Address(RVA = "0x1A76810", Offset = "0x1A76810", Length = "0x3C")]
	[FreeFunction("HierarchyCommandListBindings::Destroy", IsThreadSafe = True)]
	[Token(Token = "0x6000083")]
	private static void Destroy(IntPtr nativePtr) { }

	[Address(RVA = "0x1A767AC", Offset = "0x1A767AC", Length = "0x64")]
	[Token(Token = "0x6000080")]
	public override void Dispose() { }

	[Address(RVA = "0x1A76758", Offset = "0x1A76758", Length = "0x54")]
	[Token(Token = "0x6000081")]
	private void Dispose(bool disposing) { }

	[Address(RVA = "0x1A766D0", Offset = "0x1A766D0", Length = "0x88")]
	[Token(Token = "0x600007F")]
	protected virtual void Finalize() { }

	[Address(RVA = "0x1A7684C", Offset = "0x1A7684C", Length = "0xD8")]
	[Token(Token = "0x6000082")]
	internal static HierarchyCommandList FromIntPtr(IntPtr handlePtr) { }

}

