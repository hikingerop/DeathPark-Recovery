namespace System.ComponentModel;

[DesignerCategory("Component")]
[Token(Token = "0x2000133")]
[TypeConverter(typeof(ComponentConverter))]
public class MarshalByValueComponent : IComponent, IDisposable, IServiceProvider
{
	[Token(Token = "0x4000500")]
	private static readonly object s_eventDisposed; //Field offset: 0x0
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000501")]
	private ISite _site; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000502")]
	private EventHandlerList _events; //Field offset: 0x18

	[Browsable(False)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility::Hidden (0))]
	[Token(Token = "0x17000172")]
	public override ISite Site
	{
		[Address(RVA = "0x1720BD0", Offset = "0x1720BD0", Length = "0x8")]
		[Token(Token = "0x6000732")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x17210BC", Offset = "0x17210BC", Length = "0x70")]
	[Token(Token = "0x6000737")]
	private static MarshalByValueComponent() { }

	[Address(RVA = "0x1720B38", Offset = "0x1720B38", Length = "0x8")]
	[Token(Token = "0x6000730")]
	public MarshalByValueComponent() { }

	[Address(RVA = "0x1720BD8", Offset = "0x1720BD8", Length = "0x6C")]
	[Token(Token = "0x6000733")]
	public override void Dispose() { }

	[Address(RVA = "0x1720C44", Offset = "0x1720C44", Length = "0x294")]
	[Token(Token = "0x6000734")]
	protected override void Dispose(bool disposing) { }

	[Address(RVA = "0x1720B40", Offset = "0x1720B40", Length = "0x90")]
	[Token(Token = "0x6000731")]
	protected virtual void Finalize() { }

	[Address(RVA = "0x1720BD0", Offset = "0x1720BD0", Length = "0x8")]
	[Token(Token = "0x6000732")]
	public override ISite get_Site() { }

	[Address(RVA = "0x1720ED8", Offset = "0x1720ED8", Length = "0xB4")]
	[Token(Token = "0x6000735")]
	public override object GetService(Type service) { }

	[Address(RVA = "0x1720F8C", Offset = "0x1720F8C", Length = "0x130")]
	[Token(Token = "0x6000736")]
	public virtual string ToString() { }

}

