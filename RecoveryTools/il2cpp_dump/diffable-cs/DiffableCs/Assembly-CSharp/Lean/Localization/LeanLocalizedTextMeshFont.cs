namespace Lean.Localization;

[AddComponentMenu("Lean/Localization/Lean Localized TextMesh Font")]
[DisallowMultipleComponent]
[ExecuteInEditMode]
[RequireComponent(typeof(TextMesh))]
[Token(Token = "0x200028F")]
public class LeanLocalizedTextMeshFont : LeanLocalizedBehaviour
{
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000A9A")]
	[Tooltip("If PhraseName couldn't be found, this font asset will be used")]
	public Font FallbackFont; //Field offset: 0x30

	[Address(RVA = "0xE95364", Offset = "0xE95364", Length = "0x8")]
	[Token(Token = "0x6000E10")]
	public LeanLocalizedTextMeshFont() { }

	[Address(RVA = "0xE952B8", Offset = "0xE952B8", Length = "0xAC")]
	[Token(Token = "0x6000E0F")]
	protected override void Awake() { }

	[Address(RVA = "0xE95210", Offset = "0xE95210", Length = "0xA8")]
	[Token(Token = "0x6000E0E")]
	public virtual void UpdateTranslation(LeanTranslation translation) { }

}

