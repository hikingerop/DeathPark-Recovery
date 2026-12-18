//Type is in global namespace

[Token(Token = "0x20001B8")]
public class GoldManager : MonoBehaviour
{
	[CompilerGenerated]
	[Token(Token = "0x20001B9")]
	private sealed class <>c
	{
		[Token(Token = "0x400070D")]
		public static readonly <>c <>9; //Field offset: 0x0
		[Token(Token = "0x400070E")]
		public static Func<GoldInfo, Int32> <>9__4_0; //Field offset: 0x8
		[Token(Token = "0x400070F")]
		public static Func<GameObject, Gold> <>9__8_0; //Field offset: 0x10

		[Address(RVA = "0xE60218", Offset = "0xE60218", Length = "0x5C")]
		[Token(Token = "0x6000895")]
		private static <>c() { }

		[Address(RVA = "0xE60274", Offset = "0xE60274", Length = "0x8")]
		[Token(Token = "0x6000896")]
		public <>c() { }

		[Address(RVA = "0xE60294", Offset = "0xE60294", Length = "0x5C")]
		[Token(Token = "0x6000898")]
		internal Gold <ActivateGold>b__8_0(GameObject s) { }

		[Address(RVA = "0xE6027C", Offset = "0xE6027C", Length = "0x18")]
		[Token(Token = "0x6000897")]
		internal int <GetFullBalance>b__4_0(GoldInfo x) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x20001BA")]
	private sealed class <>c__DisplayClass8_0
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000710")]
		public LevelInfo curLevel; //Field offset: 0x10

		[Address(RVA = "0xE60208", Offset = "0xE60208", Length = "0x8")]
		[Token(Token = "0x6000899")]
		public <>c__DisplayClass8_0() { }

		[Address(RVA = "0xE602F0", Offset = "0xE602F0", Length = "0x20")]
		[Token(Token = "0x600089A")]
		internal bool <ActivateGold>b__1(GoldInfo x) { }

	}

	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400070A")]
	private bool _isQuitting; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x400070B")]
	private List<GoldInfo> _levelGoldInfo; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x400070C")]
	public Action OnActivatedGoldsChanged; //Field offset: 0x30

	[Address(RVA = "0xE60210", Offset = "0xE60210", Length = "0x8")]
	[Token(Token = "0x6000894")]
	public GoldManager() { }

	[Address(RVA = "0xE5FB1C", Offset = "0xE5FB1C", Length = "0x6EC")]
	[Token(Token = "0x6000893")]
	private void ActivateGold() { }

	[Address(RVA = "0xE5F72C", Offset = "0xE5F72C", Length = "0xF4")]
	[Token(Token = "0x600088F")]
	public int GetFullBalance() { }

	[Address(RVA = "0xE5F820", Offset = "0xE5F820", Length = "0xC")]
	[Token(Token = "0x6000890")]
	private void OnApplicationQuit() { }

	[Address(RVA = "0xE5F998", Offset = "0xE5F998", Length = "0x184")]
	[Token(Token = "0x6000892")]
	private void OnDisable() { }

	[Address(RVA = "0xE5F82C", Offset = "0xE5F82C", Length = "0x16C")]
	[Token(Token = "0x6000891")]
	private void OnEnable() { }

	[Address(RVA = "0xE5F2DC", Offset = "0xE5F2DC", Length = "0x450")]
	[Token(Token = "0x600088E")]
	private void Start() { }

}

