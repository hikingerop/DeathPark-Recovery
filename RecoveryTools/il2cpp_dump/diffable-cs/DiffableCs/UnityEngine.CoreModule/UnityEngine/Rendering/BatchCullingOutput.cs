namespace UnityEngine.Rendering;

[Token(Token = "0x2000352")]
public struct BatchCullingOutput
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000AC7")]
	public NativeArray<BatchCullingOutputDrawCommands> drawCommands; //Field offset: 0x0
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000AC8")]
	public NativeArray<IntPtr> customCullingResult; //Field offset: 0x10

}

