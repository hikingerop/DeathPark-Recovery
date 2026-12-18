namespace UnityEngine.Rendering.RenderGraphModule;

[DebuggerDisplay("RayTracingAccelerationStructureResource ({desc.name})")]
[Token(Token = "0x2000259")]
internal class RayTracingAccelerationStructureResource : RenderGraphResource<RayTracingAccelerationStructureDesc, RayTracingAccelerationStructure>
{

	[Address(RVA = "0x1971C9C", Offset = "0x1971C9C", Length = "0x48")]
	[Token(Token = "0x600107B")]
	public RayTracingAccelerationStructureResource() { }

	[Address(RVA = "0x1971C94", Offset = "0x1971C94", Length = "0x8")]
	[Token(Token = "0x600107A")]
	public virtual string GetName() { }

}

