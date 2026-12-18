namespace UnityEngine.Rendering;

[Token(Token = "0x20000D5")]
public struct ProfilingScope : IDisposable
{

	[Address(RVA = "0x18F9568", Offset = "0x18F9568", Length = "0x4")]
	[Token(Token = "0x600070F")]
	public ProfilingScope(ProfilingSampler sampler) { }

	[Address(RVA = "0x18F956C", Offset = "0x18F956C", Length = "0x4")]
	[Token(Token = "0x6000710")]
	public ProfilingScope(CommandBuffer cmd, ProfilingSampler sampler) { }

	[Address(RVA = "0x18F9570", Offset = "0x18F9570", Length = "0x4")]
	[Token(Token = "0x6000711")]
	public ProfilingScope(BaseCommandBuffer cmd, ProfilingSampler sampler) { }

	[Address(RVA = "0x18F9574", Offset = "0x18F9574", Length = "0x4")]
	[Token(Token = "0x6000712")]
	public override void Dispose() { }

}

