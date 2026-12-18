namespace Tayx.Graphy.Utils;

[Token(Token = "0x2000018")]
public class G_Singleton : MonoBehaviour
{
	[Token(Token = "0x40000A2")]
	private static T _instance; //Field offset: 0x0
	[Token(Token = "0x40000A3")]
	private static object _lock; //Field offset: 0x0
	[Token(Token = "0x40000A4")]
	private static bool _applicationIsQuitting; //Field offset: 0x0

	[Token(Token = "0x1700002A")]
	public static T Instance
	{
		[Address(RVA = "0xFF1150", Offset = "0xFF1150", Length = "0x7B4")]
		[Token(Token = "0x6000083")]
		 get { } //Length: 1972
	}

	[Address(RVA = "0xFF1AF8", Offset = "0xFF1AF8", Length = "0xE8")]
	[Token(Token = "0x6000087")]
	private static G_Singleton`1() { }

	[Address(RVA = "0xFF1AF0", Offset = "0xFF1AF0", Length = "0x8")]
	[Token(Token = "0x6000086")]
	public G_Singleton`1() { }

	[Address(RVA = "0xFF1904", Offset = "0xFF1904", Length = "0x18C")]
	[Token(Token = "0x6000084")]
	private void Awake() { }

	[Address(RVA = "0xFF1150", Offset = "0xFF1150", Length = "0x7B4")]
	[Token(Token = "0x6000083")]
	public static T get_Instance() { }

	[Address(RVA = "0xFF1A90", Offset = "0xFF1A90", Length = "0x60")]
	[Token(Token = "0x6000085")]
	private void OnDestroy() { }

}

