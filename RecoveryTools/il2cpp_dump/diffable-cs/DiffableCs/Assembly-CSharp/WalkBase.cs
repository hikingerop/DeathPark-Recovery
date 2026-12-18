//Type is in global namespace

[Token(Token = "0x200017C")]
public abstract class WalkBase : MonoBehaviour
{

	[Address(RVA = "0xE52C80", Offset = "0xE52C80", Length = "0x8")]
	[Token(Token = "0x6000749")]
	protected WalkBase() { }

	[Token(Token = "0x6000748")]
	protected abstract Vector2 GetDeltaMovement() { }

	[Address(RVA = "0xE52B3C", Offset = "0xE52B3C", Length = "0x144")]
	[Token(Token = "0x6000747")]
	private void Update() { }

}

