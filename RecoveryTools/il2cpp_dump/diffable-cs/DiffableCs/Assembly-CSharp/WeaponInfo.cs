//Type is in global namespace

[Token(Token = "0x2000135")]
public class WeaponInfo
{
	[CompilerGenerated]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000563")]
	private WeaponType <WeaponType>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x4000564")]
	private int <ShellsCount>k__BackingField; //Field offset: 0x14
	[CompilerGenerated]
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000565")]
	private readonly Dictionary<WeaponParam, Int32> <Parameters>k__BackingField; //Field offset: 0x18

	[Token(Token = "0x170000FF")]
	public Dictionary<WeaponParam, Int32> Parameters
	{
		[Address(RVA = "0xE42AC4", Offset = "0xE42AC4", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60005EE")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170000FE")]
	public int ShellsCount
	{
		[Address(RVA = "0xE42AB4", Offset = "0xE42AB4", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60005EC")]
		 get { } //Length: 8
		[Address(RVA = "0xE42ABC", Offset = "0xE42ABC", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60005ED")]
		 set { } //Length: 8
	}

	[Token(Token = "0x170000FD")]
	public private WeaponType WeaponType
	{
		[Address(RVA = "0xE42AA4", Offset = "0xE42AA4", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60005EA")]
		 get { } //Length: 8
		[Address(RVA = "0xE42AAC", Offset = "0xE42AAC", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60005EB")]
		private set { } //Length: 8
	}

	[Address(RVA = "0xE408E8", Offset = "0xE408E8", Length = "0x94")]
	[Token(Token = "0x60005EF")]
	public WeaponInfo(WeaponType weaponType, int shellsCount) { }

	[Address(RVA = "0xE4097C", Offset = "0xE4097C", Length = "0x70")]
	[Token(Token = "0x60005F0")]
	public void AddParameter(WeaponParam param, int value) { }

	[Address(RVA = "0xE42AC4", Offset = "0xE42AC4", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60005EE")]
	public Dictionary<WeaponParam, Int32> get_Parameters() { }

	[Address(RVA = "0xE42AB4", Offset = "0xE42AB4", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60005EC")]
	public int get_ShellsCount() { }

	[Address(RVA = "0xE42AA4", Offset = "0xE42AA4", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60005EA")]
	public WeaponType get_WeaponType() { }

	[Address(RVA = "0xE42ACC", Offset = "0xE42ACC", Length = "0x438")]
	[Token(Token = "0x60005F1")]
	public bool ParametersIsEqual(Dictionary<WeaponParam, Int32> parameters) { }

	[Address(RVA = "0xE42ABC", Offset = "0xE42ABC", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60005ED")]
	public void set_ShellsCount(int value) { }

	[Address(RVA = "0xE42AAC", Offset = "0xE42AAC", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60005EB")]
	private void set_WeaponType(WeaponType value) { }

}

