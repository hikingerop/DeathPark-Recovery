namespace UnityEngine.Rendering.RenderGraphModule;

[MovedFrom(True, "UnityEngine.Experimental.Rendering.RenderGraphModule", "UnityEngine.Rendering.RenderGraphModule", null)]
[Token(Token = "0x200023C")]
public class InternalRenderGraphContext
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000A1A")]
	internal ScriptableRenderContext renderContext; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000A1B")]
	internal CommandBuffer cmd; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000A1C")]
	internal RenderGraphObjectPool renderGraphPool; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000A1D")]
	internal RenderGraphDefaultResources defaultResources; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000A1E")]
	internal RenderGraphPass executingPass; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000A1F")]
	internal bool contextlessTesting; //Field offset: 0x38
	[FieldOffset(Offset = "0x39")]
	[Token(Token = "0x4000A20")]
	internal bool forceResourceCreation; //Field offset: 0x39

	[Address(RVA = "0x195E7A0", Offset = "0x195E7A0", Length = "0x8")]
	[Token(Token = "0x6000F8B")]
	public InternalRenderGraphContext() { }

}

