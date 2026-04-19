using System;
using System.Collections.Generic;

namespace Korotkov.Models;

public partial class Book
{
    public int Id { get; set; }

    public string Title { get; set; } = null!;

    public int IdGenre { get; set; }

    public string Author { get; set; } = null!;

    public string? Description { get; set; }

    public int Price { get; set; }

    public int CountShop { get; set; }

    public int CountStock { get; set; }

    public string? Image { get; set; }

    public virtual Genre IdGenreNavigation { get; set; } = null!;
}
