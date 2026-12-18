namespace UnityEngine.Rendering;

[DefaultMember("Item")]
[NativeHeader("Runtime/Export/Math/SphericalHarmonicsL2.bindings.h")]
[Token(Token = "0x2000306")]
[UsedByNativeCode]
public struct SphericalHarmonicsL2 : IEquatable<SphericalHarmonicsL2>
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40008B5")]
	private float shr0; //Field offset: 0x0
	[FieldOffset(Offset = "0x4")]
	[Token(Token = "0x40008B6")]
	private float shr1; //Field offset: 0x4
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x40008B7")]
	private float shr2; //Field offset: 0x8
	[FieldOffset(Offset = "0xC")]
	[Token(Token = "0x40008B8")]
	private float shr3; //Field offset: 0xC
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40008B9")]
	private float shr4; //Field offset: 0x10
	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x40008BA")]
	private float shr5; //Field offset: 0x14
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40008BB")]
	private float shr6; //Field offset: 0x18
	[FieldOffset(Offset = "0x1C")]
	[Token(Token = "0x40008BC")]
	private float shr7; //Field offset: 0x1C
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40008BD")]
	private float shr8; //Field offset: 0x20
	[FieldOffset(Offset = "0x24")]
	[Token(Token = "0x40008BE")]
	private float shg0; //Field offset: 0x24
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40008BF")]
	private float shg1; //Field offset: 0x28
	[FieldOffset(Offset = "0x2C")]
	[Token(Token = "0x40008C0")]
	private float shg2; //Field offset: 0x2C
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x40008C1")]
	private float shg3; //Field offset: 0x30
	[FieldOffset(Offset = "0x34")]
	[Token(Token = "0x40008C2")]
	private float shg4; //Field offset: 0x34
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x40008C3")]
	private float shg5; //Field offset: 0x38
	[FieldOffset(Offset = "0x3C")]
	[Token(Token = "0x40008C4")]
	private float shg6; //Field offset: 0x3C
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x40008C5")]
	private float shg7; //Field offset: 0x40
	[FieldOffset(Offset = "0x44")]
	[Token(Token = "0x40008C6")]
	private float shg8; //Field offset: 0x44
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x40008C7")]
	private float shb0; //Field offset: 0x48
	[FieldOffset(Offset = "0x4C")]
	[Token(Token = "0x40008C8")]
	private float shb1; //Field offset: 0x4C
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x40008C9")]
	private float shb2; //Field offset: 0x50
	[FieldOffset(Offset = "0x54")]
	[Token(Token = "0x40008CA")]
	private float shb3; //Field offset: 0x54
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x40008CB")]
	private float shb4; //Field offset: 0x58
	[FieldOffset(Offset = "0x5C")]
	[Token(Token = "0x40008CC")]
	private float shb5; //Field offset: 0x5C
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x40008CD")]
	private float shb6; //Field offset: 0x60
	[FieldOffset(Offset = "0x64")]
	[Token(Token = "0x40008CE")]
	private float shb7; //Field offset: 0x64
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x40008CF")]
	private float shb8; //Field offset: 0x68

	[Token(Token = "0x1700028F")]
	public float Item
	{
		[Address(RVA = "0x1A60D38", Offset = "0x1A60D38", Length = "0x148")]
		[Token(Token = "0x600114B")]
		 get { } //Length: 328
		[Address(RVA = "0x1A60E80", Offset = "0x1A60E80", Length = "0x148")]
		[Token(Token = "0x600114C")]
		 set { } //Length: 328
	}

	[Address(RVA = "0x1A6119C", Offset = "0x1A6119C", Length = "0xA8")]
	[Token(Token = "0x600114E")]
	public virtual bool Equals(object other) { }

	[Address(RVA = "0x1A61244", Offset = "0x1A61244", Length = "0x48")]
	[Token(Token = "0x600114F")]
	public override bool Equals(SphericalHarmonicsL2 other) { }

	[Address(RVA = "0x1A60D38", Offset = "0x1A60D38", Length = "0x148")]
	[Token(Token = "0x600114B")]
	public float get_Item(int rgb, int coefficient) { }

	[Address(RVA = "0x1A60FC8", Offset = "0x1A60FC8", Length = "0x1D4")]
	[Token(Token = "0x600114D")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x1A6128C", Offset = "0x1A6128C", Length = "0x1BC")]
	[Token(Token = "0x6001150")]
	public static bool op_Equality(SphericalHarmonicsL2 lhs, SphericalHarmonicsL2 rhs) { }

	[Address(RVA = "0x1A60E80", Offset = "0x1A60E80", Length = "0x148")]
	[Token(Token = "0x600114C")]
	public void set_Item(int rgb, int coefficient, float value) { }

}

