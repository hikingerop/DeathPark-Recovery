namespace Lean.Localization;

[AddComponentMenu("Lean/Localization/Lean Localized AudioSource")]
[DisallowMultipleComponent]
[ExecuteInEditMode]
[HelpURL("http://carloswilkes.github.io/Documentation/LeanLocalization#LeanLocalizedAudioSource")]
[RequireComponent(typeof(AudioSource))]
[Token(Token = "0x2000288")]
public class LeanLocalizedAudioSource : LeanLocalizedBehaviour
{
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000A92")]
	[Tooltip("If PhraseName couldn't be found, this clip will be used")]
	public AudioClip FallbackAudioClip; //Field offset: 0x30

	[Address(RVA = "0xE94820", Offset = "0xE94820", Length = "0x8")]
	[Token(Token = "0x6000DFB")]
	public LeanLocalizedAudioSource() { }

	[Address(RVA = "0xE94774", Offset = "0xE94774", Length = "0xAC")]
	[Token(Token = "0x6000DFA")]
	protected override void Awake() { }

	[Address(RVA = "0xE946CC", Offset = "0xE946CC", Length = "0xA8")]
	[Token(Token = "0x6000DF9")]
	public virtual void UpdateTranslation(LeanTranslation translation) { }

}

