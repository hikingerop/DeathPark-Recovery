namespace UnityEngine.Rendering;

[Token(Token = "0x20000C8")]
internal struct FrameTimeSample
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400027B")]
	internal float FramesPerSecond; //Field offset: 0x0
	[FieldOffset(Offset = "0x4")]
	[Token(Token = "0x400027C")]
	internal float FullFrameTime; //Field offset: 0x4
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x400027D")]
	internal float MainThreadCPUFrameTime; //Field offset: 0x8
	[FieldOffset(Offset = "0xC")]
	[Token(Token = "0x400027E")]
	internal float MainThreadCPUPresentWaitTime; //Field offset: 0xC
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400027F")]
	internal float RenderThreadCPUFrameTime; //Field offset: 0x10
	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x4000280")]
	internal float GPUFrameTime; //Field offset: 0x14

	[Address(RVA = "0x18F8C00", Offset = "0x18F8C00", Length = "0x10")]
	[Token(Token = "0x60006C7")]
	internal FrameTimeSample(float initValue) { }

}

