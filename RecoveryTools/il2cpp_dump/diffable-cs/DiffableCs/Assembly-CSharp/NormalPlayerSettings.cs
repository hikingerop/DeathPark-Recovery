//Type is in global namespace

[Token(Token = "0x2000240")]
public class NormalPlayerSettings : PlayerSettings
{
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000937")]
	private readonly PlayerSettings _settings; //Field offset: 0x18

	[Token(Token = "0x170001F2")]
	public virtual float HearbeatDistance
	{
		[Address(RVA = "0xE84698", Offset = "0xE84698", Length = "0x1C")]
		[Token(Token = "0x6000BDB")]
		 get { } //Length: 28
	}

	[Token(Token = "0x170001F0")]
	public virtual float LookDistance
	{
		[Address(RVA = "0xE84660", Offset = "0xE84660", Length = "0x1C")]
		[Token(Token = "0x6000BD9")]
		 get { } //Length: 28
	}

	[Token(Token = "0x170001F1")]
	public virtual float StepsDistance
	{
		[Address(RVA = "0xE8467C", Offset = "0xE8467C", Length = "0x1C")]
		[Token(Token = "0x6000BDA")]
		 get { } //Length: 28
	}

	[Address(RVA = "0xE83E60", Offset = "0xE83E60", Length = "0x38")]
	[Token(Token = "0x6000BD8")]
	public NormalPlayerSettings(PlayerSettings settings) { }

	[Address(RVA = "0xE84698", Offset = "0xE84698", Length = "0x1C")]
	[Token(Token = "0x6000BDB")]
	public virtual float get_HearbeatDistance() { }

	[Address(RVA = "0xE84660", Offset = "0xE84660", Length = "0x1C")]
	[Token(Token = "0x6000BD9")]
	public virtual float get_LookDistance() { }

	[Address(RVA = "0xE8467C", Offset = "0xE8467C", Length = "0x1C")]
	[Token(Token = "0x6000BDA")]
	public virtual float get_StepsDistance() { }

}

