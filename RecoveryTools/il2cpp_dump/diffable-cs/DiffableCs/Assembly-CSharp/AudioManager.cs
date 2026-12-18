//Type is in global namespace

[CreateAssetMenu(fileName = "AudioManager", menuName = "Managers/Audio manager")]
[Token(Token = "0x20001A8")]
public class AudioManager : ScriptableObject
{
	[CompilerGenerated]
	[Token(Token = "0x20001A9")]
	private sealed class <>c__DisplayClass4_0
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40006CD")]
		public string name; //Field offset: 0x10

		[Address(RVA = "0xE59A48", Offset = "0xE59A48", Length = "0x8")]
		[Token(Token = "0x6000826")]
		public <>c__DisplayClass4_0() { }

		[Address(RVA = "0xE5AFD8", Offset = "0xE5AFD8", Length = "0x2C")]
		[Token(Token = "0x6000827")]
		internal bool <Play>b__0(Sound x) { }

	}

	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40006CB")]
	private bool _isQuitting; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40006CC")]
	public Sound[] sounds; //Field offset: 0x20

	[Token(Token = "0x17000163")]
	private GameObject Player
	{
		[Address(RVA = "0xE599DC", Offset = "0xE599DC", Length = "0x6C")]
		[Token(Token = "0x6000814")]
		private get { } //Length: 108
	}

	[Address(RVA = "0xE5AFD0", Offset = "0xE5AFD0", Length = "0x8")]
	[Token(Token = "0x6000825")]
	public AudioManager() { }

	[Address(RVA = "0xE5AE2C", Offset = "0xE5AE2C", Length = "0x54")]
	[Token(Token = "0x6000820")]
	private void ChangeFlashlight() { }

	[Address(RVA = "0xE599DC", Offset = "0xE599DC", Length = "0x6C")]
	[Token(Token = "0x6000814")]
	private GameObject get_Player() { }

	[Address(RVA = "0xE59B48", Offset = "0xE59B48", Length = "0xC")]
	[Token(Token = "0x6000817")]
	private void OnApplicationQuit() { }

	[Address(RVA = "0xE5A39C", Offset = "0xE5A39C", Length = "0x868")]
	[Token(Token = "0x6000819")]
	private void OnDisable() { }

	[Address(RVA = "0xE59B54", Offset = "0xE59B54", Length = "0x848")]
	[Token(Token = "0x6000818")]
	private void OnEnable() { }

	[Address(RVA = "0xE5AC58", Offset = "0xE5AC58", Length = "0x84")]
	[Token(Token = "0x600081B")]
	private void OnHit(string soundName) { }

	[Address(RVA = "0xE5AD84", Offset = "0xE5AD84", Length = "0x54")]
	[Token(Token = "0x600081E")]
	private void OnPlayerHiding() { }

	[Address(RVA = "0xE5ACDC", Offset = "0xE5ACDC", Length = "0x54")]
	[Token(Token = "0x600081C")]
	private void OnPlayerSitDown() { }

	[Address(RVA = "0xE5AD30", Offset = "0xE5AD30", Length = "0x54")]
	[Token(Token = "0x600081D")]
	private void OnPlayerStandUp() { }

	[Address(RVA = "0xE5AF7C", Offset = "0xE5AF7C", Length = "0x54")]
	[Token(Token = "0x6000824")]
	private void OnPlayerTakeFirework() { }

	[Address(RVA = "0xE5AF28", Offset = "0xE5AF28", Length = "0x54")]
	[Token(Token = "0x6000823")]
	private void OnPlayerTakeGold(int coins) { }

	[Address(RVA = "0xE5AED4", Offset = "0xE5AED4", Length = "0x54")]
	[Token(Token = "0x6000822")]
	private void OnPlayerTakeHiddenItem(HiddenObject item) { }

	[Address(RVA = "0xE5AE80", Offset = "0xE5AE80", Length = "0x54")]
	[Token(Token = "0x6000821")]
	private void OnPlayerTakeItem(InventoryCell item) { }

	[Address(RVA = "0xE5ADD8", Offset = "0xE5ADD8", Length = "0x54")]
	[Token(Token = "0x600081F")]
	private void OnPlayerUnhiding() { }

	[Address(RVA = "0xE5AC04", Offset = "0xE5AC04", Length = "0x54")]
	[Token(Token = "0x600081A")]
	private void OnTentAttack() { }

	[Address(RVA = "0xE56524", Offset = "0xE56524", Length = "0x39C")]
	[Token(Token = "0x6000815")]
	public void Play(string name, GameObject sourceObject, bool ignoreListenerPause = false) { }

	[Address(RVA = "0xE59A50", Offset = "0xE59A50", Length = "0xF8")]
	[Token(Token = "0x6000816")]
	public void StopPlaying(GameObject sourceObject) { }

}

