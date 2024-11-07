using System;
using System.Collections.Generic;
using System.Text;

namespace Gama_Model.ViewModel
{
    public class AddressStickerRowViewModel
    {
        public RGReportRowViewModel AddressLabelCol1 { get; set; }
        public RGReportRowViewModel AddressLabelCol2 { get; set; }
    }

    public class DummyAddressStickerRowViewModel
    {
        public FPTemplateRowViewModel AddressLabelCol1 { get; set; }
        public FPTemplateRowViewModel AddressLabelCol2 { get; set; }
        public FPTemplateRowViewModel AddressLabelCol3 { get; set; }

        public string CoverageName { get; set; }
        public string FPNo { get; set; }
        public string RTNo { get; set; }
        public string LocationAndSegment { get; set; }
        public string HeatNo { get; set; }

    }
}
