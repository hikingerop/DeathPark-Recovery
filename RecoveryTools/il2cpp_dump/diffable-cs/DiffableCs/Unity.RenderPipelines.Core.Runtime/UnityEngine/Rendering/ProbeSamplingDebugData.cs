namespace UnityEngine.Rendering;

[Token(Token = "0x200011A")]
internal class ProbeSamplingDebugData
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40004FA")]
	public ProbeSamplingDebugUpdate update; //Field offset: 0x10
	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x40004FB")]
	public Vector2 coordinates; //Field offset: 0x14
	[FieldOffset(Offset = "0x1C")]
	[Token(Token = "0x40004FC")]
	public bool forceScreenCenterCoordinates; //Field offset: 0x1C
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40004FD")]
	public Camera camera; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40004FE")]
	public bool shortcutPressed; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x40004FF")]
	public GraphicsBuffer positionNormalBuffer; //Field offset: 0x30

	[Address(RVA = "0x191D0FC", Offset = "0x191D0FC", Length = "0x10")]
	[Token(Token = "0x6000986")]
	public ProbeSamplingDebugData() { }

}

