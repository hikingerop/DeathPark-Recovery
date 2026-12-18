namespace System.Runtime.Remoting.Messaging;

[CLSCompliant(False)]
[ComVisible(True)]
[Token(Token = "0x2000387")]
public class ConstructionCall : MethodCall, IConstructionCallMessage, IMessage, IMethodCallMessage, IMethodMessage
{
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x4000E25")]
	private IActivator _activator; //Field offset: 0x68
	[FieldOffset(Offset = "0x70")]
	[Token(Token = "0x4000E26")]
	private Object[] _activationAttributes; //Field offset: 0x70
	[FieldOffset(Offset = "0x78")]
	[Token(Token = "0x4000E27")]
	private IList _contextProperties; //Field offset: 0x78
	[FieldOffset(Offset = "0x80")]
	[Token(Token = "0x4000E28")]
	private Type _activationType; //Field offset: 0x80
	[FieldOffset(Offset = "0x88")]
	[Token(Token = "0x4000E29")]
	private string _activationTypeName; //Field offset: 0x88
	[FieldOffset(Offset = "0x90")]
	[Token(Token = "0x4000E2A")]
	private bool _isContextOk; //Field offset: 0x90
	[FieldOffset(Offset = "0x98")]
	[Token(Token = "0x4000E2B")]
	private RemotingProxy _sourceProxy; //Field offset: 0x98

	[Token(Token = "0x17000338")]
	public override Type ActivationType
	{
		[Address(RVA = "0x11AEE4C", Offset = "0x11AEE4C", Length = "0xBC")]
		[Token(Token = "0x6001BF8")]
		 get { } //Length: 188
	}

	[Token(Token = "0x17000339")]
	public override string ActivationTypeName
	{
		[Address(RVA = "0x11AEF08", Offset = "0x11AEF08", Length = "0x8")]
		[Token(Token = "0x6001BF9")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700033A")]
	public override IActivator Activator
	{
		[Address(RVA = "0x11AEF10", Offset = "0x11AEF10", Length = "0x8")]
		[Token(Token = "0x6001BFA")]
		 get { } //Length: 8
		[Address(RVA = "0x11AEF18", Offset = "0x11AEF18", Length = "0x8")]
		[Token(Token = "0x6001BFB")]
		 set { } //Length: 8
	}

	[Token(Token = "0x1700033B")]
	public override Object[] CallSiteActivationAttributes
	{
		[Address(RVA = "0x11AEF20", Offset = "0x11AEF20", Length = "0x8")]
		[Token(Token = "0x6001BFC")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700033C")]
	public override IList ContextProperties
	{
		[Address(RVA = "0x11AEF30", Offset = "0x11AEF30", Length = "0x64")]
		[Token(Token = "0x6001BFE")]
		 get { } //Length: 100
	}

	[Token(Token = "0x17000337")]
	internal bool IsContextOk
	{
		[Address(RVA = "0x11AEE3C", Offset = "0x11AEE3C", Length = "0x8")]
		[Token(Token = "0x6001BF6")]
		internal get { } //Length: 8
		[Address(RVA = "0x11AEE44", Offset = "0x11AEE44", Length = "0x8")]
		[Token(Token = "0x6001BF7")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x1700033D")]
	public virtual IDictionary Properties
	{
		[Address(RVA = "0x11AFC00", Offset = "0x11AFC00", Length = "0x30")]
		[Token(Token = "0x6001C01")]
		 get { } //Length: 48
	}

	[Token(Token = "0x1700033E")]
	internal RemotingProxy SourceProxy
	{
		[Address(RVA = "0x11AFC60", Offset = "0x11AFC60", Length = "0x8")]
		[Token(Token = "0x6001C02")]
		internal get { } //Length: 8
		[Address(RVA = "0x11AFC68", Offset = "0x11AFC68", Length = "0x8")]
		[Token(Token = "0x6001C03")]
		internal set { } //Length: 8
	}

	[Address(RVA = "0x11AEC08", Offset = "0x11AEC08", Length = "0x50")]
	[Token(Token = "0x6001BF3")]
	internal ConstructionCall(Type type) { }

	[Address(RVA = "0x11AEC60", Offset = "0x11AEC60", Length = "0x4")]
	[Token(Token = "0x6001BF4")]
	internal ConstructionCall(SerializationInfo info, StreamingContext context) { }

	[Address(RVA = "0x11AEE4C", Offset = "0x11AEE4C", Length = "0xBC")]
	[Token(Token = "0x6001BF8")]
	public override Type get_ActivationType() { }

	[Address(RVA = "0x11AEF08", Offset = "0x11AEF08", Length = "0x8")]
	[Token(Token = "0x6001BF9")]
	public override string get_ActivationTypeName() { }

	[Address(RVA = "0x11AEF10", Offset = "0x11AEF10", Length = "0x8")]
	[Token(Token = "0x6001BFA")]
	public override IActivator get_Activator() { }

	[Address(RVA = "0x11AEF20", Offset = "0x11AEF20", Length = "0x8")]
	[Token(Token = "0x6001BFC")]
	public override Object[] get_CallSiteActivationAttributes() { }

	[Address(RVA = "0x11AEF30", Offset = "0x11AEF30", Length = "0x64")]
	[Token(Token = "0x6001BFE")]
	public override IList get_ContextProperties() { }

	[Address(RVA = "0x11AEE3C", Offset = "0x11AEE3C", Length = "0x8")]
	[Token(Token = "0x6001BF6")]
	internal bool get_IsContextOk() { }

	[Address(RVA = "0x11AFC00", Offset = "0x11AFC00", Length = "0x30")]
	[Token(Token = "0x6001C01")]
	public virtual IDictionary get_Properties() { }

	[Address(RVA = "0x11AFC60", Offset = "0x11AFC60", Length = "0x8")]
	[Token(Token = "0x6001C02")]
	internal RemotingProxy get_SourceProxy() { }

	[Address(RVA = "0x11AF648", Offset = "0x11AF648", Length = "0x184")]
	[Token(Token = "0x6001C00")]
	public virtual void GetObjectData(SerializationInfo info, StreamingContext context) { }

	[Address(RVA = "0x11AED0C", Offset = "0x11AED0C", Length = "0x84")]
	[Token(Token = "0x6001BF5")]
	internal virtual void InitDictionary() { }

	[Address(RVA = "0x11AEF94", Offset = "0x11AEF94", Length = "0x294")]
	[Token(Token = "0x6001BFF")]
	internal virtual void InitMethodProperty(string key, object value) { }

	[Address(RVA = "0x11AEF18", Offset = "0x11AEF18", Length = "0x8")]
	[Token(Token = "0x6001BFB")]
	public override void set_Activator(IActivator value) { }

	[Address(RVA = "0x11AEE44", Offset = "0x11AEE44", Length = "0x8")]
	[Token(Token = "0x6001BF7")]
	internal void set_IsContextOk(bool value) { }

	[Address(RVA = "0x11AFC68", Offset = "0x11AFC68", Length = "0x8")]
	[Token(Token = "0x6001C03")]
	internal void set_SourceProxy(RemotingProxy value) { }

	[Address(RVA = "0x11AEF28", Offset = "0x11AEF28", Length = "0x8")]
	[Token(Token = "0x6001BFD")]
	internal void SetActivationAttributes(Object[] attributes) { }

}

