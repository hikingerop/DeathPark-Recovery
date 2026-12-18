namespace UnityEngine.ProBuilder;

[DefaultMember("Item")]
[Token(Token = "0x2000018")]
internal sealed class ColorPalette : ScriptableObject, IHasDefault
{
	[CompilerGenerated]
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000064")]
	private Color <current>k__BackingField; //Field offset: 0x18
	[FieldOffset(Offset = "0x28")]
	[FormerlySerializedAs("colors")]
	[SerializeField]
	[Token(Token = "0x4000065")]
	private List<Color> m_Colors; //Field offset: 0x28

	[Token(Token = "0x17000025")]
	public ReadOnlyCollection<Color> colors
	{
		[Address(RVA = "0x17F5C94", Offset = "0x17F5C94", Length = "0x7C")]
		[Token(Token = "0x6000088")]
		 get { } //Length: 124
	}

	[Token(Token = "0x17000027")]
	public int Count
	{
		[Address(RVA = "0x17F6108", Offset = "0x17F6108", Length = "0x48")]
		[Token(Token = "0x600008D")]
		 get { } //Length: 72
	}

	[Token(Token = "0x17000024")]
	public Color current
	{
		[Address(RVA = "0x17F5C7C", Offset = "0x17F5C7C", Length = "0xC")]
		[CompilerGenerated]
		[Token(Token = "0x6000086")]
		 get { } //Length: 12
		[Address(RVA = "0x17F5C88", Offset = "0x17F5C88", Length = "0xC")]
		[CompilerGenerated]
		[Token(Token = "0x6000087")]
		 set { } //Length: 12
	}

	[Token(Token = "0x17000026")]
	public Color Item
	{
		[Address(RVA = "0x17F6008", Offset = "0x17F6008", Length = "0x70")]
		[Token(Token = "0x600008B")]
		 get { } //Length: 112
		[Address(RVA = "0x17F6078", Offset = "0x17F6078", Length = "0x90")]
		[Token(Token = "0x600008C")]
		 set { } //Length: 144
	}

	[Address(RVA = "0x17F6150", Offset = "0x17F6150", Length = "0x8")]
	[Token(Token = "0x600008E")]
	public ColorPalette() { }

	[Address(RVA = "0x17F5C94", Offset = "0x17F5C94", Length = "0x7C")]
	[Token(Token = "0x6000088")]
	public ReadOnlyCollection<Color> get_colors() { }

	[Address(RVA = "0x17F6108", Offset = "0x17F6108", Length = "0x48")]
	[Token(Token = "0x600008D")]
	public int get_Count() { }

	[Address(RVA = "0x17F5C7C", Offset = "0x17F5C7C", Length = "0xC")]
	[CompilerGenerated]
	[Token(Token = "0x6000086")]
	public Color get_current() { }

	[Address(RVA = "0x17F6008", Offset = "0x17F6008", Length = "0x70")]
	[Token(Token = "0x600008B")]
	public Color get_Item(int i) { }

	[Address(RVA = "0x17F5C88", Offset = "0x17F5C88", Length = "0xC")]
	[CompilerGenerated]
	[Token(Token = "0x6000087")]
	public void set_current(Color value) { }

	[Address(RVA = "0x17F6078", Offset = "0x17F6078", Length = "0x90")]
	[Token(Token = "0x600008C")]
	public void set_Item(int i, Color value) { }

	[Address(RVA = "0x17F5D10", Offset = "0x17F5D10", Length = "0xA0")]
	[Token(Token = "0x6000089")]
	public void SetColors(IEnumerable<Color> colors) { }

	[Address(RVA = "0x17F5DB0", Offset = "0x17F5DB0", Length = "0x258")]
	[Token(Token = "0x600008A")]
	public override void SetDefaultValues() { }

}

