namespace UnityEngine.UIElements;

[Token(Token = "0x20002DE")]
internal class InlineStyleAccessPropertyBag : PropertyBag<InlineStyleAccess>, INamedProperties<InlineStyleAccess>
{
	[Token(Token = "0x20002DF")]
	private class AlignContentProperty : InlineStyleEnumProperty<Align>
	{

		[Token(Token = "0x17000515")]
		public virtual bool IsReadOnly
		{
			[Address(RVA = "0x1B5059C", Offset = "0x1B5059C", Length = "0x8")]
			[Token(Token = "0x600162F")]
			 get { } //Length: 8
		}

		[Token(Token = "0x17000513")]
		public virtual string Name
		{
			[Address(RVA = "0x1B5051C", Offset = "0x1B5051C", Length = "0x40")]
			[Token(Token = "0x600162D")]
			 get { } //Length: 64
		}

		[Token(Token = "0x17000514")]
		public virtual string ussName
		{
			[Address(RVA = "0x1B5055C", Offset = "0x1B5055C", Length = "0x40")]
			[Token(Token = "0x600162E")]
			 get { } //Length: 64
		}

		[Address(RVA = "0x1B4FC80", Offset = "0x1B4FC80", Length = "0x48")]
		[Token(Token = "0x6001632")]
		public AlignContentProperty() { }

		[Address(RVA = "0x1B5059C", Offset = "0x1B5059C", Length = "0x8")]
		[Token(Token = "0x600162F")]
		public virtual bool get_IsReadOnly() { }

		[Address(RVA = "0x1B5051C", Offset = "0x1B5051C", Length = "0x40")]
		[Token(Token = "0x600162D")]
		public virtual string get_Name() { }

		[Address(RVA = "0x1B5055C", Offset = "0x1B5055C", Length = "0x40")]
		[Token(Token = "0x600162E")]
		public virtual string get_ussName() { }

		[Address(RVA = "0x1B505A4", Offset = "0x1B505A4", Length = "0xA0")]
		[Token(Token = "0x6001630")]
		public virtual StyleEnum<Align> GetValue(ref InlineStyleAccess container) { }

		[Address(RVA = "0x1B50644", Offset = "0x1B50644", Length = "0xAC")]
		[Token(Token = "0x6001631")]
		public virtual void SetValue(ref InlineStyleAccess container, StyleEnum<Align> value) { }

	}

	[Token(Token = "0x20002E0")]
	private class AlignItemsProperty : InlineStyleEnumProperty<Align>
	{

		[Token(Token = "0x17000518")]
		public virtual bool IsReadOnly
		{
			[Address(RVA = "0x1B50770", Offset = "0x1B50770", Length = "0x8")]
			[Token(Token = "0x6001635")]
			 get { } //Length: 8
		}

		[Token(Token = "0x17000516")]
		public virtual string Name
		{
			[Address(RVA = "0x1B506F0", Offset = "0x1B506F0", Length = "0x40")]
			[Token(Token = "0x6001633")]
			 get { } //Length: 64
		}

		[Token(Token = "0x17000517")]
		public virtual string ussName
		{
			[Address(RVA = "0x1B50730", Offset = "0x1B50730", Length = "0x40")]
			[Token(Token = "0x6001634")]
			 get { } //Length: 64
		}

		[Address(RVA = "0x1B4FCC8", Offset = "0x1B4FCC8", Length = "0x48")]
		[Token(Token = "0x6001638")]
		public AlignItemsProperty() { }

		[Address(RVA = "0x1B50770", Offset = "0x1B50770", Length = "0x8")]
		[Token(Token = "0x6001635")]
		public virtual bool get_IsReadOnly() { }

		[Address(RVA = "0x1B506F0", Offset = "0x1B506F0", Length = "0x40")]
		[Token(Token = "0x6001633")]
		public virtual string get_Name() { }

		[Address(RVA = "0x1B50730", Offset = "0x1B50730", Length = "0x40")]
		[Token(Token = "0x6001634")]
		public virtual string get_ussName() { }

		[Address(RVA = "0x1B50778", Offset = "0x1B50778", Length = "0xA4")]
		[Token(Token = "0x6001636")]
		public virtual StyleEnum<Align> GetValue(ref InlineStyleAccess container) { }

		[Address(RVA = "0x1B5081C", Offset = "0x1B5081C", Length = "0xAC")]
		[Token(Token = "0x6001637")]
		public virtual void SetValue(ref InlineStyleAccess container, StyleEnum<Align> value) { }

	}

	[Token(Token = "0x20002E1")]
	private class AlignSelfProperty : InlineStyleEnumProperty<Align>
	{

		[Token(Token = "0x1700051B")]
		public virtual bool IsReadOnly
		{
			[Address(RVA = "0x1B50948", Offset = "0x1B50948", Length = "0x8")]
			[Token(Token = "0x600163B")]
			 get { } //Length: 8
		}

		[Token(Token = "0x17000519")]
		public virtual string Name
		{
			[Address(RVA = "0x1B508C8", Offset = "0x1B508C8", Length = "0x40")]
			[Token(Token = "0x6001639")]
			 get { } //Length: 64
		}

		[Token(Token = "0x1700051A")]
		public virtual string ussName
		{
			[Address(RVA = "0x1B50908", Offset = "0x1B50908", Length = "0x40")]
			[Token(Token = "0x600163A")]
			 get { } //Length: 64
		}

		[Address(RVA = "0x1B4FD10", Offset = "0x1B4FD10", Length = "0x48")]
		[Token(Token = "0x600163E")]
		public AlignSelfProperty() { }

		[Address(RVA = "0x1B50948", Offset = "0x1B50948", Length = "0x8")]
		[Token(Token = "0x600163B")]
		public virtual bool get_IsReadOnly() { }

		[Address(RVA = "0x1B508C8", Offset = "0x1B508C8", Length = "0x40")]
		[Token(Token = "0x6001639")]
		public virtual string get_Name() { }

		[Address(RVA = "0x1B50908", Offset = "0x1B50908", Length = "0x40")]
		[Token(Token = "0x600163A")]
		public virtual string get_ussName() { }

		[Address(RVA = "0x1B50950", Offset = "0x1B50950", Length = "0xA4")]
		[Token(Token = "0x600163C")]
		public virtual StyleEnum<Align> GetValue(ref InlineStyleAccess container) { }

		[Address(RVA = "0x1B509F4", Offset = "0x1B509F4", Length = "0xAC")]
		[Token(Token = "0x600163D")]
		public virtual void SetValue(ref InlineStyleAccess container, StyleEnum<Align> value) { }

	}

	[Token(Token = "0x20002E2")]
	private class BackgroundColorProperty : InlineStyleColorProperty
	{

		[Token(Token = "0x1700051E")]
		public virtual bool IsReadOnly
		{
			[Address(RVA = "0x1B50B20", Offset = "0x1B50B20", Length = "0x8")]
			[Token(Token = "0x6001641")]
			 get { } //Length: 8
		}

		[Token(Token = "0x1700051C")]
		public virtual string Name
		{
			[Address(RVA = "0x1B50AA0", Offset = "0x1B50AA0", Length = "0x40")]
			[Token(Token = "0x600163F")]
			 get { } //Length: 64
		}

		[Token(Token = "0x1700051D")]
		public virtual string ussName
		{
			[Address(RVA = "0x1B50AE0", Offset = "0x1B50AE0", Length = "0x40")]
			[Token(Token = "0x6001640")]
			 get { } //Length: 64
		}

		[Address(RVA = "0x1B4FD58", Offset = "0x1B4FD58", Length = "0x4")]
		[Token(Token = "0x6001644")]
		public BackgroundColorProperty() { }

		[Address(RVA = "0x1B50B20", Offset = "0x1B50B20", Length = "0x8")]
		[Token(Token = "0x6001641")]
		public virtual bool get_IsReadOnly() { }

		[Address(RVA = "0x1B50AA0", Offset = "0x1B50AA0", Length = "0x40")]
		[Token(Token = "0x600163F")]
		public virtual string get_Name() { }

		[Address(RVA = "0x1B50AE0", Offset = "0x1B50AE0", Length = "0x40")]
		[Token(Token = "0x6001640")]
		public virtual string get_ussName() { }

		[Address(RVA = "0x1B50B28", Offset = "0x1B50B28", Length = "0xC8")]
		[Token(Token = "0x6001642")]
		public virtual StyleColor GetValue(ref InlineStyleAccess container) { }

		[Address(RVA = "0x1B50BF0", Offset = "0x1B50BF0", Length = "0xDC")]
		[Token(Token = "0x6001643")]
		public virtual void SetValue(ref InlineStyleAccess container, StyleColor value) { }

	}

	[Token(Token = "0x20002E3")]
	private class BackgroundImageProperty : InlineStyleBackgroundProperty
	{

		[Token(Token = "0x17000521")]
		public virtual bool IsReadOnly
		{
			[Address(RVA = "0x1B50F34", Offset = "0x1B50F34", Length = "0x8")]
			[Token(Token = "0x6001647")]
			 get { } //Length: 8
		}

		[Token(Token = "0x1700051F")]
		public virtual string Name
		{
			[Address(RVA = "0x1B50EB4", Offset = "0x1B50EB4", Length = "0x40")]
			[Token(Token = "0x6001645")]
			 get { } //Length: 64
		}

		[Token(Token = "0x17000520")]
		public virtual string ussName
		{
			[Address(RVA = "0x1B50EF4", Offset = "0x1B50EF4", Length = "0x40")]
			[Token(Token = "0x6001646")]
			 get { } //Length: 64
		}

		[Address(RVA = "0x1B4FD5C", Offset = "0x1B4FD5C", Length = "0x4")]
		[Token(Token = "0x600164A")]
		public BackgroundImageProperty() { }

		[Address(RVA = "0x1B50F34", Offset = "0x1B50F34", Length = "0x8")]
		[Token(Token = "0x6001647")]
		public virtual bool get_IsReadOnly() { }

		[Address(RVA = "0x1B50EB4", Offset = "0x1B50EB4", Length = "0x40")]
		[Token(Token = "0x6001645")]
		public virtual string get_Name() { }

		[Address(RVA = "0x1B50EF4", Offset = "0x1B50EF4", Length = "0x40")]
		[Token(Token = "0x6001646")]
		public virtual string get_ussName() { }

		[Address(RVA = "0x1B50F3C", Offset = "0x1B50F3C", Length = "0xCC")]
		[Token(Token = "0x6001648")]
		public virtual StyleBackground GetValue(ref InlineStyleAccess container) { }

		[Address(RVA = "0x1B51008", Offset = "0x1B51008", Length = "0xDC")]
		[Token(Token = "0x6001649")]
		public virtual void SetValue(ref InlineStyleAccess container, StyleBackground value) { }

	}

	[Token(Token = "0x20002E4")]
	private class BackgroundPositionXProperty : InlineStyleBackgroundPositionProperty
	{

		[Token(Token = "0x17000524")]
		public virtual bool IsReadOnly
		{
			[Address(RVA = "0x1B5179C", Offset = "0x1B5179C", Length = "0x8")]
			[Token(Token = "0x600164D")]
			 get { } //Length: 8
		}

		[Token(Token = "0x17000522")]
		public virtual string Name
		{
			[Address(RVA = "0x1B5171C", Offset = "0x1B5171C", Length = "0x40")]
			[Token(Token = "0x600164B")]
			 get { } //Length: 64
		}

		[Token(Token = "0x17000523")]
		public virtual string ussName
		{
			[Address(RVA = "0x1B5175C", Offset = "0x1B5175C", Length = "0x40")]
			[Token(Token = "0x600164C")]
			 get { } //Length: 64
		}

		[Address(RVA = "0x1B4FD60", Offset = "0x1B4FD60", Length = "0x4")]
		[Token(Token = "0x6001650")]
		public BackgroundPositionXProperty() { }

		[Address(RVA = "0x1B5179C", Offset = "0x1B5179C", Length = "0x8")]
		[Token(Token = "0x600164D")]
		public virtual bool get_IsReadOnly() { }

		[Address(RVA = "0x1B5171C", Offset = "0x1B5171C", Length = "0x40")]
		[Token(Token = "0x600164B")]
		public virtual string get_Name() { }

		[Address(RVA = "0x1B5175C", Offset = "0x1B5175C", Length = "0x40")]
		[Token(Token = "0x600164C")]
		public virtual string get_ussName() { }

		[Address(RVA = "0x1B517A4", Offset = "0x1B517A4", Length = "0xA4")]
		[Token(Token = "0x600164E")]
		public virtual StyleBackgroundPosition GetValue(ref InlineStyleAccess container) { }

		[Address(RVA = "0x1B51848", Offset = "0x1B51848", Length = "0xBC")]
		[Token(Token = "0x600164F")]
		public virtual void SetValue(ref InlineStyleAccess container, StyleBackgroundPosition value) { }

	}

	[Token(Token = "0x20002E5")]
	private class BackgroundPositionYProperty : InlineStyleBackgroundPositionProperty
	{

		[Token(Token = "0x17000527")]
		public virtual bool IsReadOnly
		{
			[Address(RVA = "0x1B519CC", Offset = "0x1B519CC", Length = "0x8")]
			[Token(Token = "0x6001653")]
			 get { } //Length: 8
		}

		[Token(Token = "0x17000525")]
		public virtual string Name
		{
			[Address(RVA = "0x1B5194C", Offset = "0x1B5194C", Length = "0x40")]
			[Token(Token = "0x6001651")]
			 get { } //Length: 64
		}

		[Token(Token = "0x17000526")]
		public virtual string ussName
		{
			[Address(RVA = "0x1B5198C", Offset = "0x1B5198C", Length = "0x40")]
			[Token(Token = "0x6001652")]
			 get { } //Length: 64
		}

		[Address(RVA = "0x1B4FD64", Offset = "0x1B4FD64", Length = "0x4")]
		[Token(Token = "0x6001656")]
		public BackgroundPositionYProperty() { }

		[Address(RVA = "0x1B519CC", Offset = "0x1B519CC", Length = "0x8")]
		[Token(Token = "0x6001653")]
		public virtual bool get_IsReadOnly() { }

		[Address(RVA = "0x1B5194C", Offset = "0x1B5194C", Length = "0x40")]
		[Token(Token = "0x6001651")]
		public virtual string get_Name() { }

		[Address(RVA = "0x1B5198C", Offset = "0x1B5198C", Length = "0x40")]
		[Token(Token = "0x6001652")]
		public virtual string get_ussName() { }

		[Address(RVA = "0x1B519D4", Offset = "0x1B519D4", Length = "0xA4")]
		[Token(Token = "0x6001654")]
		public virtual StyleBackgroundPosition GetValue(ref InlineStyleAccess container) { }

		[Address(RVA = "0x1B51A78", Offset = "0x1B51A78", Length = "0xBC")]
		[Token(Token = "0x6001655")]
		public virtual void SetValue(ref InlineStyleAccess container, StyleBackgroundPosition value) { }

	}

	[Token(Token = "0x20002E6")]
	private class BackgroundRepeatProperty : InlineStyleBackgroundRepeatProperty
	{

		[Token(Token = "0x1700052A")]
		public virtual bool IsReadOnly
		{
			[Address(RVA = "0x1B51BB4", Offset = "0x1B51BB4", Length = "0x8")]
			[Token(Token = "0x6001659")]
			 get { } //Length: 8
		}

		[Token(Token = "0x17000528")]
		public virtual string Name
		{
			[Address(RVA = "0x1B51B34", Offset = "0x1B51B34", Length = "0x40")]
			[Token(Token = "0x6001657")]
			 get { } //Length: 64
		}

		[Token(Token = "0x17000529")]
		public virtual string ussName
		{
			[Address(RVA = "0x1B51B74", Offset = "0x1B51B74", Length = "0x40")]
			[Token(Token = "0x6001658")]
			 get { } //Length: 64
		}

		[Address(RVA = "0x1B4FD68", Offset = "0x1B4FD68", Length = "0x4")]
		[Token(Token = "0x600165C")]
		public BackgroundRepeatProperty() { }

		[Address(RVA = "0x1B51BB4", Offset = "0x1B51BB4", Length = "0x8")]
		[Token(Token = "0x6001659")]
		public virtual bool get_IsReadOnly() { }

		[Address(RVA = "0x1B51B34", Offset = "0x1B51B34", Length = "0x40")]
		[Token(Token = "0x6001657")]
		public virtual string get_Name() { }

		[Address(RVA = "0x1B51B74", Offset = "0x1B51B74", Length = "0x40")]
		[Token(Token = "0x6001658")]
		public virtual string get_ussName() { }

		[Address(RVA = "0x1B51BBC", Offset = "0x1B51BBC", Length = "0xAC")]
		[Token(Token = "0x600165A")]
		public virtual StyleBackgroundRepeat GetValue(ref InlineStyleAccess container) { }

		[Address(RVA = "0x1B51C68", Offset = "0x1B51C68", Length = "0xBC")]
		[Token(Token = "0x600165B")]
		public virtual void SetValue(ref InlineStyleAccess container, StyleBackgroundRepeat value) { }

	}

	[Token(Token = "0x20002E7")]
	private class BackgroundSizeProperty : InlineStyleBackgroundSizeProperty
	{

		[Token(Token = "0x1700052D")]
		public virtual bool IsReadOnly
		{
			[Address(RVA = "0x1B51DEC", Offset = "0x1B51DEC", Length = "0x8")]
			[Token(Token = "0x600165F")]
			 get { } //Length: 8
		}

		[Token(Token = "0x1700052B")]
		public virtual string Name
		{
			[Address(RVA = "0x1B51D6C", Offset = "0x1B51D6C", Length = "0x40")]
			[Token(Token = "0x600165D")]
			 get { } //Length: 64
		}

		[Token(Token = "0x1700052C")]
		public virtual string ussName
		{
			[Address(RVA = "0x1B51DAC", Offset = "0x1B51DAC", Length = "0x40")]
			[Token(Token = "0x600165E")]
			 get { } //Length: 64
		}

		[Address(RVA = "0x1B4FD6C", Offset = "0x1B4FD6C", Length = "0x4")]
		[Token(Token = "0x6001662")]
		public BackgroundSizeProperty() { }

		[Address(RVA = "0x1B51DEC", Offset = "0x1B51DEC", Length = "0x8")]
		[Token(Token = "0x600165F")]
		public virtual bool get_IsReadOnly() { }

		[Address(RVA = "0x1B51D6C", Offset = "0x1B51D6C", Length = "0x40")]
		[Token(Token = "0x600165D")]
		public virtual string get_Name() { }

		[Address(RVA = "0x1B51DAC", Offset = "0x1B51DAC", Length = "0x40")]
		[Token(Token = "0x600165E")]
		public virtual string get_ussName() { }

		[Address(RVA = "0x1B51DF4", Offset = "0x1B51DF4", Length = "0xC8")]
		[Token(Token = "0x6001660")]
		public virtual StyleBackgroundSize GetValue(ref InlineStyleAccess container) { }

		[Address(RVA = "0x1B51EBC", Offset = "0x1B51EBC", Length = "0xDC")]
		[Token(Token = "0x6001661")]
		public virtual void SetValue(ref InlineStyleAccess container, StyleBackgroundSize value) { }

	}

	[Token(Token = "0x20002E8")]
	private class BorderBottomColorProperty : InlineStyleColorProperty
	{

		[Token(Token = "0x17000530")]
		public virtual bool IsReadOnly
		{
			[Address(RVA = "0x1B52060", Offset = "0x1B52060", Length = "0x8")]
			[Token(Token = "0x6001665")]
			 get { } //Length: 8
		}

		[Token(Token = "0x1700052E")]
		public virtual string Name
		{
			[Address(RVA = "0x1B51FE0", Offset = "0x1B51FE0", Length = "0x40")]
			[Token(Token = "0x6001663")]
			 get { } //Length: 64
		}

		[Token(Token = "0x1700052F")]
		public virtual string ussName
		{
			[Address(RVA = "0x1B52020", Offset = "0x1B52020", Length = "0x40")]
			[Token(Token = "0x6001664")]
			 get { } //Length: 64
		}

		[Address(RVA = "0x1B4FD70", Offset = "0x1B4FD70", Length = "0x4")]
		[Token(Token = "0x6001668")]
		public BorderBottomColorProperty() { }

		[Address(RVA = "0x1B52060", Offset = "0x1B52060", Length = "0x8")]
		[Token(Token = "0x6001665")]
		public virtual bool get_IsReadOnly() { }

		[Address(RVA = "0x1B51FE0", Offset = "0x1B51FE0", Length = "0x40")]
		[Token(Token = "0x6001663")]
		public virtual string get_Name() { }

		[Address(RVA = "0x1B52020", Offset = "0x1B52020", Length = "0x40")]
		[Token(Token = "0x6001664")]
		public virtual string get_ussName() { }

		[Address(RVA = "0x1B52068", Offset = "0x1B52068", Length = "0xC8")]
		[Token(Token = "0x6001666")]
		public virtual StyleColor GetValue(ref InlineStyleAccess container) { }

		[Address(RVA = "0x1B52130", Offset = "0x1B52130", Length = "0xDC")]
		[Token(Token = "0x6001667")]
		public virtual void SetValue(ref InlineStyleAccess container, StyleColor value) { }

	}

	[Token(Token = "0x20002E9")]
	private class BorderBottomLeftRadiusProperty : InlineStyleLengthProperty
	{

		[Token(Token = "0x17000533")]
		public virtual bool IsReadOnly
		{
			[Address(RVA = "0x1B5228C", Offset = "0x1B5228C", Length = "0x8")]
			[Token(Token = "0x600166B")]
			 get { } //Length: 8
		}

		[Token(Token = "0x17000531")]
		public virtual string Name
		{
			[Address(RVA = "0x1B5220C", Offset = "0x1B5220C", Length = "0x40")]
			[Token(Token = "0x6001669")]
			 get { } //Length: 64
		}

		[Token(Token = "0x17000532")]
		public virtual string ussName
		{
			[Address(RVA = "0x1B5224C", Offset = "0x1B5224C", Length = "0x40")]
			[Token(Token = "0x600166A")]
			 get { } //Length: 64
		}

		[Address(RVA = "0x1B4FD74", Offset = "0x1B4FD74", Length = "0x4")]
		[Token(Token = "0x600166E")]
		public BorderBottomLeftRadiusProperty() { }

		[Address(RVA = "0x1B5228C", Offset = "0x1B5228C", Length = "0x8")]
		[Token(Token = "0x600166B")]
		public virtual bool get_IsReadOnly() { }

		[Address(RVA = "0x1B5220C", Offset = "0x1B5220C", Length = "0x40")]
		[Token(Token = "0x6001669")]
		public virtual string get_Name() { }

		[Address(RVA = "0x1B5224C", Offset = "0x1B5224C", Length = "0x40")]
		[Token(Token = "0x600166A")]
		public virtual string get_ussName() { }

		[Address(RVA = "0x1B52294", Offset = "0x1B52294", Length = "0xAC")]
		[Token(Token = "0x600166C")]
		public virtual StyleLength GetValue(ref InlineStyleAccess container) { }

		[Address(RVA = "0x1B52340", Offset = "0x1B52340", Length = "0xBC")]
		[Token(Token = "0x600166D")]
		public virtual void SetValue(ref InlineStyleAccess container, StyleLength value) { }

	}

	[Token(Token = "0x20002EA")]
	private class BorderBottomRightRadiusProperty : InlineStyleLengthProperty
	{

		[Token(Token = "0x17000536")]
		public virtual bool IsReadOnly
		{
			[Address(RVA = "0x1B527D4", Offset = "0x1B527D4", Length = "0x8")]
			[Token(Token = "0x6001671")]
			 get { } //Length: 8
		}

		[Token(Token = "0x17000534")]
		public virtual string Name
		{
			[Address(RVA = "0x1B52754", Offset = "0x1B52754", Length = "0x40")]
			[Token(Token = "0x600166F")]
			 get { } //Length: 64
		}

		[Token(Token = "0x17000535")]
		public virtual string ussName
		{
			[Address(RVA = "0x1B52794", Offset = "0x1B52794", Length = "0x40")]
			[Token(Token = "0x6001670")]
			 get { } //Length: 64
		}

		[Address(RVA = "0x1B4FD78", Offset = "0x1B4FD78", Length = "0x4")]
		[Token(Token = "0x6001674")]
		public BorderBottomRightRadiusProperty() { }

		[Address(RVA = "0x1B527D4", Offset = "0x1B527D4", Length = "0x8")]
		[Token(Token = "0x6001671")]
		public virtual bool get_IsReadOnly() { }

		[Address(RVA = "0x1B52754", Offset = "0x1B52754", Length = "0x40")]
		[Token(Token = "0x600166F")]
		public virtual string get_Name() { }

		[Address(RVA = "0x1B52794", Offset = "0x1B52794", Length = "0x40")]
		[Token(Token = "0x6001670")]
		public virtual string get_ussName() { }

		[Address(RVA = "0x1B527DC", Offset = "0x1B527DC", Length = "0xAC")]
		[Token(Token = "0x6001672")]
		public virtual StyleLength GetValue(ref InlineStyleAccess container) { }

		[Address(RVA = "0x1B52888", Offset = "0x1B52888", Length = "0xBC")]
		[Token(Token = "0x6001673")]
		public virtual void SetValue(ref InlineStyleAccess container, StyleLength value) { }

	}

	[Token(Token = "0x20002EB")]
	private class BorderBottomWidthProperty : InlineStyleFloatProperty
	{

		[Token(Token = "0x17000539")]
		public virtual bool IsReadOnly
		{
			[Address(RVA = "0x1B529C4", Offset = "0x1B529C4", Length = "0x8")]
			[Token(Token = "0x6001677")]
			 get { } //Length: 8
		}

		[Token(Token = "0x17000537")]
		public virtual string Name
		{
			[Address(RVA = "0x1B52944", Offset = "0x1B52944", Length = "0x40")]
			[Token(Token = "0x6001675")]
			 get { } //Length: 64
		}

		[Token(Token = "0x17000538")]
		public virtual string ussName
		{
			[Address(RVA = "0x1B52984", Offset = "0x1B52984", Length = "0x40")]
			[Token(Token = "0x6001676")]
			 get { } //Length: 64
		}

		[Address(RVA = "0x1B4FD7C", Offset = "0x1B4FD7C", Length = "0x4")]
		[Token(Token = "0x600167A")]
		public BorderBottomWidthProperty() { }

		[Address(RVA = "0x1B529C4", Offset = "0x1B529C4", Length = "0x8")]
		[Token(Token = "0x6001677")]
		public virtual bool get_IsReadOnly() { }

		[Address(RVA = "0x1B52944", Offset = "0x1B52944", Length = "0x40")]
		[Token(Token = "0x6001675")]
		public virtual string get_Name() { }

		[Address(RVA = "0x1B52984", Offset = "0x1B52984", Length = "0x40")]
		[Token(Token = "0x6001676")]
		public virtual string get_ussName() { }

		[Address(RVA = "0x1B529CC", Offset = "0x1B529CC", Length = "0xA4")]
		[Token(Token = "0x6001678")]
		public virtual StyleFloat GetValue(ref InlineStyleAccess container) { }

		[Address(RVA = "0x1B52A70", Offset = "0x1B52A70", Length = "0xAC")]
		[Token(Token = "0x6001679")]
		public virtual void SetValue(ref InlineStyleAccess container, StyleFloat value) { }

	}

	[Token(Token = "0x20002EC")]
	private class BorderLeftColorProperty : InlineStyleColorProperty
	{

		[Token(Token = "0x1700053C")]
		public virtual bool IsReadOnly
		{
			[Address(RVA = "0x1B52D84", Offset = "0x1B52D84", Length = "0x8")]
			[Token(Token = "0x600167D")]
			 get { } //Length: 8
		}

		[Token(Token = "0x1700053A")]
		public virtual string Name
		{
			[Address(RVA = "0x1B52D04", Offset = "0x1B52D04", Length = "0x40")]
			[Token(Token = "0x600167B")]
			 get { } //Length: 64
		}

		[Token(Token = "0x1700053B")]
		public virtual string ussName
		{
			[Address(RVA = "0x1B52D44", Offset = "0x1B52D44", Length = "0x40")]
			[Token(Token = "0x600167C")]
			 get { } //Length: 64
		}

		[Address(RVA = "0x1B4FD80", Offset = "0x1B4FD80", Length = "0x4")]
		[Token(Token = "0x6001680")]
		public BorderLeftColorProperty() { }

		[Address(RVA = "0x1B52D84", Offset = "0x1B52D84", Length = "0x8")]
		[Token(Token = "0x600167D")]
		public virtual bool get_IsReadOnly() { }

		[Address(RVA = "0x1B52D04", Offset = "0x1B52D04", Length = "0x40")]
		[Token(Token = "0x600167B")]
		public virtual string get_Name() { }

		[Address(RVA = "0x1B52D44", Offset = "0x1B52D44", Length = "0x40")]
		[Token(Token = "0x600167C")]
		public virtual string get_ussName() { }

		[Address(RVA = "0x1B52D8C", Offset = "0x1B52D8C", Length = "0xC8")]
		[Token(Token = "0x600167E")]
		public virtual StyleColor GetValue(ref InlineStyleAccess container) { }

		[Address(RVA = "0x1B52E54", Offset = "0x1B52E54", Length = "0xDC")]
		[Token(Token = "0x600167F")]
		public virtual void SetValue(ref InlineStyleAccess container, StyleColor value) { }

	}

	[Token(Token = "0x20002ED")]
	private class BorderLeftWidthProperty : InlineStyleFloatProperty
	{

		[Token(Token = "0x1700053F")]
		public virtual bool IsReadOnly
		{
			[Address(RVA = "0x1B52FB0", Offset = "0x1B52FB0", Length = "0x8")]
			[Token(Token = "0x6001683")]
			 get { } //Length: 8
		}

		[Token(Token = "0x1700053D")]
		public virtual string Name
		{
			[Address(RVA = "0x1B52F30", Offset = "0x1B52F30", Length = "0x40")]
			[Token(Token = "0x6001681")]
			 get { } //Length: 64
		}

		[Token(Token = "0x1700053E")]
		public virtual string ussName
		{
			[Address(RVA = "0x1B52F70", Offset = "0x1B52F70", Length = "0x40")]
			[Token(Token = "0x6001682")]
			 get { } //Length: 64
		}

		[Address(RVA = "0x1B4FD84", Offset = "0x1B4FD84", Length = "0x4")]
		[Token(Token = "0x6001686")]
		public BorderLeftWidthProperty() { }

		[Address(RVA = "0x1B52FB0", Offset = "0x1B52FB0", Length = "0x8")]
		[Token(Token = "0x6001683")]
		public virtual bool get_IsReadOnly() { }

		[Address(RVA = "0x1B52F30", Offset = "0x1B52F30", Length = "0x40")]
		[Token(Token = "0x6001681")]
		public virtual string get_Name() { }

		[Address(RVA = "0x1B52F70", Offset = "0x1B52F70", Length = "0x40")]
		[Token(Token = "0x6001682")]
		public virtual string get_ussName() { }

		[Address(RVA = "0x1B52FB8", Offset = "0x1B52FB8", Length = "0xA4")]
		[Token(Token = "0x6001684")]
		public virtual StyleFloat GetValue(ref InlineStyleAccess container) { }

		[Address(RVA = "0x1B5305C", Offset = "0x1B5305C", Length = "0xAC")]
		[Token(Token = "0x6001685")]
		public virtual void SetValue(ref InlineStyleAccess container, StyleFloat value) { }

	}

	[Token(Token = "0x20002EE")]
	private class BorderRightColorProperty : InlineStyleColorProperty
	{

		[Token(Token = "0x17000542")]
		public virtual bool IsReadOnly
		{
			[Address(RVA = "0x1B53188", Offset = "0x1B53188", Length = "0x8")]
			[Token(Token = "0x6001689")]
			 get { } //Length: 8
		}

		[Token(Token = "0x17000540")]
		public virtual string Name
		{
			[Address(RVA = "0x1B53108", Offset = "0x1B53108", Length = "0x40")]
			[Token(Token = "0x6001687")]
			 get { } //Length: 64
		}

		[Token(Token = "0x17000541")]
		public virtual string ussName
		{
			[Address(RVA = "0x1B53148", Offset = "0x1B53148", Length = "0x40")]
			[Token(Token = "0x6001688")]
			 get { } //Length: 64
		}

		[Address(RVA = "0x1B4FD88", Offset = "0x1B4FD88", Length = "0x4")]
		[Token(Token = "0x600168C")]
		public BorderRightColorProperty() { }

		[Address(RVA = "0x1B53188", Offset = "0x1B53188", Length = "0x8")]
		[Token(Token = "0x6001689")]
		public virtual bool get_IsReadOnly() { }

		[Address(RVA = "0x1B53108", Offset = "0x1B53108", Length = "0x40")]
		[Token(Token = "0x6001687")]
		public virtual string get_Name() { }

		[Address(RVA = "0x1B53148", Offset = "0x1B53148", Length = "0x40")]
		[Token(Token = "0x6001688")]
		public virtual string get_ussName() { }

		[Address(RVA = "0x1B53190", Offset = "0x1B53190", Length = "0xC8")]
		[Token(Token = "0x600168A")]
		public virtual StyleColor GetValue(ref InlineStyleAccess container) { }

		[Address(RVA = "0x1B53258", Offset = "0x1B53258", Length = "0xDC")]
		[Token(Token = "0x600168B")]
		public virtual void SetValue(ref InlineStyleAccess container, StyleColor value) { }

	}

	[Token(Token = "0x20002EF")]
	private class BorderRightWidthProperty : InlineStyleFloatProperty
	{

		[Token(Token = "0x17000545")]
		public virtual bool IsReadOnly
		{
			[Address(RVA = "0x1B533B4", Offset = "0x1B533B4", Length = "0x8")]
			[Token(Token = "0x600168F")]
			 get { } //Length: 8
		}

		[Token(Token = "0x17000543")]
		public virtual string Name
		{
			[Address(RVA = "0x1B53334", Offset = "0x1B53334", Length = "0x40")]
			[Token(Token = "0x600168D")]
			 get { } //Length: 64
		}

		[Token(Token = "0x17000544")]
		public virtual string ussName
		{
			[Address(RVA = "0x1B53374", Offset = "0x1B53374", Length = "0x40")]
			[Token(Token = "0x600168E")]
			 get { } //Length: 64
		}

		[Address(RVA = "0x1B4FD8C", Offset = "0x1B4FD8C", Length = "0x4")]
		[Token(Token = "0x6001692")]
		public BorderRightWidthProperty() { }

		[Address(RVA = "0x1B533B4", Offset = "0x1B533B4", Length = "0x8")]
		[Token(Token = "0x600168F")]
		public virtual bool get_IsReadOnly() { }

		[Address(RVA = "0x1B53334", Offset = "0x1B53334", Length = "0x40")]
		[Token(Token = "0x600168D")]
		public virtual string get_Name() { }

		[Address(RVA = "0x1B53374", Offset = "0x1B53374", Length = "0x40")]
		[Token(Token = "0x600168E")]
		public virtual string get_ussName() { }

		[Address(RVA = "0x1B533BC", Offset = "0x1B533BC", Length = "0xA4")]
		[Token(Token = "0x6001690")]
		public virtual StyleFloat GetValue(ref InlineStyleAccess container) { }

		[Address(RVA = "0x1B53460", Offset = "0x1B53460", Length = "0xAC")]
		[Token(Token = "0x6001691")]
		public virtual void SetValue(ref InlineStyleAccess container, StyleFloat value) { }

	}

	[Token(Token = "0x20002F0")]
	private class BorderTopColorProperty : InlineStyleColorProperty
	{

		[Token(Token = "0x17000548")]
		public virtual bool IsReadOnly
		{
			[Address(RVA = "0x1B5358C", Offset = "0x1B5358C", Length = "0x8")]
			[Token(Token = "0x6001695")]
			 get { } //Length: 8
		}

		[Token(Token = "0x17000546")]
		public virtual string Name
		{
			[Address(RVA = "0x1B5350C", Offset = "0x1B5350C", Length = "0x40")]
			[Token(Token = "0x6001693")]
			 get { } //Length: 64
		}

		[Token(Token = "0x17000547")]
		public virtual string ussName
		{
			[Address(RVA = "0x1B5354C", Offset = "0x1B5354C", Length = "0x40")]
			[Token(Token = "0x6001694")]
			 get { } //Length: 64
		}

		[Address(RVA = "0x1B4FD90", Offset = "0x1B4FD90", Length = "0x4")]
		[Token(Token = "0x6001698")]
		public BorderTopColorProperty() { }

		[Address(RVA = "0x1B5358C", Offset = "0x1B5358C", Length = "0x8")]
		[Token(Token = "0x6001695")]
		public virtual bool get_IsReadOnly() { }

		[Address(RVA = "0x1B5350C", Offset = "0x1B5350C", Length = "0x40")]
		[Token(Token = "0x6001693")]
		public virtual string get_Name() { }

		[Address(RVA = "0x1B5354C", Offset = "0x1B5354C", Length = "0x40")]
		[Token(Token = "0x6001694")]
		public virtual string get_ussName() { }

		[Address(RVA = "0x1B53594", Offset = "0x1B53594", Length = "0xC8")]
		[Token(Token = "0x6001696")]
		public virtual StyleColor GetValue(ref InlineStyleAccess container) { }

		[Address(RVA = "0x1B5365C", Offset = "0x1B5365C", Length = "0xDC")]
		[Token(Token = "0x6001697")]
		public virtual void SetValue(ref InlineStyleAccess container, StyleColor value) { }

	}

	[Token(Token = "0x20002F1")]
	private class BorderTopLeftRadiusProperty : InlineStyleLengthProperty
	{

		[Token(Token = "0x1700054B")]
		public virtual bool IsReadOnly
		{
			[Address(RVA = "0x1B537B8", Offset = "0x1B537B8", Length = "0x8")]
			[Token(Token = "0x600169B")]
			 get { } //Length: 8
		}

		[Token(Token = "0x17000549")]
		public virtual string Name
		{
			[Address(RVA = "0x1B53738", Offset = "0x1B53738", Length = "0x40")]
			[Token(Token = "0x6001699")]
			 get { } //Length: 64
		}

		[Token(Token = "0x1700054A")]
		public virtual string ussName
		{
			[Address(RVA = "0x1B53778", Offset = "0x1B53778", Length = "0x40")]
			[Token(Token = "0x600169A")]
			 get { } //Length: 64
		}

		[Address(RVA = "0x1B4FD94", Offset = "0x1B4FD94", Length = "0x4")]
		[Token(Token = "0x600169E")]
		public BorderTopLeftRadiusProperty() { }

		[Address(RVA = "0x1B537B8", Offset = "0x1B537B8", Length = "0x8")]
		[Token(Token = "0x600169B")]
		public virtual bool get_IsReadOnly() { }

		[Address(RVA = "0x1B53738", Offset = "0x1B53738", Length = "0x40")]
		[Token(Token = "0x6001699")]
		public virtual string get_Name() { }

		[Address(RVA = "0x1B53778", Offset = "0x1B53778", Length = "0x40")]
		[Token(Token = "0x600169A")]
		public virtual string get_ussName() { }

		[Address(RVA = "0x1B537C0", Offset = "0x1B537C0", Length = "0xAC")]
		[Token(Token = "0x600169C")]
		public virtual StyleLength GetValue(ref InlineStyleAccess container) { }

		[Address(RVA = "0x1B5386C", Offset = "0x1B5386C", Length = "0xBC")]
		[Token(Token = "0x600169D")]
		public virtual void SetValue(ref InlineStyleAccess container, StyleLength value) { }

	}

	[Token(Token = "0x20002F2")]
	private class BorderTopRightRadiusProperty : InlineStyleLengthProperty
	{

		[Token(Token = "0x1700054E")]
		public virtual bool IsReadOnly
		{
			[Address(RVA = "0x1B539A8", Offset = "0x1B539A8", Length = "0x8")]
			[Token(Token = "0x60016A1")]
			 get { } //Length: 8
		}

		[Token(Token = "0x1700054C")]
		public virtual string Name
		{
			[Address(RVA = "0x1B53928", Offset = "0x1B53928", Length = "0x40")]
			[Token(Token = "0x600169F")]
			 get { } //Length: 64
		}

		[Token(Token = "0x1700054D")]
		public virtual string ussName
		{
			[Address(RVA = "0x1B53968", Offset = "0x1B53968", Length = "0x40")]
			[Token(Token = "0x60016A0")]
			 get { } //Length: 64
		}

		[Address(RVA = "0x1B4FD98", Offset = "0x1B4FD98", Length = "0x4")]
		[Token(Token = "0x60016A4")]
		public BorderTopRightRadiusProperty() { }

		[Address(RVA = "0x1B539A8", Offset = "0x1B539A8", Length = "0x8")]
		[Token(Token = "0x60016A1")]
		public virtual bool get_IsReadOnly() { }

		[Address(RVA = "0x1B53928", Offset = "0x1B53928", Length = "0x40")]
		[Token(Token = "0x600169F")]
		public virtual string get_Name() { }

		[Address(RVA = "0x1B53968", Offset = "0x1B53968", Length = "0x40")]
		[Token(Token = "0x60016A0")]
		public virtual string get_ussName() { }

		[Address(RVA = "0x1B539B0", Offset = "0x1B539B0", Length = "0xAC")]
		[Token(Token = "0x60016A2")]
		public virtual StyleLength GetValue(ref InlineStyleAccess container) { }

		[Address(RVA = "0x1B53A5C", Offset = "0x1B53A5C", Length = "0xBC")]
		[Token(Token = "0x60016A3")]
		public virtual void SetValue(ref InlineStyleAccess container, StyleLength value) { }

	}

	[Token(Token = "0x20002F3")]
	private class BorderTopWidthProperty : InlineStyleFloatProperty
	{

		[Token(Token = "0x17000551")]
		public virtual bool IsReadOnly
		{
			[Address(RVA = "0x1B53B98", Offset = "0x1B53B98", Length = "0x8")]
			[Token(Token = "0x60016A7")]
			 get { } //Length: 8
		}

		[Token(Token = "0x1700054F")]
		public virtual string Name
		{
			[Address(RVA = "0x1B53B18", Offset = "0x1B53B18", Length = "0x40")]
			[Token(Token = "0x60016A5")]
			 get { } //Length: 64
		}

		[Token(Token = "0x17000550")]
		public virtual string ussName
		{
			[Address(RVA = "0x1B53B58", Offset = "0x1B53B58", Length = "0x40")]
			[Token(Token = "0x60016A6")]
			 get { } //Length: 64
		}

		[Address(RVA = "0x1B4FD9C", Offset = "0x1B4FD9C", Length = "0x4")]
		[Token(Token = "0x60016AA")]
		public BorderTopWidthProperty() { }

		[Address(RVA = "0x1B53B98", Offset = "0x1B53B98", Length = "0x8")]
		[Token(Token = "0x60016A7")]
		public virtual bool get_IsReadOnly() { }

		[Address(RVA = "0x1B53B18", Offset = "0x1B53B18", Length = "0x40")]
		[Token(Token = "0x60016A5")]
		public virtual string get_Name() { }

		[Address(RVA = "0x1B53B58", Offset = "0x1B53B58", Length = "0x40")]
		[Token(Token = "0x60016A6")]
		public virtual string get_ussName() { }

		[Address(RVA = "0x1B53BA0", Offset = "0x1B53BA0", Length = "0xA4")]
		[Token(Token = "0x60016A8")]
		public virtual StyleFloat GetValue(ref InlineStyleAccess container) { }

		[Address(RVA = "0x1B53C44", Offset = "0x1B53C44", Length = "0xAC")]
		[Token(Token = "0x60016A9")]
		public virtual void SetValue(ref InlineStyleAccess container, StyleFloat value) { }

	}

	[Token(Token = "0x20002F4")]
	private class BottomProperty : InlineStyleLengthProperty
	{

		[Token(Token = "0x17000554")]
		public virtual bool IsReadOnly
		{
			[Address(RVA = "0x1B53D70", Offset = "0x1B53D70", Length = "0x8")]
			[Token(Token = "0x60016AD")]
			 get { } //Length: 8
		}

		[Token(Token = "0x17000552")]
		public virtual string Name
		{
			[Address(RVA = "0x1B53CF0", Offset = "0x1B53CF0", Length = "0x40")]
			[Token(Token = "0x60016AB")]
			 get { } //Length: 64
		}

		[Token(Token = "0x17000553")]
		public virtual string ussName
		{
			[Address(RVA = "0x1B53D30", Offset = "0x1B53D30", Length = "0x40")]
			[Token(Token = "0x60016AC")]
			 get { } //Length: 64
		}

		[Address(RVA = "0x1B4FDA0", Offset = "0x1B4FDA0", Length = "0x4")]
		[Token(Token = "0x60016B0")]
		public BottomProperty() { }

		[Address(RVA = "0x1B53D70", Offset = "0x1B53D70", Length = "0x8")]
		[Token(Token = "0x60016AD")]
		public virtual bool get_IsReadOnly() { }

		[Address(RVA = "0x1B53CF0", Offset = "0x1B53CF0", Length = "0x40")]
		[Token(Token = "0x60016AB")]
		public virtual string get_Name() { }

		[Address(RVA = "0x1B53D30", Offset = "0x1B53D30", Length = "0x40")]
		[Token(Token = "0x60016AC")]
		public virtual string get_ussName() { }

		[Address(RVA = "0x1B53D78", Offset = "0x1B53D78", Length = "0xAC")]
		[Token(Token = "0x60016AE")]
		public virtual StyleLength GetValue(ref InlineStyleAccess container) { }

		[Address(RVA = "0x1B53E24", Offset = "0x1B53E24", Length = "0xBC")]
		[Token(Token = "0x60016AF")]
		public virtual void SetValue(ref InlineStyleAccess container, StyleLength value) { }

	}

	[Token(Token = "0x20002F5")]
	private class ColorProperty : InlineStyleColorProperty
	{

		[Token(Token = "0x17000557")]
		public virtual bool IsReadOnly
		{
			[Address(RVA = "0x1B53F60", Offset = "0x1B53F60", Length = "0x8")]
			[Token(Token = "0x60016B3")]
			 get { } //Length: 8
		}

		[Token(Token = "0x17000555")]
		public virtual string Name
		{
			[Address(RVA = "0x1B53EE0", Offset = "0x1B53EE0", Length = "0x40")]
			[Token(Token = "0x60016B1")]
			 get { } //Length: 64
		}

		[Token(Token = "0x17000556")]
		public virtual string ussName
		{
			[Address(RVA = "0x1B53F20", Offset = "0x1B53F20", Length = "0x40")]
			[Token(Token = "0x60016B2")]
			 get { } //Length: 64
		}

		[Address(RVA = "0x1B4FDA4", Offset = "0x1B4FDA4", Length = "0x4")]
		[Token(Token = "0x60016B6")]
		public ColorProperty() { }

		[Address(RVA = "0x1B53F60", Offset = "0x1B53F60", Length = "0x8")]
		[Token(Token = "0x60016B3")]
		public virtual bool get_IsReadOnly() { }

		[Address(RVA = "0x1B53EE0", Offset = "0x1B53EE0", Length = "0x40")]
		[Token(Token = "0x60016B1")]
		public virtual string get_Name() { }

		[Address(RVA = "0x1B53F20", Offset = "0x1B53F20", Length = "0x40")]
		[Token(Token = "0x60016B2")]
		public virtual string get_ussName() { }

		[Address(RVA = "0x1B53F68", Offset = "0x1B53F68", Length = "0xC8")]
		[Token(Token = "0x60016B4")]
		public virtual StyleColor GetValue(ref InlineStyleAccess container) { }

		[Address(RVA = "0x1B54030", Offset = "0x1B54030", Length = "0xDC")]
		[Token(Token = "0x60016B5")]
		public virtual void SetValue(ref InlineStyleAccess container, StyleColor value) { }

	}

	[Token(Token = "0x20002F6")]
	private class CursorProperty : InlineStyleCursorProperty
	{

		[Token(Token = "0x1700055A")]
		public virtual bool IsReadOnly
		{
			[Address(RVA = "0x1B5418C", Offset = "0x1B5418C", Length = "0x8")]
			[Token(Token = "0x60016B9")]
			 get { } //Length: 8
		}

		[Token(Token = "0x17000558")]
		public virtual string Name
		{
			[Address(RVA = "0x1B5410C", Offset = "0x1B5410C", Length = "0x40")]
			[Token(Token = "0x60016B7")]
			 get { } //Length: 64
		}

		[Token(Token = "0x17000559")]
		public virtual string ussName
		{
			[Address(RVA = "0x1B5414C", Offset = "0x1B5414C", Length = "0x40")]
			[Token(Token = "0x60016B8")]
			 get { } //Length: 64
		}

		[Address(RVA = "0x1B4FDA8", Offset = "0x1B4FDA8", Length = "0x4")]
		[Token(Token = "0x60016BC")]
		public CursorProperty() { }

		[Address(RVA = "0x1B5418C", Offset = "0x1B5418C", Length = "0x8")]
		[Token(Token = "0x60016B9")]
		public virtual bool get_IsReadOnly() { }

		[Address(RVA = "0x1B5410C", Offset = "0x1B5410C", Length = "0x40")]
		[Token(Token = "0x60016B7")]
		public virtual string get_Name() { }

		[Address(RVA = "0x1B5414C", Offset = "0x1B5414C", Length = "0x40")]
		[Token(Token = "0x60016B8")]
		public virtual string get_ussName() { }

		[Address(RVA = "0x1B54194", Offset = "0x1B54194", Length = "0xC0")]
		[Token(Token = "0x60016BA")]
		public virtual StyleCursor GetValue(ref InlineStyleAccess container) { }

		[Address(RVA = "0x1B54254", Offset = "0x1B54254", Length = "0xCC")]
		[Token(Token = "0x60016BB")]
		public virtual void SetValue(ref InlineStyleAccess container, StyleCursor value) { }

	}

	[Token(Token = "0x20002F7")]
	private class DisplayProperty : InlineStyleEnumProperty<DisplayStyle>
	{

		[Token(Token = "0x1700055D")]
		public virtual bool IsReadOnly
		{
			[Address(RVA = "0x1B543E8", Offset = "0x1B543E8", Length = "0x8")]
			[Token(Token = "0x60016BF")]
			 get { } //Length: 8
		}

		[Token(Token = "0x1700055B")]
		public virtual string Name
		{
			[Address(RVA = "0x1B54368", Offset = "0x1B54368", Length = "0x40")]
			[Token(Token = "0x60016BD")]
			 get { } //Length: 64
		}

		[Token(Token = "0x1700055C")]
		public virtual string ussName
		{
			[Address(RVA = "0x1B543A8", Offset = "0x1B543A8", Length = "0x40")]
			[Token(Token = "0x60016BE")]
			 get { } //Length: 64
		}

		[Address(RVA = "0x1B4FDAC", Offset = "0x1B4FDAC", Length = "0x48")]
		[Token(Token = "0x60016C2")]
		public DisplayProperty() { }

		[Address(RVA = "0x1B543E8", Offset = "0x1B543E8", Length = "0x8")]
		[Token(Token = "0x60016BF")]
		public virtual bool get_IsReadOnly() { }

		[Address(RVA = "0x1B54368", Offset = "0x1B54368", Length = "0x40")]
		[Token(Token = "0x60016BD")]
		public virtual string get_Name() { }

		[Address(RVA = "0x1B543A8", Offset = "0x1B543A8", Length = "0x40")]
		[Token(Token = "0x60016BE")]
		public virtual string get_ussName() { }

		[Address(RVA = "0x1B543F0", Offset = "0x1B543F0", Length = "0xA4")]
		[Token(Token = "0x60016C0")]
		public virtual StyleEnum<DisplayStyle> GetValue(ref InlineStyleAccess container) { }

		[Address(RVA = "0x1B54494", Offset = "0x1B54494", Length = "0xAC")]
		[Token(Token = "0x60016C1")]
		public virtual void SetValue(ref InlineStyleAccess container, StyleEnum<DisplayStyle> value) { }

	}

	[Token(Token = "0x20002F8")]
	private class FlexBasisProperty : InlineStyleLengthProperty
	{

		[Token(Token = "0x17000560")]
		public virtual bool IsReadOnly
		{
			[Address(RVA = "0x1B545C0", Offset = "0x1B545C0", Length = "0x8")]
			[Token(Token = "0x60016C5")]
			 get { } //Length: 8
		}

		[Token(Token = "0x1700055E")]
		public virtual string Name
		{
			[Address(RVA = "0x1B54540", Offset = "0x1B54540", Length = "0x40")]
			[Token(Token = "0x60016C3")]
			 get { } //Length: 64
		}

		[Token(Token = "0x1700055F")]
		public virtual string ussName
		{
			[Address(RVA = "0x1B54580", Offset = "0x1B54580", Length = "0x40")]
			[Token(Token = "0x60016C4")]
			 get { } //Length: 64
		}

		[Address(RVA = "0x1B4FDF4", Offset = "0x1B4FDF4", Length = "0x4")]
		[Token(Token = "0x60016C8")]
		public FlexBasisProperty() { }

		[Address(RVA = "0x1B545C0", Offset = "0x1B545C0", Length = "0x8")]
		[Token(Token = "0x60016C5")]
		public virtual bool get_IsReadOnly() { }

		[Address(RVA = "0x1B54540", Offset = "0x1B54540", Length = "0x40")]
		[Token(Token = "0x60016C3")]
		public virtual string get_Name() { }

		[Address(RVA = "0x1B54580", Offset = "0x1B54580", Length = "0x40")]
		[Token(Token = "0x60016C4")]
		public virtual string get_ussName() { }

		[Address(RVA = "0x1B545C8", Offset = "0x1B545C8", Length = "0xAC")]
		[Token(Token = "0x60016C6")]
		public virtual StyleLength GetValue(ref InlineStyleAccess container) { }

		[Address(RVA = "0x1B54674", Offset = "0x1B54674", Length = "0xBC")]
		[Token(Token = "0x60016C7")]
		public virtual void SetValue(ref InlineStyleAccess container, StyleLength value) { }

	}

	[Token(Token = "0x20002F9")]
	private class FlexDirectionProperty : InlineStyleEnumProperty<FlexDirection>
	{

		[Token(Token = "0x17000563")]
		public virtual bool IsReadOnly
		{
			[Address(RVA = "0x1B547B0", Offset = "0x1B547B0", Length = "0x8")]
			[Token(Token = "0x60016CB")]
			 get { } //Length: 8
		}

		[Token(Token = "0x17000561")]
		public virtual string Name
		{
			[Address(RVA = "0x1B54730", Offset = "0x1B54730", Length = "0x40")]
			[Token(Token = "0x60016C9")]
			 get { } //Length: 64
		}

		[Token(Token = "0x17000562")]
		public virtual string ussName
		{
			[Address(RVA = "0x1B54770", Offset = "0x1B54770", Length = "0x40")]
			[Token(Token = "0x60016CA")]
			 get { } //Length: 64
		}

		[Address(RVA = "0x1B4FDF8", Offset = "0x1B4FDF8", Length = "0x48")]
		[Token(Token = "0x60016CE")]
		public FlexDirectionProperty() { }

		[Address(RVA = "0x1B547B0", Offset = "0x1B547B0", Length = "0x8")]
		[Token(Token = "0x60016CB")]
		public virtual bool get_IsReadOnly() { }

		[Address(RVA = "0x1B54730", Offset = "0x1B54730", Length = "0x40")]
		[Token(Token = "0x60016C9")]
		public virtual string get_Name() { }

		[Address(RVA = "0x1B54770", Offset = "0x1B54770", Length = "0x40")]
		[Token(Token = "0x60016CA")]
		public virtual string get_ussName() { }

		[Address(RVA = "0x1B547B8", Offset = "0x1B547B8", Length = "0xA4")]
		[Token(Token = "0x60016CC")]
		public virtual StyleEnum<FlexDirection> GetValue(ref InlineStyleAccess container) { }

		[Address(RVA = "0x1B5485C", Offset = "0x1B5485C", Length = "0xAC")]
		[Token(Token = "0x60016CD")]
		public virtual void SetValue(ref InlineStyleAccess container, StyleEnum<FlexDirection> value) { }

	}

	[Token(Token = "0x20002FA")]
	private class FlexGrowProperty : InlineStyleFloatProperty
	{

		[Token(Token = "0x17000566")]
		public virtual bool IsReadOnly
		{
			[Address(RVA = "0x1B54988", Offset = "0x1B54988", Length = "0x8")]
			[Token(Token = "0x60016D1")]
			 get { } //Length: 8
		}

		[Token(Token = "0x17000564")]
		public virtual string Name
		{
			[Address(RVA = "0x1B54908", Offset = "0x1B54908", Length = "0x40")]
			[Token(Token = "0x60016CF")]
			 get { } //Length: 64
		}

		[Token(Token = "0x17000565")]
		public virtual string ussName
		{
			[Address(RVA = "0x1B54948", Offset = "0x1B54948", Length = "0x40")]
			[Token(Token = "0x60016D0")]
			 get { } //Length: 64
		}

		[Address(RVA = "0x1B4FE40", Offset = "0x1B4FE40", Length = "0x4")]
		[Token(Token = "0x60016D4")]
		public FlexGrowProperty() { }

		[Address(RVA = "0x1B54988", Offset = "0x1B54988", Length = "0x8")]
		[Token(Token = "0x60016D1")]
		public virtual bool get_IsReadOnly() { }

		[Address(RVA = "0x1B54908", Offset = "0x1B54908", Length = "0x40")]
		[Token(Token = "0x60016CF")]
		public virtual string get_Name() { }

		[Address(RVA = "0x1B54948", Offset = "0x1B54948", Length = "0x40")]
		[Token(Token = "0x60016D0")]
		public virtual string get_ussName() { }

		[Address(RVA = "0x1B54990", Offset = "0x1B54990", Length = "0xA4")]
		[Token(Token = "0x60016D2")]
		public virtual StyleFloat GetValue(ref InlineStyleAccess container) { }

		[Address(RVA = "0x1B54A34", Offset = "0x1B54A34", Length = "0xAC")]
		[Token(Token = "0x60016D3")]
		public virtual void SetValue(ref InlineStyleAccess container, StyleFloat value) { }

	}

	[Token(Token = "0x20002FB")]
	private class FlexShrinkProperty : InlineStyleFloatProperty
	{

		[Token(Token = "0x17000569")]
		public virtual bool IsReadOnly
		{
			[Address(RVA = "0x1B54B60", Offset = "0x1B54B60", Length = "0x8")]
			[Token(Token = "0x60016D7")]
			 get { } //Length: 8
		}

		[Token(Token = "0x17000567")]
		public virtual string Name
		{
			[Address(RVA = "0x1B54AE0", Offset = "0x1B54AE0", Length = "0x40")]
			[Token(Token = "0x60016D5")]
			 get { } //Length: 64
		}

		[Token(Token = "0x17000568")]
		public virtual string ussName
		{
			[Address(RVA = "0x1B54B20", Offset = "0x1B54B20", Length = "0x40")]
			[Token(Token = "0x60016D6")]
			 get { } //Length: 64
		}

		[Address(RVA = "0x1B4FE44", Offset = "0x1B4FE44", Length = "0x4")]
		[Token(Token = "0x60016DA")]
		public FlexShrinkProperty() { }

		[Address(RVA = "0x1B54B60", Offset = "0x1B54B60", Length = "0x8")]
		[Token(Token = "0x60016D7")]
		public virtual bool get_IsReadOnly() { }

		[Address(RVA = "0x1B54AE0", Offset = "0x1B54AE0", Length = "0x40")]
		[Token(Token = "0x60016D5")]
		public virtual string get_Name() { }

		[Address(RVA = "0x1B54B20", Offset = "0x1B54B20", Length = "0x40")]
		[Token(Token = "0x60016D6")]
		public virtual string get_ussName() { }

		[Address(RVA = "0x1B54B68", Offset = "0x1B54B68", Length = "0xA4")]
		[Token(Token = "0x60016D8")]
		public virtual StyleFloat GetValue(ref InlineStyleAccess container) { }

		[Address(RVA = "0x1B54C0C", Offset = "0x1B54C0C", Length = "0xAC")]
		[Token(Token = "0x60016D9")]
		public virtual void SetValue(ref InlineStyleAccess container, StyleFloat value) { }

	}

	[Token(Token = "0x20002FC")]
	private class FlexWrapProperty : InlineStyleEnumProperty<Wrap>
	{

		[Token(Token = "0x1700056C")]
		public virtual bool IsReadOnly
		{
			[Address(RVA = "0x1B54D38", Offset = "0x1B54D38", Length = "0x8")]
			[Token(Token = "0x60016DD")]
			 get { } //Length: 8
		}

		[Token(Token = "0x1700056A")]
		public virtual string Name
		{
			[Address(RVA = "0x1B54CB8", Offset = "0x1B54CB8", Length = "0x40")]
			[Token(Token = "0x60016DB")]
			 get { } //Length: 64
		}

		[Token(Token = "0x1700056B")]
		public virtual string ussName
		{
			[Address(RVA = "0x1B54CF8", Offset = "0x1B54CF8", Length = "0x40")]
			[Token(Token = "0x60016DC")]
			 get { } //Length: 64
		}

		[Address(RVA = "0x1B4FE48", Offset = "0x1B4FE48", Length = "0x48")]
		[Token(Token = "0x60016E0")]
		public FlexWrapProperty() { }

		[Address(RVA = "0x1B54D38", Offset = "0x1B54D38", Length = "0x8")]
		[Token(Token = "0x60016DD")]
		public virtual bool get_IsReadOnly() { }

		[Address(RVA = "0x1B54CB8", Offset = "0x1B54CB8", Length = "0x40")]
		[Token(Token = "0x60016DB")]
		public virtual string get_Name() { }

		[Address(RVA = "0x1B54CF8", Offset = "0x1B54CF8", Length = "0x40")]
		[Token(Token = "0x60016DC")]
		public virtual string get_ussName() { }

		[Address(RVA = "0x1B54D40", Offset = "0x1B54D40", Length = "0xA4")]
		[Token(Token = "0x60016DE")]
		public virtual StyleEnum<Wrap> GetValue(ref InlineStyleAccess container) { }

		[Address(RVA = "0x1B54DE4", Offset = "0x1B54DE4", Length = "0xAC")]
		[Token(Token = "0x60016DF")]
		public virtual void SetValue(ref InlineStyleAccess container, StyleEnum<Wrap> value) { }

	}

	[Token(Token = "0x20002FD")]
	private class FontSizeProperty : InlineStyleLengthProperty
	{

		[Token(Token = "0x1700056F")]
		public virtual bool IsReadOnly
		{
			[Address(RVA = "0x1B54F10", Offset = "0x1B54F10", Length = "0x8")]
			[Token(Token = "0x60016E3")]
			 get { } //Length: 8
		}

		[Token(Token = "0x1700056D")]
		public virtual string Name
		{
			[Address(RVA = "0x1B54E90", Offset = "0x1B54E90", Length = "0x40")]
			[Token(Token = "0x60016E1")]
			 get { } //Length: 64
		}

		[Token(Token = "0x1700056E")]
		public virtual string ussName
		{
			[Address(RVA = "0x1B54ED0", Offset = "0x1B54ED0", Length = "0x40")]
			[Token(Token = "0x60016E2")]
			 get { } //Length: 64
		}

		[Address(RVA = "0x1B4FE90", Offset = "0x1B4FE90", Length = "0x4")]
		[Token(Token = "0x60016E6")]
		public FontSizeProperty() { }

		[Address(RVA = "0x1B54F10", Offset = "0x1B54F10", Length = "0x8")]
		[Token(Token = "0x60016E3")]
		public virtual bool get_IsReadOnly() { }

		[Address(RVA = "0x1B54E90", Offset = "0x1B54E90", Length = "0x40")]
		[Token(Token = "0x60016E1")]
		public virtual string get_Name() { }

		[Address(RVA = "0x1B54ED0", Offset = "0x1B54ED0", Length = "0x40")]
		[Token(Token = "0x60016E2")]
		public virtual string get_ussName() { }

		[Address(RVA = "0x1B54F18", Offset = "0x1B54F18", Length = "0xAC")]
		[Token(Token = "0x60016E4")]
		public virtual StyleLength GetValue(ref InlineStyleAccess container) { }

		[Address(RVA = "0x1B54FC4", Offset = "0x1B54FC4", Length = "0xBC")]
		[Token(Token = "0x60016E5")]
		public virtual void SetValue(ref InlineStyleAccess container, StyleLength value) { }

	}

	[Token(Token = "0x20002FE")]
	private class HeightProperty : InlineStyleLengthProperty
	{

		[Token(Token = "0x17000572")]
		public virtual bool IsReadOnly
		{
			[Address(RVA = "0x1B55100", Offset = "0x1B55100", Length = "0x8")]
			[Token(Token = "0x60016E9")]
			 get { } //Length: 8
		}

		[Token(Token = "0x17000570")]
		public virtual string Name
		{
			[Address(RVA = "0x1B55080", Offset = "0x1B55080", Length = "0x40")]
			[Token(Token = "0x60016E7")]
			 get { } //Length: 64
		}

		[Token(Token = "0x17000571")]
		public virtual string ussName
		{
			[Address(RVA = "0x1B550C0", Offset = "0x1B550C0", Length = "0x40")]
			[Token(Token = "0x60016E8")]
			 get { } //Length: 64
		}

		[Address(RVA = "0x1B4FE94", Offset = "0x1B4FE94", Length = "0x4")]
		[Token(Token = "0x60016EC")]
		public HeightProperty() { }

		[Address(RVA = "0x1B55100", Offset = "0x1B55100", Length = "0x8")]
		[Token(Token = "0x60016E9")]
		public virtual bool get_IsReadOnly() { }

		[Address(RVA = "0x1B55080", Offset = "0x1B55080", Length = "0x40")]
		[Token(Token = "0x60016E7")]
		public virtual string get_Name() { }

		[Address(RVA = "0x1B550C0", Offset = "0x1B550C0", Length = "0x40")]
		[Token(Token = "0x60016E8")]
		public virtual string get_ussName() { }

		[Address(RVA = "0x1B55108", Offset = "0x1B55108", Length = "0xAC")]
		[Token(Token = "0x60016EA")]
		public virtual StyleLength GetValue(ref InlineStyleAccess container) { }

		[Address(RVA = "0x1B551B4", Offset = "0x1B551B4", Length = "0xBC")]
		[Token(Token = "0x60016EB")]
		public virtual void SetValue(ref InlineStyleAccess container, StyleLength value) { }

	}

	[Token(Token = "0x2000349")]
	private abstract class InlineStyleBackgroundPositionProperty : InlineStyleProperty<StyleBackgroundPosition, BackgroundPosition>
	{

		[Address(RVA = "0x1B51904", Offset = "0x1B51904", Length = "0x48")]
		[Token(Token = "0x600185A")]
		protected InlineStyleBackgroundPositionProperty() { }

	}

	[Token(Token = "0x2000338")]
	private abstract class InlineStyleBackgroundProperty : InlineStyleProperty<StyleBackground, Background>
	{
		[CompilerGenerated]
		[Token(Token = "0x2000339")]
		private sealed class <>c
		{
			[Token(Token = "0x4000B9A")]
			public static readonly <>c <>9; //Field offset: 0x0
			[Token(Token = "0x4000B9B")]
			public static TypeConverter<Texture2D, StyleBackground> <>9__0_0; //Field offset: 0x8
			[Token(Token = "0x4000B9C")]
			public static TypeConverter<Sprite, StyleBackground> <>9__0_1; //Field offset: 0x10
			[Token(Token = "0x4000B9D")]
			public static TypeConverter<VectorImage, StyleBackground> <>9__0_2; //Field offset: 0x18
			[Token(Token = "0x4000B9E")]
			public static TypeConverter<RenderTexture, StyleBackground> <>9__0_3; //Field offset: 0x20
			[Token(Token = "0x4000B9F")]
			public static TypeConverter<StyleBackground, Texture2D> <>9__0_4; //Field offset: 0x28
			[Token(Token = "0x4000BA0")]
			public static TypeConverter<StyleBackground, Sprite> <>9__0_5; //Field offset: 0x30
			[Token(Token = "0x4000BA1")]
			public static TypeConverter<StyleBackground, RenderTexture> <>9__0_6; //Field offset: 0x38
			[Token(Token = "0x4000BA2")]
			public static TypeConverter<StyleBackground, VectorImage> <>9__0_7; //Field offset: 0x40

			[Address(RVA = "0x1B5BD14", Offset = "0x1B5BD14", Length = "0x5C")]
			[Token(Token = "0x6001834")]
			private static <>c() { }

			[Address(RVA = "0x1B5BD70", Offset = "0x1B5BD70", Length = "0x8")]
			[Token(Token = "0x6001835")]
			public <>c() { }

			[Address(RVA = "0x1B5BD78", Offset = "0x1B5BD78", Length = "0x1C")]
			[Token(Token = "0x6001836")]
			internal StyleBackground <.ctor>b__0_0(ref Texture2D v) { }

			[Address(RVA = "0x1B5BD94", Offset = "0x1B5BD94", Length = "0x1C")]
			[Token(Token = "0x6001837")]
			internal StyleBackground <.ctor>b__0_1(ref Sprite v) { }

			[Address(RVA = "0x1B5BDB0", Offset = "0x1B5BDB0", Length = "0x1C")]
			[Token(Token = "0x6001838")]
			internal StyleBackground <.ctor>b__0_2(ref VectorImage v) { }

			[Address(RVA = "0x1B5BDCC", Offset = "0x1B5BDCC", Length = "0x4C")]
			[Token(Token = "0x6001839")]
			internal StyleBackground <.ctor>b__0_3(ref RenderTexture v) { }

			[Address(RVA = "0x1B5BE18", Offset = "0x1B5BE18", Length = "0x40")]
			[Token(Token = "0x600183A")]
			internal Texture2D <.ctor>b__0_4(ref StyleBackground sv) { }

			[Address(RVA = "0x1B5BE58", Offset = "0x1B5BE58", Length = "0x40")]
			[Token(Token = "0x600183B")]
			internal Sprite <.ctor>b__0_5(ref StyleBackground sv) { }

			[Address(RVA = "0x1B5BE98", Offset = "0x1B5BE98", Length = "0x40")]
			[Token(Token = "0x600183C")]
			internal RenderTexture <.ctor>b__0_6(ref StyleBackground sv) { }

			[Address(RVA = "0x1B5BED8", Offset = "0x1B5BED8", Length = "0x40")]
			[Token(Token = "0x600183D")]
			internal VectorImage <.ctor>b__0_7(ref StyleBackground sv) { }

		}


		[Address(RVA = "0x1B510E4", Offset = "0x1B510E4", Length = "0x638")]
		[Token(Token = "0x6001833")]
		protected InlineStyleBackgroundProperty() { }

	}

	[Token(Token = "0x200034A")]
	private abstract class InlineStyleBackgroundRepeatProperty : InlineStyleProperty<StyleBackgroundRepeat, BackgroundRepeat>
	{

		[Address(RVA = "0x1B51D24", Offset = "0x1B51D24", Length = "0x48")]
		[Token(Token = "0x600185B")]
		protected InlineStyleBackgroundRepeatProperty() { }

	}

	[Token(Token = "0x200034B")]
	private abstract class InlineStyleBackgroundSizeProperty : InlineStyleProperty<StyleBackgroundSize, BackgroundSize>
	{

		[Address(RVA = "0x1B51F98", Offset = "0x1B51F98", Length = "0x48")]
		[Token(Token = "0x600185C")]
		protected InlineStyleBackgroundSizeProperty() { }

	}

	[Token(Token = "0x2000336")]
	private abstract class InlineStyleColorProperty : InlineStyleProperty<StyleColor, Color>
	{
		[CompilerGenerated]
		[Token(Token = "0x2000337")]
		private sealed class <>c
		{
			[Token(Token = "0x4000B97")]
			public static readonly <>c <>9; //Field offset: 0x0
			[Token(Token = "0x4000B98")]
			public static TypeConverter<Color32, StyleColor> <>9__0_0; //Field offset: 0x8
			[Token(Token = "0x4000B99")]
			public static TypeConverter<StyleColor, Color32> <>9__0_1; //Field offset: 0x10

			[Address(RVA = "0x1B5BC40", Offset = "0x1B5BC40", Length = "0x5C")]
			[Token(Token = "0x600182F")]
			private static <>c() { }

			[Address(RVA = "0x1B5BC9C", Offset = "0x1B5BC9C", Length = "0x8")]
			[Token(Token = "0x6001830")]
			public <>c() { }

			[Address(RVA = "0x1B5BCA4", Offset = "0x1B5BCA4", Length = "0x54")]
			[Token(Token = "0x6001831")]
			internal StyleColor <.ctor>b__0_0(ref Color32 v) { }

			[Address(RVA = "0x1B5BCF8", Offset = "0x1B5BCF8", Length = "0x1C")]
			[Token(Token = "0x6001832")]
			internal Color32 <.ctor>b__0_1(ref StyleColor sv) { }

		}


		[Address(RVA = "0x1B50CCC", Offset = "0x1B50CCC", Length = "0x1E8")]
		[Token(Token = "0x600182E")]
		protected InlineStyleColorProperty() { }

	}

	[Token(Token = "0x2000345")]
	private abstract class InlineStyleCursorProperty : InlineStyleProperty<StyleCursor, Cursor>
	{

		[Address(RVA = "0x1B54320", Offset = "0x1B54320", Length = "0x48")]
		[Token(Token = "0x6001856")]
		protected InlineStyleCursorProperty() { }

	}

	[Token(Token = "0x2000335")]
	private abstract class InlineStyleEnumProperty : InlineStyleProperty<StyleEnum`1<TValue>, TValue>
	{

		[Address(RVA = "0xFFE76C", Offset = "0xFFE76C", Length = "0x10")]
		[Token(Token = "0x600182D")]
		protected InlineStyleEnumProperty`1() { }

	}

	[Token(Token = "0x200033C")]
	private abstract class InlineStyleFloatProperty : InlineStyleProperty<StyleFloat, Single>
	{
		[CompilerGenerated]
		[Token(Token = "0x200033D")]
		private sealed class <>c
		{
			[Token(Token = "0x4000BA8")]
			public static readonly <>c <>9; //Field offset: 0x0
			[Token(Token = "0x4000BA9")]
			public static TypeConverter<Int32, StyleFloat> <>9__0_0; //Field offset: 0x8
			[Token(Token = "0x4000BAA")]
			public static TypeConverter<StyleFloat, Int32> <>9__0_1; //Field offset: 0x10

			[Address(RVA = "0x1B5C038", Offset = "0x1B5C038", Length = "0x5C")]
			[Token(Token = "0x6001846")]
			private static <>c() { }

			[Address(RVA = "0x1B5C094", Offset = "0x1B5C094", Length = "0x8")]
			[Token(Token = "0x6001847")]
			public <>c() { }

			[Address(RVA = "0x1B5C09C", Offset = "0x1B5C09C", Length = "0x24")]
			[Token(Token = "0x6001848")]
			internal StyleFloat <.ctor>b__0_0(ref int v) { }

			[Address(RVA = "0x1B5C0C0", Offset = "0x1B5C0C0", Length = "0x30")]
			[Token(Token = "0x6001849")]
			internal int <.ctor>b__0_1(ref StyleFloat sv) { }

		}


		[Address(RVA = "0x1B52B1C", Offset = "0x1B52B1C", Length = "0x1E8")]
		[Token(Token = "0x6001845")]
		protected InlineStyleFloatProperty() { }

	}

	[Token(Token = "0x2000340")]
	private abstract class InlineStyleFontDefinitionProperty : InlineStyleProperty<StyleFontDefinition, FontDefinition>
	{
		[CompilerGenerated]
		[Token(Token = "0x2000341")]
		private sealed class <>c
		{
			[Token(Token = "0x4000BAB")]
			public static readonly <>c <>9; //Field offset: 0x0
			[Token(Token = "0x4000BAC")]
			public static TypeConverter<Font, StyleFontDefinition> <>9__0_0; //Field offset: 0x8
			[Token(Token = "0x4000BAD")]
			public static TypeConverter<FontAsset, StyleFontDefinition> <>9__0_1; //Field offset: 0x10
			[Token(Token = "0x4000BAE")]
			public static TypeConverter<StyleFontDefinition, Font> <>9__0_2; //Field offset: 0x18
			[Token(Token = "0x4000BAF")]
			public static TypeConverter<StyleFontDefinition, FontAsset> <>9__0_3; //Field offset: 0x20

			[Address(RVA = "0x1B5C0F0", Offset = "0x1B5C0F0", Length = "0x5C")]
			[Token(Token = "0x600184D")]
			private static <>c() { }

			[Address(RVA = "0x1B5C14C", Offset = "0x1B5C14C", Length = "0x8")]
			[Token(Token = "0x600184E")]
			public <>c() { }

			[Address(RVA = "0x1B5C154", Offset = "0x1B5C154", Length = "0x18")]
			[Token(Token = "0x600184F")]
			internal StyleFontDefinition <.ctor>b__0_0(ref Font v) { }

			[Address(RVA = "0x1B5C16C", Offset = "0x1B5C16C", Length = "0x18")]
			[Token(Token = "0x6001850")]
			internal StyleFontDefinition <.ctor>b__0_1(ref FontAsset v) { }

			[Address(RVA = "0x1B5C184", Offset = "0x1B5C184", Length = "0x34")]
			[Token(Token = "0x6001851")]
			internal Font <.ctor>b__0_2(ref StyleFontDefinition sv) { }

			[Address(RVA = "0x1B5C1B8", Offset = "0x1B5C1B8", Length = "0x34")]
			[Token(Token = "0x6001852")]
			internal FontAsset <.ctor>b__0_3(ref StyleFontDefinition sv) { }

		}


		[Address(RVA = "0x1B596D4", Offset = "0x1B596D4", Length = "0x358")]
		[Token(Token = "0x600184C")]
		protected InlineStyleFontDefinitionProperty() { }

	}

	[Token(Token = "0x200033F")]
	private abstract class InlineStyleFontProperty : InlineStyleProperty<StyleFont, Font>
	{

		[Address(RVA = "0x1B59460", Offset = "0x1B59460", Length = "0x48")]
		[Token(Token = "0x600184B")]
		protected InlineStyleFontProperty() { }

	}

	[Token(Token = "0x2000342")]
	private abstract class InlineStyleIntProperty : InlineStyleProperty<StyleInt, Int32>
	{

		[Address(RVA = "0x1B5A1A4", Offset = "0x1B5A1A4", Length = "0x48")]
		[Token(Token = "0x6001853")]
		protected InlineStyleIntProperty() { }

	}

	[Token(Token = "0x200033A")]
	private abstract class InlineStyleLengthProperty : InlineStyleProperty<StyleLength, Length>
	{
		[CompilerGenerated]
		[Token(Token = "0x200033B")]
		private sealed class <>c
		{
			[Token(Token = "0x4000BA3")]
			public static readonly <>c <>9; //Field offset: 0x0
			[Token(Token = "0x4000BA4")]
			public static TypeConverter<Single, StyleLength> <>9__0_0; //Field offset: 0x8
			[Token(Token = "0x4000BA5")]
			public static TypeConverter<Int32, StyleLength> <>9__0_1; //Field offset: 0x10
			[Token(Token = "0x4000BA6")]
			public static TypeConverter<StyleLength, Single> <>9__0_2; //Field offset: 0x18
			[Token(Token = "0x4000BA7")]
			public static TypeConverter<StyleLength, Int32> <>9__0_3; //Field offset: 0x20

			[Address(RVA = "0x1B5BF18", Offset = "0x1B5BF18", Length = "0x5C")]
			[Token(Token = "0x600183F")]
			private static <>c() { }

			[Address(RVA = "0x1B5BF74", Offset = "0x1B5BF74", Length = "0x8")]
			[Token(Token = "0x6001840")]
			public <>c() { }

			[Address(RVA = "0x1B5BF7C", Offset = "0x1B5BF7C", Length = "0x34")]
			[Token(Token = "0x6001841")]
			internal StyleLength <.ctor>b__0_0(ref float v) { }

			[Address(RVA = "0x1B5BFB0", Offset = "0x1B5BFB0", Length = "0x38")]
			[Token(Token = "0x6001842")]
			internal StyleLength <.ctor>b__0_1(ref int v) { }

			[Address(RVA = "0x1B5BFE8", Offset = "0x1B5BFE8", Length = "0x1C")]
			[Token(Token = "0x6001843")]
			internal float <.ctor>b__0_2(ref StyleLength sv) { }

			[Address(RVA = "0x1B5C004", Offset = "0x1B5C004", Length = "0x34")]
			[Token(Token = "0x6001844")]
			internal int <.ctor>b__0_3(ref StyleLength sv) { }

		}


		[Address(RVA = "0x1B523FC", Offset = "0x1B523FC", Length = "0x358")]
		[Token(Token = "0x600183E")]
		protected InlineStyleLengthProperty() { }

	}

	[Token(Token = "0x200033E")]
	private abstract class InlineStyleListProperty : InlineStyleProperty<StyleList`1<T>, List`1<T>>
	{

		[Address(RVA = "0xFFE77C", Offset = "0xFFE77C", Length = "0x10")]
		[Token(Token = "0x600184A")]
		protected InlineStyleListProperty`1() { }

	}

	[Token(Token = "0x2000333")]
	private abstract class InlineStyleProperty : Property<InlineStyleAccess, TStyleValue>
	{
		[CompilerGenerated]
		[Token(Token = "0x2000334")]
		private sealed class <>c
		{
			[Token(Token = "0x4000B92")]
			public static readonly <>c<TStyleValue, TValue> <>9; //Field offset: 0x0
			[Token(Token = "0x4000B93")]
			public static TypeConverter<TStyleValue, TValue> <>9__0_0; //Field offset: 0x0
			[Token(Token = "0x4000B94")]
			public static TypeConverter<TValue, TStyleValue> <>9__0_1; //Field offset: 0x0
			[Token(Token = "0x4000B95")]
			public static TypeConverter<TStyleValue, StyleKeyword> <>9__0_2; //Field offset: 0x0
			[Token(Token = "0x4000B96")]
			public static TypeConverter<StyleKeyword, TStyleValue> <>9__0_3; //Field offset: 0x0

			[Address(RVA = "0xF6967C", Offset = "0xF6967C", Length = "0xD8")]
			[Token(Token = "0x6001827")]
			private static <>c() { }

			[Address(RVA = "0xF69754", Offset = "0xF69754", Length = "0x8")]
			[Token(Token = "0x6001828")]
			public <>c() { }

			[Address(RVA = "0xF6975C", Offset = "0xF6975C", Length = "0x120")]
			[Token(Token = "0x6001829")]
			internal TValue <.ctor>b__0_0(ref TStyleValue sv) { }

			[Address(RVA = "0xF6987C", Offset = "0xF6987C", Length = "0x190")]
			[Token(Token = "0x600182A")]
			internal TStyleValue <.ctor>b__0_1(ref TValue v) { }

			[Address(RVA = "0xF69A0C", Offset = "0xF69A0C", Length = "0xE0")]
			[Token(Token = "0x600182B")]
			internal StyleKeyword <.ctor>b__0_2(ref TStyleValue sv) { }

			[Address(RVA = "0xF69AEC", Offset = "0xF69AEC", Length = "0x160")]
			[Token(Token = "0x600182C")]
			internal TStyleValue <.ctor>b__0_3(ref StyleKeyword kw) { }

		}


		[Token(Token = "0x1700060F")]
		public abstract string ussName
		{
			[Token(Token = "0x6001826")]
			 get { } //Length: 0
		}

		[Address(RVA = "0xFFE78C", Offset = "0xFFE78C", Length = "0x56C")]
		[Token(Token = "0x6001825")]
		protected InlineStyleProperty`2() { }

		[Token(Token = "0x6001826")]
		public abstract string get_ussName() { }

	}

	[Token(Token = "0x2000343")]
	private abstract class InlineStyleRotateProperty : InlineStyleProperty<StyleRotate, Rotate>
	{

		[Address(RVA = "0x1B5790C", Offset = "0x1B5790C", Length = "0x48")]
		[Token(Token = "0x6001854")]
		protected InlineStyleRotateProperty() { }

	}

	[Token(Token = "0x2000344")]
	private abstract class InlineStyleScaleProperty : InlineStyleProperty<StyleScale, Scale>
	{

		[Address(RVA = "0x1B57B80", Offset = "0x1B57B80", Length = "0x48")]
		[Token(Token = "0x6001855")]
		protected InlineStyleScaleProperty() { }

	}

	[Token(Token = "0x2000346")]
	private abstract class InlineStyleTextShadowProperty : InlineStyleProperty<StyleTextShadow, TextShadow>
	{

		[Address(RVA = "0x1B57FB4", Offset = "0x1B57FB4", Length = "0x48")]
		[Token(Token = "0x6001857")]
		protected InlineStyleTextShadowProperty() { }

	}

	[Token(Token = "0x2000347")]
	private abstract class InlineStyleTransformOriginProperty : InlineStyleProperty<StyleTransformOrigin, TransformOrigin>
	{

		[Address(RVA = "0x1B58418", Offset = "0x1B58418", Length = "0x48")]
		[Token(Token = "0x6001858")]
		protected InlineStyleTransformOriginProperty() { }

	}

	[Token(Token = "0x2000348")]
	private abstract class InlineStyleTranslateProperty : InlineStyleProperty<StyleTranslate, Translate>
	{

		[Address(RVA = "0x1B58E2C", Offset = "0x1B58E2C", Length = "0x48")]
		[Token(Token = "0x6001859")]
		protected InlineStyleTranslateProperty() { }

	}

	[Token(Token = "0x20002FF")]
	private class JustifyContentProperty : InlineStyleEnumProperty<Justify>
	{

		[Token(Token = "0x17000575")]
		public virtual bool IsReadOnly
		{
			[Address(RVA = "0x1B552F0", Offset = "0x1B552F0", Length = "0x8")]
			[Token(Token = "0x60016EF")]
			 get { } //Length: 8
		}

		[Token(Token = "0x17000573")]
		public virtual string Name
		{
			[Address(RVA = "0x1B55270", Offset = "0x1B55270", Length = "0x40")]
			[Token(Token = "0x60016ED")]
			 get { } //Length: 64
		}

		[Token(Token = "0x17000574")]
		public virtual string ussName
		{
			[Address(RVA = "0x1B552B0", Offset = "0x1B552B0", Length = "0x40")]
			[Token(Token = "0x60016EE")]
			 get { } //Length: 64
		}

		[Address(RVA = "0x1B4FE98", Offset = "0x1B4FE98", Length = "0x48")]
		[Token(Token = "0x60016F2")]
		public JustifyContentProperty() { }

		[Address(RVA = "0x1B552F0", Offset = "0x1B552F0", Length = "0x8")]
		[Token(Token = "0x60016EF")]
		public virtual bool get_IsReadOnly() { }

		[Address(RVA = "0x1B55270", Offset = "0x1B55270", Length = "0x40")]
		[Token(Token = "0x60016ED")]
		public virtual string get_Name() { }

		[Address(RVA = "0x1B552B0", Offset = "0x1B552B0", Length = "0x40")]
		[Token(Token = "0x60016EE")]
		public virtual string get_ussName() { }

		[Address(RVA = "0x1B552F8", Offset = "0x1B552F8", Length = "0xA4")]
		[Token(Token = "0x60016F0")]
		public virtual StyleEnum<Justify> GetValue(ref InlineStyleAccess container) { }

		[Address(RVA = "0x1B5539C", Offset = "0x1B5539C", Length = "0xAC")]
		[Token(Token = "0x60016F1")]
		public virtual void SetValue(ref InlineStyleAccess container, StyleEnum<Justify> value) { }

	}

	[Token(Token = "0x2000300")]
	private class LeftProperty : InlineStyleLengthProperty
	{

		[Token(Token = "0x17000578")]
		public virtual bool IsReadOnly
		{
			[Address(RVA = "0x1B554C8", Offset = "0x1B554C8", Length = "0x8")]
			[Token(Token = "0x60016F5")]
			 get { } //Length: 8
		}

		[Token(Token = "0x17000576")]
		public virtual string Name
		{
			[Address(RVA = "0x1B55448", Offset = "0x1B55448", Length = "0x40")]
			[Token(Token = "0x60016F3")]
			 get { } //Length: 64
		}

		[Token(Token = "0x17000577")]
		public virtual string ussName
		{
			[Address(RVA = "0x1B55488", Offset = "0x1B55488", Length = "0x40")]
			[Token(Token = "0x60016F4")]
			 get { } //Length: 64
		}

		[Address(RVA = "0x1B4FEE0", Offset = "0x1B4FEE0", Length = "0x4")]
		[Token(Token = "0x60016F8")]
		public LeftProperty() { }

		[Address(RVA = "0x1B554C8", Offset = "0x1B554C8", Length = "0x8")]
		[Token(Token = "0x60016F5")]
		public virtual bool get_IsReadOnly() { }

		[Address(RVA = "0x1B55448", Offset = "0x1B55448", Length = "0x40")]
		[Token(Token = "0x60016F3")]
		public virtual string get_Name() { }

		[Address(RVA = "0x1B55488", Offset = "0x1B55488", Length = "0x40")]
		[Token(Token = "0x60016F4")]
		public virtual string get_ussName() { }

		[Address(RVA = "0x1B554D0", Offset = "0x1B554D0", Length = "0xAC")]
		[Token(Token = "0x60016F6")]
		public virtual StyleLength GetValue(ref InlineStyleAccess container) { }

		[Address(RVA = "0x1B5557C", Offset = "0x1B5557C", Length = "0xBC")]
		[Token(Token = "0x60016F7")]
		public virtual void SetValue(ref InlineStyleAccess container, StyleLength value) { }

	}

	[Token(Token = "0x2000301")]
	private class LetterSpacingProperty : InlineStyleLengthProperty
	{

		[Token(Token = "0x1700057B")]
		public virtual bool IsReadOnly
		{
			[Address(RVA = "0x1B556B8", Offset = "0x1B556B8", Length = "0x8")]
			[Token(Token = "0x60016FB")]
			 get { } //Length: 8
		}

		[Token(Token = "0x17000579")]
		public virtual string Name
		{
			[Address(RVA = "0x1B55638", Offset = "0x1B55638", Length = "0x40")]
			[Token(Token = "0x60016F9")]
			 get { } //Length: 64
		}

		[Token(Token = "0x1700057A")]
		public virtual string ussName
		{
			[Address(RVA = "0x1B55678", Offset = "0x1B55678", Length = "0x40")]
			[Token(Token = "0x60016FA")]
			 get { } //Length: 64
		}

		[Address(RVA = "0x1B4FEE4", Offset = "0x1B4FEE4", Length = "0x4")]
		[Token(Token = "0x60016FE")]
		public LetterSpacingProperty() { }

		[Address(RVA = "0x1B556B8", Offset = "0x1B556B8", Length = "0x8")]
		[Token(Token = "0x60016FB")]
		public virtual bool get_IsReadOnly() { }

		[Address(RVA = "0x1B55638", Offset = "0x1B55638", Length = "0x40")]
		[Token(Token = "0x60016F9")]
		public virtual string get_Name() { }

		[Address(RVA = "0x1B55678", Offset = "0x1B55678", Length = "0x40")]
		[Token(Token = "0x60016FA")]
		public virtual string get_ussName() { }

		[Address(RVA = "0x1B556C0", Offset = "0x1B556C0", Length = "0xAC")]
		[Token(Token = "0x60016FC")]
		public virtual StyleLength GetValue(ref InlineStyleAccess container) { }

		[Address(RVA = "0x1B5576C", Offset = "0x1B5576C", Length = "0xBC")]
		[Token(Token = "0x60016FD")]
		public virtual void SetValue(ref InlineStyleAccess container, StyleLength value) { }

	}

	[Token(Token = "0x2000302")]
	private class MarginBottomProperty : InlineStyleLengthProperty
	{

		[Token(Token = "0x1700057E")]
		public virtual bool IsReadOnly
		{
			[Address(RVA = "0x1B558A8", Offset = "0x1B558A8", Length = "0x8")]
			[Token(Token = "0x6001701")]
			 get { } //Length: 8
		}

		[Token(Token = "0x1700057C")]
		public virtual string Name
		{
			[Address(RVA = "0x1B55828", Offset = "0x1B55828", Length = "0x40")]
			[Token(Token = "0x60016FF")]
			 get { } //Length: 64
		}

		[Token(Token = "0x1700057D")]
		public virtual string ussName
		{
			[Address(RVA = "0x1B55868", Offset = "0x1B55868", Length = "0x40")]
			[Token(Token = "0x6001700")]
			 get { } //Length: 64
		}

		[Address(RVA = "0x1B4FEE8", Offset = "0x1B4FEE8", Length = "0x4")]
		[Token(Token = "0x6001704")]
		public MarginBottomProperty() { }

		[Address(RVA = "0x1B558A8", Offset = "0x1B558A8", Length = "0x8")]
		[Token(Token = "0x6001701")]
		public virtual bool get_IsReadOnly() { }

		[Address(RVA = "0x1B55828", Offset = "0x1B55828", Length = "0x40")]
		[Token(Token = "0x60016FF")]
		public virtual string get_Name() { }

		[Address(RVA = "0x1B55868", Offset = "0x1B55868", Length = "0x40")]
		[Token(Token = "0x6001700")]
		public virtual string get_ussName() { }

		[Address(RVA = "0x1B558B0", Offset = "0x1B558B0", Length = "0xAC")]
		[Token(Token = "0x6001702")]
		public virtual StyleLength GetValue(ref InlineStyleAccess container) { }

		[Address(RVA = "0x1B5595C", Offset = "0x1B5595C", Length = "0xBC")]
		[Token(Token = "0x6001703")]
		public virtual void SetValue(ref InlineStyleAccess container, StyleLength value) { }

	}

	[Token(Token = "0x2000303")]
	private class MarginLeftProperty : InlineStyleLengthProperty
	{

		[Token(Token = "0x17000581")]
		public virtual bool IsReadOnly
		{
			[Address(RVA = "0x1B55A98", Offset = "0x1B55A98", Length = "0x8")]
			[Token(Token = "0x6001707")]
			 get { } //Length: 8
		}

		[Token(Token = "0x1700057F")]
		public virtual string Name
		{
			[Address(RVA = "0x1B55A18", Offset = "0x1B55A18", Length = "0x40")]
			[Token(Token = "0x6001705")]
			 get { } //Length: 64
		}

		[Token(Token = "0x17000580")]
		public virtual string ussName
		{
			[Address(RVA = "0x1B55A58", Offset = "0x1B55A58", Length = "0x40")]
			[Token(Token = "0x6001706")]
			 get { } //Length: 64
		}

		[Address(RVA = "0x1B4FEEC", Offset = "0x1B4FEEC", Length = "0x4")]
		[Token(Token = "0x600170A")]
		public MarginLeftProperty() { }

		[Address(RVA = "0x1B55A98", Offset = "0x1B55A98", Length = "0x8")]
		[Token(Token = "0x6001707")]
		public virtual bool get_IsReadOnly() { }

		[Address(RVA = "0x1B55A18", Offset = "0x1B55A18", Length = "0x40")]
		[Token(Token = "0x6001705")]
		public virtual string get_Name() { }

		[Address(RVA = "0x1B55A58", Offset = "0x1B55A58", Length = "0x40")]
		[Token(Token = "0x6001706")]
		public virtual string get_ussName() { }

		[Address(RVA = "0x1B55AA0", Offset = "0x1B55AA0", Length = "0xAC")]
		[Token(Token = "0x6001708")]
		public virtual StyleLength GetValue(ref InlineStyleAccess container) { }

		[Address(RVA = "0x1B55B4C", Offset = "0x1B55B4C", Length = "0xBC")]
		[Token(Token = "0x6001709")]
		public virtual void SetValue(ref InlineStyleAccess container, StyleLength value) { }

	}

	[Token(Token = "0x2000304")]
	private class MarginRightProperty : InlineStyleLengthProperty
	{

		[Token(Token = "0x17000584")]
		public virtual bool IsReadOnly
		{
			[Address(RVA = "0x1B55C88", Offset = "0x1B55C88", Length = "0x8")]
			[Token(Token = "0x600170D")]
			 get { } //Length: 8
		}

		[Token(Token = "0x17000582")]
		public virtual string Name
		{
			[Address(RVA = "0x1B55C08", Offset = "0x1B55C08", Length = "0x40")]
			[Token(Token = "0x600170B")]
			 get { } //Length: 64
		}

		[Token(Token = "0x17000583")]
		public virtual string ussName
		{
			[Address(RVA = "0x1B55C48", Offset = "0x1B55C48", Length = "0x40")]
			[Token(Token = "0x600170C")]
			 get { } //Length: 64
		}

		[Address(RVA = "0x1B4FEF0", Offset = "0x1B4FEF0", Length = "0x4")]
		[Token(Token = "0x6001710")]
		public MarginRightProperty() { }

		[Address(RVA = "0x1B55C88", Offset = "0x1B55C88", Length = "0x8")]
		[Token(Token = "0x600170D")]
		public virtual bool get_IsReadOnly() { }

		[Address(RVA = "0x1B55C08", Offset = "0x1B55C08", Length = "0x40")]
		[Token(Token = "0x600170B")]
		public virtual string get_Name() { }

		[Address(RVA = "0x1B55C48", Offset = "0x1B55C48", Length = "0x40")]
		[Token(Token = "0x600170C")]
		public virtual string get_ussName() { }

		[Address(RVA = "0x1B55C90", Offset = "0x1B55C90", Length = "0xAC")]
		[Token(Token = "0x600170E")]
		public virtual StyleLength GetValue(ref InlineStyleAccess container) { }

		[Address(RVA = "0x1B55D3C", Offset = "0x1B55D3C", Length = "0xBC")]
		[Token(Token = "0x600170F")]
		public virtual void SetValue(ref InlineStyleAccess container, StyleLength value) { }

	}

	[Token(Token = "0x2000305")]
	private class MarginTopProperty : InlineStyleLengthProperty
	{

		[Token(Token = "0x17000587")]
		public virtual bool IsReadOnly
		{
			[Address(RVA = "0x1B55E78", Offset = "0x1B55E78", Length = "0x8")]
			[Token(Token = "0x6001713")]
			 get { } //Length: 8
		}

		[Token(Token = "0x17000585")]
		public virtual string Name
		{
			[Address(RVA = "0x1B55DF8", Offset = "0x1B55DF8", Length = "0x40")]
			[Token(Token = "0x6001711")]
			 get { } //Length: 64
		}

		[Token(Token = "0x17000586")]
		public virtual string ussName
		{
			[Address(RVA = "0x1B55E38", Offset = "0x1B55E38", Length = "0x40")]
			[Token(Token = "0x6001712")]
			 get { } //Length: 64
		}

		[Address(RVA = "0x1B4FEF4", Offset = "0x1B4FEF4", Length = "0x4")]
		[Token(Token = "0x6001716")]
		public MarginTopProperty() { }

		[Address(RVA = "0x1B55E78", Offset = "0x1B55E78", Length = "0x8")]
		[Token(Token = "0x6001713")]
		public virtual bool get_IsReadOnly() { }

		[Address(RVA = "0x1B55DF8", Offset = "0x1B55DF8", Length = "0x40")]
		[Token(Token = "0x6001711")]
		public virtual string get_Name() { }

		[Address(RVA = "0x1B55E38", Offset = "0x1B55E38", Length = "0x40")]
		[Token(Token = "0x6001712")]
		public virtual string get_ussName() { }

		[Address(RVA = "0x1B55E80", Offset = "0x1B55E80", Length = "0xAC")]
		[Token(Token = "0x6001714")]
		public virtual StyleLength GetValue(ref InlineStyleAccess container) { }

		[Address(RVA = "0x1B55F2C", Offset = "0x1B55F2C", Length = "0xBC")]
		[Token(Token = "0x6001715")]
		public virtual void SetValue(ref InlineStyleAccess container, StyleLength value) { }

	}

	[Token(Token = "0x2000306")]
	private class MaxHeightProperty : InlineStyleLengthProperty
	{

		[Token(Token = "0x1700058A")]
		public virtual bool IsReadOnly
		{
			[Address(RVA = "0x1B56068", Offset = "0x1B56068", Length = "0x8")]
			[Token(Token = "0x6001719")]
			 get { } //Length: 8
		}

		[Token(Token = "0x17000588")]
		public virtual string Name
		{
			[Address(RVA = "0x1B55FE8", Offset = "0x1B55FE8", Length = "0x40")]
			[Token(Token = "0x6001717")]
			 get { } //Length: 64
		}

		[Token(Token = "0x17000589")]
		public virtual string ussName
		{
			[Address(RVA = "0x1B56028", Offset = "0x1B56028", Length = "0x40")]
			[Token(Token = "0x6001718")]
			 get { } //Length: 64
		}

		[Address(RVA = "0x1B4FEF8", Offset = "0x1B4FEF8", Length = "0x4")]
		[Token(Token = "0x600171C")]
		public MaxHeightProperty() { }

		[Address(RVA = "0x1B56068", Offset = "0x1B56068", Length = "0x8")]
		[Token(Token = "0x6001719")]
		public virtual bool get_IsReadOnly() { }

		[Address(RVA = "0x1B55FE8", Offset = "0x1B55FE8", Length = "0x40")]
		[Token(Token = "0x6001717")]
		public virtual string get_Name() { }

		[Address(RVA = "0x1B56028", Offset = "0x1B56028", Length = "0x40")]
		[Token(Token = "0x6001718")]
		public virtual string get_ussName() { }

		[Address(RVA = "0x1B56070", Offset = "0x1B56070", Length = "0xAC")]
		[Token(Token = "0x600171A")]
		public virtual StyleLength GetValue(ref InlineStyleAccess container) { }

		[Address(RVA = "0x1B5611C", Offset = "0x1B5611C", Length = "0xBC")]
		[Token(Token = "0x600171B")]
		public virtual void SetValue(ref InlineStyleAccess container, StyleLength value) { }

	}

	[Token(Token = "0x2000307")]
	private class MaxWidthProperty : InlineStyleLengthProperty
	{

		[Token(Token = "0x1700058D")]
		public virtual bool IsReadOnly
		{
			[Address(RVA = "0x1B56258", Offset = "0x1B56258", Length = "0x8")]
			[Token(Token = "0x600171F")]
			 get { } //Length: 8
		}

		[Token(Token = "0x1700058B")]
		public virtual string Name
		{
			[Address(RVA = "0x1B561D8", Offset = "0x1B561D8", Length = "0x40")]
			[Token(Token = "0x600171D")]
			 get { } //Length: 64
		}

		[Token(Token = "0x1700058C")]
		public virtual string ussName
		{
			[Address(RVA = "0x1B56218", Offset = "0x1B56218", Length = "0x40")]
			[Token(Token = "0x600171E")]
			 get { } //Length: 64
		}

		[Address(RVA = "0x1B4FEFC", Offset = "0x1B4FEFC", Length = "0x4")]
		[Token(Token = "0x6001722")]
		public MaxWidthProperty() { }

		[Address(RVA = "0x1B56258", Offset = "0x1B56258", Length = "0x8")]
		[Token(Token = "0x600171F")]
		public virtual bool get_IsReadOnly() { }

		[Address(RVA = "0x1B561D8", Offset = "0x1B561D8", Length = "0x40")]
		[Token(Token = "0x600171D")]
		public virtual string get_Name() { }

		[Address(RVA = "0x1B56218", Offset = "0x1B56218", Length = "0x40")]
		[Token(Token = "0x600171E")]
		public virtual string get_ussName() { }

		[Address(RVA = "0x1B56260", Offset = "0x1B56260", Length = "0xAC")]
		[Token(Token = "0x6001720")]
		public virtual StyleLength GetValue(ref InlineStyleAccess container) { }

		[Address(RVA = "0x1B5630C", Offset = "0x1B5630C", Length = "0xBC")]
		[Token(Token = "0x6001721")]
		public virtual void SetValue(ref InlineStyleAccess container, StyleLength value) { }

	}

	[Token(Token = "0x2000308")]
	private class MinHeightProperty : InlineStyleLengthProperty
	{

		[Token(Token = "0x17000590")]
		public virtual bool IsReadOnly
		{
			[Address(RVA = "0x1B56448", Offset = "0x1B56448", Length = "0x8")]
			[Token(Token = "0x6001725")]
			 get { } //Length: 8
		}

		[Token(Token = "0x1700058E")]
		public virtual string Name
		{
			[Address(RVA = "0x1B563C8", Offset = "0x1B563C8", Length = "0x40")]
			[Token(Token = "0x6001723")]
			 get { } //Length: 64
		}

		[Token(Token = "0x1700058F")]
		public virtual string ussName
		{
			[Address(RVA = "0x1B56408", Offset = "0x1B56408", Length = "0x40")]
			[Token(Token = "0x6001724")]
			 get { } //Length: 64
		}

		[Address(RVA = "0x1B4FF00", Offset = "0x1B4FF00", Length = "0x4")]
		[Token(Token = "0x6001728")]
		public MinHeightProperty() { }

		[Address(RVA = "0x1B56448", Offset = "0x1B56448", Length = "0x8")]
		[Token(Token = "0x6001725")]
		public virtual bool get_IsReadOnly() { }

		[Address(RVA = "0x1B563C8", Offset = "0x1B563C8", Length = "0x40")]
		[Token(Token = "0x6001723")]
		public virtual string get_Name() { }

		[Address(RVA = "0x1B56408", Offset = "0x1B56408", Length = "0x40")]
		[Token(Token = "0x6001724")]
		public virtual string get_ussName() { }

		[Address(RVA = "0x1B56450", Offset = "0x1B56450", Length = "0xAC")]
		[Token(Token = "0x6001726")]
		public virtual StyleLength GetValue(ref InlineStyleAccess container) { }

		[Address(RVA = "0x1B564FC", Offset = "0x1B564FC", Length = "0xBC")]
		[Token(Token = "0x6001727")]
		public virtual void SetValue(ref InlineStyleAccess container, StyleLength value) { }

	}

	[Token(Token = "0x2000309")]
	private class MinWidthProperty : InlineStyleLengthProperty
	{

		[Token(Token = "0x17000593")]
		public virtual bool IsReadOnly
		{
			[Address(RVA = "0x1B56638", Offset = "0x1B56638", Length = "0x8")]
			[Token(Token = "0x600172B")]
			 get { } //Length: 8
		}

		[Token(Token = "0x17000591")]
		public virtual string Name
		{
			[Address(RVA = "0x1B565B8", Offset = "0x1B565B8", Length = "0x40")]
			[Token(Token = "0x6001729")]
			 get { } //Length: 64
		}

		[Token(Token = "0x17000592")]
		public virtual string ussName
		{
			[Address(RVA = "0x1B565F8", Offset = "0x1B565F8", Length = "0x40")]
			[Token(Token = "0x600172A")]
			 get { } //Length: 64
		}

		[Address(RVA = "0x1B4FF04", Offset = "0x1B4FF04", Length = "0x4")]
		[Token(Token = "0x600172E")]
		public MinWidthProperty() { }

		[Address(RVA = "0x1B56638", Offset = "0x1B56638", Length = "0x8")]
		[Token(Token = "0x600172B")]
		public virtual bool get_IsReadOnly() { }

		[Address(RVA = "0x1B565B8", Offset = "0x1B565B8", Length = "0x40")]
		[Token(Token = "0x6001729")]
		public virtual string get_Name() { }

		[Address(RVA = "0x1B565F8", Offset = "0x1B565F8", Length = "0x40")]
		[Token(Token = "0x600172A")]
		public virtual string get_ussName() { }

		[Address(RVA = "0x1B56640", Offset = "0x1B56640", Length = "0xAC")]
		[Token(Token = "0x600172C")]
		public virtual StyleLength GetValue(ref InlineStyleAccess container) { }

		[Address(RVA = "0x1B566EC", Offset = "0x1B566EC", Length = "0xBC")]
		[Token(Token = "0x600172D")]
		public virtual void SetValue(ref InlineStyleAccess container, StyleLength value) { }

	}

	[Token(Token = "0x200030A")]
	private class OpacityProperty : InlineStyleFloatProperty
	{

		[Token(Token = "0x17000596")]
		public virtual bool IsReadOnly
		{
			[Address(RVA = "0x1B56828", Offset = "0x1B56828", Length = "0x8")]
			[Token(Token = "0x6001731")]
			 get { } //Length: 8
		}

		[Token(Token = "0x17000594")]
		public virtual string Name
		{
			[Address(RVA = "0x1B567A8", Offset = "0x1B567A8", Length = "0x40")]
			[Token(Token = "0x600172F")]
			 get { } //Length: 64
		}

		[Token(Token = "0x17000595")]
		public virtual string ussName
		{
			[Address(RVA = "0x1B567E8", Offset = "0x1B567E8", Length = "0x40")]
			[Token(Token = "0x6001730")]
			 get { } //Length: 64
		}

		[Address(RVA = "0x1B4FF08", Offset = "0x1B4FF08", Length = "0x4")]
		[Token(Token = "0x6001734")]
		public OpacityProperty() { }

		[Address(RVA = "0x1B56828", Offset = "0x1B56828", Length = "0x8")]
		[Token(Token = "0x6001731")]
		public virtual bool get_IsReadOnly() { }

		[Address(RVA = "0x1B567A8", Offset = "0x1B567A8", Length = "0x40")]
		[Token(Token = "0x600172F")]
		public virtual string get_Name() { }

		[Address(RVA = "0x1B567E8", Offset = "0x1B567E8", Length = "0x40")]
		[Token(Token = "0x6001730")]
		public virtual string get_ussName() { }

		[Address(RVA = "0x1B56830", Offset = "0x1B56830", Length = "0xA4")]
		[Token(Token = "0x6001732")]
		public virtual StyleFloat GetValue(ref InlineStyleAccess container) { }

		[Address(RVA = "0x1B568D4", Offset = "0x1B568D4", Length = "0xAC")]
		[Token(Token = "0x6001733")]
		public virtual void SetValue(ref InlineStyleAccess container, StyleFloat value) { }

	}

	[Token(Token = "0x200030B")]
	private class OverflowProperty : InlineStyleEnumProperty<Overflow>
	{

		[Token(Token = "0x17000599")]
		public virtual bool IsReadOnly
		{
			[Address(RVA = "0x1B56A00", Offset = "0x1B56A00", Length = "0x8")]
			[Token(Token = "0x6001737")]
			 get { } //Length: 8
		}

		[Token(Token = "0x17000597")]
		public virtual string Name
		{
			[Address(RVA = "0x1B56980", Offset = "0x1B56980", Length = "0x40")]
			[Token(Token = "0x6001735")]
			 get { } //Length: 64
		}

		[Token(Token = "0x17000598")]
		public virtual string ussName
		{
			[Address(RVA = "0x1B569C0", Offset = "0x1B569C0", Length = "0x40")]
			[Token(Token = "0x6001736")]
			 get { } //Length: 64
		}

		[Address(RVA = "0x1B4FF0C", Offset = "0x1B4FF0C", Length = "0x48")]
		[Token(Token = "0x600173A")]
		public OverflowProperty() { }

		[Address(RVA = "0x1B56A00", Offset = "0x1B56A00", Length = "0x8")]
		[Token(Token = "0x6001737")]
		public virtual bool get_IsReadOnly() { }

		[Address(RVA = "0x1B56980", Offset = "0x1B56980", Length = "0x40")]
		[Token(Token = "0x6001735")]
		public virtual string get_Name() { }

		[Address(RVA = "0x1B569C0", Offset = "0x1B569C0", Length = "0x40")]
		[Token(Token = "0x6001736")]
		public virtual string get_ussName() { }

		[Address(RVA = "0x1B56A08", Offset = "0x1B56A08", Length = "0xA4")]
		[Token(Token = "0x6001738")]
		public virtual StyleEnum<Overflow> GetValue(ref InlineStyleAccess container) { }

		[Address(RVA = "0x1B56AAC", Offset = "0x1B56AAC", Length = "0xAC")]
		[Token(Token = "0x6001739")]
		public virtual void SetValue(ref InlineStyleAccess container, StyleEnum<Overflow> value) { }

	}

	[Token(Token = "0x200030C")]
	private class PaddingBottomProperty : InlineStyleLengthProperty
	{

		[Token(Token = "0x1700059C")]
		public virtual bool IsReadOnly
		{
			[Address(RVA = "0x1B56BD8", Offset = "0x1B56BD8", Length = "0x8")]
			[Token(Token = "0x600173D")]
			 get { } //Length: 8
		}

		[Token(Token = "0x1700059A")]
		public virtual string Name
		{
			[Address(RVA = "0x1B56B58", Offset = "0x1B56B58", Length = "0x40")]
			[Token(Token = "0x600173B")]
			 get { } //Length: 64
		}

		[Token(Token = "0x1700059B")]
		public virtual string ussName
		{
			[Address(RVA = "0x1B56B98", Offset = "0x1B56B98", Length = "0x40")]
			[Token(Token = "0x600173C")]
			 get { } //Length: 64
		}

		[Address(RVA = "0x1B4FF54", Offset = "0x1B4FF54", Length = "0x4")]
		[Token(Token = "0x6001740")]
		public PaddingBottomProperty() { }

		[Address(RVA = "0x1B56BD8", Offset = "0x1B56BD8", Length = "0x8")]
		[Token(Token = "0x600173D")]
		public virtual bool get_IsReadOnly() { }

		[Address(RVA = "0x1B56B58", Offset = "0x1B56B58", Length = "0x40")]
		[Token(Token = "0x600173B")]
		public virtual string get_Name() { }

		[Address(RVA = "0x1B56B98", Offset = "0x1B56B98", Length = "0x40")]
		[Token(Token = "0x600173C")]
		public virtual string get_ussName() { }

		[Address(RVA = "0x1B56BE0", Offset = "0x1B56BE0", Length = "0xAC")]
		[Token(Token = "0x600173E")]
		public virtual StyleLength GetValue(ref InlineStyleAccess container) { }

		[Address(RVA = "0x1B56C8C", Offset = "0x1B56C8C", Length = "0xBC")]
		[Token(Token = "0x600173F")]
		public virtual void SetValue(ref InlineStyleAccess container, StyleLength value) { }

	}

	[Token(Token = "0x200030D")]
	private class PaddingLeftProperty : InlineStyleLengthProperty
	{

		[Token(Token = "0x1700059F")]
		public virtual bool IsReadOnly
		{
			[Address(RVA = "0x1B56DC8", Offset = "0x1B56DC8", Length = "0x8")]
			[Token(Token = "0x6001743")]
			 get { } //Length: 8
		}

		[Token(Token = "0x1700059D")]
		public virtual string Name
		{
			[Address(RVA = "0x1B56D48", Offset = "0x1B56D48", Length = "0x40")]
			[Token(Token = "0x6001741")]
			 get { } //Length: 64
		}

		[Token(Token = "0x1700059E")]
		public virtual string ussName
		{
			[Address(RVA = "0x1B56D88", Offset = "0x1B56D88", Length = "0x40")]
			[Token(Token = "0x6001742")]
			 get { } //Length: 64
		}

		[Address(RVA = "0x1B4FF58", Offset = "0x1B4FF58", Length = "0x4")]
		[Token(Token = "0x6001746")]
		public PaddingLeftProperty() { }

		[Address(RVA = "0x1B56DC8", Offset = "0x1B56DC8", Length = "0x8")]
		[Token(Token = "0x6001743")]
		public virtual bool get_IsReadOnly() { }

		[Address(RVA = "0x1B56D48", Offset = "0x1B56D48", Length = "0x40")]
		[Token(Token = "0x6001741")]
		public virtual string get_Name() { }

		[Address(RVA = "0x1B56D88", Offset = "0x1B56D88", Length = "0x40")]
		[Token(Token = "0x6001742")]
		public virtual string get_ussName() { }

		[Address(RVA = "0x1B56DD0", Offset = "0x1B56DD0", Length = "0xAC")]
		[Token(Token = "0x6001744")]
		public virtual StyleLength GetValue(ref InlineStyleAccess container) { }

		[Address(RVA = "0x1B56E7C", Offset = "0x1B56E7C", Length = "0xBC")]
		[Token(Token = "0x6001745")]
		public virtual void SetValue(ref InlineStyleAccess container, StyleLength value) { }

	}

	[Token(Token = "0x200030E")]
	private class PaddingRightProperty : InlineStyleLengthProperty
	{

		[Token(Token = "0x170005A2")]
		public virtual bool IsReadOnly
		{
			[Address(RVA = "0x1B56FB8", Offset = "0x1B56FB8", Length = "0x8")]
			[Token(Token = "0x6001749")]
			 get { } //Length: 8
		}

		[Token(Token = "0x170005A0")]
		public virtual string Name
		{
			[Address(RVA = "0x1B56F38", Offset = "0x1B56F38", Length = "0x40")]
			[Token(Token = "0x6001747")]
			 get { } //Length: 64
		}

		[Token(Token = "0x170005A1")]
		public virtual string ussName
		{
			[Address(RVA = "0x1B56F78", Offset = "0x1B56F78", Length = "0x40")]
			[Token(Token = "0x6001748")]
			 get { } //Length: 64
		}

		[Address(RVA = "0x1B4FF5C", Offset = "0x1B4FF5C", Length = "0x4")]
		[Token(Token = "0x600174C")]
		public PaddingRightProperty() { }

		[Address(RVA = "0x1B56FB8", Offset = "0x1B56FB8", Length = "0x8")]
		[Token(Token = "0x6001749")]
		public virtual bool get_IsReadOnly() { }

		[Address(RVA = "0x1B56F38", Offset = "0x1B56F38", Length = "0x40")]
		[Token(Token = "0x6001747")]
		public virtual string get_Name() { }

		[Address(RVA = "0x1B56F78", Offset = "0x1B56F78", Length = "0x40")]
		[Token(Token = "0x6001748")]
		public virtual string get_ussName() { }

		[Address(RVA = "0x1B56FC0", Offset = "0x1B56FC0", Length = "0xAC")]
		[Token(Token = "0x600174A")]
		public virtual StyleLength GetValue(ref InlineStyleAccess container) { }

		[Address(RVA = "0x1B5706C", Offset = "0x1B5706C", Length = "0xBC")]
		[Token(Token = "0x600174B")]
		public virtual void SetValue(ref InlineStyleAccess container, StyleLength value) { }

	}

	[Token(Token = "0x200030F")]
	private class PaddingTopProperty : InlineStyleLengthProperty
	{

		[Token(Token = "0x170005A5")]
		public virtual bool IsReadOnly
		{
			[Address(RVA = "0x1B571A8", Offset = "0x1B571A8", Length = "0x8")]
			[Token(Token = "0x600174F")]
			 get { } //Length: 8
		}

		[Token(Token = "0x170005A3")]
		public virtual string Name
		{
			[Address(RVA = "0x1B57128", Offset = "0x1B57128", Length = "0x40")]
			[Token(Token = "0x600174D")]
			 get { } //Length: 64
		}

		[Token(Token = "0x170005A4")]
		public virtual string ussName
		{
			[Address(RVA = "0x1B57168", Offset = "0x1B57168", Length = "0x40")]
			[Token(Token = "0x600174E")]
			 get { } //Length: 64
		}

		[Address(RVA = "0x1B4FF60", Offset = "0x1B4FF60", Length = "0x4")]
		[Token(Token = "0x6001752")]
		public PaddingTopProperty() { }

		[Address(RVA = "0x1B571A8", Offset = "0x1B571A8", Length = "0x8")]
		[Token(Token = "0x600174F")]
		public virtual bool get_IsReadOnly() { }

		[Address(RVA = "0x1B57128", Offset = "0x1B57128", Length = "0x40")]
		[Token(Token = "0x600174D")]
		public virtual string get_Name() { }

		[Address(RVA = "0x1B57168", Offset = "0x1B57168", Length = "0x40")]
		[Token(Token = "0x600174E")]
		public virtual string get_ussName() { }

		[Address(RVA = "0x1B571B0", Offset = "0x1B571B0", Length = "0xAC")]
		[Token(Token = "0x6001750")]
		public virtual StyleLength GetValue(ref InlineStyleAccess container) { }

		[Address(RVA = "0x1B5725C", Offset = "0x1B5725C", Length = "0xBC")]
		[Token(Token = "0x6001751")]
		public virtual void SetValue(ref InlineStyleAccess container, StyleLength value) { }

	}

	[Token(Token = "0x2000310")]
	private class PositionProperty : InlineStyleEnumProperty<Position>
	{

		[Token(Token = "0x170005A8")]
		public virtual bool IsReadOnly
		{
			[Address(RVA = "0x1B57398", Offset = "0x1B57398", Length = "0x8")]
			[Token(Token = "0x6001755")]
			 get { } //Length: 8
		}

		[Token(Token = "0x170005A6")]
		public virtual string Name
		{
			[Address(RVA = "0x1B57318", Offset = "0x1B57318", Length = "0x40")]
			[Token(Token = "0x6001753")]
			 get { } //Length: 64
		}

		[Token(Token = "0x170005A7")]
		public virtual string ussName
		{
			[Address(RVA = "0x1B57358", Offset = "0x1B57358", Length = "0x40")]
			[Token(Token = "0x6001754")]
			 get { } //Length: 64
		}

		[Address(RVA = "0x1B4FF64", Offset = "0x1B4FF64", Length = "0x48")]
		[Token(Token = "0x6001758")]
		public PositionProperty() { }

		[Address(RVA = "0x1B57398", Offset = "0x1B57398", Length = "0x8")]
		[Token(Token = "0x6001755")]
		public virtual bool get_IsReadOnly() { }

		[Address(RVA = "0x1B57318", Offset = "0x1B57318", Length = "0x40")]
		[Token(Token = "0x6001753")]
		public virtual string get_Name() { }

		[Address(RVA = "0x1B57358", Offset = "0x1B57358", Length = "0x40")]
		[Token(Token = "0x6001754")]
		public virtual string get_ussName() { }

		[Address(RVA = "0x1B573A0", Offset = "0x1B573A0", Length = "0xA4")]
		[Token(Token = "0x6001756")]
		public virtual StyleEnum<Position> GetValue(ref InlineStyleAccess container) { }

		[Address(RVA = "0x1B57444", Offset = "0x1B57444", Length = "0xAC")]
		[Token(Token = "0x6001757")]
		public virtual void SetValue(ref InlineStyleAccess container, StyleEnum<Position> value) { }

	}

	[Token(Token = "0x2000311")]
	private class RightProperty : InlineStyleLengthProperty
	{

		[Token(Token = "0x170005AB")]
		public virtual bool IsReadOnly
		{
			[Address(RVA = "0x1B57570", Offset = "0x1B57570", Length = "0x8")]
			[Token(Token = "0x600175B")]
			 get { } //Length: 8
		}

		[Token(Token = "0x170005A9")]
		public virtual string Name
		{
			[Address(RVA = "0x1B574F0", Offset = "0x1B574F0", Length = "0x40")]
			[Token(Token = "0x6001759")]
			 get { } //Length: 64
		}

		[Token(Token = "0x170005AA")]
		public virtual string ussName
		{
			[Address(RVA = "0x1B57530", Offset = "0x1B57530", Length = "0x40")]
			[Token(Token = "0x600175A")]
			 get { } //Length: 64
		}

		[Address(RVA = "0x1B4FFAC", Offset = "0x1B4FFAC", Length = "0x4")]
		[Token(Token = "0x600175E")]
		public RightProperty() { }

		[Address(RVA = "0x1B57570", Offset = "0x1B57570", Length = "0x8")]
		[Token(Token = "0x600175B")]
		public virtual bool get_IsReadOnly() { }

		[Address(RVA = "0x1B574F0", Offset = "0x1B574F0", Length = "0x40")]
		[Token(Token = "0x6001759")]
		public virtual string get_Name() { }

		[Address(RVA = "0x1B57530", Offset = "0x1B57530", Length = "0x40")]
		[Token(Token = "0x600175A")]
		public virtual string get_ussName() { }

		[Address(RVA = "0x1B57578", Offset = "0x1B57578", Length = "0xAC")]
		[Token(Token = "0x600175C")]
		public virtual StyleLength GetValue(ref InlineStyleAccess container) { }

		[Address(RVA = "0x1B57624", Offset = "0x1B57624", Length = "0xBC")]
		[Token(Token = "0x600175D")]
		public virtual void SetValue(ref InlineStyleAccess container, StyleLength value) { }

	}

	[Token(Token = "0x2000312")]
	private class RotateProperty : InlineStyleRotateProperty
	{

		[Token(Token = "0x170005AE")]
		public virtual bool IsReadOnly
		{
			[Address(RVA = "0x1B57760", Offset = "0x1B57760", Length = "0x8")]
			[Token(Token = "0x6001761")]
			 get { } //Length: 8
		}

		[Token(Token = "0x170005AC")]
		public virtual string Name
		{
			[Address(RVA = "0x1B576E0", Offset = "0x1B576E0", Length = "0x40")]
			[Token(Token = "0x600175F")]
			 get { } //Length: 64
		}

		[Token(Token = "0x170005AD")]
		public virtual string ussName
		{
			[Address(RVA = "0x1B57720", Offset = "0x1B57720", Length = "0x40")]
			[Token(Token = "0x6001760")]
			 get { } //Length: 64
		}

		[Address(RVA = "0x1B4FFB0", Offset = "0x1B4FFB0", Length = "0x4")]
		[Token(Token = "0x6001764")]
		public RotateProperty() { }

		[Address(RVA = "0x1B57760", Offset = "0x1B57760", Length = "0x8")]
		[Token(Token = "0x6001761")]
		public virtual bool get_IsReadOnly() { }

		[Address(RVA = "0x1B576E0", Offset = "0x1B576E0", Length = "0x40")]
		[Token(Token = "0x600175F")]
		public virtual string get_Name() { }

		[Address(RVA = "0x1B57720", Offset = "0x1B57720", Length = "0x40")]
		[Token(Token = "0x6001760")]
		public virtual string get_ussName() { }

		[Address(RVA = "0x1B57768", Offset = "0x1B57768", Length = "0xC8")]
		[Token(Token = "0x6001762")]
		public virtual StyleRotate GetValue(ref InlineStyleAccess container) { }

		[Address(RVA = "0x1B57830", Offset = "0x1B57830", Length = "0xDC")]
		[Token(Token = "0x6001763")]
		public virtual void SetValue(ref InlineStyleAccess container, StyleRotate value) { }

	}

	[Token(Token = "0x2000313")]
	private class ScaleProperty : InlineStyleScaleProperty
	{

		[Token(Token = "0x170005B1")]
		public virtual bool IsReadOnly
		{
			[Address(RVA = "0x1B579D4", Offset = "0x1B579D4", Length = "0x8")]
			[Token(Token = "0x6001767")]
			 get { } //Length: 8
		}

		[Token(Token = "0x170005AF")]
		public virtual string Name
		{
			[Address(RVA = "0x1B57954", Offset = "0x1B57954", Length = "0x40")]
			[Token(Token = "0x6001765")]
			 get { } //Length: 64
		}

		[Token(Token = "0x170005B0")]
		public virtual string ussName
		{
			[Address(RVA = "0x1B57994", Offset = "0x1B57994", Length = "0x40")]
			[Token(Token = "0x6001766")]
			 get { } //Length: 64
		}

		[Address(RVA = "0x1B4FFB4", Offset = "0x1B4FFB4", Length = "0x4")]
		[Token(Token = "0x600176A")]
		public ScaleProperty() { }

		[Address(RVA = "0x1B579D4", Offset = "0x1B579D4", Length = "0x8")]
		[Token(Token = "0x6001767")]
		public virtual bool get_IsReadOnly() { }

		[Address(RVA = "0x1B57954", Offset = "0x1B57954", Length = "0x40")]
		[Token(Token = "0x6001765")]
		public virtual string get_Name() { }

		[Address(RVA = "0x1B57994", Offset = "0x1B57994", Length = "0x40")]
		[Token(Token = "0x6001766")]
		public virtual string get_ussName() { }

		[Address(RVA = "0x1B579DC", Offset = "0x1B579DC", Length = "0xC8")]
		[Token(Token = "0x6001768")]
		public virtual StyleScale GetValue(ref InlineStyleAccess container) { }

		[Address(RVA = "0x1B57AA4", Offset = "0x1B57AA4", Length = "0xDC")]
		[Token(Token = "0x6001769")]
		public virtual void SetValue(ref InlineStyleAccess container, StyleScale value) { }

	}

	[Token(Token = "0x2000314")]
	private class TextOverflowProperty : InlineStyleEnumProperty<TextOverflow>
	{

		[Token(Token = "0x170005B4")]
		public virtual bool IsReadOnly
		{
			[Address(RVA = "0x1B57C48", Offset = "0x1B57C48", Length = "0x8")]
			[Token(Token = "0x600176D")]
			 get { } //Length: 8
		}

		[Token(Token = "0x170005B2")]
		public virtual string Name
		{
			[Address(RVA = "0x1B57BC8", Offset = "0x1B57BC8", Length = "0x40")]
			[Token(Token = "0x600176B")]
			 get { } //Length: 64
		}

		[Token(Token = "0x170005B3")]
		public virtual string ussName
		{
			[Address(RVA = "0x1B57C08", Offset = "0x1B57C08", Length = "0x40")]
			[Token(Token = "0x600176C")]
			 get { } //Length: 64
		}

		[Address(RVA = "0x1B4FFB8", Offset = "0x1B4FFB8", Length = "0x48")]
		[Token(Token = "0x6001770")]
		public TextOverflowProperty() { }

		[Address(RVA = "0x1B57C48", Offset = "0x1B57C48", Length = "0x8")]
		[Token(Token = "0x600176D")]
		public virtual bool get_IsReadOnly() { }

		[Address(RVA = "0x1B57BC8", Offset = "0x1B57BC8", Length = "0x40")]
		[Token(Token = "0x600176B")]
		public virtual string get_Name() { }

		[Address(RVA = "0x1B57C08", Offset = "0x1B57C08", Length = "0x40")]
		[Token(Token = "0x600176C")]
		public virtual string get_ussName() { }

		[Address(RVA = "0x1B57C50", Offset = "0x1B57C50", Length = "0xA4")]
		[Token(Token = "0x600176E")]
		public virtual StyleEnum<TextOverflow> GetValue(ref InlineStyleAccess container) { }

		[Address(RVA = "0x1B57CF4", Offset = "0x1B57CF4", Length = "0xAC")]
		[Token(Token = "0x600176F")]
		public virtual void SetValue(ref InlineStyleAccess container, StyleEnum<TextOverflow> value) { }

	}

	[Token(Token = "0x2000315")]
	private class TextShadowProperty : InlineStyleTextShadowProperty
	{

		[Token(Token = "0x170005B7")]
		public virtual bool IsReadOnly
		{
			[Address(RVA = "0x1B57E20", Offset = "0x1B57E20", Length = "0x8")]
			[Token(Token = "0x6001773")]
			 get { } //Length: 8
		}

		[Token(Token = "0x170005B5")]
		public virtual string Name
		{
			[Address(RVA = "0x1B57DA0", Offset = "0x1B57DA0", Length = "0x40")]
			[Token(Token = "0x6001771")]
			 get { } //Length: 64
		}

		[Token(Token = "0x170005B6")]
		public virtual string ussName
		{
			[Address(RVA = "0x1B57DE0", Offset = "0x1B57DE0", Length = "0x40")]
			[Token(Token = "0x6001772")]
			 get { } //Length: 64
		}

		[Address(RVA = "0x1B50000", Offset = "0x1B50000", Length = "0x4")]
		[Token(Token = "0x6001776")]
		public TextShadowProperty() { }

		[Address(RVA = "0x1B57E20", Offset = "0x1B57E20", Length = "0x8")]
		[Token(Token = "0x6001773")]
		public virtual bool get_IsReadOnly() { }

		[Address(RVA = "0x1B57DA0", Offset = "0x1B57DA0", Length = "0x40")]
		[Token(Token = "0x6001771")]
		public virtual string get_Name() { }

		[Address(RVA = "0x1B57DE0", Offset = "0x1B57DE0", Length = "0x40")]
		[Token(Token = "0x6001772")]
		public virtual string get_ussName() { }

		[Address(RVA = "0x1B57E28", Offset = "0x1B57E28", Length = "0xC0")]
		[Token(Token = "0x6001774")]
		public virtual StyleTextShadow GetValue(ref InlineStyleAccess container) { }

		[Address(RVA = "0x1B57EE8", Offset = "0x1B57EE8", Length = "0xCC")]
		[Token(Token = "0x6001775")]
		public virtual void SetValue(ref InlineStyleAccess container, StyleTextShadow value) { }

	}

	[Token(Token = "0x2000316")]
	private class TopProperty : InlineStyleLengthProperty
	{

		[Token(Token = "0x170005BA")]
		public virtual bool IsReadOnly
		{
			[Address(RVA = "0x1B5807C", Offset = "0x1B5807C", Length = "0x8")]
			[Token(Token = "0x6001779")]
			 get { } //Length: 8
		}

		[Token(Token = "0x170005B8")]
		public virtual string Name
		{
			[Address(RVA = "0x1B57FFC", Offset = "0x1B57FFC", Length = "0x40")]
			[Token(Token = "0x6001777")]
			 get { } //Length: 64
		}

		[Token(Token = "0x170005B9")]
		public virtual string ussName
		{
			[Address(RVA = "0x1B5803C", Offset = "0x1B5803C", Length = "0x40")]
			[Token(Token = "0x6001778")]
			 get { } //Length: 64
		}

		[Address(RVA = "0x1B50004", Offset = "0x1B50004", Length = "0x4")]
		[Token(Token = "0x600177C")]
		public TopProperty() { }

		[Address(RVA = "0x1B5807C", Offset = "0x1B5807C", Length = "0x8")]
		[Token(Token = "0x6001779")]
		public virtual bool get_IsReadOnly() { }

		[Address(RVA = "0x1B57FFC", Offset = "0x1B57FFC", Length = "0x40")]
		[Token(Token = "0x6001777")]
		public virtual string get_Name() { }

		[Address(RVA = "0x1B5803C", Offset = "0x1B5803C", Length = "0x40")]
		[Token(Token = "0x6001778")]
		public virtual string get_ussName() { }

		[Address(RVA = "0x1B58084", Offset = "0x1B58084", Length = "0xAC")]
		[Token(Token = "0x600177A")]
		public virtual StyleLength GetValue(ref InlineStyleAccess container) { }

		[Address(RVA = "0x1B58130", Offset = "0x1B58130", Length = "0xBC")]
		[Token(Token = "0x600177B")]
		public virtual void SetValue(ref InlineStyleAccess container, StyleLength value) { }

	}

	[Token(Token = "0x2000317")]
	private class TransformOriginProperty : InlineStyleTransformOriginProperty
	{

		[Token(Token = "0x170005BD")]
		public virtual bool IsReadOnly
		{
			[Address(RVA = "0x1B5826C", Offset = "0x1B5826C", Length = "0x8")]
			[Token(Token = "0x600177F")]
			 get { } //Length: 8
		}

		[Token(Token = "0x170005BB")]
		public virtual string Name
		{
			[Address(RVA = "0x1B581EC", Offset = "0x1B581EC", Length = "0x40")]
			[Token(Token = "0x600177D")]
			 get { } //Length: 64
		}

		[Token(Token = "0x170005BC")]
		public virtual string ussName
		{
			[Address(RVA = "0x1B5822C", Offset = "0x1B5822C", Length = "0x40")]
			[Token(Token = "0x600177E")]
			 get { } //Length: 64
		}

		[Address(RVA = "0x1B50008", Offset = "0x1B50008", Length = "0x4")]
		[Token(Token = "0x6001782")]
		public TransformOriginProperty() { }

		[Address(RVA = "0x1B5826C", Offset = "0x1B5826C", Length = "0x8")]
		[Token(Token = "0x600177F")]
		public virtual bool get_IsReadOnly() { }

		[Address(RVA = "0x1B581EC", Offset = "0x1B581EC", Length = "0x40")]
		[Token(Token = "0x600177D")]
		public virtual string get_Name() { }

		[Address(RVA = "0x1B5822C", Offset = "0x1B5822C", Length = "0x40")]
		[Token(Token = "0x600177E")]
		public virtual string get_ussName() { }

		[Address(RVA = "0x1B58274", Offset = "0x1B58274", Length = "0xC8")]
		[Token(Token = "0x6001780")]
		public virtual StyleTransformOrigin GetValue(ref InlineStyleAccess container) { }

		[Address(RVA = "0x1B5833C", Offset = "0x1B5833C", Length = "0xDC")]
		[Token(Token = "0x6001781")]
		public virtual void SetValue(ref InlineStyleAccess container, StyleTransformOrigin value) { }

	}

	[Token(Token = "0x2000318")]
	private class TransitionDelayProperty : InlineStyleListProperty<TimeValue>
	{

		[Token(Token = "0x170005C0")]
		public virtual bool IsReadOnly
		{
			[Address(RVA = "0x1B584E0", Offset = "0x1B584E0", Length = "0x8")]
			[Token(Token = "0x6001785")]
			 get { } //Length: 8
		}

		[Token(Token = "0x170005BE")]
		public virtual string Name
		{
			[Address(RVA = "0x1B58460", Offset = "0x1B58460", Length = "0x40")]
			[Token(Token = "0x6001783")]
			 get { } //Length: 64
		}

		[Token(Token = "0x170005BF")]
		public virtual string ussName
		{
			[Address(RVA = "0x1B584A0", Offset = "0x1B584A0", Length = "0x40")]
			[Token(Token = "0x6001784")]
			 get { } //Length: 64
		}

		[Address(RVA = "0x1B5000C", Offset = "0x1B5000C", Length = "0x48")]
		[Token(Token = "0x6001788")]
		public TransitionDelayProperty() { }

		[Address(RVA = "0x1B584E0", Offset = "0x1B584E0", Length = "0x8")]
		[Token(Token = "0x6001785")]
		public virtual bool get_IsReadOnly() { }

		[Address(RVA = "0x1B58460", Offset = "0x1B58460", Length = "0x40")]
		[Token(Token = "0x6001783")]
		public virtual string get_Name() { }

		[Address(RVA = "0x1B584A0", Offset = "0x1B584A0", Length = "0x40")]
		[Token(Token = "0x6001784")]
		public virtual string get_ussName() { }

		[Address(RVA = "0x1B584E8", Offset = "0x1B584E8", Length = "0xA4")]
		[Token(Token = "0x6001786")]
		public virtual StyleList<TimeValue> GetValue(ref InlineStyleAccess container) { }

		[Address(RVA = "0x1B5858C", Offset = "0x1B5858C", Length = "0xBC")]
		[Token(Token = "0x6001787")]
		public virtual void SetValue(ref InlineStyleAccess container, StyleList<TimeValue> value) { }

	}

	[Token(Token = "0x2000319")]
	private class TransitionDurationProperty : InlineStyleListProperty<TimeValue>
	{

		[Token(Token = "0x170005C3")]
		public virtual bool IsReadOnly
		{
			[Address(RVA = "0x1B586C8", Offset = "0x1B586C8", Length = "0x8")]
			[Token(Token = "0x600178B")]
			 get { } //Length: 8
		}

		[Token(Token = "0x170005C1")]
		public virtual string Name
		{
			[Address(RVA = "0x1B58648", Offset = "0x1B58648", Length = "0x40")]
			[Token(Token = "0x6001789")]
			 get { } //Length: 64
		}

		[Token(Token = "0x170005C2")]
		public virtual string ussName
		{
			[Address(RVA = "0x1B58688", Offset = "0x1B58688", Length = "0x40")]
			[Token(Token = "0x600178A")]
			 get { } //Length: 64
		}

		[Address(RVA = "0x1B50054", Offset = "0x1B50054", Length = "0x48")]
		[Token(Token = "0x600178E")]
		public TransitionDurationProperty() { }

		[Address(RVA = "0x1B586C8", Offset = "0x1B586C8", Length = "0x8")]
		[Token(Token = "0x600178B")]
		public virtual bool get_IsReadOnly() { }

		[Address(RVA = "0x1B58648", Offset = "0x1B58648", Length = "0x40")]
		[Token(Token = "0x6001789")]
		public virtual string get_Name() { }

		[Address(RVA = "0x1B58688", Offset = "0x1B58688", Length = "0x40")]
		[Token(Token = "0x600178A")]
		public virtual string get_ussName() { }

		[Address(RVA = "0x1B586D0", Offset = "0x1B586D0", Length = "0xA4")]
		[Token(Token = "0x600178C")]
		public virtual StyleList<TimeValue> GetValue(ref InlineStyleAccess container) { }

		[Address(RVA = "0x1B58774", Offset = "0x1B58774", Length = "0xBC")]
		[Token(Token = "0x600178D")]
		public virtual void SetValue(ref InlineStyleAccess container, StyleList<TimeValue> value) { }

	}

	[Token(Token = "0x200031A")]
	private class TransitionPropertyProperty : InlineStyleListProperty<StylePropertyName>
	{

		[Token(Token = "0x170005C6")]
		public virtual bool IsReadOnly
		{
			[Address(RVA = "0x1B588B0", Offset = "0x1B588B0", Length = "0x8")]
			[Token(Token = "0x6001791")]
			 get { } //Length: 8
		}

		[Token(Token = "0x170005C4")]
		public virtual string Name
		{
			[Address(RVA = "0x1B58830", Offset = "0x1B58830", Length = "0x40")]
			[Token(Token = "0x600178F")]
			 get { } //Length: 64
		}

		[Token(Token = "0x170005C5")]
		public virtual string ussName
		{
			[Address(RVA = "0x1B58870", Offset = "0x1B58870", Length = "0x40")]
			[Token(Token = "0x6001790")]
			 get { } //Length: 64
		}

		[Address(RVA = "0x1B5009C", Offset = "0x1B5009C", Length = "0x48")]
		[Token(Token = "0x6001794")]
		public TransitionPropertyProperty() { }

		[Address(RVA = "0x1B588B0", Offset = "0x1B588B0", Length = "0x8")]
		[Token(Token = "0x6001791")]
		public virtual bool get_IsReadOnly() { }

		[Address(RVA = "0x1B58830", Offset = "0x1B58830", Length = "0x40")]
		[Token(Token = "0x600178F")]
		public virtual string get_Name() { }

		[Address(RVA = "0x1B58870", Offset = "0x1B58870", Length = "0x40")]
		[Token(Token = "0x6001790")]
		public virtual string get_ussName() { }

		[Address(RVA = "0x1B588B8", Offset = "0x1B588B8", Length = "0xA4")]
		[Token(Token = "0x6001792")]
		public virtual StyleList<StylePropertyName> GetValue(ref InlineStyleAccess container) { }

		[Address(RVA = "0x1B5895C", Offset = "0x1B5895C", Length = "0xBC")]
		[Token(Token = "0x6001793")]
		public virtual void SetValue(ref InlineStyleAccess container, StyleList<StylePropertyName> value) { }

	}

	[Token(Token = "0x200031B")]
	private class TransitionTimingFunctionProperty : InlineStyleListProperty<EasingFunction>
	{

		[Token(Token = "0x170005C9")]
		public virtual bool IsReadOnly
		{
			[Address(RVA = "0x1B58A98", Offset = "0x1B58A98", Length = "0x8")]
			[Token(Token = "0x6001797")]
			 get { } //Length: 8
		}

		[Token(Token = "0x170005C7")]
		public virtual string Name
		{
			[Address(RVA = "0x1B58A18", Offset = "0x1B58A18", Length = "0x40")]
			[Token(Token = "0x6001795")]
			 get { } //Length: 64
		}

		[Token(Token = "0x170005C8")]
		public virtual string ussName
		{
			[Address(RVA = "0x1B58A58", Offset = "0x1B58A58", Length = "0x40")]
			[Token(Token = "0x6001796")]
			 get { } //Length: 64
		}

		[Address(RVA = "0x1B500E4", Offset = "0x1B500E4", Length = "0x48")]
		[Token(Token = "0x600179A")]
		public TransitionTimingFunctionProperty() { }

		[Address(RVA = "0x1B58A98", Offset = "0x1B58A98", Length = "0x8")]
		[Token(Token = "0x6001797")]
		public virtual bool get_IsReadOnly() { }

		[Address(RVA = "0x1B58A18", Offset = "0x1B58A18", Length = "0x40")]
		[Token(Token = "0x6001795")]
		public virtual string get_Name() { }

		[Address(RVA = "0x1B58A58", Offset = "0x1B58A58", Length = "0x40")]
		[Token(Token = "0x6001796")]
		public virtual string get_ussName() { }

		[Address(RVA = "0x1B58AA0", Offset = "0x1B58AA0", Length = "0xA4")]
		[Token(Token = "0x6001798")]
		public virtual StyleList<EasingFunction> GetValue(ref InlineStyleAccess container) { }

		[Address(RVA = "0x1B58B44", Offset = "0x1B58B44", Length = "0xBC")]
		[Token(Token = "0x6001799")]
		public virtual void SetValue(ref InlineStyleAccess container, StyleList<EasingFunction> value) { }

	}

	[Token(Token = "0x200031C")]
	private class TranslateProperty : InlineStyleTranslateProperty
	{

		[Token(Token = "0x170005CC")]
		public virtual bool IsReadOnly
		{
			[Address(RVA = "0x1B58C80", Offset = "0x1B58C80", Length = "0x8")]
			[Token(Token = "0x600179D")]
			 get { } //Length: 8
		}

		[Token(Token = "0x170005CA")]
		public virtual string Name
		{
			[Address(RVA = "0x1B58C00", Offset = "0x1B58C00", Length = "0x40")]
			[Token(Token = "0x600179B")]
			 get { } //Length: 64
		}

		[Token(Token = "0x170005CB")]
		public virtual string ussName
		{
			[Address(RVA = "0x1B58C40", Offset = "0x1B58C40", Length = "0x40")]
			[Token(Token = "0x600179C")]
			 get { } //Length: 64
		}

		[Address(RVA = "0x1B5012C", Offset = "0x1B5012C", Length = "0x4")]
		[Token(Token = "0x60017A0")]
		public TranslateProperty() { }

		[Address(RVA = "0x1B58C80", Offset = "0x1B58C80", Length = "0x8")]
		[Token(Token = "0x600179D")]
		public virtual bool get_IsReadOnly() { }

		[Address(RVA = "0x1B58C00", Offset = "0x1B58C00", Length = "0x40")]
		[Token(Token = "0x600179B")]
		public virtual string get_Name() { }

		[Address(RVA = "0x1B58C40", Offset = "0x1B58C40", Length = "0x40")]
		[Token(Token = "0x600179C")]
		public virtual string get_ussName() { }

		[Address(RVA = "0x1B58C88", Offset = "0x1B58C88", Length = "0xC8")]
		[Token(Token = "0x600179E")]
		public virtual StyleTranslate GetValue(ref InlineStyleAccess container) { }

		[Address(RVA = "0x1B58D50", Offset = "0x1B58D50", Length = "0xDC")]
		[Token(Token = "0x600179F")]
		public virtual void SetValue(ref InlineStyleAccess container, StyleTranslate value) { }

	}

	[Token(Token = "0x200031D")]
	private class UnityBackgroundImageTintColorProperty : InlineStyleColorProperty
	{

		[Token(Token = "0x170005CF")]
		public virtual bool IsReadOnly
		{
			[Address(RVA = "0x1B58EF4", Offset = "0x1B58EF4", Length = "0x8")]
			[Token(Token = "0x60017A3")]
			 get { } //Length: 8
		}

		[Token(Token = "0x170005CD")]
		public virtual string Name
		{
			[Address(RVA = "0x1B58E74", Offset = "0x1B58E74", Length = "0x40")]
			[Token(Token = "0x60017A1")]
			 get { } //Length: 64
		}

		[Token(Token = "0x170005CE")]
		public virtual string ussName
		{
			[Address(RVA = "0x1B58EB4", Offset = "0x1B58EB4", Length = "0x40")]
			[Token(Token = "0x60017A2")]
			 get { } //Length: 64
		}

		[Address(RVA = "0x1B50130", Offset = "0x1B50130", Length = "0x4")]
		[Token(Token = "0x60017A6")]
		public UnityBackgroundImageTintColorProperty() { }

		[Address(RVA = "0x1B58EF4", Offset = "0x1B58EF4", Length = "0x8")]
		[Token(Token = "0x60017A3")]
		public virtual bool get_IsReadOnly() { }

		[Address(RVA = "0x1B58E74", Offset = "0x1B58E74", Length = "0x40")]
		[Token(Token = "0x60017A1")]
		public virtual string get_Name() { }

		[Address(RVA = "0x1B58EB4", Offset = "0x1B58EB4", Length = "0x40")]
		[Token(Token = "0x60017A2")]
		public virtual string get_ussName() { }

		[Address(RVA = "0x1B58EFC", Offset = "0x1B58EFC", Length = "0xC8")]
		[Token(Token = "0x60017A4")]
		public virtual StyleColor GetValue(ref InlineStyleAccess container) { }

		[Address(RVA = "0x1B58FC4", Offset = "0x1B58FC4", Length = "0xDC")]
		[Token(Token = "0x60017A5")]
		public virtual void SetValue(ref InlineStyleAccess container, StyleColor value) { }

	}

	[Token(Token = "0x200031E")]
	private class UnityEditorTextRenderingModeProperty : InlineStyleEnumProperty<EditorTextRenderingMode>
	{

		[Token(Token = "0x170005D2")]
		public virtual bool IsReadOnly
		{
			[Address(RVA = "0x1B59120", Offset = "0x1B59120", Length = "0x8")]
			[Token(Token = "0x60017A9")]
			 get { } //Length: 8
		}

		[Token(Token = "0x170005D0")]
		public virtual string Name
		{
			[Address(RVA = "0x1B590A0", Offset = "0x1B590A0", Length = "0x40")]
			[Token(Token = "0x60017A7")]
			 get { } //Length: 64
		}

		[Token(Token = "0x170005D1")]
		public virtual string ussName
		{
			[Address(RVA = "0x1B590E0", Offset = "0x1B590E0", Length = "0x40")]
			[Token(Token = "0x60017A8")]
			 get { } //Length: 64
		}

		[Address(RVA = "0x1B50134", Offset = "0x1B50134", Length = "0x48")]
		[Token(Token = "0x60017AC")]
		public UnityEditorTextRenderingModeProperty() { }

		[Address(RVA = "0x1B59120", Offset = "0x1B59120", Length = "0x8")]
		[Token(Token = "0x60017A9")]
		public virtual bool get_IsReadOnly() { }

		[Address(RVA = "0x1B590A0", Offset = "0x1B590A0", Length = "0x40")]
		[Token(Token = "0x60017A7")]
		public virtual string get_Name() { }

		[Address(RVA = "0x1B590E0", Offset = "0x1B590E0", Length = "0x40")]
		[Token(Token = "0x60017A8")]
		public virtual string get_ussName() { }

		[Address(RVA = "0x1B59128", Offset = "0x1B59128", Length = "0xA4")]
		[Token(Token = "0x60017AA")]
		public virtual StyleEnum<EditorTextRenderingMode> GetValue(ref InlineStyleAccess container) { }

		[Address(RVA = "0x1B591CC", Offset = "0x1B591CC", Length = "0xAC")]
		[Token(Token = "0x60017AB")]
		public virtual void SetValue(ref InlineStyleAccess container, StyleEnum<EditorTextRenderingMode> value) { }

	}

	[Token(Token = "0x2000320")]
	private class UnityFontDefinitionProperty : InlineStyleFontDefinitionProperty
	{

		[Token(Token = "0x170005D8")]
		public virtual bool IsReadOnly
		{
			[Address(RVA = "0x1B59528", Offset = "0x1B59528", Length = "0x8")]
			[Token(Token = "0x60017B5")]
			 get { } //Length: 8
		}

		[Token(Token = "0x170005D6")]
		public virtual string Name
		{
			[Address(RVA = "0x1B594A8", Offset = "0x1B594A8", Length = "0x40")]
			[Token(Token = "0x60017B3")]
			 get { } //Length: 64
		}

		[Token(Token = "0x170005D7")]
		public virtual string ussName
		{
			[Address(RVA = "0x1B594E8", Offset = "0x1B594E8", Length = "0x40")]
			[Token(Token = "0x60017B4")]
			 get { } //Length: 64
		}

		[Address(RVA = "0x1B50180", Offset = "0x1B50180", Length = "0x4")]
		[Token(Token = "0x60017B8")]
		public UnityFontDefinitionProperty() { }

		[Address(RVA = "0x1B59528", Offset = "0x1B59528", Length = "0x8")]
		[Token(Token = "0x60017B5")]
		public virtual bool get_IsReadOnly() { }

		[Address(RVA = "0x1B594A8", Offset = "0x1B594A8", Length = "0x40")]
		[Token(Token = "0x60017B3")]
		public virtual string get_Name() { }

		[Address(RVA = "0x1B594E8", Offset = "0x1B594E8", Length = "0x40")]
		[Token(Token = "0x60017B4")]
		public virtual string get_ussName() { }

		[Address(RVA = "0x1B59530", Offset = "0x1B59530", Length = "0xC8")]
		[Token(Token = "0x60017B6")]
		public virtual StyleFontDefinition GetValue(ref InlineStyleAccess container) { }

		[Address(RVA = "0x1B595F8", Offset = "0x1B595F8", Length = "0xDC")]
		[Token(Token = "0x60017B7")]
		public virtual void SetValue(ref InlineStyleAccess container, StyleFontDefinition value) { }

	}

	[Token(Token = "0x200031F")]
	private class UnityFontProperty : InlineStyleFontProperty
	{

		[Token(Token = "0x170005D5")]
		public virtual bool IsReadOnly
		{
			[Address(RVA = "0x1B592F8", Offset = "0x1B592F8", Length = "0x8")]
			[Token(Token = "0x60017AF")]
			 get { } //Length: 8
		}

		[Token(Token = "0x170005D3")]
		public virtual string Name
		{
			[Address(RVA = "0x1B59278", Offset = "0x1B59278", Length = "0x40")]
			[Token(Token = "0x60017AD")]
			 get { } //Length: 64
		}

		[Token(Token = "0x170005D4")]
		public virtual string ussName
		{
			[Address(RVA = "0x1B592B8", Offset = "0x1B592B8", Length = "0x40")]
			[Token(Token = "0x60017AE")]
			 get { } //Length: 64
		}

		[Address(RVA = "0x1B5017C", Offset = "0x1B5017C", Length = "0x4")]
		[Token(Token = "0x60017B2")]
		public UnityFontProperty() { }

		[Address(RVA = "0x1B592F8", Offset = "0x1B592F8", Length = "0x8")]
		[Token(Token = "0x60017AF")]
		public virtual bool get_IsReadOnly() { }

		[Address(RVA = "0x1B59278", Offset = "0x1B59278", Length = "0x40")]
		[Token(Token = "0x60017AD")]
		public virtual string get_Name() { }

		[Address(RVA = "0x1B592B8", Offset = "0x1B592B8", Length = "0x40")]
		[Token(Token = "0x60017AE")]
		public virtual string get_ussName() { }

		[Address(RVA = "0x1B59300", Offset = "0x1B59300", Length = "0xA4")]
		[Token(Token = "0x60017B0")]
		public virtual StyleFont GetValue(ref InlineStyleAccess container) { }

		[Address(RVA = "0x1B593A4", Offset = "0x1B593A4", Length = "0xBC")]
		[Token(Token = "0x60017B1")]
		public virtual void SetValue(ref InlineStyleAccess container, StyleFont value) { }

	}

	[Token(Token = "0x2000321")]
	private class UnityFontStyleAndWeightProperty : InlineStyleEnumProperty<FontStyle>
	{

		[Token(Token = "0x170005DB")]
		public virtual bool IsReadOnly
		{
			[Address(RVA = "0x1B59AAC", Offset = "0x1B59AAC", Length = "0x8")]
			[Token(Token = "0x60017BB")]
			 get { } //Length: 8
		}

		[Token(Token = "0x170005D9")]
		public virtual string Name
		{
			[Address(RVA = "0x1B59A2C", Offset = "0x1B59A2C", Length = "0x40")]
			[Token(Token = "0x60017B9")]
			 get { } //Length: 64
		}

		[Token(Token = "0x170005DA")]
		public virtual string ussName
		{
			[Address(RVA = "0x1B59A6C", Offset = "0x1B59A6C", Length = "0x40")]
			[Token(Token = "0x60017BA")]
			 get { } //Length: 64
		}

		[Address(RVA = "0x1B50184", Offset = "0x1B50184", Length = "0x48")]
		[Token(Token = "0x60017BE")]
		public UnityFontStyleAndWeightProperty() { }

		[Address(RVA = "0x1B59AAC", Offset = "0x1B59AAC", Length = "0x8")]
		[Token(Token = "0x60017BB")]
		public virtual bool get_IsReadOnly() { }

		[Address(RVA = "0x1B59A2C", Offset = "0x1B59A2C", Length = "0x40")]
		[Token(Token = "0x60017B9")]
		public virtual string get_Name() { }

		[Address(RVA = "0x1B59A6C", Offset = "0x1B59A6C", Length = "0x40")]
		[Token(Token = "0x60017BA")]
		public virtual string get_ussName() { }

		[Address(RVA = "0x1B59AB4", Offset = "0x1B59AB4", Length = "0xA4")]
		[Token(Token = "0x60017BC")]
		public virtual StyleEnum<FontStyle> GetValue(ref InlineStyleAccess container) { }

		[Address(RVA = "0x1B59B58", Offset = "0x1B59B58", Length = "0xAC")]
		[Token(Token = "0x60017BD")]
		public virtual void SetValue(ref InlineStyleAccess container, StyleEnum<FontStyle> value) { }

	}

	[Token(Token = "0x2000322")]
	private class UnityOverflowClipBoxProperty : InlineStyleEnumProperty<OverflowClipBox>
	{

		[Token(Token = "0x170005DE")]
		public virtual bool IsReadOnly
		{
			[Address(RVA = "0x1B59C84", Offset = "0x1B59C84", Length = "0x8")]
			[Token(Token = "0x60017C1")]
			 get { } //Length: 8
		}

		[Token(Token = "0x170005DC")]
		public virtual string Name
		{
			[Address(RVA = "0x1B59C04", Offset = "0x1B59C04", Length = "0x40")]
			[Token(Token = "0x60017BF")]
			 get { } //Length: 64
		}

		[Token(Token = "0x170005DD")]
		public virtual string ussName
		{
			[Address(RVA = "0x1B59C44", Offset = "0x1B59C44", Length = "0x40")]
			[Token(Token = "0x60017C0")]
			 get { } //Length: 64
		}

		[Address(RVA = "0x1B501CC", Offset = "0x1B501CC", Length = "0x48")]
		[Token(Token = "0x60017C4")]
		public UnityOverflowClipBoxProperty() { }

		[Address(RVA = "0x1B59C84", Offset = "0x1B59C84", Length = "0x8")]
		[Token(Token = "0x60017C1")]
		public virtual bool get_IsReadOnly() { }

		[Address(RVA = "0x1B59C04", Offset = "0x1B59C04", Length = "0x40")]
		[Token(Token = "0x60017BF")]
		public virtual string get_Name() { }

		[Address(RVA = "0x1B59C44", Offset = "0x1B59C44", Length = "0x40")]
		[Token(Token = "0x60017C0")]
		public virtual string get_ussName() { }

		[Address(RVA = "0x1B59C8C", Offset = "0x1B59C8C", Length = "0xA4")]
		[Token(Token = "0x60017C2")]
		public virtual StyleEnum<OverflowClipBox> GetValue(ref InlineStyleAccess container) { }

		[Address(RVA = "0x1B59D30", Offset = "0x1B59D30", Length = "0xAC")]
		[Token(Token = "0x60017C3")]
		public virtual void SetValue(ref InlineStyleAccess container, StyleEnum<OverflowClipBox> value) { }

	}

	[Token(Token = "0x2000323")]
	private class UnityParagraphSpacingProperty : InlineStyleLengthProperty
	{

		[Token(Token = "0x170005E1")]
		public virtual bool IsReadOnly
		{
			[Address(RVA = "0x1B59E5C", Offset = "0x1B59E5C", Length = "0x8")]
			[Token(Token = "0x60017C7")]
			 get { } //Length: 8
		}

		[Token(Token = "0x170005DF")]
		public virtual string Name
		{
			[Address(RVA = "0x1B59DDC", Offset = "0x1B59DDC", Length = "0x40")]
			[Token(Token = "0x60017C5")]
			 get { } //Length: 64
		}

		[Token(Token = "0x170005E0")]
		public virtual string ussName
		{
			[Address(RVA = "0x1B59E1C", Offset = "0x1B59E1C", Length = "0x40")]
			[Token(Token = "0x60017C6")]
			 get { } //Length: 64
		}

		[Address(RVA = "0x1B50214", Offset = "0x1B50214", Length = "0x4")]
		[Token(Token = "0x60017CA")]
		public UnityParagraphSpacingProperty() { }

		[Address(RVA = "0x1B59E5C", Offset = "0x1B59E5C", Length = "0x8")]
		[Token(Token = "0x60017C7")]
		public virtual bool get_IsReadOnly() { }

		[Address(RVA = "0x1B59DDC", Offset = "0x1B59DDC", Length = "0x40")]
		[Token(Token = "0x60017C5")]
		public virtual string get_Name() { }

		[Address(RVA = "0x1B59E1C", Offset = "0x1B59E1C", Length = "0x40")]
		[Token(Token = "0x60017C6")]
		public virtual string get_ussName() { }

		[Address(RVA = "0x1B59E64", Offset = "0x1B59E64", Length = "0xAC")]
		[Token(Token = "0x60017C8")]
		public virtual StyleLength GetValue(ref InlineStyleAccess container) { }

		[Address(RVA = "0x1B59F10", Offset = "0x1B59F10", Length = "0xBC")]
		[Token(Token = "0x60017C9")]
		public virtual void SetValue(ref InlineStyleAccess container, StyleLength value) { }

	}

	[Token(Token = "0x2000324")]
	private class UnitySliceBottomProperty : InlineStyleIntProperty
	{

		[Token(Token = "0x170005E4")]
		public virtual bool IsReadOnly
		{
			[Address(RVA = "0x1B5A04C", Offset = "0x1B5A04C", Length = "0x8")]
			[Token(Token = "0x60017CD")]
			 get { } //Length: 8
		}

		[Token(Token = "0x170005E2")]
		public virtual string Name
		{
			[Address(RVA = "0x1B59FCC", Offset = "0x1B59FCC", Length = "0x40")]
			[Token(Token = "0x60017CB")]
			 get { } //Length: 64
		}

		[Token(Token = "0x170005E3")]
		public virtual string ussName
		{
			[Address(RVA = "0x1B5A00C", Offset = "0x1B5A00C", Length = "0x40")]
			[Token(Token = "0x60017CC")]
			 get { } //Length: 64
		}

		[Address(RVA = "0x1B50218", Offset = "0x1B50218", Length = "0x4")]
		[Token(Token = "0x60017D0")]
		public UnitySliceBottomProperty() { }

		[Address(RVA = "0x1B5A04C", Offset = "0x1B5A04C", Length = "0x8")]
		[Token(Token = "0x60017CD")]
		public virtual bool get_IsReadOnly() { }

		[Address(RVA = "0x1B59FCC", Offset = "0x1B59FCC", Length = "0x40")]
		[Token(Token = "0x60017CB")]
		public virtual string get_Name() { }

		[Address(RVA = "0x1B5A00C", Offset = "0x1B5A00C", Length = "0x40")]
		[Token(Token = "0x60017CC")]
		public virtual string get_ussName() { }

		[Address(RVA = "0x1B5A054", Offset = "0x1B5A054", Length = "0xA4")]
		[Token(Token = "0x60017CE")]
		public virtual StyleInt GetValue(ref InlineStyleAccess container) { }

		[Address(RVA = "0x1B5A0F8", Offset = "0x1B5A0F8", Length = "0xAC")]
		[Token(Token = "0x60017CF")]
		public virtual void SetValue(ref InlineStyleAccess container, StyleInt value) { }

	}

	[Token(Token = "0x2000325")]
	private class UnitySliceLeftProperty : InlineStyleIntProperty
	{

		[Token(Token = "0x170005E7")]
		public virtual bool IsReadOnly
		{
			[Address(RVA = "0x1B5A26C", Offset = "0x1B5A26C", Length = "0x8")]
			[Token(Token = "0x60017D3")]
			 get { } //Length: 8
		}

		[Token(Token = "0x170005E5")]
		public virtual string Name
		{
			[Address(RVA = "0x1B5A1EC", Offset = "0x1B5A1EC", Length = "0x40")]
			[Token(Token = "0x60017D1")]
			 get { } //Length: 64
		}

		[Token(Token = "0x170005E6")]
		public virtual string ussName
		{
			[Address(RVA = "0x1B5A22C", Offset = "0x1B5A22C", Length = "0x40")]
			[Token(Token = "0x60017D2")]
			 get { } //Length: 64
		}

		[Address(RVA = "0x1B5021C", Offset = "0x1B5021C", Length = "0x4")]
		[Token(Token = "0x60017D6")]
		public UnitySliceLeftProperty() { }

		[Address(RVA = "0x1B5A26C", Offset = "0x1B5A26C", Length = "0x8")]
		[Token(Token = "0x60017D3")]
		public virtual bool get_IsReadOnly() { }

		[Address(RVA = "0x1B5A1EC", Offset = "0x1B5A1EC", Length = "0x40")]
		[Token(Token = "0x60017D1")]
		public virtual string get_Name() { }

		[Address(RVA = "0x1B5A22C", Offset = "0x1B5A22C", Length = "0x40")]
		[Token(Token = "0x60017D2")]
		public virtual string get_ussName() { }

		[Address(RVA = "0x1B5A274", Offset = "0x1B5A274", Length = "0xA4")]
		[Token(Token = "0x60017D4")]
		public virtual StyleInt GetValue(ref InlineStyleAccess container) { }

		[Address(RVA = "0x1B5A318", Offset = "0x1B5A318", Length = "0xAC")]
		[Token(Token = "0x60017D5")]
		public virtual void SetValue(ref InlineStyleAccess container, StyleInt value) { }

	}

	[Token(Token = "0x2000326")]
	private class UnitySliceRightProperty : InlineStyleIntProperty
	{

		[Token(Token = "0x170005EA")]
		public virtual bool IsReadOnly
		{
			[Address(RVA = "0x1B5A444", Offset = "0x1B5A444", Length = "0x8")]
			[Token(Token = "0x60017D9")]
			 get { } //Length: 8
		}

		[Token(Token = "0x170005E8")]
		public virtual string Name
		{
			[Address(RVA = "0x1B5A3C4", Offset = "0x1B5A3C4", Length = "0x40")]
			[Token(Token = "0x60017D7")]
			 get { } //Length: 64
		}

		[Token(Token = "0x170005E9")]
		public virtual string ussName
		{
			[Address(RVA = "0x1B5A404", Offset = "0x1B5A404", Length = "0x40")]
			[Token(Token = "0x60017D8")]
			 get { } //Length: 64
		}

		[Address(RVA = "0x1B50220", Offset = "0x1B50220", Length = "0x4")]
		[Token(Token = "0x60017DC")]
		public UnitySliceRightProperty() { }

		[Address(RVA = "0x1B5A444", Offset = "0x1B5A444", Length = "0x8")]
		[Token(Token = "0x60017D9")]
		public virtual bool get_IsReadOnly() { }

		[Address(RVA = "0x1B5A3C4", Offset = "0x1B5A3C4", Length = "0x40")]
		[Token(Token = "0x60017D7")]
		public virtual string get_Name() { }

		[Address(RVA = "0x1B5A404", Offset = "0x1B5A404", Length = "0x40")]
		[Token(Token = "0x60017D8")]
		public virtual string get_ussName() { }

		[Address(RVA = "0x1B5A44C", Offset = "0x1B5A44C", Length = "0xA4")]
		[Token(Token = "0x60017DA")]
		public virtual StyleInt GetValue(ref InlineStyleAccess container) { }

		[Address(RVA = "0x1B5A4F0", Offset = "0x1B5A4F0", Length = "0xAC")]
		[Token(Token = "0x60017DB")]
		public virtual void SetValue(ref InlineStyleAccess container, StyleInt value) { }

	}

	[Token(Token = "0x2000327")]
	private class UnitySliceScaleProperty : InlineStyleFloatProperty
	{

		[Token(Token = "0x170005ED")]
		public virtual bool IsReadOnly
		{
			[Address(RVA = "0x1B5A61C", Offset = "0x1B5A61C", Length = "0x8")]
			[Token(Token = "0x60017DF")]
			 get { } //Length: 8
		}

		[Token(Token = "0x170005EB")]
		public virtual string Name
		{
			[Address(RVA = "0x1B5A59C", Offset = "0x1B5A59C", Length = "0x40")]
			[Token(Token = "0x60017DD")]
			 get { } //Length: 64
		}

		[Token(Token = "0x170005EC")]
		public virtual string ussName
		{
			[Address(RVA = "0x1B5A5DC", Offset = "0x1B5A5DC", Length = "0x40")]
			[Token(Token = "0x60017DE")]
			 get { } //Length: 64
		}

		[Address(RVA = "0x1B50224", Offset = "0x1B50224", Length = "0x4")]
		[Token(Token = "0x60017E2")]
		public UnitySliceScaleProperty() { }

		[Address(RVA = "0x1B5A61C", Offset = "0x1B5A61C", Length = "0x8")]
		[Token(Token = "0x60017DF")]
		public virtual bool get_IsReadOnly() { }

		[Address(RVA = "0x1B5A59C", Offset = "0x1B5A59C", Length = "0x40")]
		[Token(Token = "0x60017DD")]
		public virtual string get_Name() { }

		[Address(RVA = "0x1B5A5DC", Offset = "0x1B5A5DC", Length = "0x40")]
		[Token(Token = "0x60017DE")]
		public virtual string get_ussName() { }

		[Address(RVA = "0x1B5A624", Offset = "0x1B5A624", Length = "0xA4")]
		[Token(Token = "0x60017E0")]
		public virtual StyleFloat GetValue(ref InlineStyleAccess container) { }

		[Address(RVA = "0x1B5A6C8", Offset = "0x1B5A6C8", Length = "0xAC")]
		[Token(Token = "0x60017E1")]
		public virtual void SetValue(ref InlineStyleAccess container, StyleFloat value) { }

	}

	[Token(Token = "0x2000328")]
	private class UnitySliceTopProperty : InlineStyleIntProperty
	{

		[Token(Token = "0x170005F0")]
		public virtual bool IsReadOnly
		{
			[Address(RVA = "0x1B5A7F4", Offset = "0x1B5A7F4", Length = "0x8")]
			[Token(Token = "0x60017E5")]
			 get { } //Length: 8
		}

		[Token(Token = "0x170005EE")]
		public virtual string Name
		{
			[Address(RVA = "0x1B5A774", Offset = "0x1B5A774", Length = "0x40")]
			[Token(Token = "0x60017E3")]
			 get { } //Length: 64
		}

		[Token(Token = "0x170005EF")]
		public virtual string ussName
		{
			[Address(RVA = "0x1B5A7B4", Offset = "0x1B5A7B4", Length = "0x40")]
			[Token(Token = "0x60017E4")]
			 get { } //Length: 64
		}

		[Address(RVA = "0x1B50228", Offset = "0x1B50228", Length = "0x4")]
		[Token(Token = "0x60017E8")]
		public UnitySliceTopProperty() { }

		[Address(RVA = "0x1B5A7F4", Offset = "0x1B5A7F4", Length = "0x8")]
		[Token(Token = "0x60017E5")]
		public virtual bool get_IsReadOnly() { }

		[Address(RVA = "0x1B5A774", Offset = "0x1B5A774", Length = "0x40")]
		[Token(Token = "0x60017E3")]
		public virtual string get_Name() { }

		[Address(RVA = "0x1B5A7B4", Offset = "0x1B5A7B4", Length = "0x40")]
		[Token(Token = "0x60017E4")]
		public virtual string get_ussName() { }

		[Address(RVA = "0x1B5A7FC", Offset = "0x1B5A7FC", Length = "0xA4")]
		[Token(Token = "0x60017E6")]
		public virtual StyleInt GetValue(ref InlineStyleAccess container) { }

		[Address(RVA = "0x1B5A8A0", Offset = "0x1B5A8A0", Length = "0xAC")]
		[Token(Token = "0x60017E7")]
		public virtual void SetValue(ref InlineStyleAccess container, StyleInt value) { }

	}

	[Token(Token = "0x2000329")]
	private class UnitySliceTypeProperty : InlineStyleEnumProperty<SliceType>
	{

		[Token(Token = "0x170005F3")]
		public virtual bool IsReadOnly
		{
			[Address(RVA = "0x1B5A9CC", Offset = "0x1B5A9CC", Length = "0x8")]
			[Token(Token = "0x60017EB")]
			 get { } //Length: 8
		}

		[Token(Token = "0x170005F1")]
		public virtual string Name
		{
			[Address(RVA = "0x1B5A94C", Offset = "0x1B5A94C", Length = "0x40")]
			[Token(Token = "0x60017E9")]
			 get { } //Length: 64
		}

		[Token(Token = "0x170005F2")]
		public virtual string ussName
		{
			[Address(RVA = "0x1B5A98C", Offset = "0x1B5A98C", Length = "0x40")]
			[Token(Token = "0x60017EA")]
			 get { } //Length: 64
		}

		[Address(RVA = "0x1B5022C", Offset = "0x1B5022C", Length = "0x48")]
		[Token(Token = "0x60017EE")]
		public UnitySliceTypeProperty() { }

		[Address(RVA = "0x1B5A9CC", Offset = "0x1B5A9CC", Length = "0x8")]
		[Token(Token = "0x60017EB")]
		public virtual bool get_IsReadOnly() { }

		[Address(RVA = "0x1B5A94C", Offset = "0x1B5A94C", Length = "0x40")]
		[Token(Token = "0x60017E9")]
		public virtual string get_Name() { }

		[Address(RVA = "0x1B5A98C", Offset = "0x1B5A98C", Length = "0x40")]
		[Token(Token = "0x60017EA")]
		public virtual string get_ussName() { }

		[Address(RVA = "0x1B5A9D4", Offset = "0x1B5A9D4", Length = "0xA4")]
		[Token(Token = "0x60017EC")]
		public virtual StyleEnum<SliceType> GetValue(ref InlineStyleAccess container) { }

		[Address(RVA = "0x1B5AA78", Offset = "0x1B5AA78", Length = "0xAC")]
		[Token(Token = "0x60017ED")]
		public virtual void SetValue(ref InlineStyleAccess container, StyleEnum<SliceType> value) { }

	}

	[Token(Token = "0x200032A")]
	private class UnityTextAlignProperty : InlineStyleEnumProperty<TextAnchor>
	{

		[Token(Token = "0x170005F6")]
		public virtual bool IsReadOnly
		{
			[Address(RVA = "0x1B5ABA4", Offset = "0x1B5ABA4", Length = "0x8")]
			[Token(Token = "0x60017F1")]
			 get { } //Length: 8
		}

		[Token(Token = "0x170005F4")]
		public virtual string Name
		{
			[Address(RVA = "0x1B5AB24", Offset = "0x1B5AB24", Length = "0x40")]
			[Token(Token = "0x60017EF")]
			 get { } //Length: 64
		}

		[Token(Token = "0x170005F5")]
		public virtual string ussName
		{
			[Address(RVA = "0x1B5AB64", Offset = "0x1B5AB64", Length = "0x40")]
			[Token(Token = "0x60017F0")]
			 get { } //Length: 64
		}

		[Address(RVA = "0x1B50274", Offset = "0x1B50274", Length = "0x48")]
		[Token(Token = "0x60017F4")]
		public UnityTextAlignProperty() { }

		[Address(RVA = "0x1B5ABA4", Offset = "0x1B5ABA4", Length = "0x8")]
		[Token(Token = "0x60017F1")]
		public virtual bool get_IsReadOnly() { }

		[Address(RVA = "0x1B5AB24", Offset = "0x1B5AB24", Length = "0x40")]
		[Token(Token = "0x60017EF")]
		public virtual string get_Name() { }

		[Address(RVA = "0x1B5AB64", Offset = "0x1B5AB64", Length = "0x40")]
		[Token(Token = "0x60017F0")]
		public virtual string get_ussName() { }

		[Address(RVA = "0x1B5ABAC", Offset = "0x1B5ABAC", Length = "0xA4")]
		[Token(Token = "0x60017F2")]
		public virtual StyleEnum<TextAnchor> GetValue(ref InlineStyleAccess container) { }

		[Address(RVA = "0x1B5AC50", Offset = "0x1B5AC50", Length = "0xAC")]
		[Token(Token = "0x60017F3")]
		public virtual void SetValue(ref InlineStyleAccess container, StyleEnum<TextAnchor> value) { }

	}

	[Token(Token = "0x200032B")]
	private class UnityTextGeneratorProperty : InlineStyleEnumProperty<TextGeneratorType>
	{

		[Token(Token = "0x170005F9")]
		public virtual bool IsReadOnly
		{
			[Address(RVA = "0x1B5AD7C", Offset = "0x1B5AD7C", Length = "0x8")]
			[Token(Token = "0x60017F7")]
			 get { } //Length: 8
		}

		[Token(Token = "0x170005F7")]
		public virtual string Name
		{
			[Address(RVA = "0x1B5ACFC", Offset = "0x1B5ACFC", Length = "0x40")]
			[Token(Token = "0x60017F5")]
			 get { } //Length: 64
		}

		[Token(Token = "0x170005F8")]
		public virtual string ussName
		{
			[Address(RVA = "0x1B5AD3C", Offset = "0x1B5AD3C", Length = "0x40")]
			[Token(Token = "0x60017F6")]
			 get { } //Length: 64
		}

		[Address(RVA = "0x1B502BC", Offset = "0x1B502BC", Length = "0x48")]
		[Token(Token = "0x60017FA")]
		public UnityTextGeneratorProperty() { }

		[Address(RVA = "0x1B5AD7C", Offset = "0x1B5AD7C", Length = "0x8")]
		[Token(Token = "0x60017F7")]
		public virtual bool get_IsReadOnly() { }

		[Address(RVA = "0x1B5ACFC", Offset = "0x1B5ACFC", Length = "0x40")]
		[Token(Token = "0x60017F5")]
		public virtual string get_Name() { }

		[Address(RVA = "0x1B5AD3C", Offset = "0x1B5AD3C", Length = "0x40")]
		[Token(Token = "0x60017F6")]
		public virtual string get_ussName() { }

		[Address(RVA = "0x1B5AD84", Offset = "0x1B5AD84", Length = "0xA4")]
		[Token(Token = "0x60017F8")]
		public virtual StyleEnum<TextGeneratorType> GetValue(ref InlineStyleAccess container) { }

		[Address(RVA = "0x1B5AE28", Offset = "0x1B5AE28", Length = "0xAC")]
		[Token(Token = "0x60017F9")]
		public virtual void SetValue(ref InlineStyleAccess container, StyleEnum<TextGeneratorType> value) { }

	}

	[Token(Token = "0x200032C")]
	private class UnityTextOutlineColorProperty : InlineStyleColorProperty
	{

		[Token(Token = "0x170005FC")]
		public virtual bool IsReadOnly
		{
			[Address(RVA = "0x1B5AF54", Offset = "0x1B5AF54", Length = "0x8")]
			[Token(Token = "0x60017FD")]
			 get { } //Length: 8
		}

		[Token(Token = "0x170005FA")]
		public virtual string Name
		{
			[Address(RVA = "0x1B5AED4", Offset = "0x1B5AED4", Length = "0x40")]
			[Token(Token = "0x60017FB")]
			 get { } //Length: 64
		}

		[Token(Token = "0x170005FB")]
		public virtual string ussName
		{
			[Address(RVA = "0x1B5AF14", Offset = "0x1B5AF14", Length = "0x40")]
			[Token(Token = "0x60017FC")]
			 get { } //Length: 64
		}

		[Address(RVA = "0x1B50304", Offset = "0x1B50304", Length = "0x4")]
		[Token(Token = "0x6001800")]
		public UnityTextOutlineColorProperty() { }

		[Address(RVA = "0x1B5AF54", Offset = "0x1B5AF54", Length = "0x8")]
		[Token(Token = "0x60017FD")]
		public virtual bool get_IsReadOnly() { }

		[Address(RVA = "0x1B5AED4", Offset = "0x1B5AED4", Length = "0x40")]
		[Token(Token = "0x60017FB")]
		public virtual string get_Name() { }

		[Address(RVA = "0x1B5AF14", Offset = "0x1B5AF14", Length = "0x40")]
		[Token(Token = "0x60017FC")]
		public virtual string get_ussName() { }

		[Address(RVA = "0x1B5AF5C", Offset = "0x1B5AF5C", Length = "0xC8")]
		[Token(Token = "0x60017FE")]
		public virtual StyleColor GetValue(ref InlineStyleAccess container) { }

		[Address(RVA = "0x1B5B024", Offset = "0x1B5B024", Length = "0xDC")]
		[Token(Token = "0x60017FF")]
		public virtual void SetValue(ref InlineStyleAccess container, StyleColor value) { }

	}

	[Token(Token = "0x200032D")]
	private class UnityTextOutlineWidthProperty : InlineStyleFloatProperty
	{

		[Token(Token = "0x170005FF")]
		public virtual bool IsReadOnly
		{
			[Address(RVA = "0x1B5B180", Offset = "0x1B5B180", Length = "0x8")]
			[Token(Token = "0x6001803")]
			 get { } //Length: 8
		}

		[Token(Token = "0x170005FD")]
		public virtual string Name
		{
			[Address(RVA = "0x1B5B100", Offset = "0x1B5B100", Length = "0x40")]
			[Token(Token = "0x6001801")]
			 get { } //Length: 64
		}

		[Token(Token = "0x170005FE")]
		public virtual string ussName
		{
			[Address(RVA = "0x1B5B140", Offset = "0x1B5B140", Length = "0x40")]
			[Token(Token = "0x6001802")]
			 get { } //Length: 64
		}

		[Address(RVA = "0x1B50308", Offset = "0x1B50308", Length = "0x4")]
		[Token(Token = "0x6001806")]
		public UnityTextOutlineWidthProperty() { }

		[Address(RVA = "0x1B5B180", Offset = "0x1B5B180", Length = "0x8")]
		[Token(Token = "0x6001803")]
		public virtual bool get_IsReadOnly() { }

		[Address(RVA = "0x1B5B100", Offset = "0x1B5B100", Length = "0x40")]
		[Token(Token = "0x6001801")]
		public virtual string get_Name() { }

		[Address(RVA = "0x1B5B140", Offset = "0x1B5B140", Length = "0x40")]
		[Token(Token = "0x6001802")]
		public virtual string get_ussName() { }

		[Address(RVA = "0x1B5B188", Offset = "0x1B5B188", Length = "0xA4")]
		[Token(Token = "0x6001804")]
		public virtual StyleFloat GetValue(ref InlineStyleAccess container) { }

		[Address(RVA = "0x1B5B22C", Offset = "0x1B5B22C", Length = "0xAC")]
		[Token(Token = "0x6001805")]
		public virtual void SetValue(ref InlineStyleAccess container, StyleFloat value) { }

	}

	[Token(Token = "0x200032E")]
	private class UnityTextOverflowPositionProperty : InlineStyleEnumProperty<TextOverflowPosition>
	{

		[Token(Token = "0x17000602")]
		public virtual bool IsReadOnly
		{
			[Address(RVA = "0x1B5B358", Offset = "0x1B5B358", Length = "0x8")]
			[Token(Token = "0x6001809")]
			 get { } //Length: 8
		}

		[Token(Token = "0x17000600")]
		public virtual string Name
		{
			[Address(RVA = "0x1B5B2D8", Offset = "0x1B5B2D8", Length = "0x40")]
			[Token(Token = "0x6001807")]
			 get { } //Length: 64
		}

		[Token(Token = "0x17000601")]
		public virtual string ussName
		{
			[Address(RVA = "0x1B5B318", Offset = "0x1B5B318", Length = "0x40")]
			[Token(Token = "0x6001808")]
			 get { } //Length: 64
		}

		[Address(RVA = "0x1B5030C", Offset = "0x1B5030C", Length = "0x48")]
		[Token(Token = "0x600180C")]
		public UnityTextOverflowPositionProperty() { }

		[Address(RVA = "0x1B5B358", Offset = "0x1B5B358", Length = "0x8")]
		[Token(Token = "0x6001809")]
		public virtual bool get_IsReadOnly() { }

		[Address(RVA = "0x1B5B2D8", Offset = "0x1B5B2D8", Length = "0x40")]
		[Token(Token = "0x6001807")]
		public virtual string get_Name() { }

		[Address(RVA = "0x1B5B318", Offset = "0x1B5B318", Length = "0x40")]
		[Token(Token = "0x6001808")]
		public virtual string get_ussName() { }

		[Address(RVA = "0x1B5B360", Offset = "0x1B5B360", Length = "0xA4")]
		[Token(Token = "0x600180A")]
		public virtual StyleEnum<TextOverflowPosition> GetValue(ref InlineStyleAccess container) { }

		[Address(RVA = "0x1B5B404", Offset = "0x1B5B404", Length = "0xAC")]
		[Token(Token = "0x600180B")]
		public virtual void SetValue(ref InlineStyleAccess container, StyleEnum<TextOverflowPosition> value) { }

	}

	[Token(Token = "0x200032F")]
	private class VisibilityProperty : InlineStyleEnumProperty<Visibility>
	{

		[Token(Token = "0x17000605")]
		public virtual bool IsReadOnly
		{
			[Address(RVA = "0x1B5B530", Offset = "0x1B5B530", Length = "0x8")]
			[Token(Token = "0x600180F")]
			 get { } //Length: 8
		}

		[Token(Token = "0x17000603")]
		public virtual string Name
		{
			[Address(RVA = "0x1B5B4B0", Offset = "0x1B5B4B0", Length = "0x40")]
			[Token(Token = "0x600180D")]
			 get { } //Length: 64
		}

		[Token(Token = "0x17000604")]
		public virtual string ussName
		{
			[Address(RVA = "0x1B5B4F0", Offset = "0x1B5B4F0", Length = "0x40")]
			[Token(Token = "0x600180E")]
			 get { } //Length: 64
		}

		[Address(RVA = "0x1B50354", Offset = "0x1B50354", Length = "0x48")]
		[Token(Token = "0x6001812")]
		public VisibilityProperty() { }

		[Address(RVA = "0x1B5B530", Offset = "0x1B5B530", Length = "0x8")]
		[Token(Token = "0x600180F")]
		public virtual bool get_IsReadOnly() { }

		[Address(RVA = "0x1B5B4B0", Offset = "0x1B5B4B0", Length = "0x40")]
		[Token(Token = "0x600180D")]
		public virtual string get_Name() { }

		[Address(RVA = "0x1B5B4F0", Offset = "0x1B5B4F0", Length = "0x40")]
		[Token(Token = "0x600180E")]
		public virtual string get_ussName() { }

		[Address(RVA = "0x1B5B538", Offset = "0x1B5B538", Length = "0xA4")]
		[Token(Token = "0x6001810")]
		public virtual StyleEnum<Visibility> GetValue(ref InlineStyleAccess container) { }

		[Address(RVA = "0x1B5B5DC", Offset = "0x1B5B5DC", Length = "0xAC")]
		[Token(Token = "0x6001811")]
		public virtual void SetValue(ref InlineStyleAccess container, StyleEnum<Visibility> value) { }

	}

	[Token(Token = "0x2000330")]
	private class WhiteSpaceProperty : InlineStyleEnumProperty<WhiteSpace>
	{

		[Token(Token = "0x17000608")]
		public virtual bool IsReadOnly
		{
			[Address(RVA = "0x1B5B708", Offset = "0x1B5B708", Length = "0x8")]
			[Token(Token = "0x6001815")]
			 get { } //Length: 8
		}

		[Token(Token = "0x17000606")]
		public virtual string Name
		{
			[Address(RVA = "0x1B5B688", Offset = "0x1B5B688", Length = "0x40")]
			[Token(Token = "0x6001813")]
			 get { } //Length: 64
		}

		[Token(Token = "0x17000607")]
		public virtual string ussName
		{
			[Address(RVA = "0x1B5B6C8", Offset = "0x1B5B6C8", Length = "0x40")]
			[Token(Token = "0x6001814")]
			 get { } //Length: 64
		}

		[Address(RVA = "0x1B5039C", Offset = "0x1B5039C", Length = "0x48")]
		[Token(Token = "0x6001818")]
		public WhiteSpaceProperty() { }

		[Address(RVA = "0x1B5B708", Offset = "0x1B5B708", Length = "0x8")]
		[Token(Token = "0x6001815")]
		public virtual bool get_IsReadOnly() { }

		[Address(RVA = "0x1B5B688", Offset = "0x1B5B688", Length = "0x40")]
		[Token(Token = "0x6001813")]
		public virtual string get_Name() { }

		[Address(RVA = "0x1B5B6C8", Offset = "0x1B5B6C8", Length = "0x40")]
		[Token(Token = "0x6001814")]
		public virtual string get_ussName() { }

		[Address(RVA = "0x1B5B710", Offset = "0x1B5B710", Length = "0xA4")]
		[Token(Token = "0x6001816")]
		public virtual StyleEnum<WhiteSpace> GetValue(ref InlineStyleAccess container) { }

		[Address(RVA = "0x1B5B7B4", Offset = "0x1B5B7B4", Length = "0xAC")]
		[Token(Token = "0x6001817")]
		public virtual void SetValue(ref InlineStyleAccess container, StyleEnum<WhiteSpace> value) { }

	}

	[Token(Token = "0x2000331")]
	private class WidthProperty : InlineStyleLengthProperty
	{

		[Token(Token = "0x1700060B")]
		public virtual bool IsReadOnly
		{
			[Address(RVA = "0x1B5B8E0", Offset = "0x1B5B8E0", Length = "0x8")]
			[Token(Token = "0x600181B")]
			 get { } //Length: 8
		}

		[Token(Token = "0x17000609")]
		public virtual string Name
		{
			[Address(RVA = "0x1B5B860", Offset = "0x1B5B860", Length = "0x40")]
			[Token(Token = "0x6001819")]
			 get { } //Length: 64
		}

		[Token(Token = "0x1700060A")]
		public virtual string ussName
		{
			[Address(RVA = "0x1B5B8A0", Offset = "0x1B5B8A0", Length = "0x40")]
			[Token(Token = "0x600181A")]
			 get { } //Length: 64
		}

		[Address(RVA = "0x1B503E4", Offset = "0x1B503E4", Length = "0x4")]
		[Token(Token = "0x600181E")]
		public WidthProperty() { }

		[Address(RVA = "0x1B5B8E0", Offset = "0x1B5B8E0", Length = "0x8")]
		[Token(Token = "0x600181B")]
		public virtual bool get_IsReadOnly() { }

		[Address(RVA = "0x1B5B860", Offset = "0x1B5B860", Length = "0x40")]
		[Token(Token = "0x6001819")]
		public virtual string get_Name() { }

		[Address(RVA = "0x1B5B8A0", Offset = "0x1B5B8A0", Length = "0x40")]
		[Token(Token = "0x600181A")]
		public virtual string get_ussName() { }

		[Address(RVA = "0x1B5B8E8", Offset = "0x1B5B8E8", Length = "0xAC")]
		[Token(Token = "0x600181C")]
		public virtual StyleLength GetValue(ref InlineStyleAccess container) { }

		[Address(RVA = "0x1B5B994", Offset = "0x1B5B994", Length = "0xBC")]
		[Token(Token = "0x600181D")]
		public virtual void SetValue(ref InlineStyleAccess container, StyleLength value) { }

	}

	[Token(Token = "0x2000332")]
	private class WordSpacingProperty : InlineStyleLengthProperty
	{

		[Token(Token = "0x1700060E")]
		public virtual bool IsReadOnly
		{
			[Address(RVA = "0x1B5BAD0", Offset = "0x1B5BAD0", Length = "0x8")]
			[Token(Token = "0x6001821")]
			 get { } //Length: 8
		}

		[Token(Token = "0x1700060C")]
		public virtual string Name
		{
			[Address(RVA = "0x1B5BA50", Offset = "0x1B5BA50", Length = "0x40")]
			[Token(Token = "0x600181F")]
			 get { } //Length: 64
		}

		[Token(Token = "0x1700060D")]
		public virtual string ussName
		{
			[Address(RVA = "0x1B5BA90", Offset = "0x1B5BA90", Length = "0x40")]
			[Token(Token = "0x6001820")]
			 get { } //Length: 64
		}

		[Address(RVA = "0x1B503E8", Offset = "0x1B503E8", Length = "0x4")]
		[Token(Token = "0x6001824")]
		public WordSpacingProperty() { }

		[Address(RVA = "0x1B5BAD0", Offset = "0x1B5BAD0", Length = "0x8")]
		[Token(Token = "0x6001821")]
		public virtual bool get_IsReadOnly() { }

		[Address(RVA = "0x1B5BA50", Offset = "0x1B5BA50", Length = "0x40")]
		[Token(Token = "0x600181F")]
		public virtual string get_Name() { }

		[Address(RVA = "0x1B5BA90", Offset = "0x1B5BA90", Length = "0x40")]
		[Token(Token = "0x6001820")]
		public virtual string get_ussName() { }

		[Address(RVA = "0x1B5BAD8", Offset = "0x1B5BAD8", Length = "0xAC")]
		[Token(Token = "0x6001822")]
		public virtual StyleLength GetValue(ref InlineStyleAccess container) { }

		[Address(RVA = "0x1B5BB84", Offset = "0x1B5BB84", Length = "0xBC")]
		[Token(Token = "0x6001823")]
		public virtual void SetValue(ref InlineStyleAccess container, StyleLength value) { }

	}

	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000B90")]
	private readonly List<IProperty`1<InlineStyleAccess>> m_PropertiesList; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000B91")]
	private readonly Dictionary<String, IProperty`1<InlineStyleAccess>> m_PropertiesHash; //Field offset: 0x20

	[Address(RVA = "0x1B4E784", Offset = "0x1B4E784", Length = "0x14FC")]
	[Token(Token = "0x6001628")]
	public InlineStyleAccessPropertyBag() { }

	[Address(RVA = "0xF2B140", Offset = "0xF2B140", Length = "0x120")]
	[Token(Token = "0x6001629")]
	private void AddProperty(InlineStyleProperty<TStyleValue, TValue> property) { }

	[Address(RVA = "0x1B503EC", Offset = "0x1B503EC", Length = "0x64")]
	[Token(Token = "0x600162A")]
	public virtual PropertyCollection<InlineStyleAccess> GetProperties() { }

	[Address(RVA = "0x1B50450", Offset = "0x1B50450", Length = "0x64")]
	[Token(Token = "0x600162B")]
	public virtual PropertyCollection<InlineStyleAccess> GetProperties(ref InlineStyleAccess container) { }

	[Address(RVA = "0x1B504B4", Offset = "0x1B504B4", Length = "0x68")]
	[Token(Token = "0x600162C")]
	public override bool TryGetProperty(ref InlineStyleAccess container, string name, out IProperty<InlineStyleAccess>& property) { }

}

