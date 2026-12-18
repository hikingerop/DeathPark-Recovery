namespace UnityEngine.Purchasing;

[Token(Token = "0x200007D")]
internal class OnEntitlementRevokedUseCase : IOnEntitlementRevokedUseCase, IOnEntitlementRevokedCallback
{
	[CompilerGenerated]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40000C6")]
	private Action<String> OnEntitlementRevoked; //Field offset: 0x10

	[Token(Token = "0x14000015")]
	public override event Action<String> OnEntitlementRevoked
	{
		[Address(RVA = "0x188D540", Offset = "0x188D540", Length = "0xB0")]
		[CompilerGenerated]
		[Token(Token = "0x600018A")]
		 add { } //Length: 176
		[Address(RVA = "0x188D5F0", Offset = "0x188D5F0", Length = "0xB0")]
		[CompilerGenerated]
		[Token(Token = "0x600018B")]
		 remove { } //Length: 176
	}

	[Address(RVA = "0x188D6A0", Offset = "0x188D6A0", Length = "0xB4")]
	[Preserve]
	[Token(Token = "0x600018C")]
	internal OnEntitlementRevokedUseCase(IStore storeResponsible) { }

	[Address(RVA = "0x188D540", Offset = "0x188D540", Length = "0xB0")]
	[CompilerGenerated]
	[Token(Token = "0x600018A")]
	public override void add_OnEntitlementRevoked(Action<String> value) { }

	[Address(RVA = "0x188D754", Offset = "0x188D754", Length = "0x1C")]
	[Token(Token = "0x600018D")]
	public override void onEntitlementRevoked(string productId) { }

	[Address(RVA = "0x188D5F0", Offset = "0x188D5F0", Length = "0xB0")]
	[CompilerGenerated]
	[Token(Token = "0x600018B")]
	public override void remove_OnEntitlementRevoked(Action<String> value) { }

}

