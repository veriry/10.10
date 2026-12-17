using System;
using System.Collections.Generic;

namespace App10.Models;

public partial class РасходКомплектующихНаЗаявку
{
    public int Код { get; set; }

    public int КодЗаявки { get; set; }

    public int КодКомплектующего { get; set; }

    public int Количество { get; set; }

    public virtual Заявка КодЗаявкиNavigation { get; set; } = null!;

    public virtual Комплектующее КодКомплектующегоNavigation { get; set; } = null!;
}
