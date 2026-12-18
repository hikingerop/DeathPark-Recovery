namespace Mono.Security.Interface;

[Token(Token = "0x2000028")]
public class Alert
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40000C9")]
	private AlertLevel level; //Field offset: 0x10
	[FieldOffset(Offset = "0x11")]
	[Token(Token = "0x40000CA")]
	private AlertDescription description; //Field offset: 0x11

	[Token(Token = "0x1700005C")]
	public AlertDescription Description
	{
		[Address(RVA = "0x1108A64", Offset = "0x1108A64", Length = "0x8")]
		[Token(Token = "0x600011C")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700005B")]
	public AlertLevel Level
	{
		[Address(RVA = "0x1108A5C", Offset = "0x1108A5C", Length = "0x8")]
		[Token(Token = "0x600011B")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x1108A6C", Offset = "0x1108A6C", Length = "0x70")]
	[Token(Token = "0x600011D")]
	public Alert(AlertDescription description) { }

	[Address(RVA = "0x1108A64", Offset = "0x1108A64", Length = "0x8")]
	[Token(Token = "0x600011C")]
	public AlertDescription get_Description() { }

	[Address(RVA = "0x1108A5C", Offset = "0x1108A5C", Length = "0x8")]
	[Token(Token = "0x600011B")]
	public AlertLevel get_Level() { }

	[Address(RVA = "0x1108ADC", Offset = "0x1108ADC", Length = "0x44")]
	[Token(Token = "0x600011E")]
	private void inferAlertLevel() { }

	[Address(RVA = "0x1108B20", Offset = "0x1108B20", Length = "0xBC")]
	[Token(Token = "0x600011F")]
	public virtual string ToString() { }

}

