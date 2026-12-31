using DevExpress.ExpressApp;
using DevExpress.ExpressApp.DC;
using DevExpress.Persistent.Base;
using ClinicManager.Attributes.Appearance;
using ClinicManager.Services;
using ClinicManager.Services.Internal;

namespace ClinicManager.BO{
    [DomainComponent][ForbidCRUD][ForbidNavigation]
    [ImageName("About")]
    public class Welcome : NonPersistentBaseObject {
        public Welcome() => About = GetType().Assembly.GetManifestResourceStream(s => s.EndsWith("Welcome.pdf")).Bytes();
        

        [EditorAlias(EditorAliases.PdfViewerEditor)]
        public byte[] About{ get; set; }
    }
}
