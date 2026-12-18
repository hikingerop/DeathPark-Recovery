namespace System.Runtime.CompilerServices;

[AttributeUsage(2304, Inherited = False)]
[Token(Token = "0x200044C")]
public abstract class CustomConstantAttribute : Attribute
{

	[Token(Token = "0x170003F4")]
	public abstract object Value
	{
		[Token(Token = "0x6002005")]
		 get { } //Length: 0
	}

	[Address(RVA = "0x11DA38C", Offset = "0x11DA38C", Length = "0x8")]
	[Token(Token = "0x6002006")]
	protected CustomConstantAttribute() { }

	[Token(Token = "0x6002005")]
	public abstract object get_Value() { }

}

