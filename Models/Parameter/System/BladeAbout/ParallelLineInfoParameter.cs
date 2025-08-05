using MwFramework.ManagerService;
using MXSDC2023.BLL.Cim;
using MXSDC2023.Models.EnumType;
using Stylet;
using System.ComponentModel.Composition;

namespace MXSDC2023.Models.Parameter.System.BladeAbout
{
    [Export(typeof(IParameter))]
    public class ParallelLineInfoParameter : ParameterBase
    {

        public string CameraId { get; set; }
        public double BaseLineWidth { get; set; }

        public double CutLineWidth { get; set; }

        public void Init()
        {
            this.CameraId = string.Empty;
            this.BaseLineWidth = 0;
            this.CutLineWidth = 0;
            this.Write();
        }
    }

    
}
