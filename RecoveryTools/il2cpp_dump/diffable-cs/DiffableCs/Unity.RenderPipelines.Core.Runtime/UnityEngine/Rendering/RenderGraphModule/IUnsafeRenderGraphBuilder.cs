namespace UnityEngine.Rendering.RenderGraphModule;

[MovedFrom(True, "UnityEngine.Experimental.Rendering.RenderGraphModule", "UnityEngine.Rendering.RenderGraphModule", null)]
[Token(Token = "0x2000223")]
public interface IUnsafeRenderGraphBuilder : IBaseRenderGraphBuilder, IDisposable
{

	[Token(Token = "0x6000EE2")]
	public void SetRenderFunc(BaseRenderFunc<PassData, UnsafeGraphContext> renderFunc) { }

}

