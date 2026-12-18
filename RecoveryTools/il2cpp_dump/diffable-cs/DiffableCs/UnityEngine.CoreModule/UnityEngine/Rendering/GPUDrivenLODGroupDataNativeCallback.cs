namespace UnityEngine.Rendering;

[Token(Token = "0x2000358")]
internal sealed class GPUDrivenLODGroupDataNativeCallback : MulticastDelegate
{

	[Address(RVA = "0x1A6B14C", Offset = "0x1A6B14C", Length = "0xA0")]
	[Token(Token = "0x6001278")]
	public GPUDrivenLODGroupDataNativeCallback(object object, IntPtr method) { }

	[Address(RVA = "0x1A6B1EC", Offset = "0x1A6B1EC", Length = "0x14")]
	[Token(Token = "0x6001279")]
	public override void Invoke(in GPUDrivenLODGroupDataNative lodGroupDataNative, GPUDrivenLODGroupDataCallback callback) { }

}

