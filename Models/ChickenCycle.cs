using System;
using System.Collections.Generic;

namespace Chicken_Hatchery.Models
{
    public partial class ChickenCycle
    {
        public ChickenCycle()
        {
            Relationship = new HashSet<Relationship>();
        }

        public int Number { get; set; }
        public DateTime? ReceivedDate { get; set; }
        public DateTime? DudeDate { get; set; }
        public int? CycleDuration { get; set; }
        public string Type { get; set; }
        public int? Quantity { get; set; }
        public double? ReceivedWeight { get; set; }
        public double? DudeWeight { get; set; }

        public virtual ICollection<Relationship> Relationship { get; set; }
    }
}
