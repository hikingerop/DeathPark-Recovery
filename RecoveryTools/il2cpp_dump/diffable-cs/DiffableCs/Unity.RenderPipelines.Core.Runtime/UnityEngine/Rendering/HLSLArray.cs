namespace UnityEngine.Rendering;

[AttributeUsage(AttributeTargets::Field (256))]
[Token(Token = "0x200016D")]
public class HLSLArray : Attribute
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40006F4")]
	public int arraySize; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40006F5")]
	public Type elementType; //Field offset: 0x18

	[Address(RVA = "0x192FCA4", Offset = "0x192FCA4", Length = "0x30")]
	[Token(Token = "0x6000AC1")]
	public HLSLArray(int arraySize, Type elementType) { }

}

