namespace System.ComponentModel;

[ClassInterface(ClassInterfaceType::AutoDispatch (1))]
[ComVisible(True)]
[DesignerCategory("Component")]
[Token(Token = "0x2000153")]
public class Component : MarshalByRefObject
{
	[Token(Token = "0x400052A")]
	private static readonly object EventDisposed; //Field offset: 0x0

	[Token(Token = "0x17000198")]
	protected override bool CanRaiseEvents
	{
		[Address(RVA = "0x1728234", Offset = "0x1728234", Length = "0x8")]
		[Token(Token = "0x60007FA")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000199")]
	internal bool CanRaiseEventsInternal
	{
		[Address(RVA = "0x1713588", Offset = "0x1713588", Length = "0xC")]
		[Token(Token = "0x60007FB")]
		internal get { } //Length: 12
	}

	[Address(RVA = "0x172823C", Offset = "0x172823C", Length = "0x70")]
	[Token(Token = "0x60007FC")]
	private static Component() { }

	[Address(RVA = "0x1728234", Offset = "0x1728234", Length = "0x8")]
	[Token(Token = "0x60007FA")]
	protected override bool get_CanRaiseEvents() { }

	[Address(RVA = "0x1713588", Offset = "0x1713588", Length = "0xC")]
	[Token(Token = "0x60007FB")]
	internal bool get_CanRaiseEventsInternal() { }

}

