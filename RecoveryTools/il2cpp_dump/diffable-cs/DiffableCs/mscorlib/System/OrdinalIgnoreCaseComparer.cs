namespace System;

[Token(Token = "0x200010D")]
internal sealed class OrdinalIgnoreCaseComparer : OrdinalComparer, ISerializable
{

	[Address(RVA = "0x12ADB30", Offset = "0x12ADB30", Length = "0x8")]
	[Token(Token = "0x60009C8")]
	public OrdinalIgnoreCaseComparer() { }

	[Address(RVA = "0x12AE474", Offset = "0x12AE474", Length = "0x14")]
	[Token(Token = "0x60009C9")]
	public virtual int Compare(string x, string y) { }

	[Address(RVA = "0x12AE488", Offset = "0x12AE488", Length = "0x14")]
	[Token(Token = "0x60009CA")]
	public virtual bool Equals(string x, string y) { }

	[Address(RVA = "0x12AE49C", Offset = "0x12AE49C", Length = "0x64")]
	[Token(Token = "0x60009CB")]
	public virtual int GetHashCode(string obj) { }

	[Address(RVA = "0x12AE500", Offset = "0x12AE500", Length = "0xA0")]
	[Token(Token = "0x60009CC")]
	public override void GetObjectData(SerializationInfo info, StreamingContext context) { }

}

