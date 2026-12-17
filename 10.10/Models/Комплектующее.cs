using System;
using System.Collections.Generic;

namespace App10.Models;

public partial class Комплектующее
{
    public int Код { get; set; }

    public string Наименование { get; set; } = null!;

    public int КодКатегории { get; set; }

    public decimal Стоимость { get; set; }

    public virtual КатегорияКомпЩего КодКатегорииNavigation { get; set; } = null!;

    public virtual ICollection<ПоступлениеКомплектующего> ПоступлениеКомплектующегоs { get; set; } = new List<ПоступлениеКомплектующего>();

    public virtual ICollection<РасходКомплектующихНаЗаявку> РасходКомплектующихНаЗаявкуs { get; set; } = new List<РасходКомплектующихНаЗаявку>();
}
