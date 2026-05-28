using System;
using System.Linq;
using System.Text;
using System.ComponentModel;
using System.Collections.Generic;
using DevExpress.Persistent.Base;
using DevExpress.Persistent.BaseImpl;
using DevExpress.Persistent.Base.General;
using DevExpress.ExpressApp.Demos;
using DevExpress.Xpo;
using DevExpress.ExpressApp.Utils;

using ImageType = DevExpress.Drawing.DXImage;

namespace FeatureCenter.Module.Win.TreeList {
	[DefaultProperty(nameof(TreeNodeObject.Name))]
	//[Hint(Hints.TreeNodeObjectHint)]
	//[ImageName("TreeList.TreeNodeObject")]
	public class TreeNodeObject : NamedBaseObject, ITreeNode, ITreeNodeImageProvider {
		private TreeNodeObject parentObject;
		private string additionalObjectInfo;
		public TreeNodeObject(Session session) : base(session) { }
		[Browsable(false)]
		[Association("TreeNodeObject-TreeNodeObjects")]
		public TreeNodeObject ParentObject {
			get { return parentObject; }
			set { SetPropertyValue<TreeNodeObject>(nameof(ParentObject), ref parentObject, value); }
		}
		[Association("TreeNodeObject-TreeNodeObjects"), Aggregated]
		public XPCollection<TreeNodeObject> NestedObjects {
			get { return GetCollection<TreeNodeObject>(nameof(NestedObjects)); }
		}
		public string AdditionalObjectInfo {
			get { return additionalObjectInfo; }
			set { SetPropertyValue<string>(nameof(AdditionalObjectInfo), ref additionalObjectInfo, value); }
		}

		#region ITreeNode Members
		IBindingList ITreeNode.Children {
			get { return NestedObjects; }
		}
		ITreeNode ITreeNode.Parent {
			get { return ParentObject; }
		}
		string ITreeNode.Name {
			get { return base.Name; }
		}
		#endregion

        #region ITreeNodeImageProvider Members
        ImageType ITreeNodeImageProvider.GetImage(out string imageName) {
			if(NestedObjects.Count > 0) {
				imageName = "BO_Category";
			}
			else {
				imageName = "BO_Unknown";
			}
			return ImageLoader.Instance.GetImageInfo(imageName).Image;
		}
		#endregion
	}

}
