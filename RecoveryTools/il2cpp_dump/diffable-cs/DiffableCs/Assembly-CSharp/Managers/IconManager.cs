namespace Managers;

[Token(Token = "0x20002D6")]
public class IconManager : MonoBehaviour
{
	[CompilerGenerated]
	[Token(Token = "0x20002D7")]
	private sealed class <>c
	{
		[Token(Token = "0x4000BD6")]
		public static readonly <>c <>9; //Field offset: 0x0
		[Token(Token = "0x4000BD7")]
		public static Func<IconInfo, Boolean> <>9__2_0; //Field offset: 0x8

		[Address(RVA = "0xEA7E80", Offset = "0xEA7E80", Length = "0x5C")]
		[Token(Token = "0x6000FCA")]
		private static <>c() { }

		[Address(RVA = "0xEA7EDC", Offset = "0xEA7EDC", Length = "0x8")]
		[Token(Token = "0x6000FCB")]
		public <>c() { }

		[Address(RVA = "0xEA7EE4", Offset = "0xEA7EE4", Length = "0x2C")]
		[Token(Token = "0x6000FCC")]
		internal bool <OnEnable>b__2_0(IconInfo x) { }

	}

	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	[Token(Token = "0x4000BD4")]
	private IconButton[] buttons; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[SerializeField]
	[Token(Token = "0x4000BD5")]
	private IconInfo[] icons; //Field offset: 0x28

	[Address(RVA = "0xEA7E78", Offset = "0xEA7E78", Length = "0x8")]
	[Token(Token = "0x6000FC9")]
	public IconManager() { }

	[Address(RVA = "0xEA7BF4", Offset = "0xEA7BF4", Length = "0x1A8")]
	[Token(Token = "0x6000FC8")]
	private void OnEnable() { }

}

