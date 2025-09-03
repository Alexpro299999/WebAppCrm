// Models/DatabaseModels.cs

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebAppCrm.Models;

// --- Existing Models ---
[Table("Клиент")]
public class Client
{
    [Key]
    public int ID { get; set; }
    public string ФИО { get; set; }
    public string? Адрес { get; set; }
    public string? Телефон { get; set; }
    public string? Email { get; set; }
    public DateTime? ДатаРегистрации { get; set; }

    public virtual ICollection<Dogovor> Dogovors { get; set; } = new List<Dogovor>();
}

[Table("Договор")]
public class Dogovor
{
    [Key]
    public int ID { get; set; }
    public int IDКлиента { get; set; }
    public DateTime? ДатаНачала { get; set; }
    public DateTime? ДатаОкончания { get; set; }

    [ForeignKey("IDКлиента")]
    public virtual Client Client { get; set; }
    public virtual ICollection<Oplata> Oplatas { get; set; } = new List<Oplata>();
}

[Table("Оплата")]
public class Oplata
{
    [Key]
    public int ID { get; set; }
    public int IDДоговора { get; set; }
    public DateTime? ДатаОплаты { get; set; }
    [Column(TypeName = "decimal(10, 2)")]
    public decimal Сумма { get; set; }

    [ForeignKey("IDДоговора")]
    public virtual Dogovor Dogovor { get; set; }
}

// --- EAV Models ---
[Table("eav_record_types")]
public class RecordType
{
    [Key]
    public int Id { get; set; }
    public string Descr { get; set; }
}

[Table("eav_entities")]
public class Entity
{
    [Key]
    public int Id { get; set; }
    public int RecordTypeId { get; set; }

    [ForeignKey("RecordTypeId")]
    public virtual RecordType RecordType { get; set; }
    public virtual ICollection<FieldValue> FieldValues { get; set; } = new List<FieldValue>();
}

[Table("eav_record_fields")]
public class RecordField
{
    [Key]
    public int Id { get; set; }
    public int RecordTypeId { get; set; }
    public string FieldName { get; set; }
    public string FieldDataType { get; set; } // ENUM can be represented as string

    [ForeignKey("RecordTypeId")]
    public virtual RecordType RecordType { get; set; }
}

[Table("eav_field_values")]
public class FieldValue
{
    [Key]
    public int Id { get; set; }
    public int EntityId { get; set; }
    public int FieldId { get; set; }
    public string? Value { get; set; }

    [ForeignKey("EntityId")]
    public virtual Entity Entity { get; set; }
    [ForeignKey("FieldId")]
    public virtual RecordField RecordField { get; set; }
}