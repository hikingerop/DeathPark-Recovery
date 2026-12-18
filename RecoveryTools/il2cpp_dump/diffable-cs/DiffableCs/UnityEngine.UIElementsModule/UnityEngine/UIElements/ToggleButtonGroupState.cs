namespace UnityEngine.UIElements;

[DefaultMember("Item")]
[Token(Token = "0x2000163")]
public struct ToggleButtonGroupState : IEquatable<ToggleButtonGroupState>, IComparable<ToggleButtonGroupState>
{
	[FieldOffset(Offset = "0x0")]
	[SerializeField]
	[Token(Token = "0x40006FF")]
	private ulong m_Data; //Field offset: 0x0
	[FieldOffset(Offset = "0x8")]
	[SerializeField]
	[Token(Token = "0x4000700")]
	private int m_Length; //Field offset: 0x8

	[Token(Token = "0x170001D3")]
	internal ulong data
	{
		[Address(RVA = "0x1C66C80", Offset = "0x1C66C80", Length = "0x8")]
		[Token(Token = "0x6000ABC")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x170001D4")]
	public bool Item
	{
		[Address(RVA = "0x1C66598", Offset = "0x1C66598", Length = "0xD8")]
		[Token(Token = "0x6000ABD")]
		 get { } //Length: 216
		[Address(RVA = "0x1C64B68", Offset = "0x1C64B68", Length = "0xEC")]
		[Token(Token = "0x6000ABE")]
		 set { } //Length: 236
	}

	[Token(Token = "0x170001D2")]
	public internal int length
	{
		[Address(RVA = "0x1C66C70", Offset = "0x1C66C70", Length = "0x8")]
		[Token(Token = "0x6000ABA")]
		 get { } //Length: 8
		[Address(RVA = "0x1C66C78", Offset = "0x1C66C78", Length = "0x8")]
		[Token(Token = "0x6000ABB")]
		[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
		internal set { } //Length: 8
	}

	[Address(RVA = "0x1C64EA4", Offset = "0x1C64EA4", Length = "0x150")]
	[Token(Token = "0x6000AB9")]
	public ToggleButtonGroupState(ulong optionsBitMask, int length) { }

	[Address(RVA = "0x1C66C88", Offset = "0x1C66C88", Length = "0x1C")]
	[Token(Token = "0x6000AC1")]
	public override int CompareTo(ToggleButtonGroupState other) { }

	[Address(RVA = "0x1C66CB4", Offset = "0x1C66CB4", Length = "0x24")]
	[Token(Token = "0x6000AC5")]
	public override bool Equals(ToggleButtonGroupState other) { }

	[Address(RVA = "0x1C66CD8", Offset = "0x1C66CD8", Length = "0x88")]
	[Token(Token = "0x6000AC6")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0x1C66C80", Offset = "0x1C66C80", Length = "0x8")]
	[Token(Token = "0x6000ABC")]
	internal ulong get_data() { }

	[Address(RVA = "0x1C66598", Offset = "0x1C66598", Length = "0xD8")]
	[Token(Token = "0x6000ABD")]
	public bool get_Item(int index) { }

	[Address(RVA = "0x1C66C70", Offset = "0x1C66C70", Length = "0x8")]
	[Token(Token = "0x6000ABA")]
	public int get_length() { }

	[Address(RVA = "0x1C649A8", Offset = "0x1C649A8", Length = "0x1B8")]
	[Token(Token = "0x6000ABF")]
	public Span<Int32> GetActiveOptions(Span<Int32> activeOptionsIndices) { }

	[Address(RVA = "0x1C66D60", Offset = "0x1C66D60", Length = "0x8C")]
	[Token(Token = "0x6000AC7")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x1C66CA4", Offset = "0x1C66CA4", Length = "0x10")]
	[Token(Token = "0x6000AC3")]
	public static bool op_Equality(ToggleButtonGroupState lhs, ToggleButtonGroupState rhs) { }

	[Address(RVA = "0x1C66588", Offset = "0x1C66588", Length = "0x10")]
	[Token(Token = "0x6000AC4")]
	public static bool op_Inequality(ToggleButtonGroupState lhs, ToggleButtonGroupState rhs) { }

	[Address(RVA = "0x1C64B60", Offset = "0x1C64B60", Length = "0x8")]
	[Token(Token = "0x6000AC0")]
	public void ResetAllOptions() { }

	[Address(RVA = "0x1C66BD8", Offset = "0x1C66BD8", Length = "0x98")]
	[Token(Token = "0x6000AC2")]
	private void ResetOptions(int startingIndex) { }

	[Address(RVA = "0x1C64B68", Offset = "0x1C64B68", Length = "0xEC")]
	[Token(Token = "0x6000ABE")]
	public void set_Item(int index, bool value) { }

	[Address(RVA = "0x1C66C78", Offset = "0x1C66C78", Length = "0x8")]
	[Token(Token = "0x6000ABB")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal void set_length(int value) { }

	[Address(RVA = "0x1C66DEC", Offset = "0x1C66DEC", Length = "0x78")]
	[Token(Token = "0x6000AC8")]
	public virtual string ToString() { }

}

