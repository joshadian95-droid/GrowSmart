using System;
using System.Collections.Generic;
using System.Text;

namespace GrowSmart3
{
    public class FertilizerExpense
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public decimal Price { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
