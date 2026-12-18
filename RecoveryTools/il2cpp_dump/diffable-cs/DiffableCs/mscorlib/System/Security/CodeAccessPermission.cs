namespace System.Security;

[ComVisible(True)]
[MonoTODO("CAS support is experimental (and unsupported).")]
[Token(Token = "0x20002A4")]
public abstract class CodeAccessPermission : IPermission, ISecurityEncodable
{

	[Address(RVA = "0x11641AC", Offset = "0x11641AC", Length = "0x8")]
	[Token(Token = "0x60016EF")]
	protected CodeAccessPermission() { }

	[Address(RVA = "0x11643F4", Offset = "0x11643F4", Length = "0xAC")]
	[Token(Token = "0x60016F6")]
	internal static PermissionState CheckPermissionState(PermissionState state, bool allowUnrestricted) { }

	[Address(RVA = "0x11641B4", Offset = "0x11641B4", Length = "0x2C")]
	[Conditional("MONO_FEATURE_CAS")]
	[Token(Token = "0x60016F0")]
	public override void Demand() { }

	[Address(RVA = "0x11642AC", Offset = "0x11642AC", Length = "0x118")]
	[ComVisible(False)]
	[Token(Token = "0x60016F1")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0x11643C4", Offset = "0x11643C4", Length = "0x8")]
	[ComVisible(False)]
	[Token(Token = "0x60016F2")]
	public virtual int GetHashCode() { }

	[Token(Token = "0x60016F3")]
	public abstract bool IsSubsetOf(IPermission target) { }

	[Address(RVA = "0x11644A0", Offset = "0x11644A0", Length = "0x4")]
	[Token(Token = "0x60016F7")]
	private override void System.Security.IPermission.Demand() { }

	[Address(RVA = "0x11643CC", Offset = "0x11643CC", Length = "0x28")]
	[Token(Token = "0x60016F4")]
	public virtual string ToString() { }

	[Token(Token = "0x60016F5")]
	public abstract SecurityElement ToXml() { }

}

