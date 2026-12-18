namespace UnityEngine;

[NativeHeader("Runtime/Graphics/GraphicsScriptBindings.h")]
[NativeHeader("Runtime/Graphics/LineRenderer.h")]
[Token(Token = "0x20000CD")]
public sealed class LineRenderer : Renderer
{

	[NativeProperty("PositionsCount")]
	[Token(Token = "0x170000C8")]
	public int positionCount
	{
		[Address(RVA = "0x1A04EA0", Offset = "0x1A04EA0", Length = "0x80")]
		[Token(Token = "0x60003E8")]
		 set { } //Length: 128
	}

	[Address(RVA = "0x1A050D0", Offset = "0x1A050D0", Length = "0x8")]
	[Token(Token = "0x60003EA")]
	public LineRenderer() { }

	[Address(RVA = "0x1A04EA0", Offset = "0x1A04EA0", Length = "0x80")]
	[Token(Token = "0x60003E8")]
	public void set_positionCount(int value) { }

	[Address(RVA = "0x1A04F20", Offset = "0x1A04F20", Length = "0x44")]
	[Token(Token = "0x60003EB")]
	private static void set_positionCount_Injected(IntPtr _unity_self, int value) { }

	[Address(RVA = "0x1A04F64", Offset = "0x1A04F64", Length = "0x128")]
	[FreeFunction(Name = "LineRendererScripting::SetPositions", HasExplicitThis = True)]
	[Token(Token = "0x60003E9")]
	public void SetPositions(Vector3[] positions) { }

	[Address(RVA = "0x1A0508C", Offset = "0x1A0508C", Length = "0x44")]
	[Token(Token = "0x60003EC")]
	private static void SetPositions_Injected(IntPtr _unity_self, ref ManagedSpanWrapper positions) { }

}

