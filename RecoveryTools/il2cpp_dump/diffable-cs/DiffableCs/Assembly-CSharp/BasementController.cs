//Type is in global namespace

[Token(Token = "0x200000F")]
public class BasementController : MonoBehaviour
{
	[Token(Token = "0x4000045")]
	public static bool playerInBasement; //Field offset: 0x0
	[Token(Token = "0x4000046")]
	public static bool enemyInBasement; //Field offset: 0x1

	[Address(RVA = "0xE0F540", Offset = "0xE0F540", Length = "0x8")]
	[Token(Token = "0x600003A")]
	public BasementController() { }

}

