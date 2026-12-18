namespace UnityEngine.Experimental.Rendering;

[Token(Token = "0x200000D")]
public class XRLayout
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000035")]
	private readonly List<ValueTuple`2<Camera, XRPass>> m_ActivePasses; //Field offset: 0x10

	[Address(RVA = "0x18D8E34", Offset = "0x18D8E34", Length = "0x7C")]
	[Token(Token = "0x6000031")]
	public XRLayout() { }

	[Address(RVA = "0x18D8578", Offset = "0x18D8578", Length = "0x12C")]
	[Token(Token = "0x600002B")]
	public void AddCamera(Camera camera, bool enableXR) { }

	[Address(RVA = "0x18D86B4", Offset = "0x18D86B4", Length = "0xB8")]
	[Token(Token = "0x600002E")]
	internal void AddPass(Camera camera, XRPass xrPass) { }

	[Address(RVA = "0x18D87D4", Offset = "0x18D87D4", Length = "0x158")]
	[Token(Token = "0x600002F")]
	internal void Clear() { }

	[Address(RVA = "0x18D87CC", Offset = "0x18D87CC", Length = "0x8")]
	[Token(Token = "0x600002D")]
	public List<ValueTuple`2<Camera, XRPass>> GetActivePasses() { }

	[Address(RVA = "0x18D892C", Offset = "0x18D892C", Length = "0x3D4")]
	[Token(Token = "0x6000030")]
	internal void LogDebugInfo() { }

	[Address(RVA = "0x18D876C", Offset = "0x18D876C", Length = "0x40")]
	[Token(Token = "0x600002C")]
	public void ReconfigurePass(XRPass xrPass, Camera camera) { }

}

