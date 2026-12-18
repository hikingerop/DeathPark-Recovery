namespace UnityEngine.VFX;

[NativeType(Header = "Modules/VFX/Public/VFXEventAttribute.h")]
[RequiredByNativeCode]
[Token(Token = "0x2000002")]
public sealed class VFXEventAttribute : IDisposable
{
	[Token(Token = "0x2000003")]
	public static class BindingsMarshaller
	{

		[Address(RVA = "0x1D17A10", Offset = "0x1D17A10", Length = "0x14")]
		[Token(Token = "0x600000C")]
		public static IntPtr ConvertToNative(VFXEventAttribute eventAttibute) { }

	}

	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000001")]
	private IntPtr m_Ptr; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000002")]
	private bool m_Owner; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000003")]
	private VisualEffectAsset m_VfxAsset; //Field offset: 0x20

	[Address(RVA = "0x1D175EC", Offset = "0x1D175EC", Length = "0x40")]
	[Token(Token = "0x6000001")]
	private VFXEventAttribute(IntPtr ptr, bool owner, VisualEffectAsset vfxAsset) { }

	[Address(RVA = "0x1D1762C", Offset = "0x1D1762C", Length = "0x60")]
	[Token(Token = "0x6000002")]
	internal static VFXEventAttribute CreateEventAttributeWrapper() { }

	[Address(RVA = "0x1D179B0", Offset = "0x1D179B0", Length = "0x60")]
	[Token(Token = "0x6000009")]
	public override void Dispose() { }

	[Address(RVA = "0x1D1792C", Offset = "0x1D1792C", Length = "0x84")]
	[Token(Token = "0x6000008")]
	protected virtual void Finalize() { }

	[Address(RVA = "0x1D176E8", Offset = "0x1D176E8", Length = "0x28")]
	[Token(Token = "0x6000004")]
	internal static IntPtr Internal_Create() { }

	[Address(RVA = "0x1D178F0", Offset = "0x1D178F0", Length = "0x3C")]
	[NativeMethod(IsThreadSafe = True)]
	[Token(Token = "0x600000A")]
	internal static void Internal_Destroy(IntPtr ptr) { }

	[Address(RVA = "0x1D177AC", Offset = "0x1D177AC", Length = "0xA8")]
	[Token(Token = "0x6000006")]
	internal void Internal_InitFromAsset(VisualEffectAsset vfxAsset) { }

	[Address(RVA = "0x1D17854", Offset = "0x1D17854", Length = "0x44")]
	[Token(Token = "0x600000B")]
	private static void Internal_InitFromAsset_Injected(IntPtr _unity_self, IntPtr vfxAsset) { }

	[Address(RVA = "0x1D17710", Offset = "0x1D17710", Length = "0x9C")]
	[Token(Token = "0x6000005")]
	internal static VFXEventAttribute Internal_InstanciateVFXEventAttribute(VisualEffectAsset vfxAsset) { }

	[Address(RVA = "0x1D17898", Offset = "0x1D17898", Length = "0x58")]
	[Token(Token = "0x6000007")]
	private void Release() { }

	[Address(RVA = "0x1D1768C", Offset = "0x1D1768C", Length = "0x5C")]
	[Token(Token = "0x6000003")]
	internal void SetWrapValue(IntPtr ptrToEventAttribute) { }

}

