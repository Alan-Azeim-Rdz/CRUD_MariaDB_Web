using System;
using System.Collections.Generic;

namespace CRUD_MariaDB_Web.Models;

public partial class Sale
{
    public string StorId { get; set; } = null!;

    public string OrdNum { get; set; } = null!;

    public DateTime OrdDate { get; set; }

    public short Qty { get; set; }

    public string Payterms { get; set; } = null!;

    public string TitleId { get; set; } = null!;

    public string? CreatedBy { get; set; }

    public DateTime? CreatedAt { get; set; }

    public string? UpdatedBy { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public string? DeletedBy { get; set; }

    public DateTime? DeletedAt { get; set; }

    public bool? IsActive { get; set; }

    public virtual Store Stor { get; set; } = null!;

    public virtual Title Title { get; set; } = null!;
}
