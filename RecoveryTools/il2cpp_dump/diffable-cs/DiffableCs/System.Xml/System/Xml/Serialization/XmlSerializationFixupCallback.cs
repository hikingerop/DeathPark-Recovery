namespace System.Xml.Serialization;

[Token(Token = "0x2000120")]
public sealed class XmlSerializationFixupCallback : MulticastDelegate
{

	[Address(RVA = "0x1672380", Offset = "0x1672380", Length = "0x100")]
	[Token(Token = "0x6000CC6")]
	public XmlSerializationFixupCallback(object object, IntPtr method) { }

	[Address(RVA = "0x1672480", Offset = "0x1672480", Length = "0x14")]
	[Token(Token = "0x6000CC7")]
	public override void Invoke(object fixup) { }

}

