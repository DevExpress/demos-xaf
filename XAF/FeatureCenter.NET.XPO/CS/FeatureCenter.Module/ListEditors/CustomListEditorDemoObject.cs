using System;
using System.Collections.Generic;
using System.Text;
using DevExpress.Persistent.Base;
using DevExpress.Persistent.BaseImpl;
using System.Drawing;
using DevExpress.Xpo;
using DevExpress.Xpo.Metadata;
using DevExpress.ExpressApp.Demos;

namespace FeatureCenter.Module.ListEditors {
    public interface IPictureItem {
        string ID { get; }
        byte[] Image { get; }
        string Text { get; }
    }

    [Hint(Hints.CustomListEditorObjectHint)]
    [System.ComponentModel.DisplayName(Captions.ListEditors_CustomListEditor)]
    [ImageName("ListEditors.Demo_ListEditors_Custom")]
    public class CustomListEditorDemoObject : BaseObject, IPictureItem {
        public CustomListEditorDemoObject(Session session) : base(session) { }
        [DisplayName]
        public string Title {
            get { return GetPropertyValue<string>(nameof(Title)); }
            set { SetPropertyValue<string>(nameof(Title), value); }
        }
        [ImageEditor()]
        public byte[] Cover {
            get { return GetPropertyValue<byte[]>(nameof(Cover)); }
            set { SetPropertyValue<byte[]>(nameof(Cover), value); }
        }
        public String Director {
            get { return GetPropertyValue<String>(nameof(Director)); }
            set { SetPropertyValue<String>(nameof(Director), value); }
        }
        #region IPictureItem Members
        string IPictureItem.ID {
            get { return Oid.ToString(); }
        }
        byte[] IPictureItem.Image {
            get { return Cover; }
        }
        string IPictureItem.Text {
            get { return String.Format("{0} by {1}", Title, Director); }
        }
        #endregion
    }
}
