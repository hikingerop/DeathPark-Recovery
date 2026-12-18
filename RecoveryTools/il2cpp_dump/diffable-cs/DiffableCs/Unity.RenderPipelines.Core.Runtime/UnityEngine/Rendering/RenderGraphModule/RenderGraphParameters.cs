namespace UnityEngine.Rendering.RenderGraphModule;

[MovedFrom(True, "UnityEngine.Experimental.Rendering.RenderGraphModule", "UnityEngine.Rendering.RenderGraphModule", null)]
[Token(Token = "0x2000242")]
public struct RenderGraphParameters
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000A2B")]
	public string executionName; //Field offset: 0x0
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x4000A2C")]
	public int currentFrameIndex; //Field offset: 0x8
	[FieldOffset(Offset = "0xC")]
	[Token(Token = "0x4000A2D")]
	public bool rendererListCulling; //Field offset: 0xC
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000A2E")]
	public ScriptableRenderContext scriptableRenderContext; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000A2F")]
	public CommandBuffer commandBuffer; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000A30")]
	internal bool invalidContextForTesting; //Field offset: 0x20

}

