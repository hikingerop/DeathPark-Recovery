namespace System.Runtime.Remoting.Proxies;

[Token(Token = "0x200033E")]
internal class TransparentProxy
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000D8A")]
	public RealProxy _rp; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000D8B")]
	private RuntimeRemoteClassHandle _class; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000D8C")]
	private bool _custom_type_info; //Field offset: 0x20

	[Token(Token = "0x170002E1")]
	private bool IsContextBoundObject
	{
		[Address(RVA = "0x119DD18", Offset = "0x119DD18", Length = "0x1C")]
		[Token(Token = "0x6001AAC")]
		private get { } //Length: 28
	}

	[Token(Token = "0x170002E2")]
	private Context TargetContext
	{
		[Address(RVA = "0x119DD34", Offset = "0x119DD34", Length = "0x18")]
		[Token(Token = "0x6001AAD")]
		private get { } //Length: 24
	}

	[Address(RVA = "0x119EBBC", Offset = "0x119EBBC", Length = "0x8")]
	[Token(Token = "0x6001AB1")]
	public TransparentProxy() { }

	[Address(RVA = "0x119DD18", Offset = "0x119DD18", Length = "0x1C")]
	[Token(Token = "0x6001AAC")]
	private bool get_IsContextBoundObject() { }

	[Address(RVA = "0x119DD34", Offset = "0x119DD34", Length = "0x18")]
	[Token(Token = "0x6001AAD")]
	private Context get_TargetContext() { }

	[Address(RVA = "0x119DC58", Offset = "0x119DC58", Length = "0xC0")]
	[Token(Token = "0x6001AAB")]
	internal RuntimeType GetProxyType() { }

	[Address(RVA = "0x119DD4C", Offset = "0x119DD4C", Length = "0x40")]
	[Token(Token = "0x6001AAE")]
	private bool InCurrentContext() { }

	[Address(RVA = "0x119DD8C", Offset = "0x119DD8C", Length = "0x2B4")]
	[Token(Token = "0x6001AAF")]
	internal object LoadRemoteFieldNew(IntPtr classPtr, IntPtr fieldPtr) { }

	[Address(RVA = "0x119E904", Offset = "0x119E904", Length = "0x2B8")]
	[Token(Token = "0x6001AB0")]
	internal void StoreRemoteField(IntPtr classPtr, IntPtr fieldPtr, object arg) { }

}

