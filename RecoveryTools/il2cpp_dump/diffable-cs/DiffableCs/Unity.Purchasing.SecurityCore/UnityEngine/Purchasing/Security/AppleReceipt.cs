namespace UnityEngine.Purchasing.Security;

[Token(Token = "0x2000002")]
public class AppleReceipt
{
	[CompilerGenerated]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000001")]
	private string <bundleID>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000002")]
	private string <appVersion>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000003")]
	private Byte[] <opaque>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000004")]
	private Byte[] <hash>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000005")]
	private string <originalApplicationVersion>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000006")]
	private DateTime <receiptCreationDate>k__BackingField; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000007")]
	public AppleInAppPurchaseReceipt[] inAppPurchaseReceipts; //Field offset: 0x40

	[Token(Token = "0x17000002")]
	internal string appVersion
	{
		[Address(RVA = "0x18A4334", Offset = "0x18A4334", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000002")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x17000001")]
	internal string bundleID
	{
		[Address(RVA = "0x18A432C", Offset = "0x18A432C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000001")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x17000004")]
	internal Byte[] hash
	{
		[Address(RVA = "0x18A4344", Offset = "0x18A4344", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000004")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x17000003")]
	internal Byte[] opaque
	{
		[Address(RVA = "0x18A433C", Offset = "0x18A433C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000003")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x17000005")]
	internal string originalApplicationVersion
	{
		[Address(RVA = "0x18A434C", Offset = "0x18A434C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000005")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x17000006")]
	internal DateTime receiptCreationDate
	{
		[Address(RVA = "0x18A4354", Offset = "0x18A4354", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000006")]
		internal set { } //Length: 8
	}

	[Address(RVA = "0x18A435C", Offset = "0x18A435C", Length = "0x8")]
	[Token(Token = "0x6000007")]
	public AppleReceipt() { }

	[Address(RVA = "0x18A4334", Offset = "0x18A4334", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000002")]
	internal void set_appVersion(string value) { }

	[Address(RVA = "0x18A432C", Offset = "0x18A432C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000001")]
	internal void set_bundleID(string value) { }

	[Address(RVA = "0x18A4344", Offset = "0x18A4344", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000004")]
	internal void set_hash(Byte[] value) { }

	[Address(RVA = "0x18A433C", Offset = "0x18A433C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000003")]
	internal void set_opaque(Byte[] value) { }

	[Address(RVA = "0x18A434C", Offset = "0x18A434C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000005")]
	internal void set_originalApplicationVersion(string value) { }

	[Address(RVA = "0x18A4354", Offset = "0x18A4354", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000006")]
	internal void set_receiptCreationDate(DateTime value) { }

}

