namespace System;

[ClassInterface(ClassInterfaceType::AutoDual (2))]
[ComVisible(True)]
[Token(Token = "0x2000195")]
public class object
{

	[Address(RVA = "0x12D8828", Offset = "0x12D8828", Length = "0x4")]
	[ReliabilityContract(Consistency::WillNotCorruptState (3), Cer::MayFail (1))]
	[Token(Token = "0x6000F55")]
	public Object() { }

	[Address(RVA = "0x12E5A00", Offset = "0x12E5A00", Length = "0xC")]
	[Token(Token = "0x6000F53")]
	public override bool Equals(object obj) { }

	[Address(RVA = "0x12E5A0C", Offset = "0x12E5A0C", Length = "0x2C")]
	[Token(Token = "0x6000F54")]
	public static bool Equals(object objA, object objB) { }

	[Address(RVA = "0x12E5A70", Offset = "0x12E5A70", Length = "0x4")]
	[Token(Token = "0x6000F5D")]
	private void FieldGetter(string typeName, string fieldName, ref object val) { }

	[Address(RVA = "0x12E5A74", Offset = "0x12E5A74", Length = "0x4")]
	[Token(Token = "0x6000F5E")]
	private void FieldSetter(string typeName, string fieldName, object val) { }

	[Address(RVA = "0x12E5A38", Offset = "0x12E5A38", Length = "0x4")]
	[ReliabilityContract(Consistency::WillNotCorruptState (3), Cer::Success (2))]
	[Token(Token = "0x6000F56")]
	protected override void Finalize() { }

	[Address(RVA = "0x12E5A3C", Offset = "0x12E5A3C", Length = "0x4")]
	[Token(Token = "0x6000F57")]
	public override int GetHashCode() { }

	[Address(RVA = "0x12D8F7C", Offset = "0x12D8F7C", Length = "0x4")]
	[Token(Token = "0x6000F58")]
	public Type GetType() { }

	[Address(RVA = "0x12E5A40", Offset = "0x12E5A40", Length = "0x4")]
	[Token(Token = "0x6000F5C")]
	internal static int InternalGetHashCode(object o) { }

	[Address(RVA = "0x12E03D0", Offset = "0x12E03D0", Length = "0x4")]
	[Token(Token = "0x6000F59")]
	protected object MemberwiseClone() { }

	[Address(RVA = "0x12E5A64", Offset = "0x12E5A64", Length = "0xC")]
	[ReliabilityContract(Consistency::WillNotCorruptState (3), Cer::Success (2))]
	[Token(Token = "0x6000F5B")]
	public static bool ReferenceEquals(object objA, object objB) { }

	[Address(RVA = "0x12E5A44", Offset = "0x12E5A44", Length = "0x20")]
	[Token(Token = "0x6000F5A")]
	public override string ToString() { }

}

