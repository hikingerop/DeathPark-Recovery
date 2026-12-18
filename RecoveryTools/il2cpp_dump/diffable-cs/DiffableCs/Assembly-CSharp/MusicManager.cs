//Type is in global namespace

[Token(Token = "0x20001D7")]
public class MusicManager : MonoBehaviour
{
	[CompilerGenerated]
	[Token(Token = "0x20001D8")]
	private sealed class <>c__DisplayClass11_0
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000773")]
		public string name; //Field offset: 0x10

		[Address(RVA = "0xE6974C", Offset = "0xE6974C", Length = "0x8")]
		[Token(Token = "0x600094A")]
		public <>c__DisplayClass11_0() { }

		[Address(RVA = "0xE69754", Offset = "0xE69754", Length = "0x2C")]
		[Token(Token = "0x600094B")]
		internal bool <PlayPauseMenu>b__0(Sound x) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x20001D9")]
	private sealed class <>c__DisplayClass7_0
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000774")]
		public string name; //Field offset: 0x10

		[Address(RVA = "0xE69780", Offset = "0xE69780", Length = "0x8")]
		[Token(Token = "0x600094C")]
		public <>c__DisplayClass7_0() { }

		[Address(RVA = "0xE69788", Offset = "0xE69788", Length = "0x2C")]
		[Token(Token = "0x600094D")]
		internal bool <Play>b__0(Sound x) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x20001DA")]
	private sealed class <PlayAfterCurrentStop>d__9 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000775")]
		private int <>1__state; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000776")]
		private object <>2__current; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000777")]
		public MusicManager <>4__this; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000778")]
		private AudioSource <source>5__2; //Field offset: 0x28

		[Token(Token = "0x1700017B")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[Address(RVA = "0xE698CC", Offset = "0xE698CC", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x6000951")]
			private get { } //Length: 8
		}

		[Token(Token = "0x1700017C")]
		private override object System.Collections.IEnumerator.Current
		{
			[Address(RVA = "0xE6990C", Offset = "0xE6990C", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x6000953")]
			private get { } //Length: 8
		}

		[Address(RVA = "0xE697B4", Offset = "0xE697B4", Length = "0x28")]
		[DebuggerHidden]
		[Token(Token = "0x600094E")]
		public <PlayAfterCurrentStop>d__9(int <>1__state) { }

		[Address(RVA = "0xE697E0", Offset = "0xE697E0", Length = "0xEC")]
		[Token(Token = "0x6000950")]
		private override bool MoveNext() { }

		[Address(RVA = "0xE698CC", Offset = "0xE698CC", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x6000951")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[Address(RVA = "0xE6990C", Offset = "0xE6990C", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x6000953")]
		private override object System.Collections.IEnumerator.get_Current() { }

		[Address(RVA = "0xE698D4", Offset = "0xE698D4", Length = "0x38")]
		[DebuggerHidden]
		[Token(Token = "0x6000952")]
		private override void System.Collections.IEnumerator.Reset() { }

		[Address(RVA = "0xE697DC", Offset = "0xE697DC", Length = "0x4")]
		[DebuggerHidden]
		[Token(Token = "0x600094F")]
		private override void System.IDisposable.Dispose() { }

	}

	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400076D")]
	private AudioSource _audioSource; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x400076E")]
	private AudioSource _audioSourcePause; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x400076F")]
	private bool _waitLoopStop; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000770")]
	private string _nextTrack; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000771")]
	public AudioMixer audioMixer; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x4000772")]
	public Sound[] tracks; //Field offset: 0x48

	[Address(RVA = "0xE69654", Offset = "0xE69654", Length = "0xF8")]
	[Token(Token = "0x6000949")]
	public MusicManager() { }

	[Address(RVA = "0xE69140", Offset = "0xE69140", Length = "0x14C")]
	[Token(Token = "0x6000948")]
	private void FillAudioSourceByTrack(AudioSource audioSource, Sound track) { }

	[Address(RVA = "0xE5C15C", Offset = "0xE5C15C", Length = "0x1C4")]
	[Token(Token = "0x6000940")]
	public void Play(string name, bool ignoreListenerPause = false) { }

	[Address(RVA = "0xE692BC", Offset = "0xE692BC", Length = "0x68")]
	[IteratorStateMachine(typeof(<PlayAfterCurrentStop>d__9))]
	[Token(Token = "0x6000942")]
	private IEnumerator PlayAfterCurrentStop() { }

	[Address(RVA = "0xE6928C", Offset = "0xE6928C", Length = "0x30")]
	[Token(Token = "0x6000941")]
	public void PlayNextTrack(string name) { }

	[Address(RVA = "0xE69324", Offset = "0xE69324", Length = "0x214")]
	[Token(Token = "0x6000944")]
	public void PlayPauseMenu(string name) { }

	[Address(RVA = "0xE69074", Offset = "0xE69074", Length = "0xCC")]
	[Token(Token = "0x600093F")]
	private void Start() { }

	[Address(RVA = "0xE69538", Offset = "0xE69538", Length = "0x68")]
	[Token(Token = "0x6000945")]
	public void StopPauseMenu() { }

	[Address(RVA = "0xE668E4", Offset = "0xE668E4", Length = "0x18")]
	[Token(Token = "0x6000943")]
	public void StopPlaying() { }

	[Address(RVA = "0xE695F8", Offset = "0xE695F8", Length = "0x5C")]
	[Token(Token = "0x6000947")]
	public void TurnOffMusic() { }

	[Address(RVA = "0xE695A0", Offset = "0xE695A0", Length = "0x58")]
	[Token(Token = "0x6000946")]
	public void TurnOnMusic() { }

}

