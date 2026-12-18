//Type is in global namespace

[Token(Token = "0x2000250")]
public abstract class PlayerSettings
{
	[CompilerGenerated]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000942")]
	private readonly LocationType <SettingsType>k__BackingField; //Field offset: 0x10

	[Token(Token = "0x17000220")]
	public abstract float HearbeatDistance
	{
		[Token(Token = "0x6000C18")]
		 get { } //Length: 0
	}

	[Token(Token = "0x1700021E")]
	public abstract float LookDistance
	{
		[Token(Token = "0x6000C16")]
		 get { } //Length: 0
	}

	[Token(Token = "0x1700021D")]
	public LocationType SettingsType
	{
		[Address(RVA = "0xE84B88", Offset = "0xE84B88", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000C15")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700021F")]
	public abstract float StepsDistance
	{
		[Token(Token = "0x6000C17")]
		 get { } //Length: 0
	}

	[Address(RVA = "0xE84500", Offset = "0xE84500", Length = "0x28")]
	[Token(Token = "0x6000C19")]
	public PlayerSettings(LocationType settingsType) { }

	[Token(Token = "0x6000C18")]
	public abstract float get_HearbeatDistance() { }

	[Token(Token = "0x6000C16")]
	public abstract float get_LookDistance() { }

	[Address(RVA = "0xE84B88", Offset = "0xE84B88", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000C15")]
	public LocationType get_SettingsType() { }

	[Token(Token = "0x6000C17")]
	public abstract float get_StepsDistance() { }

	[Address(RVA = "0xE84B90", Offset = "0xE84B90", Length = "0xB0")]
	[Token(Token = "0x6000C1A")]
	public static PlayerSettings GetSettings(LocationType settingsType) { }

}

