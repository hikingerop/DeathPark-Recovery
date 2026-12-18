namespace UnityEngine.ProBuilder;

[Token(Token = "0x2000060")]
public struct PickerOptions
{
	[Token(Token = "0x40001FD")]
	private static readonly PickerOptions k_Default; //Field offset: 0x0
	[CompilerGenerated]
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40001FB")]
	private bool <depthTest>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	[FieldOffset(Offset = "0x4")]
	[Token(Token = "0x40001FC")]
	private RectSelectMode <rectSelectMode>k__BackingField; //Field offset: 0x4

	[Token(Token = "0x1700007E")]
	public static PickerOptions Default
	{
		[Address(RVA = "0x181F428", Offset = "0x181F428", Length = "0x58")]
		[Token(Token = "0x60002F3")]
		 get { } //Length: 88
	}

	[Token(Token = "0x1700007C")]
	public bool depthTest
	{
		[Address(RVA = "0x181F408", Offset = "0x181F408", Length = "0x8")]
		[CompilerGenerated]
		[IsReadOnly]
		[Token(Token = "0x60002EF")]
		 get { } //Length: 8
		[Address(RVA = "0x181F410", Offset = "0x181F410", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60002F0")]
		 set { } //Length: 8
	}

	[Token(Token = "0x1700007D")]
	public RectSelectMode rectSelectMode
	{
		[Address(RVA = "0x181F418", Offset = "0x181F418", Length = "0x8")]
		[CompilerGenerated]
		[IsReadOnly]
		[Token(Token = "0x60002F1")]
		 get { } //Length: 8
		[Address(RVA = "0x181F420", Offset = "0x181F420", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60002F2")]
		 set { } //Length: 8
	}

	[Address(RVA = "0x181F740", Offset = "0x181F740", Length = "0x4C")]
	[Token(Token = "0x60002F9")]
	private static PickerOptions() { }

	[Address(RVA = "0x181F480", Offset = "0x181F480", Length = "0xAC")]
	[Token(Token = "0x60002F4")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0x181F52C", Offset = "0x181F52C", Length = "0xA0")]
	[Token(Token = "0x60002F5")]
	public bool Equals(PickerOptions other) { }

	[Address(RVA = "0x181F428", Offset = "0x181F428", Length = "0x58")]
	[Token(Token = "0x60002F3")]
	public static PickerOptions get_Default() { }

	[Address(RVA = "0x181F408", Offset = "0x181F408", Length = "0x8")]
	[CompilerGenerated]
	[IsReadOnly]
	[Token(Token = "0x60002EF")]
	public bool get_depthTest() { }

	[Address(RVA = "0x181F418", Offset = "0x181F418", Length = "0x8")]
	[CompilerGenerated]
	[IsReadOnly]
	[Token(Token = "0x60002F1")]
	public RectSelectMode get_rectSelectMode() { }

	[Address(RVA = "0x181F5CC", Offset = "0x181F5CC", Length = "0x98")]
	[Token(Token = "0x60002F6")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x181F664", Offset = "0x181F664", Length = "0x6C")]
	[Token(Token = "0x60002F7")]
	public static bool op_Equality(PickerOptions a, PickerOptions b) { }

	[Address(RVA = "0x181F6D0", Offset = "0x181F6D0", Length = "0x70")]
	[Token(Token = "0x60002F8")]
	public static bool op_Inequality(PickerOptions a, PickerOptions b) { }

	[Address(RVA = "0x181F410", Offset = "0x181F410", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60002F0")]
	public void set_depthTest(bool value) { }

	[Address(RVA = "0x181F420", Offset = "0x181F420", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60002F2")]
	public void set_rectSelectMode(RectSelectMode value) { }

}

