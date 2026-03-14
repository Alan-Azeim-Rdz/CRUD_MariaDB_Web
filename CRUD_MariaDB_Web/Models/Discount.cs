using System;
using System.Collections.Generic;

namespace CRUD_MariaDB_Web.Models;

public partial class Discount
{
    public string Discounttype { get; set; } = null!;

    public string? StorId { get; set; }

    public short? Lowqty { get; set; }

    public short? Highqty { get; set; }

    public decimal Discount1 { get; set; }

    public string? CreatedBy { get; set; }

    public DateTime? CreatedAt { get; set; }

    public string? UpdatedBy { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public string? DeletedBy { get; set; }

    public DateTime? DeletedAt { get; set; }

    public bool? IsActive { get; set; }

    public virtual Store? Stor { get; set; }
}
