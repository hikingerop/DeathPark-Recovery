namespace UnityEngine.VFX;

[NativeHeader("Modules/VFX/Public/ScriptBindings/VFXManagerBindings.h")]
[NativeHeader("Modules/VFX/Public/VFXManager.h")]
[RequiredByNativeCode]
[StaticAccessor("GetVFXManager()", StaticAccessorType::Dot (0))]
[Token(Token = "0x2000008")]
public static class VFXManager
{
	[Token(Token = "0x4000013")]
	private static readonly VFXCameraXRSettings kDefaultCameraXRSettings; //Field offset: 0x0

	[Address(RVA = "0x1D17C90", Offset = "0x1D17C90", Length = "0x50")]
	[Token(Token = "0x6000011")]
	private static VFXManager() { }

	[Address(RVA = "0x1D17B18", Offset = "0x1D17B18", Length = "0x10C")]
	[Token(Token = "0x6000010")]
	private static void Internal_ProcessCameraCommand(Camera cam, CommandBuffer cmd, VFXCameraXRSettings camXRSettings, IntPtr cullResults, IntPtr customPassCullResults) { }

	[Address(RVA = "0x1D17C24", Offset = "0x1D17C24", Length = "0x6C")]
	[Token(Token = "0x6000012")]
	private static void Internal_ProcessCameraCommand_Injected(IntPtr cam, IntPtr cmd, in VFXCameraXRSettings camXRSettings, IntPtr cullResults, IntPtr customPassCullResults) { }

	[Address(RVA = "0x1D17A90", Offset = "0x1D17A90", Length = "0x88")]
	[Token(Token = "0x600000F")]
	public static void ProcessCameraCommand(Camera cam, CommandBuffer cmd, VFXCameraXRSettings camXRSettings, CullingResults results) { }

}

