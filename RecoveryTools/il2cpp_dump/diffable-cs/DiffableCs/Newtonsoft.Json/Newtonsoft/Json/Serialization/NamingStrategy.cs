namespace Newtonsoft.Json.Serialization;

[Nullable(0)]
[NullableContext(1)]
[Token(Token = "0x20000D3")]
public abstract class NamingStrategy
{
	[CompilerGenerated]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000322")]
	private bool <ProcessDictionaryKeys>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[FieldOffset(Offset = "0x11")]
	[Token(Token = "0x4000323")]
	private bool <ProcessExtensionDataNames>k__BackingField; //Field offset: 0x11
	[CompilerGenerated]
	[FieldOffset(Offset = "0x12")]
	[Token(Token = "0x4000324")]
	private bool <OverrideSpecifiedNames>k__BackingField; //Field offset: 0x12

	[Token(Token = "0x17000109")]
	public bool OverrideSpecifiedNames
	{
		[Address(RVA = "0x136F934", Offset = "0x136F934", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60005D8")]
		 get { } //Length: 8
		[Address(RVA = "0x136F93C", Offset = "0x136F93C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60005D9")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000107")]
	public bool ProcessDictionaryKeys
	{
		[Address(RVA = "0x136F914", Offset = "0x136F914", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60005D4")]
		 get { } //Length: 8
		[Address(RVA = "0x136F91C", Offset = "0x136F91C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60005D5")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000108")]
	public bool ProcessExtensionDataNames
	{
		[Address(RVA = "0x136F924", Offset = "0x136F924", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60005D6")]
		 get { } //Length: 8
		[Address(RVA = "0x136F92C", Offset = "0x136F92C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60005D7")]
		 set { } //Length: 8
	}

	[Address(RVA = "0x136F8B8", Offset = "0x136F8B8", Length = "0x8")]
	[Token(Token = "0x60005E1")]
	protected NamingStrategy() { }

	[Address(RVA = "0x136FA58", Offset = "0x136FA58", Length = "0x80")]
	[NullableContext(2)]
	[Token(Token = "0x60005DF")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0x136FAD8", Offset = "0x136FAD8", Length = "0xE0")]
	[NullableContext(2)]
	[Token(Token = "0x60005E0")]
	protected bool Equals(NamingStrategy other) { }

	[Address(RVA = "0x136F934", Offset = "0x136F934", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60005D8")]
	public bool get_OverrideSpecifiedNames() { }

	[Address(RVA = "0x136F914", Offset = "0x136F914", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60005D4")]
	public bool get_ProcessDictionaryKeys() { }

	[Address(RVA = "0x136F924", Offset = "0x136F924", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60005D6")]
	public bool get_ProcessExtensionDataNames() { }

	[Address(RVA = "0x136F980", Offset = "0x136F980", Length = "0x1C")]
	[Token(Token = "0x60005DC")]
	public override string GetDictionaryKey(string key) { }

	[Address(RVA = "0x136F964", Offset = "0x136F964", Length = "0x1C")]
	[Token(Token = "0x60005DB")]
	public override string GetExtensionDataName(string name) { }

	[Address(RVA = "0x136F99C", Offset = "0x136F99C", Length = "0xBC")]
	[Token(Token = "0x60005DE")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x136F944", Offset = "0x136F944", Length = "0x20")]
	[Token(Token = "0x60005DA")]
	public override string GetPropertyName(string name, bool hasSpecifiedName) { }

	[Token(Token = "0x60005DD")]
	protected abstract string ResolvePropertyName(string name) { }

	[Address(RVA = "0x136F93C", Offset = "0x136F93C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60005D9")]
	public void set_OverrideSpecifiedNames(bool value) { }

	[Address(RVA = "0x136F91C", Offset = "0x136F91C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60005D5")]
	public void set_ProcessDictionaryKeys(bool value) { }

	[Address(RVA = "0x136F92C", Offset = "0x136F92C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60005D7")]
	public void set_ProcessExtensionDataNames(bool value) { }

}

