namespace UnityEngine;

[NativeHeader("Runtime/GfxDevice/FrameTiming.h")]
[Token(Token = "0x20000C1")]
public struct FrameTiming
{
	[FieldOffset(Offset = "0x0")]
	[NativeName("totalFrameTime")]
	[Token(Token = "0x400022E")]
	public double cpuFrameTime; //Field offset: 0x0
	[FieldOffset(Offset = "0x8")]
	[NativeName("mainThreadActiveTime")]
	[Token(Token = "0x400022F")]
	public double cpuMainThreadFrameTime; //Field offset: 0x8
	[FieldOffset(Offset = "0x10")]
	[NativeName("mainThreadPresentWaitTime")]
	[Token(Token = "0x4000230")]
	public double cpuMainThreadPresentWaitTime; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[NativeName("renderThreadActiveTime")]
	[Token(Token = "0x4000231")]
	public double cpuRenderThreadFrameTime; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[NativeName("gpuFrameTime")]
	[Token(Token = "0x4000232")]
	public double gpuFrameTime; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[NativeName("frameStartTimestamp")]
	[Token(Token = "0x4000233")]
	public ulong frameStartTimestamp; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[NativeName("firstSubmitTimestamp")]
	[Token(Token = "0x4000234")]
	public ulong firstSubmitTimestamp; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[NativeName("presentFrameTimestamp")]
	[Token(Token = "0x4000235")]
	public ulong cpuTimePresentCalled; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[NativeName("frameCompleteTimestamp")]
	[Token(Token = "0x4000236")]
	public ulong cpuTimeFrameComplete; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[NativeName("heightScale")]
	[Token(Token = "0x4000237")]
	public float heightScale; //Field offset: 0x48
	[FieldOffset(Offset = "0x4C")]
	[NativeName("widthScale")]
	[Token(Token = "0x4000238")]
	public float widthScale; //Field offset: 0x4C
	[FieldOffset(Offset = "0x50")]
	[NativeName("syncInterval")]
	[Token(Token = "0x4000239")]
	public uint syncInterval; //Field offset: 0x50

}

