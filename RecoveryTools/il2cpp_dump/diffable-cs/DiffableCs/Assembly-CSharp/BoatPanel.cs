//Type is in global namespace

[Token(Token = "0x200003A")]
public class BoatPanel : MonoBehaviour
{
	[CompilerGenerated]
	[Token(Token = "0x200003B")]
	private sealed class <>c
	{
		[Token(Token = "0x4000165")]
		public static readonly <>c <>9; //Field offset: 0x0
		[Token(Token = "0x4000166")]
		public static Func<Boolean, Boolean> <>9__11_0; //Field offset: 0x8

		[Address(RVA = "0xE17B9C", Offset = "0xE17B9C", Length = "0x5C")]
		[Token(Token = "0x60000F3")]
		private static <>c() { }

		[Address(RVA = "0xE17BF8", Offset = "0xE17BF8", Length = "0x8")]
		[Token(Token = "0x60000F4")]
		public <>c() { }

		[Address(RVA = "0xE17C00", Offset = "0xE17C00", Length = "0x8")]
		[Token(Token = "0x60000F5")]
		internal bool <Start>b__11_0(bool x) { }

	}

	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400015A")]
	private Material _buttonMaterial; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x400015B")]
	private Boolean[] _usedList; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x400015C")]
	public GameObject lockChain; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x400015D")]
	public GameObject ferrisWheelDoor; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x400015E")]
	public GameObject ferrisWheelDoorFallen; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x400015F")]
	public GameObject chainFull; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4000160")]
	public MeshRenderer chainAfterFallen; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x4000161")]
	public Lever lever; //Field offset: 0x58
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x4000162")]
	public GameObject signalButton; //Field offset: 0x60
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x4000163")]
	public PlayableDirector directorBoat; //Field offset: 0x68
	[FieldOffset(Offset = "0x70")]
	[Token(Token = "0x4000164")]
	public PlayableDirector directorBoatBreakFence; //Field offset: 0x70

	[Address(RVA = "0xE17B94", Offset = "0xE17B94", Length = "0x8")]
	[Token(Token = "0x60000F2")]
	public BoatPanel() { }

	[Address(RVA = "0xE178F8", Offset = "0xE178F8", Length = "0x138")]
	[Token(Token = "0x60000F1")]
	private void CreateEnemyIfNeed() { }

	[Address(RVA = "0xE17A30", Offset = "0xE17A30", Length = "0x164")]
	[Token(Token = "0x60000F0")]
	private void CutsceneBreakFenceStopped(PlayableDirector obj) { }

	[Address(RVA = "0xE17884", Offset = "0xE17884", Length = "0x74")]
	[Token(Token = "0x60000EF")]
	private void CutsceneStopped(PlayableDirector obj) { }

	[Address(RVA = "0xE1785C", Offset = "0xE1785C", Length = "0x28")]
	[Token(Token = "0x60000EE")]
	private void LeverTurnedOff(object sender, LeverEventArgs args) { }

	[Address(RVA = "0xE17658", Offset = "0xE17658", Length = "0x204")]
	[Token(Token = "0x60000ED")]
	private void LeverTurnedOn(object sender, LeverEventArgs args) { }

	[Address(RVA = "0xE17268", Offset = "0xE17268", Length = "0x3F0")]
	[Token(Token = "0x60000EC")]
	private void Start() { }

}

