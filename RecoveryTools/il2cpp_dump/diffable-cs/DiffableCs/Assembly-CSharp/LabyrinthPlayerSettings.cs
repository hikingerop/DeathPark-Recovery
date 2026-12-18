//Type is in global namespace

[Token(Token = "0x200024E")]
public class LabyrinthPlayerSettings : DefaultPlayerSettings
{

	[Token(Token = "0x1700021A")]
	public virtual float StepsDistance
	{
		[Address(RVA = "0xE84B44", Offset = "0xE84B44", Length = "0x8")]
		[Token(Token = "0x6000C11")]
		 get { } //Length: 8
	}

	[Address(RVA = "0xE84B1C", Offset = "0xE84B1C", Length = "0x28")]
	[Token(Token = "0x6000C10")]
	public LabyrinthPlayerSettings(LocationType settingsType) { }

	[Address(RVA = "0xE84B44", Offset = "0xE84B44", Length = "0x8")]
	[Token(Token = "0x6000C11")]
	public virtual float get_StepsDistance() { }

}

