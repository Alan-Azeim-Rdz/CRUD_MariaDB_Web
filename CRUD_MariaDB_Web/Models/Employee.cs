using System;
using System.Collections.Generic;

namespace CRUD_MariaDB_Web.Models;

public partial class Employee
{
    public string EmpId { get; set; } = null!;

    public string Fname { get; set; } = null!;

    public string? Minit { get; set; }

    public string Lname { get; set; } = null!;

    public short JobId { get; set; }

    public sbyte? JobLvl { get; set; }

    public string PubId { get; set; } = null!;

    public DateTime HireDate { get; set; }

    public string? CreatedBy { get; set; }

    public DateTime? CreatedAt { get; set; }

    public string? UpdatedBy { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public string? DeletedBy { get; set; }

    public DateTime? DeletedAt { get; set; }

    public bool? IsActive { get; set; }

    public virtual Job Job { get; set; } = null!;

    public virtual Publisher Pub { get; set; } = null!;
}
