namespace System.ComponentModel;

[AttributeUsage(AttributeTargets::All (32767))]
[Token(Token = "0x20000F7")]
public class DefaultValueAttribute : Attribute
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000490")]
	private object _value; //Field offset: 0x10

	[Token(Token = "0x17000130")]
	public override object Value
	{
		[Address(RVA = "0x1712020", Offset = "0x1712020", Length = "0x8")]
		[Token(Token = "0x600060C")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x1711F10", Offset = "0x1711F10", Length = "0x40")]
	[Token(Token = "0x6000607")]
	public DefaultValueAttribute(int value) { }

	[Address(RVA = "0x1711F50", Offset = "0x1711F50", Length = "0x40")]
	[Token(Token = "0x6000608")]
	public DefaultValueAttribute(long value) { }

	[Address(RVA = "0x1711F90", Offset = "0x1711F90", Length = "0x40")]
	[Token(Token = "0x6000609")]
	public DefaultValueAttribute(bool value) { }

	[Address(RVA = "0x1711FD0", Offset = "0x1711FD0", Length = "0x28")]
	[Token(Token = "0x600060A")]
	public DefaultValueAttribute(string value) { }

	[Address(RVA = "0x1711FF8", Offset = "0x1711FF8", Length = "0x28")]
	[Token(Token = "0x600060B")]
	public DefaultValueAttribute(object value) { }

	[Address(RVA = "0x1712028", Offset = "0x1712028", Length = "0x100")]
	[Token(Token = "0x600060D")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0x1712020", Offset = "0x1712020", Length = "0x8")]
	[Token(Token = "0x600060C")]
	public override object get_Value() { }

	[Address(RVA = "0x1712128", Offset = "0x1712128", Length = "0x8")]
	[Token(Token = "0x600060E")]
	public virtual int GetHashCode() { }

}

