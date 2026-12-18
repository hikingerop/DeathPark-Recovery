namespace UnityEngine.Rendering;

[Token(Token = "0x2000357")]
internal sealed class GPUDrivenLODGroupDataCallback : MulticastDelegate
{

	[Address(RVA = "0x1A6B09C", Offset = "0x1A6B09C", Length = "0x9C")]
	[Token(Token = "0x6001276")]
	public GPUDrivenLODGroupDataCallback(object object, IntPtr method) { }

	[Address(RVA = "0x1A6B138", Offset = "0x1A6B138", Length = "0x14")]
	[Token(Token = "0x6001277")]
	public override void Invoke(in GPUDrivenLODGroupData lodGroupData) { }

}

