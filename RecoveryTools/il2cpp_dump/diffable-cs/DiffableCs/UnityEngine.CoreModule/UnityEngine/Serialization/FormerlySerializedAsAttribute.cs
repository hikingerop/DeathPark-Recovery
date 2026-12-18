namespace UnityEngine.Serialization;

[AttributeUsage(AttributeTargets::Field (256), AllowMultiple = True, Inherited = False)]
[RequiredByNativeCode]
[Token(Token = "0x20001DF")]
public class FormerlySerializedAsAttribute : Attribute
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40006A2")]
	private string m_oldName; //Field offset: 0x10

	[Address(RVA = "0x1A44A50", Offset = "0x1A44A50", Length = "0x28")]
	[Token(Token = "0x6000D22")]
	public FormerlySerializedAsAttribute(string oldName) { }

}

