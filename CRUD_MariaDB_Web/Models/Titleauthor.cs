using System;
using System.Collections.Generic;

namespace CRUD_MariaDB_Web.Models;

public partial class Titleauthor
{
    public string AuId { get; set; } = null!;

    public string TitleId { get; set; } = null!;

    public sbyte? AuOrd { get; set; }

    public int? Royaltyper { get; set; }

    public string? CreatedBy { get; set; }

    public DateTime? CreatedAt { get; set; }

    public string? UpdatedBy { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public string? DeletedBy { get; set; }

    public DateTime? DeletedAt { get; set; }

    public bool? IsActive { get; set; }

    public virtual Author Au { get; set; } = null!;

    public virtual Title Title { get; set; } = null!;
}
