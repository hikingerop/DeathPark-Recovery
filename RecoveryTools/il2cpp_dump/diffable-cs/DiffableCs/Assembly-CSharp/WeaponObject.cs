//Type is in global namespace

[Token(Token = "0x2000137")]
public abstract class WeaponObject : MonoBehaviour, IWeapon
{

	[Token(Token = "0x17000100")]
	public abstract WeaponType WeaponType
	{
		[Token(Token = "0x60005F2")]
		 get { } //Length: 0
	}

	[Address(RVA = "0xE40C88", Offset = "0xE40C88", Length = "0x8")]
	[Token(Token = "0x60005F4")]
	protected WeaponObject() { }

	[Token(Token = "0x60005F3")]
	public abstract void Fire() { }

	[Token(Token = "0x60005F2")]
	public abstract WeaponType get_WeaponType() { }

}

