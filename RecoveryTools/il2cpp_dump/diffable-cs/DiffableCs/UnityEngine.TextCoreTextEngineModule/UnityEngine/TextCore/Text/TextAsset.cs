namespace UnityEngine.TextCore.Text;

[ExcludeFromObjectFactory]
[Token(Token = "0x2000036")]
public abstract class TextAsset : ScriptableObject
{
	[FieldOffset(Offset = "0x18")]
	[SerializeField]
	[Token(Token = "0x400014F")]
	internal string m_Version; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000150")]
	internal int m_InstanceID; //Field offset: 0x20
	[FieldOffset(Offset = "0x24")]
	[Token(Token = "0x4000151")]
	internal int m_HashCode; //Field offset: 0x24
	[FieldOffset(Offset = "0x28")]
	[FormerlySerializedAs("material")]
	[SerializeField]
	[Token(Token = "0x4000152")]
	internal Material m_Material; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000153")]
	internal int m_MaterialHashCode; //Field offset: 0x30

	[Token(Token = "0x17000036")]
	public int hashCode
	{
		[Address(RVA = "0x1AF7234", Offset = "0x1AF7234", Length = "0x30")]
		[Token(Token = "0x600014D")]
		 get { } //Length: 48
		[Address(RVA = "0x1AF7264", Offset = "0x1AF7264", Length = "0x8")]
		[Token(Token = "0x600014E")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000035")]
	public int instanceID
	{
		[Address(RVA = "0x1AF720C", Offset = "0x1AF720C", Length = "0x28")]
		[Token(Token = "0x600014C")]
		 get { } //Length: 40
	}

	[Token(Token = "0x17000037")]
	public Material material
	{
		[Address(RVA = "0x1AF726C", Offset = "0x1AF726C", Length = "0x8")]
		[Token(Token = "0x600014F")]
		 get { } //Length: 8
		[Address(RVA = "0x1AF7274", Offset = "0x1AF7274", Length = "0x8")]
		[Token(Token = "0x6000150")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000038")]
	public int materialHashCode
	{
		[Address(RVA = "0x1AF727C", Offset = "0x1AF727C", Length = "0x98")]
		[Token(Token = "0x6000151")]
		 get { } //Length: 152
		[Address(RVA = "0x1AF7314", Offset = "0x1AF7314", Length = "0x8")]
		[Token(Token = "0x6000152")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000034")]
	public internal string version
	{
		[Address(RVA = "0x1AF71FC", Offset = "0x1AF71FC", Length = "0x8")]
		[Token(Token = "0x600014A")]
		 get { } //Length: 8
		[Address(RVA = "0x1AF7204", Offset = "0x1AF7204", Length = "0x8")]
		[Token(Token = "0x600014B")]
		internal set { } //Length: 8
	}

	[Address(RVA = "0x1AF7134", Offset = "0x1AF7134", Length = "0x8")]
	[Token(Token = "0x6000153")]
	protected TextAsset() { }

	[Address(RVA = "0x1AF7234", Offset = "0x1AF7234", Length = "0x30")]
	[Token(Token = "0x600014D")]
	public int get_hashCode() { }

	[Address(RVA = "0x1AF720C", Offset = "0x1AF720C", Length = "0x28")]
	[Token(Token = "0x600014C")]
	public int get_instanceID() { }

	[Address(RVA = "0x1AF726C", Offset = "0x1AF726C", Length = "0x8")]
	[Token(Token = "0x600014F")]
	public Material get_material() { }

	[Address(RVA = "0x1AF727C", Offset = "0x1AF727C", Length = "0x98")]
	[Token(Token = "0x6000151")]
	public int get_materialHashCode() { }

	[Address(RVA = "0x1AF71FC", Offset = "0x1AF71FC", Length = "0x8")]
	[Token(Token = "0x600014A")]
	public string get_version() { }

	[Address(RVA = "0x1AF7264", Offset = "0x1AF7264", Length = "0x8")]
	[Token(Token = "0x600014E")]
	public void set_hashCode(int value) { }

	[Address(RVA = "0x1AF7274", Offset = "0x1AF7274", Length = "0x8")]
	[Token(Token = "0x6000150")]
	public void set_material(Material value) { }

	[Address(RVA = "0x1AF7314", Offset = "0x1AF7314", Length = "0x8")]
	[Token(Token = "0x6000152")]
	public void set_materialHashCode(int value) { }

	[Address(RVA = "0x1AF7204", Offset = "0x1AF7204", Length = "0x8")]
	[Token(Token = "0x600014B")]
	internal void set_version(string value) { }

}

