namespace Lean.Localization;

[AddComponentMenu("Lean/Localization/Lean Localized TextFont")]
[DisallowMultipleComponent]
[ExecuteInEditMode]
[HelpURL("http://carloswilkes.github.io/Documentation/LeanLocalization#LeanLocalizedTextFont")]
[RequireComponent(typeof(Text))]
[Token(Token = "0x200028D")]
public class LeanLocalizedTextFont : LeanLocalizedBehaviour
{
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000A98")]
	[Tooltip("If PhraseName couldn't be found, this font will be used")]
	public Font FallbackFont; //Field offset: 0x30

	[Address(RVA = "0xE95050", Offset = "0xE95050", Length = "0x8")]
	[Token(Token = "0x6000E0A")]
	public LeanLocalizedTextFont() { }

	[Address(RVA = "0xE94FA4", Offset = "0xE94FA4", Length = "0xAC")]
	[Token(Token = "0x6000E09")]
	protected override void Awake() { }

	[Address(RVA = "0xE94EFC", Offset = "0xE94EFC", Length = "0xA8")]
	[Token(Token = "0x6000E08")]
	public virtual void UpdateTranslation(LeanTranslation translation) { }

}

