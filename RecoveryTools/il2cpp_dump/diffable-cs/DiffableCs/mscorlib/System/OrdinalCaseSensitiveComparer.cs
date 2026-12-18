namespace System;

[Token(Token = "0x200010C")]
internal sealed class OrdinalCaseSensitiveComparer : OrdinalComparer, ISerializable
{

	[Address(RVA = "0x12ADB28", Offset = "0x12ADB28", Length = "0x8")]
	[Token(Token = "0x60009C3")]
	public OrdinalCaseSensitiveComparer() { }

	[Address(RVA = "0x12AE390", Offset = "0x12AE390", Length = "0x10")]
	[Token(Token = "0x60009C4")]
	public virtual int Compare(string x, string y) { }

	[Address(RVA = "0x12AE3A0", Offset = "0x12AE3A0", Length = "0x10")]
	[Token(Token = "0x60009C5")]
	public virtual bool Equals(string x, string y) { }

	[Address(RVA = "0x12AE3B0", Offset = "0x12AE3B0", Length = "0x24")]
	[Token(Token = "0x60009C6")]
	public virtual int GetHashCode(string obj) { }

	[Address(RVA = "0x12AE3D4", Offset = "0x12AE3D4", Length = "0xA0")]
	[Token(Token = "0x60009C7")]
	public override void GetObjectData(SerializationInfo info, StreamingContext context) { }

}

