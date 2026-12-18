namespace Tayx.Graphy.Ram;

[Token(Token = "0x200001F")]
public class G_RamMonitor : MonoBehaviour
{
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40000C3")]
	private float m_allocatedRam; //Field offset: 0x20
	[FieldOffset(Offset = "0x24")]
	[Token(Token = "0x40000C4")]
	private float m_reservedRam; //Field offset: 0x24
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40000C5")]
	private float m_monoRam; //Field offset: 0x28

	[Token(Token = "0x17000031")]
	public float AllocatedRam
	{
		[Address(RVA = "0x179B708", Offset = "0x179B708", Length = "0x8")]
		[Token(Token = "0x60000AD")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000033")]
	public float MonoRam
	{
		[Address(RVA = "0x179B718", Offset = "0x179B718", Length = "0x8")]
		[Token(Token = "0x60000AF")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000032")]
	public float ReservedRam
	{
		[Address(RVA = "0x179B710", Offset = "0x179B710", Length = "0x8")]
		[Token(Token = "0x60000AE")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x179B760", Offset = "0x179B760", Length = "0x8")]
	[Token(Token = "0x60000B1")]
	public G_RamMonitor() { }

	[Address(RVA = "0x179B708", Offset = "0x179B708", Length = "0x8")]
	[Token(Token = "0x60000AD")]
	public float get_AllocatedRam() { }

	[Address(RVA = "0x179B718", Offset = "0x179B718", Length = "0x8")]
	[Token(Token = "0x60000AF")]
	public float get_MonoRam() { }

	[Address(RVA = "0x179B710", Offset = "0x179B710", Length = "0x8")]
	[Token(Token = "0x60000AE")]
	public float get_ReservedRam() { }

	[Address(RVA = "0x179B720", Offset = "0x179B720", Length = "0x40")]
	[Token(Token = "0x60000B0")]
	private void Update() { }

}

