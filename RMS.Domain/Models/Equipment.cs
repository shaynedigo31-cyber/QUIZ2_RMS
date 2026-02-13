using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RMS.Domain.Enums;

namespace RMS.Domain.Models;

public class Equipment
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public Guid EquipmentID { get; set; }

    [Required]
    public string? SerialNumber { get; set; }

    [Required]
    public string? Model { get; set; }

    public EquipmentCategory EquipmentCategory { get; set; }
    public BorrowStatus BorrowStatus { get; set; }
    public EquipmentStatus EquipmentStatus { get; set; }
}
