using System;
using System.Collections.Generic;

namespace Chicken_Hatchery.Models
{
    public partial class Hatchery
    {
        public Hatchery()
        {
            Relationship = new HashSet<Relationship>();
        }

        public int Number { get; set; }
        public string ProcessingType { get; set; }
        public int? Capacity { get; set; }
        public string Location { get; set; }
        public DateTime? LastCheck { get; set; }

        public virtual ICollection<Relationship> Relationship { get; set; }
    }
}
