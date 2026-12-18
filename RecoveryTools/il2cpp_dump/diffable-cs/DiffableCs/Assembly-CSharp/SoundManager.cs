//Type is in global namespace

[Token(Token = "0x20001E5")]
public class SoundManager : MonoBehaviour
{
	[CompilerGenerated]
	[Token(Token = "0x20001E6")]
	private sealed class <>c__DisplayClass4_0
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40007AC")]
		public string name; //Field offset: 0x10

		[Address(RVA = "0xE7104C", Offset = "0xE7104C", Length = "0x8")]
		[Token(Token = "0x60009F2")]
		public <>c__DisplayClass4_0() { }

		[Address(RVA = "0xE712CC", Offset = "0xE712CC", Length = "0x2C")]
		[Token(Token = "0x60009F3")]
		internal bool <Play>b__0(Sound x) { }

	}

	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40007A9")]
	private AudioSource _audioSource; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40007AA")]
	public AudioMixer audioMixer; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x40007AB")]
	public Sound[] tracks; //Field offset: 0x30

	[Address(RVA = "0xE712C4", Offset = "0xE712C4", Length = "0x8")]
	[Token(Token = "0x60009F1")]
	public SoundManager() { }

	[Address(RVA = "0xE71054", Offset = "0xE71054", Length = "0x14C")]
	[Token(Token = "0x60009F0")]
	private void FillAudioSourceByTrack(AudioSource audioSource, Sound track) { }

	[Address(RVA = "0xE70E88", Offset = "0xE70E88", Length = "0x1C4")]
	[Token(Token = "0x60009EC")]
	public void Play(string name) { }

	[Address(RVA = "0xE70DBC", Offset = "0xE70DBC", Length = "0xCC")]
	[Token(Token = "0x60009EB")]
	private void Start() { }

	[Address(RVA = "0xE711A0", Offset = "0xE711A0", Length = "0x6C")]
	[Token(Token = "0x60009ED")]
	public void StopPlaying() { }

	[Address(RVA = "0xE71268", Offset = "0xE71268", Length = "0x5C")]
	[Token(Token = "0x60009EF")]
	public void TurnOffSound() { }

	[Address(RVA = "0xE7120C", Offset = "0xE7120C", Length = "0x5C")]
	[Token(Token = "0x60009EE")]
	public void TurnOnSound() { }

}

