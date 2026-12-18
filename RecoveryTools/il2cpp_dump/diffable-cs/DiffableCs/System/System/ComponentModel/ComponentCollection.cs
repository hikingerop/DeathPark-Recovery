namespace System.ComponentModel;

[DefaultMember("Item")]
[Token(Token = "0x20000FB")]
public class ComponentCollection : ReadOnlyCollectionBase
{

	[Token(Token = "0x17000132")]
	public override IComponent Item
	{
		[Address(RVA = "0x17124E0", Offset = "0x17124E0", Length = "0x544")]
		[Token(Token = "0x6000618")]
		 get { } //Length: 1348
	}

	[Address(RVA = "0x17124E0", Offset = "0x17124E0", Length = "0x544")]
	[Token(Token = "0x6000618")]
	public override IComponent get_Item(string name) { }

}

