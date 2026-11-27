using QPay.UI.CreditNoteMatrix;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QPay.UI.Models.GlobalMaster
{
    public class HsnSacRequest
    {
        public int HsnSacId { get; set; }
        public string HsnSacCode { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string CodeType { get; set; } = string.Empty;
        public string GstType { get; set; } = string.Empty; // INTRA / INTER

        public decimal CGSTPercentage { get; set; }
        public decimal SGSTPercentage { get; set; }
        public decimal IGSTPercentage { get; set; }
        public decimal CessPercentage { get; set; }

        public DateTime EffectiveFrom { get; set; }
        public bool IsActive { get; set; }

        public long CreatedBy { get; set; }
        public long ModifiedBy { get; set; }
        public Int32 UserId { get; set; }


    }
}
