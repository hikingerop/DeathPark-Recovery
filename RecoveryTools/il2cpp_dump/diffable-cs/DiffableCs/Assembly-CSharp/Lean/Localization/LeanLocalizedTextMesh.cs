namespace Lean.Localization;

[AddComponentMenu("Lean/Localization/Lean Localized TextMesh")]
[DisallowMultipleComponent]
[ExecuteInEditMode]
[RequireComponent(typeof(TextMesh))]
[Token(Token = "0x200028E")]
public class LeanLocalizedTextMesh : LeanLocalizedBehaviour
{
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000A99")]
	[Tooltip("If PhraseName couldn't be found, this text will be used")]
	public string FallbackText; //Field offset: 0x30

	[Address(RVA = "0xE95208", Offset = "0xE95208", Length = "0x8")]
	[Token(Token = "0x6000E0D")]
	public LeanLocalizedTextMesh() { }

	[Address(RVA = "0xE95190", Offset = "0xE95190", Length = "0x78")]
	[Token(Token = "0x6000E0C")]
	protected override void Awake() { }

	[Address(RVA = "0xE95058", Offset = "0xE95058", Length = "0x138")]
	[Token(Token = "0x6000E0B")]
	public virtual void UpdateTranslation(LeanTranslation translation) { }

}

