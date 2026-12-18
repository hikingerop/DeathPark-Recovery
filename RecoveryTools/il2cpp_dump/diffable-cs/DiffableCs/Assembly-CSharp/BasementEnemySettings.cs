//Type is in global namespace

[Token(Token = "0x2000241")]
public class BasementEnemySettings : DefaultEnemySettings
{

	[Token(Token = "0x170001F3")]
	public virtual float LookDistance
	{
		[Address(RVA = "0xE84704", Offset = "0xE84704", Length = "0x8")]
		[Token(Token = "0x6000BDD")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170001F5")]
	public virtual float SpeedHunting
	{
		[Address(RVA = "0xE84714", Offset = "0xE84714", Length = "0x8")]
		[Token(Token = "0x6000BDF")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170001F4")]
	public virtual float StepsDistance
	{
		[Address(RVA = "0xE8470C", Offset = "0xE8470C", Length = "0x8")]
		[Token(Token = "0x6000BDE")]
		 get { } //Length: 8
	}

	[Address(RVA = "0xE846B4", Offset = "0xE846B4", Length = "0x28")]
	[Token(Token = "0x6000BDC")]
	public BasementEnemySettings(LocationType settingsType) { }

	[Address(RVA = "0xE84704", Offset = "0xE84704", Length = "0x8")]
	[Token(Token = "0x6000BDD")]
	public virtual float get_LookDistance() { }

	[Address(RVA = "0xE84714", Offset = "0xE84714", Length = "0x8")]
	[Token(Token = "0x6000BDF")]
	public virtual float get_SpeedHunting() { }

	[Address(RVA = "0xE8470C", Offset = "0xE8470C", Length = "0x8")]
	[Token(Token = "0x6000BDE")]
	public virtual float get_StepsDistance() { }

}

