namespace Newtonsoft.Json.Linq;

[Nullable(0)]
[NullableContext(1)]
[Token(Token = "0x20000E8")]
public class JPropertyDescriptor : PropertyDescriptor
{

	[Token(Token = "0x17000135")]
	public virtual Type ComponentType
	{
		[Address(RVA = "0x137AF44", Offset = "0x137AF44", Length = "0x60")]
		[Token(Token = "0x6000700")]
		 get { } //Length: 96
	}

	[Token(Token = "0x17000136")]
	public virtual bool IsReadOnly
	{
		[Address(RVA = "0x137AFA4", Offset = "0x137AFA4", Length = "0x8")]
		[Token(Token = "0x6000701")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000138")]
	protected virtual int NameHashCode
	{
		[Address(RVA = "0x137AFDC", Offset = "0x137AFDC", Length = "0x8")]
		[Token(Token = "0x6000703")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000137")]
	public virtual Type PropertyType
	{
		[Address(RVA = "0x137AFAC", Offset = "0x137AFAC", Length = "0x30")]
		[Token(Token = "0x6000702")]
		 get { } //Length: 48
	}

	[Address(RVA = "0x1379940", Offset = "0x1379940", Length = "0xC")]
	[Token(Token = "0x60006FA")]
	public JPropertyDescriptor(string name) { }

	[Address(RVA = "0x137AD64", Offset = "0x137AD64", Length = "0x8")]
	[Token(Token = "0x60006FB")]
	public virtual bool CanResetValue(object component) { }

	[Address(RVA = "0x137AF44", Offset = "0x137AF44", Length = "0x60")]
	[Token(Token = "0x6000700")]
	public virtual Type get_ComponentType() { }

	[Address(RVA = "0x137AFA4", Offset = "0x137AFA4", Length = "0x8")]
	[Token(Token = "0x6000701")]
	public virtual bool get_IsReadOnly() { }

	[Address(RVA = "0x137AFDC", Offset = "0x137AFDC", Length = "0x8")]
	[Token(Token = "0x6000703")]
	protected virtual int get_NameHashCode() { }

	[Address(RVA = "0x137AFAC", Offset = "0x137AFAC", Length = "0x30")]
	[Token(Token = "0x6000702")]
	public virtual Type get_PropertyType() { }

	[Address(RVA = "0x137AD6C", Offset = "0x137AD6C", Length = "0x9C")]
	[NullableContext(2)]
	[Token(Token = "0x60006FC")]
	public virtual object GetValue(object component) { }

	[Address(RVA = "0x137AE08", Offset = "0x137AE08", Length = "0x4")]
	[Token(Token = "0x60006FD")]
	public virtual void ResetValue(object component) { }

	[Address(RVA = "0x137AE0C", Offset = "0x137AE0C", Length = "0x130")]
	[NullableContext(2)]
	[Token(Token = "0x60006FE")]
	public virtual void SetValue(object component, object value) { }

	[Address(RVA = "0x137AF3C", Offset = "0x137AF3C", Length = "0x8")]
	[Token(Token = "0x60006FF")]
	public virtual bool ShouldSerializeValue(object component) { }

}

