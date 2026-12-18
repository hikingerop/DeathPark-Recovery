//Type is in global namespace

[Token(Token = "0x200024A")]
public class BasementPlayerSettings : DefaultPlayerSettings
{

	[Token(Token = "0x17000211")]
	public virtual float HearbeatDistance
	{
		[Address(RVA = "0xE84A24", Offset = "0xE84A24", Length = "0x8")]
		[Token(Token = "0x6000C04")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000210")]
	public virtual float StepsDistance
	{
		[Address(RVA = "0xE84A1C", Offset = "0xE84A1C", Length = "0x8")]
		[Token(Token = "0x6000C03")]
		 get { } //Length: 8
	}

	[Address(RVA = "0xE849CC", Offset = "0xE849CC", Length = "0x28")]
	[Token(Token = "0x6000C02")]
	public BasementPlayerSettings(LocationType settingsType) { }

	[Address(RVA = "0xE84A24", Offset = "0xE84A24", Length = "0x8")]
	[Token(Token = "0x6000C04")]
	public virtual float get_HearbeatDistance() { }

	[Address(RVA = "0xE84A1C", Offset = "0xE84A1C", Length = "0x8")]
	[Token(Token = "0x6000C03")]
	public virtual float get_StepsDistance() { }

}

