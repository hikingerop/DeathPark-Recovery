namespace UnityEngine.ProBuilder;

[Token(Token = "0x200003F")]
internal sealed class PreferenceDictionary : ScriptableObject, ISerializationCallbackReceiver, IHasDefault
{
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40000D9")]
	private Dictionary<String, Boolean> m_Bool; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40000DA")]
	private Dictionary<String, Int32> m_Int; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40000DB")]
	private Dictionary<String, Single> m_Float; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x40000DC")]
	private Dictionary<String, String> m_String; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x40000DD")]
	private Dictionary<String, Color> m_Color; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x40000DE")]
	private Dictionary<String, Material> m_Material; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[SerializeField]
	[Token(Token = "0x40000DF")]
	private List<String> m_Bool_keys; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[SerializeField]
	[Token(Token = "0x40000E0")]
	private List<String> m_Int_keys; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[SerializeField]
	[Token(Token = "0x40000E1")]
	private List<String> m_Float_keys; //Field offset: 0x58
	[FieldOffset(Offset = "0x60")]
	[SerializeField]
	[Token(Token = "0x40000E2")]
	private List<String> m_String_keys; //Field offset: 0x60
	[FieldOffset(Offset = "0x68")]
	[SerializeField]
	[Token(Token = "0x40000E3")]
	private List<String> m_Color_keys; //Field offset: 0x68
	[FieldOffset(Offset = "0x70")]
	[SerializeField]
	[Token(Token = "0x40000E4")]
	private List<String> m_Material_keys; //Field offset: 0x70
	[FieldOffset(Offset = "0x78")]
	[SerializeField]
	[Token(Token = "0x40000E5")]
	private List<Boolean> m_Bool_values; //Field offset: 0x78
	[FieldOffset(Offset = "0x80")]
	[SerializeField]
	[Token(Token = "0x40000E6")]
	private List<Int32> m_Int_values; //Field offset: 0x80
	[FieldOffset(Offset = "0x88")]
	[SerializeField]
	[Token(Token = "0x40000E7")]
	private List<Single> m_Float_values; //Field offset: 0x88
	[FieldOffset(Offset = "0x90")]
	[SerializeField]
	[Token(Token = "0x40000E8")]
	private List<String> m_String_values; //Field offset: 0x90
	[FieldOffset(Offset = "0x98")]
	[SerializeField]
	[Token(Token = "0x40000E9")]
	private List<Color> m_Color_values; //Field offset: 0x98
	[FieldOffset(Offset = "0xA0")]
	[SerializeField]
	[Token(Token = "0x40000EA")]
	private List<Material> m_Material_values; //Field offset: 0xA0

	[Address(RVA = "0x180E4C4", Offset = "0x180E4C4", Length = "0x1D4")]
	[Token(Token = "0x6000223")]
	public PreferenceDictionary() { }

	[Address(RVA = "0x180E3E4", Offset = "0x180E3E4", Length = "0xE0")]
	[Token(Token = "0x6000222")]
	public void Clear() { }

	[Address(RVA = "0x180DBAC", Offset = "0x180DBAC", Length = "0x234")]
	[Token(Token = "0x600020D")]
	public void DeleteKey(string key) { }

	[Address(RVA = "0xF47E00", Offset = "0xF47E00", Length = "0x580")]
	[Token(Token = "0x600020E")]
	public T Get(string key, T fallback = null) { }

	[Address(RVA = "0x180DDE0", Offset = "0x180DDE0", Length = "0x88")]
	[Token(Token = "0x6000210")]
	public bool GetBool(string key, bool fallback = false) { }

	[Address(RVA = "0x180E3B4", Offset = "0x180E3B4", Length = "0x8")]
	[Token(Token = "0x600021C")]
	public Dictionary<String, Boolean> GetBoolDictionary() { }

	[Address(RVA = "0x180DFDC", Offset = "0x180DFDC", Length = "0xA8")]
	[Token(Token = "0x6000214")]
	public Color GetColor(string key, Color fallback = null) { }

	[Address(RVA = "0x180E3D4", Offset = "0x180E3D4", Length = "0x8")]
	[Token(Token = "0x6000220")]
	public Dictionary<String, Color> GetColorDictionary() { }

	[Address(RVA = "0x180DEE4", Offset = "0x180DEE4", Length = "0x7C")]
	[Token(Token = "0x6000212")]
	public float GetFloat(string key, float fallback = 0) { }

	[Address(RVA = "0x180E3C4", Offset = "0x180E3C4", Length = "0x8")]
	[Token(Token = "0x600021E")]
	public Dictionary<String, Single> GetFloatDictionary() { }

	[Address(RVA = "0x180DE68", Offset = "0x180DE68", Length = "0x7C")]
	[Token(Token = "0x6000211")]
	public int GetInt(string key, int fallback = 0) { }

	[Address(RVA = "0x180E3BC", Offset = "0x180E3BC", Length = "0x8")]
	[Token(Token = "0x600021D")]
	public Dictionary<String, Int32> GetIntDictionary() { }

	[Address(RVA = "0x180E084", Offset = "0x180E084", Length = "0x7C")]
	[Token(Token = "0x6000215")]
	public Material GetMaterial(string key, Material fallback = null) { }

	[Address(RVA = "0x180E3DC", Offset = "0x180E3DC", Length = "0x8")]
	[Token(Token = "0x6000221")]
	public Dictionary<String, Material> GetMaterialDictionary() { }

	[Address(RVA = "0x180DF60", Offset = "0x180DF60", Length = "0x7C")]
	[Token(Token = "0x6000213")]
	public string GetString(string key, string fallback = null) { }

	[Address(RVA = "0x180E3CC", Offset = "0x180E3CC", Length = "0x8")]
	[Token(Token = "0x600021F")]
	public Dictionary<String, String> GetStringDictionary() { }

	[Address(RVA = "0xF48380", Offset = "0xF48380", Length = "0x340")]
	[Token(Token = "0x600020C")]
	public bool HasKey(string key) { }

	[Address(RVA = "0x180DA68", Offset = "0x180DA68", Length = "0x144")]
	[Token(Token = "0x600020B")]
	public bool HasKey(string key) { }

	[Address(RVA = "0x180D554", Offset = "0x180D554", Length = "0x410")]
	[Token(Token = "0x6000209")]
	public override void OnAfterDeserialize() { }

	[Address(RVA = "0x180D240", Offset = "0x180D240", Length = "0x314")]
	[Token(Token = "0x6000208")]
	public override void OnBeforeSerialize() { }

	[Address(RVA = "0xF486C0", Offset = "0xF486C0", Length = "0x4FC")]
	[Token(Token = "0x600020F")]
	public void Set(string key, T value) { }

	[Address(RVA = "0x180E100", Offset = "0x180E100", Length = "0x74")]
	[Token(Token = "0x6000216")]
	public void SetBool(string key, bool value) { }

	[Address(RVA = "0x180E2BC", Offset = "0x180E2BC", Length = "0x90")]
	[Token(Token = "0x600021A")]
	public void SetColor(string key, Color value) { }

	[Address(RVA = "0x180D964", Offset = "0x180D964", Length = "0x104")]
	[Token(Token = "0x600020A")]
	public override void SetDefaultValues() { }

	[Address(RVA = "0x180E1E4", Offset = "0x180E1E4", Length = "0x70")]
	[Token(Token = "0x6000218")]
	public void SetFloat(string key, float value) { }

	[Address(RVA = "0x180E174", Offset = "0x180E174", Length = "0x70")]
	[Token(Token = "0x6000217")]
	public void SetInt(string key, int value) { }

	[Address(RVA = "0x180E34C", Offset = "0x180E34C", Length = "0x68")]
	[Token(Token = "0x600021B")]
	public void SetMaterial(string key, Material value) { }

	[Address(RVA = "0x180E254", Offset = "0x180E254", Length = "0x68")]
	[Token(Token = "0x6000219")]
	public void SetString(string key, string value) { }

}

