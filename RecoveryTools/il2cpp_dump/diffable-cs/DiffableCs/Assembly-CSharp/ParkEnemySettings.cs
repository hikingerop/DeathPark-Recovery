//Type is in global namespace

[Token(Token = "0x2000247")]
public class ParkEnemySettings : DefaultEnemySettings
{

	[Token(Token = "0x17000209")]
	public virtual float LookDistance
	{
		[Address(RVA = "0xE84990", Offset = "0xE84990", Length = "0x8")]
		[Token(Token = "0x6000BFA")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700020C")]
	public virtual float SpeedHunting
	{
		[Address(RVA = "0xE849A8", Offset = "0xE849A8", Length = "0x8")]
		[Token(Token = "0x6000BFD")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700020B")]
	public virtual float SpeedPatrol
	{
		[Address(RVA = "0xE849A0", Offset = "0xE849A0", Length = "0x8")]
		[Token(Token = "0x6000BFC")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700020A")]
	public virtual float StepsDistance
	{
		[Address(RVA = "0xE84998", Offset = "0xE84998", Length = "0x8")]
		[Token(Token = "0x6000BFB")]
		 get { } //Length: 8
	}

	[Address(RVA = "0xE84838", Offset = "0xE84838", Length = "0x28")]
	[Token(Token = "0x6000BF9")]
	public ParkEnemySettings(LocationType settingsType) { }

	[Address(RVA = "0xE84990", Offset = "0xE84990", Length = "0x8")]
	[Token(Token = "0x6000BFA")]
	public virtual float get_LookDistance() { }

	[Address(RVA = "0xE849A8", Offset = "0xE849A8", Length = "0x8")]
	[Token(Token = "0x6000BFD")]
	public virtual float get_SpeedHunting() { }

	[Address(RVA = "0xE849A0", Offset = "0xE849A0", Length = "0x8")]
	[Token(Token = "0x6000BFC")]
	public virtual float get_SpeedPatrol() { }

	[Address(RVA = "0xE84998", Offset = "0xE84998", Length = "0x8")]
	[Token(Token = "0x6000BFB")]
	public virtual float get_StepsDistance() { }

}

