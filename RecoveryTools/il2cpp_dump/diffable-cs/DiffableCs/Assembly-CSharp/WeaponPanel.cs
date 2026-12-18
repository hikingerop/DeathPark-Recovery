//Type is in global namespace

[Token(Token = "0x2000196")]
public class WeaponPanel : MonoBehaviour
{
	[CompilerGenerated]
	[Token(Token = "0x2000197")]
	private sealed class <>c
	{
		[Token(Token = "0x40006AA")]
		public static readonly <>c <>9; //Field offset: 0x0
		[Token(Token = "0x40006AB")]
		public static Func<WeaponInfo, WeaponType> <>9__8_0; //Field offset: 0x8

		[Address(RVA = "0xE586A4", Offset = "0xE586A4", Length = "0x5C")]
		[Token(Token = "0x60007E0")]
		private static <>c() { }

		[Address(RVA = "0xE58700", Offset = "0xE58700", Length = "0x8")]
		[Token(Token = "0x60007E1")]
		public <>c() { }

		[Address(RVA = "0xE58708", Offset = "0xE58708", Length = "0x14")]
		[Token(Token = "0x60007E2")]
		internal WeaponType <UpdatePanel>b__8_0(WeaponInfo x) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x2000198")]
	private sealed class <>c__DisplayClass8_0
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40006AC")]
		public WeaponType weaponType; //Field offset: 0x10

		[Address(RVA = "0xE584EC", Offset = "0xE584EC", Length = "0x8")]
		[Token(Token = "0x60007E3")]
		public <>c__DisplayClass8_0() { }

		[Address(RVA = "0xE5871C", Offset = "0xE5871C", Length = "0x20")]
		[Token(Token = "0x60007E4")]
		internal bool <UpdatePanel>b__1(WeaponButton x) { }

	}

	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40006A8")]
	private bool _isQuitting; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40006A9")]
	public WeaponButton[] weaponButtons; //Field offset: 0x28

	[Address(RVA = "0xE5869C", Offset = "0xE5869C", Length = "0x8")]
	[Token(Token = "0x60007DF")]
	public WeaponPanel() { }

	[Address(RVA = "0xE57DDC", Offset = "0xE57DDC", Length = "0xC")]
	[Token(Token = "0x60007DA")]
	private void OnActivePanel(bool isActive) { }

	[Address(RVA = "0xE57778", Offset = "0xE57778", Length = "0xC")]
	[Token(Token = "0x60007D7")]
	private void OnApplicationQuit() { }

	[Address(RVA = "0xE57AA0", Offset = "0xE57AA0", Length = "0x33C")]
	[Token(Token = "0x60007D9")]
	private void OnDisable() { }

	[Address(RVA = "0xE57784", Offset = "0xE57784", Length = "0x31C")]
	[Token(Token = "0x60007D8")]
	private void OnEnable() { }

	[Address(RVA = "0xE58450", Offset = "0xE58450", Length = "0x10")]
	[Token(Token = "0x60007DB")]
	private void OnVisibleAttackButton(bool isVisible) { }

	[Address(RVA = "0xE584DC", Offset = "0xE584DC", Length = "0x10")]
	[Token(Token = "0x60007DC")]
	private void OnVisiblePanel(bool isVisible) { }

	[Address(RVA = "0xE58460", Offset = "0xE58460", Length = "0x7C")]
	[Token(Token = "0x60007DE")]
	private void SetActiveButtons(bool isActive) { }

	[Address(RVA = "0xE57DE8", Offset = "0xE57DE8", Length = "0x668")]
	[Token(Token = "0x60007DD")]
	private void UpdatePanel() { }

}

