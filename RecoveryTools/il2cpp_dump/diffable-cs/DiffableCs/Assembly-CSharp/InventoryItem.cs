//Type is in global namespace

[Token(Token = "0x20000D4")]
public class InventoryItem : MonoBehaviour, IInteractable
{
	[CompilerGenerated]
	[Token(Token = "0x20000D5")]
	private sealed class <FlashObject>d__20 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40003A1")]
		private int <>1__state; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40003A2")]
		private object <>2__current; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x40003A3")]
		public InventoryItem <>4__this; //Field offset: 0x20

		[Token(Token = "0x170000A0")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[Address(RVA = "0xE33460", Offset = "0xE33460", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x60003FD")]
			private get { } //Length: 8
		}

		[Token(Token = "0x170000A1")]
		private override object System.Collections.IEnumerator.Current
		{
			[Address(RVA = "0xE334A0", Offset = "0xE334A0", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x60003FF")]
			private get { } //Length: 8
		}

		[Address(RVA = "0xE3326C", Offset = "0xE3326C", Length = "0x28")]
		[DebuggerHidden]
		[Token(Token = "0x60003FA")]
		public <FlashObject>d__20(int <>1__state) { }

		[Address(RVA = "0xE332F8", Offset = "0xE332F8", Length = "0x168")]
		[Token(Token = "0x60003FC")]
		private override bool MoveNext() { }

		[Address(RVA = "0xE33460", Offset = "0xE33460", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x60003FD")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[Address(RVA = "0xE334A0", Offset = "0xE334A0", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x60003FF")]
		private override object System.Collections.IEnumerator.get_Current() { }

		[Address(RVA = "0xE33468", Offset = "0xE33468", Length = "0x38")]
		[DebuggerHidden]
		[Token(Token = "0x60003FE")]
		private override void System.Collections.IEnumerator.Reset() { }

		[Address(RVA = "0xE332F4", Offset = "0xE332F4", Length = "0x4")]
		[DebuggerHidden]
		[Token(Token = "0x60003FB")]
		private override void System.IDisposable.Dispose() { }

	}

	[Token(Token = "0x400039F")]
	public static float flashSpeed; //Field offset: 0x0
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000394")]
	private Renderer _renderer; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000395")]
	private Shader _standardShader; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000396")]
	private Color32 _realColor; //Field offset: 0x30
	[FieldOffset(Offset = "0x34")]
	[Token(Token = "0x4000397")]
	private bool _isQuitting; //Field offset: 0x34
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000398")]
	private Coroutine _flashCoroutine; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000399")]
	private bool _isFlashing; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x400039A")]
	public ItemData item; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x400039B")]
	public bool flashingIn; //Field offset: 0x50
	[FieldOffset(Offset = "0x54")]
	[Token(Token = "0x400039C")]
	public int redCol; //Field offset: 0x54
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x400039D")]
	public int greenCol; //Field offset: 0x58
	[FieldOffset(Offset = "0x5C")]
	[Token(Token = "0x400039E")]
	public int blueCol; //Field offset: 0x5C
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x40003A0")]
	public List<DifficultyType> difficultyTypes; //Field offset: 0x60

	[Address(RVA = "0xE332A4", Offset = "0xE332A4", Length = "0x50")]
	[Token(Token = "0x60003F9")]
	private static InventoryItem() { }

	[Address(RVA = "0xE33294", Offset = "0xE33294", Length = "0x10")]
	[Token(Token = "0x60003F8")]
	public InventoryItem() { }

	[Address(RVA = "0xE33124", Offset = "0xE33124", Length = "0x60")]
	[IteratorStateMachine(typeof(<FlashObject>d__20))]
	[Token(Token = "0x60003F7")]
	private IEnumerator FlashObject() { }

	[Address(RVA = "0xE33184", Offset = "0xE33184", Length = "0xE8")]
	[Token(Token = "0x60003F6")]
	private void OffHighlightItem() { }

	[Address(RVA = "0xE32C84", Offset = "0xE32C84", Length = "0xC")]
	[Token(Token = "0x60003F2")]
	private void OnApplicationQuit() { }

	[Address(RVA = "0xE32E80", Offset = "0xE32E80", Length = "0x20C")]
	[Token(Token = "0x60003F4")]
	private void OnDisable() { }

	[Address(RVA = "0xE32C90", Offset = "0xE32C90", Length = "0x1F0")]
	[Token(Token = "0x60003F3")]
	private void OnEnable() { }

	[Address(RVA = "0xE3308C", Offset = "0xE3308C", Length = "0x98")]
	[Token(Token = "0x60003F5")]
	private void OnHighlightItem(IInteractable item) { }

	[Address(RVA = "0xE32B68", Offset = "0xE32B68", Length = "0x11C")]
	[Token(Token = "0x60003F1")]
	public void OnPickup() { }

	[Address(RVA = "0xE32808", Offset = "0xE32808", Length = "0x360")]
	[Token(Token = "0x60003F0")]
	private void Start() { }

}

