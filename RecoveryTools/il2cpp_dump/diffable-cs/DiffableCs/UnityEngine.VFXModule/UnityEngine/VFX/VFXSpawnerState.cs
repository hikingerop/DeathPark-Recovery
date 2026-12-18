namespace UnityEngine.VFX;

[NativeType(Header = "Modules/VFX/Public/VFXSpawnerState.h")]
[RequiredByNativeCode]
[Token(Token = "0x200000A")]
public sealed class VFXSpawnerState : IDisposable
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000014")]
	private IntPtr m_Ptr; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000015")]
	private bool m_Owner; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000016")]
	private VFXEventAttribute m_WrapEventAttribute; //Field offset: 0x20

	[Address(RVA = "0x1D17CE8", Offset = "0x1D17CE8", Length = "0x30")]
	[Token(Token = "0x6000017")]
	internal VFXSpawnerState(IntPtr ptr, bool owner) { }

	[Address(RVA = "0x1D17D18", Offset = "0x1D17D18", Length = "0x64")]
	[RequiredByNativeCode]
	[Token(Token = "0x6000018")]
	internal static VFXSpawnerState CreateSpawnerStateWrapper() { }

	[Address(RVA = "0x1D17FB8", Offset = "0x1D17FB8", Length = "0x60")]
	[Token(Token = "0x600001D")]
	public override void Dispose() { }

	[Address(RVA = "0x1D17F34", Offset = "0x1D17F34", Length = "0x84")]
	[Token(Token = "0x600001C")]
	protected virtual void Finalize() { }

	[Address(RVA = "0x1D17EF8", Offset = "0x1D17EF8", Length = "0x3C")]
	[NativeMethod(IsThreadSafe = True)]
	[Token(Token = "0x600001E")]
	private static void Internal_Destroy(IntPtr ptr) { }

	[Address(RVA = "0x1D17D7C", Offset = "0x1D17D7C", Length = "0x90")]
	[Token(Token = "0x6000019")]
	private void PrepareWrapper() { }

	[Address(RVA = "0x1D17EA0", Offset = "0x1D17EA0", Length = "0x58")]
	[Token(Token = "0x600001B")]
	private void Release() { }

	[Address(RVA = "0x1D17E0C", Offset = "0x1D17E0C", Length = "0x94")]
	[RequiredByNativeCode]
	[Token(Token = "0x600001A")]
	internal void SetWrapValue(IntPtr ptrToSpawnerState, IntPtr ptrToEventAttribute) { }

}

