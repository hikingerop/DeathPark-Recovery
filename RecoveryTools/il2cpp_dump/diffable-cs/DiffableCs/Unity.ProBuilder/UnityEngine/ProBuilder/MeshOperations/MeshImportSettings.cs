namespace UnityEngine.ProBuilder.MeshOperations;

[Token(Token = "0x20000B6")]
public sealed class MeshImportSettings
{
	[FieldOffset(Offset = "0x10")]
	[SerializeField]
	[Token(Token = "0x400030A")]
	private bool m_Quads; //Field offset: 0x10
	[FieldOffset(Offset = "0x11")]
	[SerializeField]
	[Token(Token = "0x400030B")]
	private bool m_Smoothing; //Field offset: 0x11
	[FieldOffset(Offset = "0x14")]
	[SerializeField]
	[Token(Token = "0x400030C")]
	private float m_SmoothingThreshold; //Field offset: 0x14

	[Token(Token = "0x170000CD")]
	public bool quads
	{
		[Address(RVA = "0x186D114", Offset = "0x186D114", Length = "0x8")]
		[Token(Token = "0x6000589")]
		 get { } //Length: 8
		[Address(RVA = "0x186D11C", Offset = "0x186D11C", Length = "0x8")]
		[Token(Token = "0x600058A")]
		 set { } //Length: 8
	}

	[Token(Token = "0x170000CE")]
	public bool smoothing
	{
		[Address(RVA = "0x186D124", Offset = "0x186D124", Length = "0x8")]
		[Token(Token = "0x600058B")]
		 get { } //Length: 8
		[Address(RVA = "0x186D12C", Offset = "0x186D12C", Length = "0x8")]
		[Token(Token = "0x600058C")]
		 set { } //Length: 8
	}

	[Token(Token = "0x170000CF")]
	public float smoothingAngle
	{
		[Address(RVA = "0x186D134", Offset = "0x186D134", Length = "0x8")]
		[Token(Token = "0x600058D")]
		 get { } //Length: 8
		[Address(RVA = "0x186D13C", Offset = "0x186D13C", Length = "0x8")]
		[Token(Token = "0x600058E")]
		 set { } //Length: 8
	}

	[Address(RVA = "0x186D1FC", Offset = "0x186D1FC", Length = "0x18")]
	[Token(Token = "0x6000590")]
	public MeshImportSettings() { }

	[Address(RVA = "0x186D114", Offset = "0x186D114", Length = "0x8")]
	[Token(Token = "0x6000589")]
	public bool get_quads() { }

	[Address(RVA = "0x186D124", Offset = "0x186D124", Length = "0x8")]
	[Token(Token = "0x600058B")]
	public bool get_smoothing() { }

	[Address(RVA = "0x186D134", Offset = "0x186D134", Length = "0x8")]
	[Token(Token = "0x600058D")]
	public float get_smoothingAngle() { }

	[Address(RVA = "0x186D11C", Offset = "0x186D11C", Length = "0x8")]
	[Token(Token = "0x600058A")]
	public void set_quads(bool value) { }

	[Address(RVA = "0x186D12C", Offset = "0x186D12C", Length = "0x8")]
	[Token(Token = "0x600058C")]
	public void set_smoothing(bool value) { }

	[Address(RVA = "0x186D13C", Offset = "0x186D13C", Length = "0x8")]
	[Token(Token = "0x600058E")]
	public void set_smoothingAngle(float value) { }

	[Address(RVA = "0x186D144", Offset = "0x186D144", Length = "0xB8")]
	[Token(Token = "0x600058F")]
	public virtual string ToString() { }

}

