namespace System.ComponentModel.Design;

[Token(Token = "0x2000170")]
public interface IComponentChangeService
{

	[Token(Token = "0x60008FC")]
	public void OnComponentChanged(object component, MemberDescriptor member, object oldValue, object newValue) { }

	[Token(Token = "0x60008FD")]
	public void OnComponentChanging(object component, MemberDescriptor member) { }

}

