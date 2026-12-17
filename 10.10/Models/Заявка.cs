using System;
using System.Collections.Generic;

namespace App10.Models;

public partial class Заявка
{
    public int КодЗаявки { get; set; }

    public DateTime ДатаИВремяЗаявки { get; set; }

    public string СерНомерУстройства { get; set; } = null!;

    public int КодСтатусаЗаявки { get; set; }

    public virtual СтатусЗаявки КодСтатусаЗаявкиNavigation { get; set; } = null!;

    public virtual ICollection<РасходКомплектующихНаЗаявку> РасходКомплектующихНаЗаявкуs { get; set; } = new List<РасходКомплектующихНаЗаявку>();

    public virtual УстройстваКлиента СерНомерУстройстваNavigation { get; set; } = null!;
}
