//Type is in global namespace

[Token(Token = "0x200024F")]
public class ParkPlayerSettings : DefaultPlayerSettings
{

	[Token(Token = "0x1700021C")]
	public virtual float HearbeatDistance
	{
		[Address(RVA = "0xE84B7C", Offset = "0xE84B7C", Length = "0xC")]
		[Token(Token = "0x6000C14")]
		 get { } //Length: 12
	}

	[Token(Token = "0x1700021B")]
	public virtual float LookDistance
	{
		[Address(RVA = "0xE84B74", Offset = "0xE84B74", Length = "0x8")]
		[Token(Token = "0x6000C13")]
		 get { } //Length: 8
	}

	[Address(RVA = "0xE84B4C", Offset = "0xE84B4C", Length = "0x28")]
	[Token(Token = "0x6000C12")]
	public ParkPlayerSettings(LocationType settingsType) { }

	[Address(RVA = "0xE84B7C", Offset = "0xE84B7C", Length = "0xC")]
	[Token(Token = "0x6000C14")]
	public virtual float get_HearbeatDistance() { }

	[Address(RVA = "0xE84B74", Offset = "0xE84B74", Length = "0x8")]
	[Token(Token = "0x6000C13")]
	public virtual float get_LookDistance() { }

}

