namespace Lean.Localization;

[Token(Token = "0x200029C")]
public class LeanPrefab
{
	[Token(Token = "0x4000ACC")]
	private static List<LeanSource> tempSources; //Field offset: 0x0
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000AC8")]
	public object Root; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[SerializeField]
	[Token(Token = "0x4000AC9")]
	private List<LeanSource> sources; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000ACA")]
	private int buildingCount; //Field offset: 0x20
	[FieldOffset(Offset = "0x24")]
	[Token(Token = "0x4000ACB")]
	private bool buildingModified; //Field offset: 0x24

	[Token(Token = "0x170002B1")]
	public List<LeanSource> Sources
	{
		[Address(RVA = "0xE97ED8", Offset = "0xE97ED8", Length = "0x78")]
		[Token(Token = "0x6000E55")]
		 get { } //Length: 120
	}

	[Address(RVA = "0xE99414", Offset = "0xE99414", Length = "0x8C")]
	[Token(Token = "0x6000E5B")]
	private static LeanPrefab() { }

	[Address(RVA = "0xE96B64", Offset = "0xE96B64", Length = "0x8")]
	[Token(Token = "0x6000E5A")]
	public LeanPrefab() { }

	[Address(RVA = "0xE990C0", Offset = "0xE990C0", Length = "0x120")]
	[Token(Token = "0x6000E58")]
	private void AddSource(LeanSource source) { }

	[Address(RVA = "0xE991E0", Offset = "0xE991E0", Length = "0xA8")]
	[Token(Token = "0x6000E57")]
	private bool FinalizeBuild() { }

	[Address(RVA = "0xE99288", Offset = "0xE99288", Length = "0x18C")]
	[Token(Token = "0x6000E59")]
	private void FindFromGameObject(Transform prefab) { }

	[Address(RVA = "0xE97ED8", Offset = "0xE97ED8", Length = "0x78")]
	[Token(Token = "0x6000E55")]
	public List<LeanSource> get_Sources() { }

	[Address(RVA = "0xE98F1C", Offset = "0xE98F1C", Length = "0x1A4")]
	[Token(Token = "0x6000E56")]
	public bool RebuildSources() { }

}

