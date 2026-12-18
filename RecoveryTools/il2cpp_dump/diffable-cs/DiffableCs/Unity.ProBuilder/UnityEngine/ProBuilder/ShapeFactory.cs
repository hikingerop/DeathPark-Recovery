namespace UnityEngine.ProBuilder;

[Token(Token = "0x200006C")]
public static class ShapeFactory
{

	[Address(RVA = "0xF5014C", Offset = "0xF5014C", Length = "0x54")]
	[Token(Token = "0x600034F")]
	public static ProBuilderMesh Instantiate(PivotLocation pivotType = 0) { }

	[Address(RVA = "0x18258B8", Offset = "0x18258B8", Length = "0x270")]
	[Token(Token = "0x6000350")]
	public static ProBuilderMesh Instantiate(Type shapeType, PivotLocation pivotType = 0) { }

	[Address(RVA = "0x1825B28", Offset = "0x1825B28", Length = "0x23C")]
	[Token(Token = "0x6000351")]
	public static ProBuilderMesh Instantiate(Shape shape) { }

}

