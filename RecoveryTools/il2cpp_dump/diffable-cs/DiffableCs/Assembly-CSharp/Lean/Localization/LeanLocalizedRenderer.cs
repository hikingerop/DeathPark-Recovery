namespace Lean.Localization;

[AddComponentMenu("Lean/Localization/Lean Localized Renderer")]
[DisallowMultipleComponent]
[ExecuteInEditMode]
[HelpURL("http://carloswilkes.github.io/Documentation/LeanLocalization#LeanLocalizedRenderer")]
[RequireComponent(typeof(Renderer))]
[Token(Token = "0x200028A")]
public class LeanLocalizedRenderer : LeanLocalizedBehaviour
{
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000A94")]
	[Tooltip("If PhraseName couldn't be found, this material will be used")]
	public Material FallbackMaterial; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000A95")]
	[Tooltip("The material index you want to replace.")]
	public int Index; //Field offset: 0x38

	[Address(RVA = "0xE94BC0", Offset = "0xE94BC0", Length = "0x8")]
	[Token(Token = "0x6000E01")]
	public LeanLocalizedRenderer() { }

	[Address(RVA = "0xE94AF4", Offset = "0xE94AF4", Length = "0xCC")]
	[Token(Token = "0x6000E00")]
	protected override void Awake() { }

	[Address(RVA = "0xE94980", Offset = "0xE94980", Length = "0x174")]
	[Token(Token = "0x6000DFF")]
	public virtual void UpdateTranslation(LeanTranslation translation) { }

}

