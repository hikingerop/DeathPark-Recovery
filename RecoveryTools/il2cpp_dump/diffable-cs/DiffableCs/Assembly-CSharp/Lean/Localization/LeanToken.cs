namespace Lean.Localization;

[AddComponentMenu("Lean/Localization/Lean Token")]
[ExecuteInEditMode]
[HelpURL("http://carloswilkes.github.io/Documentation/LeanLocalization#LeanToken")]
[Token(Token = "0x200029E")]
public class LeanToken : LeanSource
{
	[Token(Token = "0x4000AD1")]
	private static HashSet<LeanLocalizedBehaviour> tempBehaviours; //Field offset: 0x0
	[FieldOffset(Offset = "0x28")]
	[SerializeField]
	[Token(Token = "0x4000ACF")]
	private string value; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000AD0")]
	private HashSet<LeanLocalizedBehaviour> behaviours; //Field offset: 0x30

	[Token(Token = "0x170002B2")]
	public string Value
	{
		[Address(RVA = "0xE99684", Offset = "0xE99684", Length = "0x8")]
		[Token(Token = "0x6000E62")]
		 get { } //Length: 8
		[Address(RVA = "0xE97020", Offset = "0xE97020", Length = "0x254")]
		[Token(Token = "0x6000E61")]
		 set { } //Length: 596
	}

	[Address(RVA = "0xE99AE8", Offset = "0xE99AE8", Length = "0x8C")]
	[Token(Token = "0x6000E6C")]
	private static LeanToken() { }

	[Address(RVA = "0xE99A90", Offset = "0xE99A90", Length = "0x58")]
	[Token(Token = "0x6000E6B")]
	public LeanToken() { }

	[Address(RVA = "0xE999C0", Offset = "0xE999C0", Length = "0xB8")]
	[Token(Token = "0x6000E69")]
	public virtual void Compile(string primaryLanguage, string secondaryLanguage) { }

	[Address(RVA = "0xE99684", Offset = "0xE99684", Length = "0x8")]
	[Token(Token = "0x6000E62")]
	public string get_Value() { }

	[Address(RVA = "0xE99A78", Offset = "0xE99A78", Length = "0x18")]
	[Token(Token = "0x6000E6A")]
	protected virtual void OnDisable() { }

	[Address(RVA = "0xE996F8", Offset = "0xE996F8", Length = "0xF0")]
	[Token(Token = "0x6000E66")]
	public void Register(LeanLocalizedBehaviour behaviour) { }

	[Address(RVA = "0xE97020", Offset = "0xE97020", Length = "0x254")]
	[Token(Token = "0x6000E61")]
	public void set_Value(string value) { }

	[Address(RVA = "0xE9968C", Offset = "0xE9968C", Length = "0x34")]
	[Token(Token = "0x6000E63")]
	public void SetValue(float value) { }

	[Address(RVA = "0xE996C0", Offset = "0xE996C0", Length = "0x4")]
	[Token(Token = "0x6000E64")]
	public void SetValue(string value) { }

	[Address(RVA = "0xE996C4", Offset = "0xE996C4", Length = "0x34")]
	[Token(Token = "0x6000E65")]
	public void SetValue(int value) { }

	[Address(RVA = "0xE98638", Offset = "0xE98638", Length = "0x60")]
	[Token(Token = "0x6000E67")]
	public void Unregister(LeanLocalizedBehaviour behaviour) { }

	[Address(RVA = "0xE997E8", Offset = "0xE997E8", Length = "0x1D8")]
	[Token(Token = "0x6000E68")]
	public void UnregisterAll() { }

}

