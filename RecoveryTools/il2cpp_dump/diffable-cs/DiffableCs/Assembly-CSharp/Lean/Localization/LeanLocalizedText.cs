namespace Lean.Localization;

[AddComponentMenu("Lean/Localization/Lean Localized Text")]
[DisallowMultipleComponent]
[ExecuteInEditMode]
[HelpURL("http://carloswilkes.github.io/Documentation/LeanLocalization#LeanLocalizedText")]
[RequireComponent(typeof(Text))]
[Token(Token = "0x200028C")]
public class LeanLocalizedText : LeanLocalizedBehaviour
{
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000A97")]
	[Tooltip("If PhraseName couldn't be found, this text will be used")]
	public string FallbackText; //Field offset: 0x30

	[Address(RVA = "0xE94EF4", Offset = "0xE94EF4", Length = "0x8")]
	[Token(Token = "0x6000E07")]
	public LeanLocalizedText() { }

	[Address(RVA = "0xE94E74", Offset = "0xE94E74", Length = "0x80")]
	[Token(Token = "0x6000E06")]
	protected override void Awake() { }

	[Address(RVA = "0xE94D24", Offset = "0xE94D24", Length = "0x150")]
	[Token(Token = "0x6000E05")]
	public virtual void UpdateTranslation(LeanTranslation translation) { }

}

