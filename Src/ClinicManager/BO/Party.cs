using DevExpress.Persistent.Base;
using DevExpress.Persistent.BaseImpl;
using DevExpress.Xpo;

namespace ClinicManager.BO;

[NonPersistent]
public abstract class Party : BaseObject
{
    protected Party(Session session) : base(session) { }

    [Delayed(true)]
    [Size(SizeAttribute.Unlimited)]
    [ImageEditor(
        ListViewImageEditorMode = ImageEditorMode.PictureEdit,
        DetailViewImageEditorMode = ImageEditorMode.PictureEdit,
        ListViewImageEditorCustomHeight = 40,
        DetailViewImageEditorFixedWidth = 160,
        DetailViewImageEditorFixedHeight = 160)]
    public byte[] Photo
    {
        get => GetDelayedPropertyValue<byte[]>(nameof(Photo));
        set => SetDelayedPropertyValue(nameof(Photo), value);
    }
}
