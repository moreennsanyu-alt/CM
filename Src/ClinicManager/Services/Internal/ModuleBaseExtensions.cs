using System;
using System.Drawing;
using System.Windows.Forms;
using DevExpress.ExpressApp;
using DevExpress.ExpressApp.Win;
using System.Collections.Generic;
using System.Linq;

namespace ClinicManager.Services.Internal;

public static partial class ModuleBaseExtensions{
        public static IEnumerable<(string id,string model)> EmbeddedModels(this ModuleBase module){
            var assembly = module.GetType().Assembly;
            var defaultModelName = $"{ModelStoreBase.ModelDiffDefaultName}.xafml";
            return assembly.GetName().PublicKeyToken() != AssemblyInfo.PublicKeyToken
                ? assembly.GetManifestResourceNames().Where(s => s.EndsWith(".xafml"))
                    .Where(s => !s.EndsWith(defaultModelName))
                    .Select(s => (id:s,model:assembly.GetManifestResourceStream(s).ReadToEnd()))
                : Enumerable.Empty<(string id,string model)>();
        }
    }
