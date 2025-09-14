using System;
using System.Collections.Generic;

namespace Chicken_Hatchery.Models
{
    public partial class Relationship
    {
        public double? FeedQuantity { get; set; }
        public string Vaccination { get; set; }
        public int? DayCount { get; set; }
        public int? DayLoss { get; set; }
        public int HNumber { get; set; }
        public int CcNumber { get; set; }

        public virtual ChickenCycle CcNumberNavigation { get; set; }
        public virtual Hatchery HNumberNavigation { get; set; }
    }
}
