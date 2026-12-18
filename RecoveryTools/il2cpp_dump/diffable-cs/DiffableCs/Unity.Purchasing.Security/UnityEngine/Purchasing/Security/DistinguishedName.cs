namespace UnityEngine.Purchasing.Security;

[Token(Token = "0x2000009")]
internal class DistinguishedName
{
	[CompilerGenerated]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000017")]
	private string <Country>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000018")]
	private string <Organization>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000019")]
	private string <OrganizationalUnit>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x400001A")]
	private string <Dnq>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x400001B")]
	private string <State>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x400001C")]
	private string <CommonName>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x400001D")]
	private string <SerialNumber>k__BackingField; //Field offset: 0x40

	[Token(Token = "0x17000011")]
	public string CommonName
	{
		[Address(RVA = "0x18A28C8", Offset = "0x18A28C8", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000068")]
		 get { } //Length: 8
		[Address(RVA = "0x18A28D0", Offset = "0x18A28D0", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000069")]
		 set { } //Length: 8
	}

	[Token(Token = "0x1700000C")]
	public string Country
	{
		[Address(RVA = "0x18A2878", Offset = "0x18A2878", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600005E")]
		 get { } //Length: 8
		[Address(RVA = "0x18A2880", Offset = "0x18A2880", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600005F")]
		 set { } //Length: 8
	}

	[Token(Token = "0x1700000F")]
	public string Dnq
	{
		[Address(RVA = "0x18A28A8", Offset = "0x18A28A8", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000064")]
		 get { } //Length: 8
		[Address(RVA = "0x18A28B0", Offset = "0x18A28B0", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000065")]
		 set { } //Length: 8
	}

	[Token(Token = "0x1700000D")]
	public string Organization
	{
		[Address(RVA = "0x18A2888", Offset = "0x18A2888", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000060")]
		 get { } //Length: 8
		[Address(RVA = "0x18A2890", Offset = "0x18A2890", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000061")]
		 set { } //Length: 8
	}

	[Token(Token = "0x1700000E")]
	public string OrganizationalUnit
	{
		[Address(RVA = "0x18A2898", Offset = "0x18A2898", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000062")]
		 get { } //Length: 8
		[Address(RVA = "0x18A28A0", Offset = "0x18A28A0", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000063")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000012")]
	public string SerialNumber
	{
		[Address(RVA = "0x18A28D8", Offset = "0x18A28D8", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600006A")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000010")]
	public string State
	{
		[Address(RVA = "0x18A28B8", Offset = "0x18A28B8", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000066")]
		 get { } //Length: 8
		[Address(RVA = "0x18A28C0", Offset = "0x18A28C0", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000067")]
		 set { } //Length: 8
	}

	[Address(RVA = "0x18A28E0", Offset = "0x18A28E0", Length = "0x51C")]
	[Token(Token = "0x600006B")]
	public DistinguishedName(Asn1Node n) { }

	[Address(RVA = "0x18A2E80", Offset = "0x18A2E80", Length = "0xA4")]
	[Token(Token = "0x600006C")]
	public bool Equals(DistinguishedName n2) { }

	[Address(RVA = "0x18A28C8", Offset = "0x18A28C8", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000068")]
	public string get_CommonName() { }

	[Address(RVA = "0x18A2878", Offset = "0x18A2878", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600005E")]
	public string get_Country() { }

	[Address(RVA = "0x18A28A8", Offset = "0x18A28A8", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000064")]
	public string get_Dnq() { }

	[Address(RVA = "0x18A2888", Offset = "0x18A2888", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000060")]
	public string get_Organization() { }

	[Address(RVA = "0x18A2898", Offset = "0x18A2898", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000062")]
	public string get_OrganizationalUnit() { }

	[Address(RVA = "0x18A28B8", Offset = "0x18A28B8", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000066")]
	public string get_State() { }

	[Address(RVA = "0x18A28D0", Offset = "0x18A28D0", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000069")]
	public void set_CommonName(string value) { }

	[Address(RVA = "0x18A2880", Offset = "0x18A2880", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600005F")]
	public void set_Country(string value) { }

	[Address(RVA = "0x18A28B0", Offset = "0x18A28B0", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000065")]
	public void set_Dnq(string value) { }

	[Address(RVA = "0x18A2890", Offset = "0x18A2890", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000061")]
	public void set_Organization(string value) { }

	[Address(RVA = "0x18A28A0", Offset = "0x18A28A0", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000063")]
	public void set_OrganizationalUnit(string value) { }

	[Address(RVA = "0x18A28D8", Offset = "0x18A28D8", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600006A")]
	public void set_SerialNumber(string value) { }

	[Address(RVA = "0x18A28C0", Offset = "0x18A28C0", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000067")]
	public void set_State(string value) { }

	[Address(RVA = "0x18A2F24", Offset = "0x18A2F24", Length = "0x12C")]
	[Token(Token = "0x600006D")]
	public virtual string ToString() { }

}

