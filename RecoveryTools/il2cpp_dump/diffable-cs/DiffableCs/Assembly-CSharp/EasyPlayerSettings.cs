//Type is in global namespace

[Token(Token = "0x200023D")]
public class EasyPlayerSettings : PlayerSettings
{
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000934")]
	private readonly PlayerSettings _settings; //Field offset: 0x18

	[Token(Token = "0x170001E9")]
	public virtual float HearbeatDistance
	{
		[Address(RVA = "0xE84574", Offset = "0xE84574", Length = "0x1C")]
		[Token(Token = "0x6000BCF")]
		 get { } //Length: 28
	}

	[Token(Token = "0x170001E7")]
	public virtual float LookDistance
	{
		[Address(RVA = "0xE84528", Offset = "0xE84528", Length = "0x1C")]
		[Token(Token = "0x6000BCD")]
		 get { } //Length: 28
	}

	[Token(Token = "0x170001E8")]
	public virtual float StepsDistance
	{
		[Address(RVA = "0xE84544", Offset = "0xE84544", Length = "0x30")]
		[Token(Token = "0x6000BCE")]
		 get { } //Length: 48
	}

	[Address(RVA = "0xE83E28", Offset = "0xE83E28", Length = "0x38")]
	[Token(Token = "0x6000BCC")]
	public EasyPlayerSettings(PlayerSettings settings) { }

	[Address(RVA = "0xE84574", Offset = "0xE84574", Length = "0x1C")]
	[Token(Token = "0x6000BCF")]
	public virtual float get_HearbeatDistance() { }

	[Address(RVA = "0xE84528", Offset = "0xE84528", Length = "0x1C")]
	[Token(Token = "0x6000BCD")]
	public virtual float get_LookDistance() { }

	[Address(RVA = "0xE84544", Offset = "0xE84544", Length = "0x30")]
	[Token(Token = "0x6000BCE")]
	public virtual float get_StepsDistance() { }

}

