//Type is in global namespace

[Token(Token = "0x2000246")]
public class LabyrinthEnemySettings : DefaultEnemySettings
{

	[Token(Token = "0x17000208")]
	public virtual float StepsDistance
	{
		[Address(RVA = "0xE84988", Offset = "0xE84988", Length = "0x8")]
		[Token(Token = "0x6000BF8")]
		 get { } //Length: 8
	}

	[Address(RVA = "0xE84860", Offset = "0xE84860", Length = "0x28")]
	[Token(Token = "0x6000BF7")]
	public LabyrinthEnemySettings(LocationType settingsType) { }

	[Address(RVA = "0xE84988", Offset = "0xE84988", Length = "0x8")]
	[Token(Token = "0x6000BF8")]
	public virtual float get_StepsDistance() { }

}

