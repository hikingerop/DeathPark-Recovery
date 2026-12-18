//Type is in global namespace

[Token(Token = "0x2000098")]
public class TrainTerminal : InteractWithInventoryItem
{
	[CompilerGenerated]
	[Token(Token = "0x2000099")]
	private sealed class <>c
	{
		[Token(Token = "0x40002B6")]
		public static readonly <>c <>9; //Field offset: 0x0
		[Token(Token = "0x40002B7")]
		public static Func<Boolean, Boolean> <>9__9_0; //Field offset: 0x8

		[Address(RVA = "0xE29688", Offset = "0xE29688", Length = "0x5C")]
		[Token(Token = "0x60002D8")]
		private static <>c() { }

		[Address(RVA = "0xE296E4", Offset = "0xE296E4", Length = "0x8")]
		[Token(Token = "0x60002D9")]
		public <>c() { }

		[Address(RVA = "0xE296EC", Offset = "0xE296EC", Length = "0x8")]
		[Token(Token = "0x60002DA")]
		internal bool <Start>b__9_0(bool x) { }

	}

	[FieldOffset(Offset = "0x78")]
	[Token(Token = "0x40002AD")]
	private Material _buttonMaterial; //Field offset: 0x78
	[FieldOffset(Offset = "0x80")]
	[Token(Token = "0x40002AE")]
	private bool _isSkip; //Field offset: 0x80
	[FieldOffset(Offset = "0x88")]
	[Token(Token = "0x40002AF")]
	public PlayableDirector director; //Field offset: 0x88
	[FieldOffset(Offset = "0x90")]
	[Token(Token = "0x40002B0")]
	public Button skip; //Field offset: 0x90
	[FieldOffset(Offset = "0x98")]
	[Token(Token = "0x40002B1")]
	public GameObject train; //Field offset: 0x98
	[FieldOffset(Offset = "0xA0")]
	[Token(Token = "0x40002B2")]
	public GameObject boards; //Field offset: 0xA0
	[FieldOffset(Offset = "0xA8")]
	[Token(Token = "0x40002B3")]
	public GameObject signalButton; //Field offset: 0xA8
	[FieldOffset(Offset = "0xB0")]
	[Token(Token = "0x40002B4")]
	public BoxCollider wallTrigger; //Field offset: 0xB0
	[FieldOffset(Offset = "0xB8")]
	[Token(Token = "0x40002B5")]
	public GameObject[] fence; //Field offset: 0xB8

	[Address(RVA = "0xE29628", Offset = "0xE29628", Length = "0x60")]
	[Token(Token = "0x60002D7")]
	public TrainTerminal() { }

	[Address(RVA = "0xE292A8", Offset = "0xE292A8", Length = "0x250")]
	[Token(Token = "0x60002D5")]
	private void CutsceneStopped(PlayableDirector obj) { }

	[Address(RVA = "0xE294F8", Offset = "0xE294F8", Length = "0x130")]
	[Token(Token = "0x60002D6")]
	private void OnSkipClick() { }

	[Address(RVA = "0xE28F90", Offset = "0xE28F90", Length = "0x28C")]
	[Token(Token = "0x60002D3")]
	public virtual bool Operate(InventoryCell item) { }

	[Address(RVA = "0xE28CEC", Offset = "0xE28CEC", Length = "0x2A4")]
	[Token(Token = "0x60002D2")]
	public virtual void Start() { }

	[Address(RVA = "0xE2921C", Offset = "0xE2921C", Length = "0x8C")]
	[Token(Token = "0x60002D4")]
	private void StartCutscene() { }

}

