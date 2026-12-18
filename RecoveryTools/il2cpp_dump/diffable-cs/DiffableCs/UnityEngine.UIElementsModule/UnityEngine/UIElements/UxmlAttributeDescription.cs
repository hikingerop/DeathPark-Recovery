namespace UnityEngine.UIElements;

[Token(Token = "0x2000490")]
public abstract class UxmlAttributeDescription
{
	[Token(Token = "0x2000491")]
	internal enum Use
	{
		None = 0,
		Optional = 1,
		Prohibited = 2,
		Required = 3,
	}

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000F35")]
	private string <name>k__BackingField; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000F36")]
	private String[] m_ObsoleteNames; //Field offset: 0x18
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000F37")]
	private string <type>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000F38")]
	private string <typeNamespace>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000F39")]
	private Use <use>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000F3A")]
	private UxmlTypeRestriction <restriction>k__BackingField; //Field offset: 0x38

	[Token(Token = "0x1700091E")]
	public string name
	{
		[Address(RVA = "0x1BAD378", Offset = "0x1BAD378", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6002245")]
		 get { } //Length: 8
		[Address(RVA = "0x1BAD380", Offset = "0x1BAD380", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6002246")]
		 set { } //Length: 8
	}

	[Token(Token = "0x1700091F")]
	public IEnumerable<String> obsoleteNames
	{
		[Address(RVA = "0x1BAD388", Offset = "0x1BAD388", Length = "0x80")]
		[Token(Token = "0x6002247")]
		 set { } //Length: 128
	}

	[Token(Token = "0x17000923")]
	public UxmlTypeRestriction restriction
	{
		[Address(RVA = "0x1BAD420", Offset = "0x1BAD420", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600224B")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000920")]
	protected private string type
	{
		[Address(RVA = "0x1BAD408", Offset = "0x1BAD408", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6002248")]
		private set { } //Length: 8
	}

	[Token(Token = "0x17000921")]
	protected string typeNamespace
	{
		[Address(RVA = "0x1BAD410", Offset = "0x1BAD410", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6002249")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000922")]
	public Use use
	{
		[Address(RVA = "0x1BAD418", Offset = "0x1BAD418", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600224A")]
		 set { } //Length: 8
	}

	[Address(RVA = "0x1BAD354", Offset = "0x1BAD354", Length = "0x24")]
	[Token(Token = "0x6002244")]
	protected UxmlAttributeDescription() { }

	[Address(RVA = "0x1BAD378", Offset = "0x1BAD378", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6002245")]
	public string get_name() { }

	[Address(RVA = "0xF5E0E0", Offset = "0xF5E0E0", Length = "0x218")]
	[Token(Token = "0x6002252")]
	protected T GetValueFromBag(IUxmlAttributes bag, CreationContext cc, Func<String, T, T> converterFunc, T defaultValue) { }

	[Address(RVA = "0x1BAD380", Offset = "0x1BAD380", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6002246")]
	public void set_name(string value) { }

	[Address(RVA = "0x1BAD388", Offset = "0x1BAD388", Length = "0x80")]
	[Token(Token = "0x6002247")]
	public void set_obsoleteNames(IEnumerable<String> value) { }

	[Address(RVA = "0x1BAD420", Offset = "0x1BAD420", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600224B")]
	public void set_restriction(UxmlTypeRestriction value) { }

	[Address(RVA = "0x1BAD408", Offset = "0x1BAD408", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6002248")]
	protected private void set_type(string value) { }

	[Address(RVA = "0x1BAD410", Offset = "0x1BAD410", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6002249")]
	protected void set_typeNamespace(string value) { }

	[Address(RVA = "0x1BAD418", Offset = "0x1BAD418", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600224A")]
	public void set_use(Use value) { }

	[Address(RVA = "0x1BAD428", Offset = "0x1BAD428", Length = "0x350")]
	[Token(Token = "0x600224C")]
	internal bool TryFindValueInAttributeOverrides(string elementName, CreationContext cc, List<AttributeOverride> attributeOverrides, out string value) { }

	[Address(RVA = "0x1BADAF4", Offset = "0x1BADAF4", Length = "0x2F8")]
	[Token(Token = "0x600224E")]
	internal bool TryGetAttributeOverrideValueFromBagAsString(IUxmlAttributes bag, CreationContext cc, out string value, out VisualTreeAsset sourceAsset) { }

	[Address(RVA = "0xF5E2F8", Offset = "0xF5E2F8", Length = "0x1AC")]
	[Token(Token = "0x6002251")]
	protected bool TryGetValueFromBag(IUxmlAttributes bag, CreationContext cc, Func<String, T, T> converterFunc, T defaultValue, ref T value) { }

	[Address(RVA = "0x1BAD778", Offset = "0x1BAD778", Length = "0x3C")]
	[Token(Token = "0x600224D")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal bool TryGetValueFromBagAsString(IUxmlAttributes bag, CreationContext cc, out string value) { }

	[Address(RVA = "0x1BAD7B4", Offset = "0x1BAD7B4", Length = "0x340")]
	[Token(Token = "0x6002250")]
	internal bool TryGetValueFromBagAsString(IUxmlAttributes bag, CreationContext cc, out string value, out VisualTreeAsset sourceAsset) { }

	[Address(RVA = "0x1BADDEC", Offset = "0x1BADDEC", Length = "0x94")]
	[Token(Token = "0x600224F")]
	internal bool ValidateName() { }

}

