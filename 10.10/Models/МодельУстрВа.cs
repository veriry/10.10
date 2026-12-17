using System;
using System.Collections.Generic;

namespace App10.Models;

public partial class МодельУстрВа
{
    public int Код { get; set; }

    public string Наименование { get; set; } = null!;

    public int КодПроизводителя { get; set; }

    public int? ГодВыпуска { get; set; }

    public virtual ПроизводительУстрВа КодПроизводителяNavigation { get; set; } = null!;

    public virtual ICollection<УстройстваКлиента> УстройстваКлиентаs { get; set; } = new List<УстройстваКлиента>();
}
