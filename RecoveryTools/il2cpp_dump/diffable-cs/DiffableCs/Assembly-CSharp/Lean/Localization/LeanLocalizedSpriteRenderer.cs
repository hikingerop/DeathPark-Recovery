namespace Lean.Localization;

[AddComponentMenu("Lean/Localization/Lean Localized SpriteRenderer")]
[DisallowMultipleComponent]
[ExecuteInEditMode]
[HelpURL("http://carloswilkes.github.io/Documentation/LeanLocalization#LeanLocalizedSpriteRenderer")]
[RequireComponent(typeof(SpriteRenderer))]
[Token(Token = "0x200028B")]
public class LeanLocalizedSpriteRenderer : LeanLocalizedBehaviour
{
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000A96")]
	[Tooltip("If PhraseName couldn't be found, this sprite will be used")]
	public Sprite FallbackSprite; //Field offset: 0x30

	[Address(RVA = "0xE94D1C", Offset = "0xE94D1C", Length = "0x8")]
	[Token(Token = "0x6000E04")]
	public LeanLocalizedSpriteRenderer() { }

	[Address(RVA = "0xE94C70", Offset = "0xE94C70", Length = "0xAC")]
	[Token(Token = "0x6000E03")]
	protected override void Awake() { }

	[Address(RVA = "0xE94BC8", Offset = "0xE94BC8", Length = "0xA8")]
	[Token(Token = "0x6000E02")]
	public virtual void UpdateTranslation(LeanTranslation translation) { }

}

