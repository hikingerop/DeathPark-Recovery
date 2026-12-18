namespace UnityEngine.UIElements;

[AttributeUsage(AttributeTargets::Class (4), Inherited = False)]
[Token(Token = "0x20004AB")]
public class UxmlElementAttribute : Attribute
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000F5D")]
	public readonly string name; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000F5E")]
	public LibraryVisibility visibility; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000F5F")]
	internal readonly Type[] supportedChildTypes; //Field offset: 0x20

	[Address(RVA = "0x1BB028C", Offset = "0x1BB028C", Length = "0x30")]
	[Token(Token = "0x60022A2")]
	public UxmlElementAttribute(string uxmlName) { }

	[Address(RVA = "0x1BB02BC", Offset = "0x1BB02BC", Length = "0x34")]
	[Token(Token = "0x60022A3")]
	public UxmlElementAttribute(string uxmlName, Type[] supportedTypes) { }

}

