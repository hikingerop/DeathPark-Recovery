//Type is in global namespace

[Token(Token = "0x2000209")]
public class SaveConfirmMenu : MonoBehaviour
{
	[CompilerGenerated]
	[Token(Token = "0x200020A")]
	private sealed class <ShowError>d__14 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400087E")]
		private int <>1__state; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x400087F")]
		private object <>2__current; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000880")]
		public SaveConfirmMenu <>4__this; //Field offset: 0x20

		[Token(Token = "0x170001BA")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[Address(RVA = "0xE7EFD8", Offset = "0xE7EFD8", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x6000B0A")]
			private get { } //Length: 8
		}

		[Token(Token = "0x170001BB")]
		private override object System.Collections.IEnumerator.Current
		{
			[Address(RVA = "0xE7F018", Offset = "0xE7F018", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x6000B0C")]
			private get { } //Length: 8
		}

		[Address(RVA = "0xE7EED4", Offset = "0xE7EED4", Length = "0x28")]
		[DebuggerHidden]
		[Token(Token = "0x6000B07")]
		public <ShowError>d__14(int <>1__state) { }

		[Address(RVA = "0xE7EF08", Offset = "0xE7EF08", Length = "0xD0")]
		[Token(Token = "0x6000B09")]
		private override bool MoveNext() { }

		[Address(RVA = "0xE7EFD8", Offset = "0xE7EFD8", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x6000B0A")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[Address(RVA = "0xE7F018", Offset = "0xE7F018", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x6000B0C")]
		private override object System.Collections.IEnumerator.get_Current() { }

		[Address(RVA = "0xE7EFE0", Offset = "0xE7EFE0", Length = "0x38")]
		[DebuggerHidden]
		[Token(Token = "0x6000B0B")]
		private override void System.Collections.IEnumerator.Reset() { }

		[Address(RVA = "0xE7EF04", Offset = "0xE7EF04", Length = "0x4")]
		[DebuggerHidden]
		[Token(Token = "0x6000B08")]
		private override void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	[Token(Token = "0x200020B")]
	private sealed class <ShowWindow>d__13 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000881")]
		private int <>1__state; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000882")]
		private object <>2__current; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000883")]
		public GameObject window; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000884")]
		public SaveConfirmMenu <>4__this; //Field offset: 0x28

		[Token(Token = "0x170001BC")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[Address(RVA = "0xE7F280", Offset = "0xE7F280", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x6000B10")]
			private get { } //Length: 8
		}

		[Token(Token = "0x170001BD")]
		private override object System.Collections.IEnumerator.Current
		{
			[Address(RVA = "0xE7F2C0", Offset = "0xE7F2C0", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x6000B12")]
			private get { } //Length: 8
		}

		[Address(RVA = "0xE7EE4C", Offset = "0xE7EE4C", Length = "0x28")]
		[DebuggerHidden]
		[Token(Token = "0x6000B0D")]
		public <ShowWindow>d__13(int <>1__state) { }

		[Address(RVA = "0xE7F024", Offset = "0xE7F024", Length = "0x25C")]
		[Token(Token = "0x6000B0F")]
		private override bool MoveNext() { }

		[Address(RVA = "0xE7F280", Offset = "0xE7F280", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x6000B10")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[Address(RVA = "0xE7F2C0", Offset = "0xE7F2C0", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x6000B12")]
		private override object System.Collections.IEnumerator.get_Current() { }

		[Address(RVA = "0xE7F288", Offset = "0xE7F288", Length = "0x38")]
		[DebuggerHidden]
		[Token(Token = "0x6000B11")]
		private override void System.Collections.IEnumerator.Reset() { }

		[Address(RVA = "0xE7F020", Offset = "0xE7F020", Length = "0x4")]
		[DebuggerHidden]
		[Token(Token = "0x6000B0E")]
		private override void System.IDisposable.Dispose() { }

	}

	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000875")]
	private Nullable<PlayerStartPoint> _savePoint; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000876")]
	private bool _isSuccessSave; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000877")]
	public GameObject connectionError; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000878")]
	public GameObject question; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000879")]
	public Text saveCountText; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x400087A")]
	public Button yes; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x400087B")]
	public Button no; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x400087C")]
	public GameObject successWindow; //Field offset: 0x58
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x400087D")]
	public GameObject errorWindow; //Field offset: 0x60

	[Address(RVA = "0xE7EEFC", Offset = "0xE7EEFC", Length = "0x8")]
	[Token(Token = "0x6000B06")]
	public SaveConfirmMenu() { }

	[Address(RVA = "0xE7EC68", Offset = "0xE7EC68", Length = "0x1E4")]
	[Token(Token = "0x6000B03")]
	private void OnEnable() { }

	[Address(RVA = "0xE7EB74", Offset = "0xE7EB74", Length = "0xF4")]
	[Token(Token = "0x6000B02")]
	private void OnNoClick() { }

	[Address(RVA = "0xE7E8EC", Offset = "0xE7E8EC", Length = "0x21C")]
	[Token(Token = "0x6000B01")]
	private void OnYesClick() { }

	[Address(RVA = "0xE7EE74", Offset = "0xE7EE74", Length = "0x60")]
	[IteratorStateMachine(typeof(<ShowError>d__14))]
	[Token(Token = "0x6000B05")]
	private IEnumerator ShowError() { }

	[Address(RVA = "0xE7EB08", Offset = "0xE7EB08", Length = "0x6C")]
	[IteratorStateMachine(typeof(<ShowWindow>d__13))]
	[Token(Token = "0x6000B04")]
	private IEnumerator ShowWindow(GameObject window) { }

	[Address(RVA = "0xE7E804", Offset = "0xE7E804", Length = "0xE8")]
	[Token(Token = "0x6000B00")]
	private void Start() { }

}

