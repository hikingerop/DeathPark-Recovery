namespace Lean.Localization;

[AddComponentMenu("Lean/Localization/Lean Localized Image")]
[DisallowMultipleComponent]
[ExecuteInEditMode]
[HelpURL("http://carloswilkes.github.io/Documentation/LeanLocalization#LeanLocalizedImage")]
[RequireComponent(typeof(Image))]
[Token(Token = "0x2000289")]
public class LeanLocalizedImage : LeanLocalizedBehaviour
{
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000A93")]
	[Tooltip("If PhraseName couldn't be found, this sprite will be used")]
	public Sprite FallbackSprite; //Field offset: 0x30

	[Address(RVA = "0xE94978", Offset = "0xE94978", Length = "0x8")]
	[Token(Token = "0x6000DFE")]
	public LeanLocalizedImage() { }

	[Address(RVA = "0xE948D0", Offset = "0xE948D0", Length = "0xA8")]
	[Token(Token = "0x6000DFD")]
	protected override void Awake() { }

	[Address(RVA = "0xE94828", Offset = "0xE94828", Length = "0xA8")]
	[Token(Token = "0x6000DFC")]
	public virtual void UpdateTranslation(LeanTranslation translation) { }

}

