namespace UnityEngine.Rendering;

[Token(Token = "0x200012C")]
internal class ProbeVolumeBakingSetWeakReference
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40005AA")]
	public int m_InstanceID; //Field offset: 0x10

	[Address(RVA = "0x19224CC", Offset = "0x19224CC", Length = "0x2C")]
	[Token(Token = "0x60009D5")]
	public ProbeVolumeBakingSetWeakReference(ProbeVolumeBakingSet bakingSet) { }

	[Address(RVA = "0x1922588", Offset = "0x1922588", Length = "0x1C")]
	[Token(Token = "0x60009D6")]
	public ProbeVolumeBakingSetWeakReference() { }

	[Address(RVA = "0x19225A4", Offset = "0x19225A4", Length = "0x60")]
	[Token(Token = "0x60009D8")]
	public ProbeVolumeBakingSet Get() { }

	[Address(RVA = "0x1922604", Offset = "0x1922604", Length = "0xC")]
	[Token(Token = "0x60009D9")]
	public bool IsLoaded() { }

	[Address(RVA = "0x19224F8", Offset = "0x19224F8", Length = "0x90")]
	[Token(Token = "0x60009D7")]
	public void Set(ProbeVolumeBakingSet bakingSet) { }

	[Address(RVA = "0x1922610", Offset = "0x1922610", Length = "0x34")]
	[Token(Token = "0x60009DA")]
	public void Unload() { }

}

