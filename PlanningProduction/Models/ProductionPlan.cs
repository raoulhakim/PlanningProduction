using System.ComponentModel.DataAnnotations;

namespace PlanningProduction.Models
{
    public class ProductionPlan
    {
        [Key]
        public int Id { get; set; }

        public int SeninOriginal { get; set; }
        public int SelasaOriginal { get; set; }
        public int RabuOriginal { get; set; }
        public int KamisOriginal { get; set; }
        public int JumatOriginal { get; set; }
        public int SabtuOriginal { get; set; }
        public int MingguOriginal { get; set; }

        public int SeninPlanned { get; set; }
        public int SelasaPlanned { get; set; }
        public int RabuPlanned { get; set; }
        public int KamisPlanned { get; set; }
        public int JumatPlanned { get; set; }
        public int SabtuPlanned { get; set; }
        public int MingguPlanned { get; set; }

        public DateTime CreatedDate { get; set; }
    }
}
