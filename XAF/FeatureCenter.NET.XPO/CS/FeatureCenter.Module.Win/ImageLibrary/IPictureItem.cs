using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DevExpress.Drawing;

namespace FeatureCenter.Module.Win {
    public interface IPictureItem {
        string ID { get; }
        Image Image { get; }
        string Text { get; }
    }
}
