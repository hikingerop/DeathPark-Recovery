namespace System.Security;

[ComVisible(True)]
[Token(Token = "0x20002A5")]
public sealed class NamedPermissionSet : PermissionSet
{
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000B6B")]
	private string name; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000B6C")]
	private string description; //Field offset: 0x38

	[Token(Token = "0x1700024B")]
	public string Name
	{
		[Address(RVA = "0x11646AC", Offset = "0x11646AC", Length = "0x8")]
		[Token(Token = "0x60016FB")]
		 get { } //Length: 8
		[Address(RVA = "0x116460C", Offset = "0x116460C", Length = "0x98")]
		[Token(Token = "0x60016FC")]
		 set { } //Length: 152
	}

	[Address(RVA = "0x11644A4", Offset = "0x11644A4", Length = "0x54")]
	[Token(Token = "0x60016F8")]
	internal NamedPermissionSet() { }

	[Address(RVA = "0x116455C", Offset = "0x116455C", Length = "0x80")]
	[Token(Token = "0x60016F9")]
	public NamedPermissionSet(string name, PermissionState state) { }

	[Address(RVA = "0x11646A4", Offset = "0x11646A4", Length = "0x8")]
	[Token(Token = "0x60016FA")]
	public NamedPermissionSet(string name) { }

	[Address(RVA = "0x1164B70", Offset = "0x1164B70", Length = "0x84")]
	[ComVisible(False)]
	[Token(Token = "0x60016FE")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0x11646AC", Offset = "0x11646AC", Length = "0x8")]
	[Token(Token = "0x60016FB")]
	public string get_Name() { }

	[Address(RVA = "0x1164D88", Offset = "0x1164D88", Length = "0x38")]
	[ComVisible(False)]
	[Token(Token = "0x60016FF")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x116460C", Offset = "0x116460C", Length = "0x98")]
	[Token(Token = "0x60016FC")]
	public void set_Name(string value) { }

	[Address(RVA = "0x11646B4", Offset = "0x11646B4", Length = "0x98")]
	[Token(Token = "0x60016FD")]
	public virtual SecurityElement ToXml() { }

}

