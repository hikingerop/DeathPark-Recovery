//Type is in global namespace

[Token(Token = "0x200024B")]
public class BuildingPlayerSettings : DefaultPlayerSettings
{

	[Token(Token = "0x17000213")]
	public virtual float HearbeatDistance
	{
		[Address(RVA = "0xE84A5C", Offset = "0xE84A5C", Length = "0x8")]
		[Token(Token = "0x6000C07")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000212")]
	public virtual float StepsDistance
	{
		[Address(RVA = "0xE84A54", Offset = "0xE84A54", Length = "0x8")]
		[Token(Token = "0x6000C06")]
		 get { } //Length: 8
	}

	[Address(RVA = "0xE84A2C", Offset = "0xE84A2C", Length = "0x28")]
	[Token(Token = "0x6000C05")]
	public BuildingPlayerSettings(LocationType settingsType) { }

	[Address(RVA = "0xE84A5C", Offset = "0xE84A5C", Length = "0x8")]
	[Token(Token = "0x6000C07")]
	public virtual float get_HearbeatDistance() { }

	[Address(RVA = "0xE84A54", Offset = "0xE84A54", Length = "0x8")]
	[Token(Token = "0x6000C06")]
	public virtual float get_StepsDistance() { }

}

