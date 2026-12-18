namespace UnityEngine.Rendering.RenderGraphModule;

[Token(Token = "0x200025E")]
internal abstract class IRenderGraphResourcePool
{

	[Address(RVA = "0x19725A0", Offset = "0x19725A0", Length = "0x8")]
	[Token(Token = "0x6001097")]
	protected IRenderGraphResourcePool() { }

	[Token(Token = "0x6001095")]
	public abstract void CheckFrameAllocation(bool onException, int frameIndex) { }

	[Token(Token = "0x6001094")]
	public abstract void Cleanup() { }

	[Token(Token = "0x6001096")]
	public abstract void LogResources(RenderGraphLogger logger) { }

	[Token(Token = "0x6001093")]
	public abstract void PurgeUnusedResources(int currentFrameIndex) { }

}

