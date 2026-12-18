//Type is in global namespace

[Token(Token = "0x200014B")]
public class Singleton : MonoBehaviour
{
	[Token(Token = "0x400059E")]
	private static T _instance; //Field offset: 0x0

	[Token(Token = "0x1700011D")]
	public static T Instance
	{
		[Address(RVA = "0x104F344", Offset = "0x104F344", Length = "0x2D4")]
		[Token(Token = "0x600064C")]
		 get { } //Length: 724
	}

	[Address(RVA = "0x104F7C8", Offset = "0x104F7C8", Length = "0x8")]
	[Token(Token = "0x600064E")]
	public Singleton`1() { }

	[Address(RVA = "0x104F618", Offset = "0x104F618", Length = "0x1B0")]
	[Token(Token = "0x600064D")]
	public override void Awake() { }

	[Address(RVA = "0x104F344", Offset = "0x104F344", Length = "0x2D4")]
	[Token(Token = "0x600064C")]
	public static T get_Instance() { }

}

