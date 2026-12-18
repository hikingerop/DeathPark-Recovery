namespace UnityEngine.ProBuilder.Shapes;

[AttributeUsage(AttributeTargets::Class (4))]
[Token(Token = "0x2000092")]
public class ShapeAttribute : Attribute
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40002A2")]
	public string name; //Field offset: 0x10

	[Address(RVA = "0x18429E0", Offset = "0x18429E0", Length = "0x28")]
	[Token(Token = "0x60004AD")]
	public ShapeAttribute(string n) { }

}

