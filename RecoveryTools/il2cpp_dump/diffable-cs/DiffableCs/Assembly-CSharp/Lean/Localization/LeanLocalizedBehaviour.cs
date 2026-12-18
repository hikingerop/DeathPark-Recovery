namespace Lean.Localization;

[Token(Token = "0x2000297")]
public abstract class LeanLocalizedBehaviour : MonoBehaviour
{
	[FieldOffset(Offset = "0x20")]
	[FormerlySerializedAs("phraseName")]
	[FormerlySerializedAs("translationTitle")]
	[LeanTranslationName]
	[SerializeField]
	[Token(Token = "0x4000ABD")]
	[Tooltip("The name of the phrase we want to use for this localized component")]
	private string translationName; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000ABE")]
	private HashSet<LeanToken> tokens; //Field offset: 0x28

	[Token(Token = "0x170002AE")]
	public string TranslationName
	{
		[Address(RVA = "0xE98308", Offset = "0xE98308", Length = "0x8")]
		[Token(Token = "0x6000E3F")]
		 get { } //Length: 8
		[Address(RVA = "0xE9825C", Offset = "0xE9825C", Length = "0x40")]
		[Token(Token = "0x6000E3E")]
		 set { } //Length: 64
	}

	[Address(RVA = "0xE98888", Offset = "0xE98888", Length = "0x8")]
	[Token(Token = "0x6000E47")]
	protected LeanLocalizedBehaviour() { }

	[Address(RVA = "0xE98308", Offset = "0xE98308", Length = "0x8")]
	[Token(Token = "0x6000E3F")]
	public string get_TranslationName() { }

	[Address(RVA = "0xE98790", Offset = "0xE98790", Length = "0xF8")]
	[Token(Token = "0x6000E46")]
	protected override void OnDisable() { }

	[Address(RVA = "0xE98698", Offset = "0xE98698", Length = "0xF8")]
	[Token(Token = "0x6000E45")]
	protected override void OnEnable() { }

	[Address(RVA = "0xE98310", Offset = "0xE98310", Length = "0xF0")]
	[Token(Token = "0x6000E40")]
	public void Register(LeanToken token) { }

	[Address(RVA = "0xE9825C", Offset = "0xE9825C", Length = "0x40")]
	[Token(Token = "0x6000E3E")]
	public void set_TranslationName(string value) { }

	[Address(RVA = "0xE98400", Offset = "0xE98400", Length = "0x60")]
	[Token(Token = "0x6000E41")]
	public void Unregister(LeanToken token) { }

	[Address(RVA = "0xE98460", Offset = "0xE98460", Length = "0x1D8")]
	[Token(Token = "0x6000E42")]
	public void UnregisterAll() { }

	[Address(RVA = "0xE9829C", Offset = "0xE9829C", Length = "0x6C")]
	[ContextMenu("Update Localization")]
	[Token(Token = "0x6000E44")]
	public void UpdateLocalization() { }

	[Token(Token = "0x6000E43")]
	public abstract void UpdateTranslation(LeanTranslation translation) { }

}

