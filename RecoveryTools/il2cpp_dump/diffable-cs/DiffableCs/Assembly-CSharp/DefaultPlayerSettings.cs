//Type is in global namespace

[Token(Token = "0x200024C")]
public class DefaultPlayerSettings : PlayerSettings
{

	[Token(Token = "0x17000216")]
	public virtual float HearbeatDistance
	{
		[Address(RVA = "0xE84A74", Offset = "0xE84A74", Length = "0x8")]
		[Token(Token = "0x6000C0B")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000214")]
	public virtual float LookDistance
	{
		[Address(RVA = "0xE84A64", Offset = "0xE84A64", Length = "0x8")]
		[Token(Token = "0x6000C09")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000215")]
	public virtual float StepsDistance
	{
		[Address(RVA = "0xE84A6C", Offset = "0xE84A6C", Length = "0x8")]
		[Token(Token = "0x6000C0A")]
		 get { } //Length: 8
	}

	[Address(RVA = "0xE849F4", Offset = "0xE849F4", Length = "0x28")]
	[Token(Token = "0x6000C08")]
	public DefaultPlayerSettings(LocationType settingsType) { }

	[Address(RVA = "0xE84A74", Offset = "0xE84A74", Length = "0x8")]
	[Token(Token = "0x6000C0B")]
	public virtual float get_HearbeatDistance() { }

	[Address(RVA = "0xE84A64", Offset = "0xE84A64", Length = "0x8")]
	[Token(Token = "0x6000C09")]
	public virtual float get_LookDistance() { }

	[Address(RVA = "0xE84A6C", Offset = "0xE84A6C", Length = "0x8")]
	[Token(Token = "0x6000C0A")]
	public virtual float get_StepsDistance() { }

}

