//Type is in global namespace

[Token(Token = "0x2000242")]
public class BuildingEnemySettings : DefaultEnemySettings
{

	[Token(Token = "0x170001F7")]
	public virtual float SpeedHunting
	{
		[Address(RVA = "0xE8474C", Offset = "0xE8474C", Length = "0x8")]
		[Token(Token = "0x6000BE2")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170001F6")]
	public virtual float StepsDistance
	{
		[Address(RVA = "0xE84744", Offset = "0xE84744", Length = "0x8")]
		[Token(Token = "0x6000BE1")]
		 get { } //Length: 8
	}

	[Address(RVA = "0xE8471C", Offset = "0xE8471C", Length = "0x28")]
	[Token(Token = "0x6000BE0")]
	public BuildingEnemySettings(LocationType settingsType) { }

	[Address(RVA = "0xE8474C", Offset = "0xE8474C", Length = "0x8")]
	[Token(Token = "0x6000BE2")]
	public virtual float get_SpeedHunting() { }

	[Address(RVA = "0xE84744", Offset = "0xE84744", Length = "0x8")]
	[Token(Token = "0x6000BE1")]
	public virtual float get_StepsDistance() { }

}

