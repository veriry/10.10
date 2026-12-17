using System;
using System.Collections.Generic;

namespace App10.Models;

public partial class Пользователь
{
    public int Код { get; set; }

    public string Фио { get; set; } = null!;

    public int КодРоли { get; set; }

    public string? НомерТелефона { get; set; }

    public virtual Роль КодРолиNavigation { get; set; } = null!;

    public virtual ICollection<УстройстваКлиента> УстройстваКлиентаs { get; set; } = new List<УстройстваКлиента>();

    public virtual УчетныеДанные? УчетныеДанные { get; set; }
}
