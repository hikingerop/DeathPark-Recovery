//Type is in global namespace

[Token(Token = "0x20001EE")]
public class ExtraLifeMenu : MonoBehaviour
{
	[CompilerGenerated]
	[Token(Token = "0x20001EF")]
	private sealed class <OnAddExtraLifeCoroutine>d__13 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40007D7")]
		private int <>1__state; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40007D8")]
		private object <>2__current; //Field offset: 0x18

		[Token(Token = "0x170001A1")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[Address(RVA = "0xE7494C", Offset = "0xE7494C", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x6000A32")]
			private get { } //Length: 8
		}

		[Token(Token = "0x170001A2")]
		private override object System.Collections.IEnumerator.Current
		{
			[Address(RVA = "0xE7498C", Offset = "0xE7498C", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x6000A34")]
			private get { } //Length: 8
		}

		[Address(RVA = "0xE745FC", Offset = "0xE745FC", Length = "0x28")]
		[DebuggerHidden]
		[Token(Token = "0x6000A2F")]
		public <OnAddExtraLifeCoroutine>d__13(int <>1__state) { }

		[Address(RVA = "0xE746D8", Offset = "0xE746D8", Length = "0x274")]
		[Token(Token = "0x6000A31")]
		private override bool MoveNext() { }

		[Address(RVA = "0xE7494C", Offset = "0xE7494C", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x6000A32")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[Address(RVA = "0xE7498C", Offset = "0xE7498C", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x6000A34")]
		private override object System.Collections.IEnumerator.get_Current() { }

		[Address(RVA = "0xE74954", Offset = "0xE74954", Length = "0x38")]
		[DebuggerHidden]
		[Token(Token = "0x6000A33")]
		private override void System.Collections.IEnumerator.Reset() { }

		[Address(RVA = "0xE746D4", Offset = "0xE746D4", Length = "0x4")]
		[DebuggerHidden]
		[Token(Token = "0x6000A30")]
		private override void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	[Token(Token = "0x20001F0")]
	private sealed class <ShowError>d__15 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40007D9")]
		private int <>1__state; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40007DA")]
		private object <>2__current; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x40007DB")]
		public ExtraLifeMenu <>4__this; //Field offset: 0x20

		[Token(Token = "0x170001A3")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[Address(RVA = "0xE74A68", Offset = "0xE74A68", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x6000A38")]
			private get { } //Length: 8
		}

		[Token(Token = "0x170001A4")]
		private override object System.Collections.IEnumerator.Current
		{
			[Address(RVA = "0xE74AA8", Offset = "0xE74AA8", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x6000A3A")]
			private get { } //Length: 8
		}

		[Address(RVA = "0xE746A4", Offset = "0xE746A4", Length = "0x28")]
		[DebuggerHidden]
		[Token(Token = "0x6000A35")]
		public <ShowError>d__15(int <>1__state) { }

		[Address(RVA = "0xE74998", Offset = "0xE74998", Length = "0xD0")]
		[Token(Token = "0x6000A37")]
		private override bool MoveNext() { }

		[Address(RVA = "0xE74A68", Offset = "0xE74A68", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x6000A38")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[Address(RVA = "0xE74AA8", Offset = "0xE74AA8", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x6000A3A")]
		private override object System.Collections.IEnumerator.get_Current() { }

		[Address(RVA = "0xE74A70", Offset = "0xE74A70", Length = "0x38")]
		[DebuggerHidden]
		[Token(Token = "0x6000A39")]
		private override void System.Collections.IEnumerator.Reset() { }

		[Address(RVA = "0xE74994", Offset = "0xE74994", Length = "0x4")]
		[DebuggerHidden]
		[Token(Token = "0x6000A36")]
		private override void System.IDisposable.Dispose() { }

	}

	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40007D1")]
	private bool _isQuitting; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40007D2")]
	public GameObject connectionError; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x40007D3")]
	public GameObject question; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x40007D4")]
	public Button yes; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x40007D5")]
	public Image video; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x40007D6")]
	public Button no; //Field offset: 0x48

	[Address(RVA = "0xE746CC", Offset = "0xE746CC", Length = "0x8")]
	[Token(Token = "0x6000A2E")]
	public ExtraLifeMenu() { }

	[Address(RVA = "0xE73EF8", Offset = "0xE73EF8", Length = "0x20")]
	[Token(Token = "0x6000A2A")]
	private void OnAddExtraLife() { }

	[Address(RVA = "0xE745A4", Offset = "0xE745A4", Length = "0x58")]
	[IteratorStateMachine(typeof(<OnAddExtraLifeCoroutine>d__13))]
	[Token(Token = "0x6000A2B")]
	private IEnumerator OnAddExtraLifeCoroutine() { }

	[Address(RVA = "0xE74124", Offset = "0xE74124", Length = "0xC")]
	[Token(Token = "0x6000A27")]
	private void OnApplicationQuit() { }

	[Address(RVA = "0xE74624", Offset = "0xE74624", Length = "0x20")]
	[Token(Token = "0x6000A2C")]
	private void OnConnectionError() { }

	[Address(RVA = "0xE743B4", Offset = "0xE743B4", Length = "0x1F0")]
	[Token(Token = "0x6000A29")]
	private void OnDisable() { }

	[Address(RVA = "0xE74130", Offset = "0xE74130", Length = "0x284")]
	[Token(Token = "0x6000A28")]
	private void OnEnable() { }

	[Address(RVA = "0xE73F18", Offset = "0xE73F18", Length = "0x20C")]
	[Token(Token = "0x6000A26")]
	private void OnNoClick() { }

	[Address(RVA = "0xE73DB0", Offset = "0xE73DB0", Length = "0x148")]
	[Token(Token = "0x6000A25")]
	private void OnYesClick() { }

	[Address(RVA = "0xE74644", Offset = "0xE74644", Length = "0x60")]
	[IteratorStateMachine(typeof(<ShowError>d__15))]
	[Token(Token = "0x6000A2D")]
	private IEnumerator ShowError() { }

	[Address(RVA = "0xE73CC8", Offset = "0xE73CC8", Length = "0xE8")]
	[Token(Token = "0x6000A24")]
	private void Start() { }

}

