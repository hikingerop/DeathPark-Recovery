//Type is in global namespace

[Token(Token = "0x2000252")]
public class PaidSettings
{
	[CompilerGenerated]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000943")]
	private Action<Product> OnPaidSettingChanged; //Field offset: 0x10
	[CompilerGenerated]
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000944")]
	private bool <NoAds>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[FieldOffset(Offset = "0x19")]
	[Token(Token = "0x4000945")]
	private bool <ClownControl>k__BackingField; //Field offset: 0x19

	[Token(Token = "0x1400000A")]
	public event Action<Product> OnPaidSettingChanged
	{
		[Address(RVA = "0xE84C74", Offset = "0xE84C74", Length = "0xB0")]
		[CompilerGenerated]
		[Token(Token = "0x6000C1D")]
		 add { } //Length: 176
		[Address(RVA = "0xE84D24", Offset = "0xE84D24", Length = "0xB0")]
		[CompilerGenerated]
		[Token(Token = "0x6000C1E")]
		 remove { } //Length: 176
	}

	[Token(Token = "0x17000223")]
	public private bool ClownControl
	{
		[Address(RVA = "0xE84DE4", Offset = "0xE84DE4", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000C21")]
		 get { } //Length: 8
		[Address(RVA = "0xE84DEC", Offset = "0xE84DEC", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000C22")]
		private set { } //Length: 8
	}

	[Token(Token = "0x17000222")]
	public private bool NoAds
	{
		[Address(RVA = "0xE84DD4", Offset = "0xE84DD4", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000C1F")]
		 get { } //Length: 8
		[Address(RVA = "0xE84DDC", Offset = "0xE84DDC", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000C20")]
		private set { } //Length: 8
	}

	[Address(RVA = "0xE85178", Offset = "0xE85178", Length = "0x8")]
	[Token(Token = "0x6000C27")]
	public PaidSettings() { }

	[Address(RVA = "0xE84C74", Offset = "0xE84C74", Length = "0xB0")]
	[CompilerGenerated]
	[Token(Token = "0x6000C1D")]
	public void add_OnPaidSettingChanged(Action<Product> value) { }

	[Address(RVA = "0xE8500C", Offset = "0xE8500C", Length = "0x60")]
	[Token(Token = "0x6000C25")]
	private bool CheckBuyState(Product product) { }

	[Address(RVA = "0xE84E9C", Offset = "0xE84E9C", Length = "0x170")]
	[Token(Token = "0x6000C24")]
	public void CheckSettings() { }

	[Address(RVA = "0xE84DE4", Offset = "0xE84DE4", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000C21")]
	public bool get_ClownControl() { }

	[Address(RVA = "0xE84DD4", Offset = "0xE84DD4", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000C1F")]
	public bool get_NoAds() { }

	[Address(RVA = "0xE84DF4", Offset = "0xE84DF4", Length = "0xA8")]
	[Token(Token = "0x6000C23")]
	public void Init() { }

	[Address(RVA = "0xE8506C", Offset = "0xE8506C", Length = "0x10C")]
	[Token(Token = "0x6000C26")]
	private void OnPurchaseNonConsumable(Product product) { }

	[Address(RVA = "0xE84D24", Offset = "0xE84D24", Length = "0xB0")]
	[CompilerGenerated]
	[Token(Token = "0x6000C1E")]
	public void remove_OnPaidSettingChanged(Action<Product> value) { }

	[Address(RVA = "0xE84DEC", Offset = "0xE84DEC", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000C22")]
	private void set_ClownControl(bool value) { }

	[Address(RVA = "0xE84DDC", Offset = "0xE84DDC", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000C20")]
	private void set_NoAds(bool value) { }

}

