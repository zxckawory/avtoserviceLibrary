using System;
using System.Collections.Generic;

namespace avtoserviceLibrary.Models;

public partial class Order
{
    public int Id { get; set; }

    public DateTime OrderDayTime { get; set; }

    public string? Description { get; set; }

    public string? Image { get; set; }

    public int CarId { get; set; }

    public virtual Car Car { get; set; } = null!;

    public virtual ICollection<Service> Services { get; set; } = new List<Service>();
}
