namespace System.ComponentModel;

[ComVisible(True)]
[Token(Token = "0x2000158")]
public abstract class MemberDescriptor
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400052D")]
	private string name; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400052E")]
	private string displayName; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400052F")]
	private int nameHash; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000530")]
	private AttributeCollection attributeCollection; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000531")]
	private Attribute[] attributes; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000532")]
	private Attribute[] originalAttributes; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000533")]
	private bool attributesFiltered; //Field offset: 0x40
	[FieldOffset(Offset = "0x41")]
	[Token(Token = "0x4000534")]
	private bool attributesFilled; //Field offset: 0x41
	[FieldOffset(Offset = "0x44")]
	[Token(Token = "0x4000535")]
	private int metadataVersion; //Field offset: 0x44
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x4000536")]
	private string category; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4000537")]
	private string description; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x4000538")]
	private object lockCookie; //Field offset: 0x58

	[Token(Token = "0x1700019E")]
	protected override Attribute[] AttributeArray
	{
		[Address(RVA = "0x172AC54", Offset = "0x172AC54", Length = "0x20")]
		[Token(Token = "0x6000815")]
		 get { } //Length: 32
		[Address(RVA = "0x172B44C", Offset = "0x172B44C", Length = "0xC8")]
		[Token(Token = "0x6000816")]
		 set { } //Length: 200
	}

	[Token(Token = "0x1700019F")]
	public override AttributeCollection Attributes
	{
		[Address(RVA = "0x172B514", Offset = "0x172B514", Length = "0xEC")]
		[Token(Token = "0x6000817")]
		 get { } //Length: 236
	}

	[Token(Token = "0x170001A2")]
	public override string DisplayName
	{
		[Address(RVA = "0x171EB10", Offset = "0x171EB10", Length = "0x110")]
		[Token(Token = "0x600081A")]
		 get { } //Length: 272
	}

	[Token(Token = "0x170001A0")]
	public override string Name
	{
		[Address(RVA = "0x172B600", Offset = "0x172B600", Length = "0x50")]
		[Token(Token = "0x6000818")]
		 get { } //Length: 80
	}

	[Token(Token = "0x170001A1")]
	protected override int NameHashCode
	{
		[Address(RVA = "0x172B650", Offset = "0x172B650", Length = "0x8")]
		[Token(Token = "0x6000819")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x1721C58", Offset = "0x1721C58", Length = "0x190")]
	[Token(Token = "0x6000813")]
	protected MemberDescriptor(string name, Attribute[] attributes) { }

	[Address(RVA = "0x1721DE8", Offset = "0x1721DE8", Length = "0x410")]
	[Token(Token = "0x6000814")]
	protected MemberDescriptor(MemberDescriptor oldMemberDescriptor, Attribute[] newAttributes) { }

	[Address(RVA = "0x172AC74", Offset = "0x172AC74", Length = "0xB0")]
	[Token(Token = "0x600081B")]
	private void CheckAttributesValid() { }

	[Address(RVA = "0x172B658", Offset = "0x172B658", Length = "0x70")]
	[Token(Token = "0x600081C")]
	protected override AttributeCollection CreateAttributeCollection() { }

	[Address(RVA = "0x172B6C8", Offset = "0x172B6C8", Length = "0x248")]
	[Token(Token = "0x600081D")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0x1722A08", Offset = "0x1722A08", Length = "0xF4")]
	[Token(Token = "0x600081E")]
	protected override void FillAttributes(IList attributeList) { }

	[Address(RVA = "0x172AD24", Offset = "0x172AD24", Length = "0x728")]
	[Token(Token = "0x600081F")]
	private void FilterAttributesIfNeeded() { }

	[Address(RVA = "0x172B910", Offset = "0x172B910", Length = "0x8")]
	[Token(Token = "0x6000820")]
	protected static MethodInfo FindMethod(Type componentClass, string name, Type[] args, Type returnType) { }

	[Address(RVA = "0x172B918", Offset = "0x172B918", Length = "0xA4")]
	[Token(Token = "0x6000821")]
	protected static MethodInfo FindMethod(Type componentClass, string name, Type[] args, Type returnType, bool publicOnly) { }

	[Address(RVA = "0x172AC54", Offset = "0x172AC54", Length = "0x20")]
	[Token(Token = "0x6000815")]
	protected override Attribute[] get_AttributeArray() { }

	[Address(RVA = "0x172B514", Offset = "0x172B514", Length = "0xEC")]
	[Token(Token = "0x6000817")]
	public override AttributeCollection get_Attributes() { }

	[Address(RVA = "0x171EB10", Offset = "0x171EB10", Length = "0x110")]
	[Token(Token = "0x600081A")]
	public override string get_DisplayName() { }

	[Address(RVA = "0x172B600", Offset = "0x172B600", Length = "0x50")]
	[Token(Token = "0x6000818")]
	public override string get_Name() { }

	[Address(RVA = "0x172B650", Offset = "0x172B650", Length = "0x8")]
	[Token(Token = "0x6000819")]
	protected override int get_NameHashCode() { }

	[Address(RVA = "0x172B9BC", Offset = "0x172B9BC", Length = "0x8")]
	[Token(Token = "0x6000822")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x1722C30", Offset = "0x1722C30", Length = "0xF8")]
	[Token(Token = "0x6000823")]
	protected override object GetInvocationTarget(Type type, object instance) { }

	[Address(RVA = "0x171EC20", Offset = "0x171EC20", Length = "0xFC")]
	[Token(Token = "0x6000824")]
	protected static ISite GetSite(object component) { }

	[Address(RVA = "0x172B44C", Offset = "0x172B44C", Length = "0xC8")]
	[Token(Token = "0x6000816")]
	protected override void set_AttributeArray(Attribute[] value) { }

}

