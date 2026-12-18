namespace System.Runtime.Serialization.Formatters.Binary;

[Token(Token = "0x200040C")]
internal sealed class ValueFixup
{
	[Token(Token = "0x40010C1")]
	internal static MemberInfo valueInfo; //Field offset: 0x0
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40010BC")]
	internal ValueFixupEnum valueFixupEnum; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40010BD")]
	internal Array arrayObj; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40010BE")]
	internal Int32[] indexMap; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40010BF")]
	internal object header; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x40010C0")]
	internal object memberObject; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x40010C2")]
	internal ReadObjectInfo objectInfo; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x40010C3")]
	internal string memberName; //Field offset: 0x40

	[Address(RVA = "0x11D61EC", Offset = "0x11D61EC", Length = "0x34")]
	[Token(Token = "0x6001F4D")]
	internal ValueFixup(Array arrayObj, Int32[] indexMap) { }

	[Address(RVA = "0x11D6220", Offset = "0x11D6220", Length = "0x44")]
	[Token(Token = "0x6001F4E")]
	internal ValueFixup(object memberObject, string memberName, ReadObjectInfo objectInfo) { }

	[Address(RVA = "0x11D6264", Offset = "0x11D6264", Length = "0x2F0")]
	[Token(Token = "0x6001F4F")]
	internal void Fixup(ParseRecord record, ParseRecord parent) { }

}

