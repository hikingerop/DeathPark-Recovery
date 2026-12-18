//Type is in global namespace

[Token(Token = "0x2000130")]
public interface IWeapon
{

	[Token(Token = "0x170000F4")]
	public WeaponType WeaponType
	{
		[Token(Token = "0x60005C7")]
		 get { } //Length: 0
	}

	[Token(Token = "0x60005C8")]
	public void Fire() { }

	[Token(Token = "0x60005C7")]
	public WeaponType get_WeaponType() { }

}

