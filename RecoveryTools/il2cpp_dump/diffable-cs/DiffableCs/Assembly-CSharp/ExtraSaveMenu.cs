//Type is in global namespace

[Token(Token = "0x20001F1")]
public class ExtraSaveMenu : MonoBehaviour
{
	[CompilerGenerated]
	[Token(Token = "0x20001F2")]
	private sealed class <ShowError>d__14 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40007E2")]
		private int <>1__state; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40007E3")]
		private object <>2__current; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x40007E4")]
		public ExtraSaveMenu <>4__this; //Field offset: 0x20

		[Token(Token = "0x170001A5")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[Address(RVA = "0xE754F4", Offset = "0xE754F4", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x6000A48")]
			private get { } //Length: 8
		}

		[Token(Token = "0x170001A6")]
		private override object System.Collections.IEnumerator.Current
		{
			[Address(RVA = "0xE75534", Offset = "0xE75534", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x6000A4A")]
			private get { } //Length: 8
		}

		[Address(RVA = "0xE753F0", Offset = "0xE753F0", Length = "0x28")]
		[DebuggerHidden]
		[Token(Token = "0x6000A45")]
		public <ShowError>d__14(int <>1__state) { }

		[Address(RVA = "0xE75424", Offset = "0xE75424", Length = "0xD0")]
		[Token(Token = "0x6000A47")]
		private override bool MoveNext() { }

		[Address(RVA = "0xE754F4", Offset = "0xE754F4", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x6000A48")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[Address(RVA = "0xE75534", Offset = "0xE75534", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x6000A4A")]
		private override object System.Collections.IEnumerator.get_Current() { }

		[Address(RVA = "0xE754FC", Offset = "0xE754FC", Length = "0x38")]
		[DebuggerHidden]
		[Token(Token = "0x6000A49")]
		private override void System.Collections.IEnumerator.Reset() { }

		[Address(RVA = "0xE75420", Offset = "0xE75420", Length = "0x4")]
		[DebuggerHidden]
		[Token(Token = "0x6000A46")]
		private override void System.IDisposable.Dispose() { }

	}

	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40007DC")]
	private bool _isQuitting; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40007DD")]
	public GameObject connectionError; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x40007DE")]
	public GameObject question; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x40007DF")]
	public Button yes; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x40007E0")]
	public Image video; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x40007E1")]
	public Button no; //Field offset: 0x48

	[Address(RVA = "0xE75418", Offset = "0xE75418", Length = "0x8")]
	[Token(Token = "0x6000A44")]
	public ExtraSaveMenu() { }

	[Address(RVA = "0xE74CD4", Offset = "0xE74CD4", Length = "0x198")]
	[Token(Token = "0x6000A41")]
	private void OnAddExtraSave() { }

	[Address(RVA = "0xE74EF0", Offset = "0xE74EF0", Length = "0xC")]
	[Token(Token = "0x6000A3E")]
	private void OnApplicationQuit() { }

	[Address(RVA = "0xE75370", Offset = "0xE75370", Length = "0x20")]
	[Token(Token = "0x6000A42")]
	private void OnConnectionError() { }

	[Address(RVA = "0xE75180", Offset = "0xE75180", Length = "0x1F0")]
	[Token(Token = "0x6000A40")]
	private void OnDisable() { }

	[Address(RVA = "0xE74EFC", Offset = "0xE74EFC", Length = "0x284")]
	[Token(Token = "0x6000A3F")]
	private void OnEnable() { }

	[Address(RVA = "0xE74E6C", Offset = "0xE74E6C", Length = "0x84")]
	[Token(Token = "0x6000A3D")]
	private void OnNoClick() { }

	[Address(RVA = "0xE74B98", Offset = "0xE74B98", Length = "0x13C")]
	[Token(Token = "0x6000A3C")]
	private void OnYesClick() { }

	[Address(RVA = "0xE75390", Offset = "0xE75390", Length = "0x60")]
	[IteratorStateMachine(typeof(<ShowError>d__14))]
	[Token(Token = "0x6000A43")]
	private IEnumerator ShowError() { }

	[Address(RVA = "0xE74AB0", Offset = "0xE74AB0", Length = "0xE8")]
	[Token(Token = "0x6000A3B")]
	private void Start() { }

}

