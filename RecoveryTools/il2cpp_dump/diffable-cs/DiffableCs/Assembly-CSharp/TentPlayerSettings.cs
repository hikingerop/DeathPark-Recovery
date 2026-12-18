//Type is in global namespace

[Token(Token = "0x2000251")]
public class TentPlayerSettings : DefaultPlayerSettings
{

	[Token(Token = "0x17000221")]
	public virtual float LookDistance
	{
		[Address(RVA = "0xE84C68", Offset = "0xE84C68", Length = "0xC")]
		[Token(Token = "0x6000C1C")]
		 get { } //Length: 12
	}

	[Address(RVA = "0xE84C40", Offset = "0xE84C40", Length = "0x28")]
	[Token(Token = "0x6000C1B")]
	public TentPlayerSettings(LocationType settingsType) { }

	[Address(RVA = "0xE84C68", Offset = "0xE84C68", Length = "0xC")]
	[Token(Token = "0x6000C1C")]
	public virtual float get_LookDistance() { }

}

