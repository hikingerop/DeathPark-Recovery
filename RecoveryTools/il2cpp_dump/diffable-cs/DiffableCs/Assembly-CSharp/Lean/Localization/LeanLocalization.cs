namespace Lean.Localization;

[AddComponentMenu("Lean/Localization/Lean Localization")]
[ExecuteInEditMode]
[HelpURL("http://carloswilkes.github.io/Documentation/LeanLocalization#LeanLocalization")]
[Token(Token = "0x2000295")]
public class LeanLocalization : MonoBehaviour
{
	[Token(Token = "0x2000296")]
	internal enum DetectType
	{
		None = 0,
		SystemLanguage = 1,
		CurrentCulture = 2,
		CurrentUICulture = 3,
	}

	[Token(Token = "0x4000AA9")]
	public const string HelpUrlPrefix = "http://carloswilkes.github.io/Documentation/LeanLocalization#"; //Field offset: 0x0
	[Token(Token = "0x4000AAA")]
	public const string ComponentPathPrefix = "Lean/Localization/Lean "; //Field offset: 0x0
	[Token(Token = "0x4000AAB")]
	public static List<LeanLocalization> Instances; //Field offset: 0x0
	[Token(Token = "0x4000AAC")]
	public static Dictionary<String, LeanToken> CurrentTokens; //Field offset: 0x8
	[Token(Token = "0x4000AAD")]
	public static Dictionary<String, LeanLanguage> CurrentLanguages; //Field offset: 0x10
	[Token(Token = "0x4000AAE")]
	public static Dictionary<String, LeanTranslation> CurrentTranslations; //Field offset: 0x18
	[Token(Token = "0x4000AB4")]
	public static Action OnLocalizationChanged; //Field offset: 0x20
	[Token(Token = "0x4000AB5")]
	private static string currentLanguage; //Field offset: 0x28
	[Token(Token = "0x4000AB6")]
	private static bool pendingUpdates; //Field offset: 0x30
	[Token(Token = "0x4000AB7")]
	private static Dictionary<String, LeanTranslation> tempTranslations; //Field offset: 0x38
	[FieldOffset(Offset = "0x20")]
	[LeanLanguageName]
	[Token(Token = "0x4000AAF")]
	public string DefaultLanguage; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000AB0")]
	public DetectType DetectLanguage; //Field offset: 0x28
	[FieldOffset(Offset = "0x2C")]
	[Token(Token = "0x4000AB1")]
	public bool SaveLanguage; //Field offset: 0x2C
	[FieldOffset(Offset = "0x30")]
	[SerializeField]
	[Token(Token = "0x4000AB2")]
	private List<LeanLanguage> languages; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[SerializeField]
	[Token(Token = "0x4000AB3")]
	private List<LeanPrefab> prefabs; //Field offset: 0x38

	[Token(Token = "0x170002AD")]
	public static string CurrentLanguage
	{
		[Address(RVA = "0xE96550", Offset = "0xE96550", Length = "0x58")]
		[Token(Token = "0x6000E22")]
		 get { } //Length: 88
		[Address(RVA = "0xE95F64", Offset = "0xE95F64", Length = "0xF0")]
		[Token(Token = "0x6000E21")]
		 set { } //Length: 240
	}

	[Token(Token = "0x170002AC")]
	public static bool CurrentSaveLanguage
	{
		[Address(RVA = "0xE95E7C", Offset = "0xE95E7C", Length = "0xE8")]
		[Token(Token = "0x6000E20")]
		 get { } //Length: 232
	}

	[Token(Token = "0x170002AA")]
	public List<LeanLanguage> Languages
	{
		[Address(RVA = "0xE95D8C", Offset = "0xE95D8C", Length = "0x78")]
		[Token(Token = "0x6000E1E")]
		 get { } //Length: 120
	}

	[Token(Token = "0x170002AB")]
	public List<LeanPrefab> Prefabs
	{
		[Address(RVA = "0xE95E04", Offset = "0xE95E04", Length = "0x78")]
		[Token(Token = "0x6000E1F")]
		 get { } //Length: 120
	}

	[Address(RVA = "0xE980C0", Offset = "0xE980C0", Length = "0x19C")]
	[Token(Token = "0x6000E3D")]
	private static LeanLocalization() { }

	[Address(RVA = "0xE980AC", Offset = "0xE980AC", Length = "0x14")]
	[Token(Token = "0x6000E3C")]
	public LeanLocalization() { }

	[Address(RVA = "0xE96B6C", Offset = "0xE96B6C", Length = "0x1B8")]
	[Token(Token = "0x6000E2A")]
	public LeanLanguage AddLanguage(string languageName, String[] cultures) { }

	[Address(RVA = "0xE97468", Offset = "0xE97468", Length = "0xDC")]
	[Token(Token = "0x6000E30")]
	public LeanPhrase AddPhrase(string name) { }

	[Address(RVA = "0xE97330", Offset = "0xE97330", Length = "0x138")]
	[Token(Token = "0x6000E2F")]
	public static LeanPhrase AddPhraseToFirst(string name) { }

	[Address(RVA = "0xE96A24", Offset = "0xE96A24", Length = "0x140")]
	[Token(Token = "0x6000E29")]
	public void AddPrefab(object root) { }

	[Address(RVA = "0xE96E5C", Offset = "0xE96E5C", Length = "0xDC")]
	[Token(Token = "0x6000E2C")]
	public LeanToken AddToken(string name) { }

	[Address(RVA = "0xE96D24", Offset = "0xE96D24", Length = "0x138")]
	[Token(Token = "0x6000E2B")]
	public static LeanToken AddTokenToFirst(string name) { }

	[Address(RVA = "0xE967CC", Offset = "0xE967CC", Length = "0x44")]
	[ContextMenu("Clear Save")]
	[Token(Token = "0x6000E24")]
	public void ClearSave() { }

	[Address(RVA = "0xE97ABC", Offset = "0xE97ABC", Length = "0x5C")]
	[Token(Token = "0x6000E35")]
	public static void DelayUpdateTranslations() { }

	[Address(RVA = "0xE97F50", Offset = "0xE97F50", Length = "0x15C")]
	[Token(Token = "0x6000E3B")]
	private string FindLanguageName(string alias) { }

	[Address(RVA = "0xE96550", Offset = "0xE96550", Length = "0x58")]
	[Token(Token = "0x6000E22")]
	public static string get_CurrentLanguage() { }

	[Address(RVA = "0xE95E7C", Offset = "0xE95E7C", Length = "0xE8")]
	[Token(Token = "0x6000E20")]
	public static bool get_CurrentSaveLanguage() { }

	[Address(RVA = "0xE95D8C", Offset = "0xE95D8C", Length = "0x78")]
	[Token(Token = "0x6000E1E")]
	public List<LeanLanguage> get_Languages() { }

	[Address(RVA = "0xE95E04", Offset = "0xE95E04", Length = "0x78")]
	[Token(Token = "0x6000E1F")]
	public List<LeanPrefab> get_Prefabs() { }

	[Address(RVA = "0xE97274", Offset = "0xE97274", Length = "0xBC")]
	[Token(Token = "0x6000E2E")]
	public static string GetToken(string name, string defaultValue = null) { }

	[Address(RVA = "0xE97544", Offset = "0xE97544", Length = "0xA8")]
	[Token(Token = "0x6000E31")]
	public static LeanTranslation GetTranslation(string name) { }

	[Address(RVA = "0xF2DA48", Offset = "0xF2DA48", Length = "0x144")]
	[Token(Token = "0x6000E33")]
	public static T GetTranslationObject(string name, T fallback = null) { }

	[Address(RVA = "0xE975EC", Offset = "0xE975EC", Length = "0xD8")]
	[Token(Token = "0x6000E32")]
	public static string GetTranslationText(string name, string fallback = null) { }

	[Address(RVA = "0xE96940", Offset = "0xE96940", Length = "0x18")]
	[Token(Token = "0x6000E27")]
	public bool LanguageExists(string languageName) { }

	[Address(RVA = "0xE97DE0", Offset = "0xE97DE0", Length = "0x84")]
	[Token(Token = "0x6000E37")]
	protected override void OnDisable() { }

	[Address(RVA = "0xE97B18", Offset = "0xE97B18", Length = "0x8C")]
	[Token(Token = "0x6000E36")]
	protected override void OnEnable() { }

	[Address(RVA = "0xE97764", Offset = "0xE97764", Length = "0x358")]
	[Token(Token = "0x6000E39")]
	private void RegisterAndBuild() { }

	[Address(RVA = "0xE965A8", Offset = "0xE965A8", Length = "0x19C")]
	[Token(Token = "0x6000E23")]
	public static LeanTranslation RegisterTranslation(string name) { }

	[Address(RVA = "0xE95F64", Offset = "0xE95F64", Length = "0xF0")]
	[Token(Token = "0x6000E21")]
	public static void set_CurrentLanguage(string value) { }

	[Address(RVA = "0xE96864", Offset = "0xE96864", Length = "0xDC")]
	[Token(Token = "0x6000E26")]
	public void SetCurrentLanguage(int newLanguageIndex) { }

	[Address(RVA = "0xE96810", Offset = "0xE96810", Length = "0x54")]
	[Token(Token = "0x6000E25")]
	public void SetCurrentLanguage(string newLanguage) { }

	[Address(RVA = "0xE96F38", Offset = "0xE96F38", Length = "0xE8")]
	[Token(Token = "0x6000E2D")]
	public static void SetToken(string name, string value, bool allowCreation = true) { }

	[Address(RVA = "0xE96958", Offset = "0xE96958", Length = "0xCC")]
	[Token(Token = "0x6000E28")]
	public bool TryGetLanguage(string languageName, ref LeanLanguage language) { }

	[Address(RVA = "0xE97E64", Offset = "0xE97E64", Length = "0x74")]
	[Token(Token = "0x6000E38")]
	protected override void Update() { }

	[Address(RVA = "0xE97BA4", Offset = "0xE97BA4", Length = "0x23C")]
	[Token(Token = "0x6000E3A")]
	private void UpdateCurrentLanguage() { }

	[Address(RVA = "0xE96054", Offset = "0xE96054", Length = "0x4FC")]
	[Token(Token = "0x6000E34")]
	public static void UpdateTranslations() { }

}

