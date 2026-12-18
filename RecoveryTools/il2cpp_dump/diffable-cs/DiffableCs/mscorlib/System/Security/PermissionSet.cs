namespace System.Security;

[ComVisible(True)]
[MonoTODO("CAS support is experimental (and unsupported).")]
[Token(Token = "0x20002A6")]
public class PermissionSet : ISecurityEncodable, ICollection, IEnumerable, IDeserializationCallback
{
	[Token(Token = "0x4000B6D")]
	private static Object[] psUnrestricted; //Field offset: 0x0
	[Token(Token = "0x4000B72")]
	private static Object[] action; //Field offset: 0x8
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000B6E")]
	private PermissionState state; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000B6F")]
	private ArrayList list; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000B70")]
	private bool _declsec; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000B71")]
	private Boolean[] _ignored; //Field offset: 0x28

	[Token(Token = "0x1700024C")]
	public override int Count
	{
		[Address(RVA = "0x1165554", Offset = "0x1165554", Length = "0x20")]
		[Token(Token = "0x600170B")]
		 get { } //Length: 32
	}

	[Token(Token = "0x1700024D")]
	public override bool IsSynchronized
	{
		[Address(RVA = "0x1165574", Offset = "0x1165574", Length = "0x20")]
		[Token(Token = "0x600170C")]
		 get { } //Length: 32
	}

	[Token(Token = "0x1700024E")]
	public override object SyncRoot
	{
		[Address(RVA = "0x1165594", Offset = "0x1165594", Length = "0x4")]
		[Token(Token = "0x600170D")]
		 get { } //Length: 4
	}

	[Address(RVA = "0x116559C", Offset = "0x116559C", Length = "0x148")]
	[Token(Token = "0x6001711")]
	private static PermissionSet() { }

	[Address(RVA = "0x11641E8", Offset = "0x11641E8", Length = "0x4C")]
	[Token(Token = "0x6001702")]
	internal PermissionSet(IPermission perm) { }

	[Address(RVA = "0x11644F8", Offset = "0x11644F8", Length = "0x64")]
	[Token(Token = "0x6001700")]
	internal PermissionSet() { }

	[Address(RVA = "0x11645DC", Offset = "0x11645DC", Length = "0x30")]
	[Token(Token = "0x6001701")]
	public PermissionSet(PermissionState state) { }

	[Address(RVA = "0x1164234", Offset = "0x1164234", Length = "0x78")]
	[Token(Token = "0x6001705")]
	internal void CasOnlyDemand(int skip) { }

	[Address(RVA = "0x1164E04", Offset = "0x1164E04", Length = "0x168")]
	[Token(Token = "0x6001703")]
	public override void CopyTo(Array array, int index) { }

	[Address(RVA = "0x1164F6C", Offset = "0x1164F6C", Length = "0x228")]
	[Token(Token = "0x6001704")]
	public override void Demand() { }

	[Address(RVA = "0x1164BF4", Offset = "0x1164BF4", Length = "0x194")]
	[ComVisible(False)]
	[Token(Token = "0x600170F")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0x1165554", Offset = "0x1165554", Length = "0x20")]
	[Token(Token = "0x600170B")]
	public override int get_Count() { }

	[Address(RVA = "0x1165574", Offset = "0x1165574", Length = "0x20")]
	[Token(Token = "0x600170C")]
	public override bool get_IsSynchronized() { }

	[Address(RVA = "0x1165594", Offset = "0x1165594", Length = "0x4")]
	[Token(Token = "0x600170D")]
	public override object get_SyncRoot() { }

	[Address(RVA = "0x1165508", Offset = "0x1165508", Length = "0x20")]
	[Token(Token = "0x6001706")]
	public override IEnumerator GetEnumerator() { }

	[Address(RVA = "0x1164DC0", Offset = "0x1164DC0", Length = "0x44")]
	[ComVisible(False)]
	[Token(Token = "0x6001710")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x1165194", Offset = "0x1165194", Length = "0x364")]
	[Token(Token = "0x6001707")]
	public bool IsEmpty() { }

	[Address(RVA = "0x11654F8", Offset = "0x11654F8", Length = "0x10")]
	[Token(Token = "0x6001708")]
	public bool IsUnrestricted() { }

	[Address(RVA = "0x1165598", Offset = "0x1165598", Length = "0x4")]
	[MonoTODO("may not be required")]
	[Token(Token = "0x600170E")]
	private override void System.Runtime.Serialization.IDeserializationCallback.OnDeserialization(object sender) { }

	[Address(RVA = "0x1165528", Offset = "0x1165528", Length = "0x2C")]
	[Token(Token = "0x6001709")]
	public virtual string ToString() { }

	[Address(RVA = "0x116474C", Offset = "0x116474C", Length = "0x424")]
	[Token(Token = "0x600170A")]
	public override SecurityElement ToXml() { }

}

