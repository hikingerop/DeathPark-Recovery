namespace UnityEngine;

[NativeHeader("Runtime/Graphics/Mesh/MeshRenderer.h")]
[Token(Token = "0x2000100")]
public class MeshRenderer : Renderer
{

	[Token(Token = "0x170000FD")]
	public Mesh additionalVertexStreams
	{
		[Address(RVA = "0x1A0DE44", Offset = "0x1A0DE44", Length = "0x94")]
		[Token(Token = "0x6000532")]
		 get { } //Length: 148
	}

	[Address(RVA = "0x1A0DF14", Offset = "0x1A0DF14", Length = "0x8")]
	[Token(Token = "0x6000533")]
	public MeshRenderer() { }

	[Address(RVA = "0x1A0DE40", Offset = "0x1A0DE40", Length = "0x4")]
	[RequiredByNativeCode]
	[Token(Token = "0x6000531")]
	private void DontStripMeshRenderer() { }

	[Address(RVA = "0x1A0DE44", Offset = "0x1A0DE44", Length = "0x94")]
	[Token(Token = "0x6000532")]
	public Mesh get_additionalVertexStreams() { }

	[Address(RVA = "0x1A0DED8", Offset = "0x1A0DED8", Length = "0x3C")]
	[Token(Token = "0x6000534")]
	private static IntPtr get_additionalVertexStreams_Injected(IntPtr _unity_self) { }

}

