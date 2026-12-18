namespace UnityEngine.Internal;

[AttributeUsage(18432)]
[Token(Token = "0x200029F")]
public class DefaultValueAttribute : Attribute
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40006FD")]
	private object DefaultValue; //Field offset: 0x10

	[Token(Token = "0x1700024F")]
	public object Value
	{
		[Address(RVA = "0x1A48E54", Offset = "0x1A48E54", Length = "0x8")]
		[Token(Token = "0x6000DC3")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x1A48E2C", Offset = "0x1A48E2C", Length = "0x28")]
	[Token(Token = "0x6000DC2")]
	public DefaultValueAttribute(string value) { }

	[Address(RVA = "0x1A48E5C", Offset = "0x1A48E5C", Length = "0xA4")]
	[Token(Token = "0x6000DC4")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0x1A48E54", Offset = "0x1A48E54", Length = "0x8")]
	[Token(Token = "0x6000DC3")]
	public object get_Value() { }

	[Address(RVA = "0x1A48F00", Offset = "0x1A48F00", Length = "0x24")]
	[Token(Token = "0x6000DC5")]
	public virtual int GetHashCode() { }

}

