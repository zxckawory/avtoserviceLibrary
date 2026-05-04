using System;
using System.Collections.Generic;

namespace avtoserviceLibrary.Models;

public partial class FuelType
{
    public int Id { get; set; }

    public string Type { get; set; } = null!;

    public virtual ICollection<Car> Cars { get; set; } = new List<Car>();

    public override string ToString()
    {
        return Type.ToString();
    }
}
